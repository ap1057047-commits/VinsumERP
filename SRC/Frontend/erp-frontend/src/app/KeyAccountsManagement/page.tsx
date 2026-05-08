"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import styles from "./style.module.css";
import { useAppSelector } from "@/store/hooks";
import { useExportXlsx } from "@/hooks/useExportXlsx";

type CustomerOption = {
  code: string;
  label: string;
};

type EmployeeOption = {
  emplid: string;
  label: string;
};

type EditableRow = {
  branch: string;
  customerCode: string;
  customerName: string;
  kamEmplid: string;
  salesPersonEmplid: string;
  managerEmplid: string;
  monthlyContractedValue: string;
  monthlyPotentialValue: string;
};

type SummaryRow = {
  branch: string;
  customerName: string;
  kamPerson: string;
  salesPerson: string;
  manager: string;
  monthlyContractedValue: string;
  monthlyPotentialValue: string;
};

const KeyAccountsManagementPage = () => {
  const {userDetail} = useAppSelector((state) => state.auth)
  const [customerOptions, setCustomerOptions] = useState<CustomerOption[]>([]);
  const [selectedCustomerCode, setSelectedCustomerCode] = useState<string>("");

  const [employees, setEmployees] = useState<EmployeeOption[]>([]);
  const [editRows, setEditRows] = useState<EditableRow[]>([]);
  const [summaryRows, setSummaryRows] = useState<SummaryRow[]>([]);

  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const { exportXlsx } = useExportXlsx();

  const fetchCustomers = async () => {
    try {
      const res = await api.get("/kam/customers", {
        params: {
          userType: userDetail?.userType,
          userCode: userDetail?.userCode
        }
      });
      const data = res.data || [];
      setCustomerOptions(
        data.map((c: any) => ({
          code: String(c.customerCode),
          label: `${c.customerName} - ${c.customerCode} - ${c.branch}`,
        }))
      );
    } catch (err) {
      console.error("Failed to load customers", err);
    }
  };

  const fetchEmployees = async () => {
    try {
      const res = await api.get("/kam/employees");
      const data = res.data || [];
      setEmployees(
        data.map((e: any) => ({
          emplid: String(e.emplid),
          label: `${e.userName} - ${e.emplid}`,
        }))
      );
    } catch (err) {
      console.error("Failed to load employees", err);
    }
  };

  const fetchSummaryGrid = async (customerCode?: string) => {
    try {
      const q = new URLSearchParams();
      if (customerCode) q.set("customerCode", customerCode);
      q.set("userType", userDetail?.userType);
      q.set("userCode", userDetail?.userCode);

      const res = await api.get(`/kam/summary?${q.toString()}`);
      const data = res.data || [];
      setSummaryRows(
        data.map((r: any) => ({
          branch: r.branch ?? "",
          customerName: r.customerName ?? "",
          kamPerson: r.kamPerson ?? "",
          salesPerson: r.salesPerson ?? "",
          manager: r.manager ?? "",
          monthlyContractedValue: r.monthlyContractedValue?.toString() ?? "0",
          monthlyPotentialValue: r.monthlyPotentialValue?.toString() ?? "0",
        }))
      );
    } catch (err) {
      console.error("Failed to load summary grid", err);
      setSummaryRows([]);
    }
  };

  const fetchEditableRows = async (customerCode: string) => {
    if (!customerCode) {
      setEditRows([]);
      return;
    }

    setLoading(true);
    setMessage("");
    try {
      const q = new URLSearchParams();
      q.set("customerCode", customerCode);

      const res = await api.get(`/kam/customer-details?${q.toString()}`);
      const data = res.data || [];

      const mapped: EditableRow[] = data.map((r: any) => ({
        branch: r.branch ?? "",
        customerCode: r.customerCode?.toString() ?? customerCode,
        customerName: r.customerName ?? "",
        kamEmplid: r.kamEmplid?.toString() ?? "",
        salesPersonEmplid: r.salesPersonEmplid?.toString() ?? "",
        managerEmplid: r.managerEmplid?.toString() ?? "",
        monthlyContractedValue:
          r.monthlyContractedValue?.toString() ?? "0",
        monthlyPotentialValue:
          r.monthlyPotentialValue?.toString() ?? "0",
      }));

      setEditRows(mapped);
    } catch (err: any) {
      console.error("Failed to load editable rows", err);
      setMessage(
        err?.response?.data?.message ||
          "Failed to load customer KAM details!"
      );
      setEditRows([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCustomers();
    fetchEmployees();
    fetchSummaryGrid();
  }, []);

  const handleCustomerChange = async (code: string) => {
    setSelectedCustomerCode(code);
    if (code) {
      await fetchEditableRows(code);
      await fetchSummaryGrid(code);
    } else {
      setEditRows([]);
      await fetchSummaryGrid();
    }
  };

  const handleRowChange = (
    index: number,
    field: keyof EditableRow,
    value: string
  ) => {
    setEditRows((prev) => {
      const copy = [...prev];
      copy[index] = { ...copy[index], [field]: value };
      return copy;
    });
  };

  const handleUpdateRow = async (row: EditableRow) => {
    setLoading(true);
    setMessage("");
    try {
      if (!row.customerCode) {
        setMessage("Customer code is missing for this row!");
        setLoading(false);
        return;
      }

      if (!row.kamEmplid && !row.salesPersonEmplid && !row.managerEmplid) {
        setMessage("Please select at least one person");
        setLoading(false);
        return;
      }

      const res = await api.post("/kam/update", {
        customerCode: row.customerCode,
        kamEmplid: row.kamEmplid,
        salesPersonEmplid: row.salesPersonEmplid,
        managerEmplid: row.managerEmplid,
        monthlyContractedValue: row.monthlyContractedValue,
        monthlyPotentialvalue: row.monthlyPotentialValue,
        createdBy: userDetail?.userCode
      });

      if (res.data !== "Success") {
        setMessage(res.data || "Update failed");
        return;
      }

      setMessage("KAM details updated successfully!");
      await fetchSummaryGrid(selectedCustomerCode || undefined);
    } catch (err: any) {
      console.error("Update error", err);
      setMessage(
        err?.response?.data?.message ||
          "Failed to update KAM details!"
      );
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    try {
      let filename = '';
      if (!selectedCustomerCode || selectedCustomerCode.trim() === "") {
        filename = 'All_Customer'
      } else {
        filename = `${selectedCustomerCode}_Customer`
      }
      exportXlsx(summaryRows, `${filename}_KamSummary`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Key Accounts Management</h2>

        <div className={styles.formRow}>
          <div className={styles.formField}>
            <FieldLabel>Customer</FieldLabel>
            <select
              value={selectedCustomerCode}
              onChange={(e) => handleCustomerChange(e.target.value)}
              className={styles.dropdown}
            >
              <option value="">[Select]</option>
              {customerOptions.map((c) => (
                <option key={c.code} value={c.code}>
                  {c.label}
                </option>
              ))}
            </select>
          </div>

          <div className={styles.buttonGroupInline}>
            <CustomButton type="button" onClick={handleExport}>
              Export Excel
            </CustomButton>
          </div>
        </div>

        {editRows.length > 0 && (
          <>
            <div className={styles.sectionHeader}>
              Customer-wise KAM / Sales / Manager Mapping
            </div>
            <div className={styles.tableContainer}>
              <table className={styles.table}>
                <thead>
                  <tr>
                    <th>Branch</th>
                    <th>Customer</th>
                    <th>KAM Person</th>
                    <th>Sales Person</th>
                    <th>Manager</th>
                    <th>Monthly Contracted Value</th>
                    <th>Monthly Potential Value</th>
                    <th>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {editRows.map((row, idx) => (
                    <tr key={idx}>
                      <td>{row.branch}</td>
                      <td>{row.customerName}</td>

                      <td>
                        <select
                          className={styles.cellSelect}
                          value={row.kamEmplid}
                          onChange={(e) =>
                            handleRowChange(
                              idx,
                              "kamEmplid",
                              e.target.value
                            )
                          }
                        >
                          <option value="">[Select]</option>
                          {employees.map((emp) => (
                            <option
                              key={emp.emplid}
                              value={emp.emplid}
                            >
                              {emp.label}
                            </option>
                          ))}
                        </select>
                      </td>

                      <td>
                        <select
                          className={styles.cellSelect}
                          value={row.salesPersonEmplid}
                          onChange={(e) =>
                            handleRowChange(
                              idx,
                              "salesPersonEmplid",
                              e.target.value
                            )
                          }
                        >
                          <option value="">[Select]</option>
                          {employees.map((emp) => (
                            <option
                              key={emp.emplid}
                              value={emp.emplid}
                            >
                              {emp.label}
                            </option>
                          ))}
                        </select>
                      </td>

                      <td>
                        <select
                          className={styles.cellSelect}
                          value={row.managerEmplid}
                          onChange={(e) =>
                            handleRowChange(
                              idx,
                              "managerEmplid",
                              e.target.value
                            )
                          }
                        >
                          <option value="">[Select]</option>
                          {employees.map((emp) => (
                            <option
                              key={emp.emplid}
                              value={emp.emplid}
                            >
                              {emp.label}
                            </option>
                          ))}
                        </select>
                      </td>

                      <td>
                        <input
                          className={styles.cellInput}
                          value={row.monthlyContractedValue}
                          onChange={(e) =>
                            handleRowChange(
                              idx,
                              "monthlyContractedValue",
                              e.target.value
                            )
                          }
                        />
                      </td>
                      <td>
                        <input
                          className={styles.cellInput}
                          value={row.monthlyPotentialValue}
                          onChange={(e) =>
                            handleRowChange(
                              idx,
                              "monthlyPotentialValue",
                              e.target.value
                            )
                          }
                        />
                      </td>

                      <td>
                        <button
                          type="button"
                          disabled={loading}
                          className={styles.updateBtn}
                          onClick={() => handleUpdateRow(row)}
                        >
                          {loading ? "Updating..." : "Update"}
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}

        {summaryRows.length > 0 && (
          <>
            <div className={styles.sectionHeader}>
              All Customers (Summary)
            </div>
            <div className={styles.tableContainer}>
              <table className={styles.table}>
                <thead>
                  <tr>
                    <th>Branch</th>
                    <th>Customer</th>
                    <th>KAM Person</th>
                    <th>Sales Person</th>
                    <th>Manager</th>
                    <th>Monthly Contracted Value</th>
                    <th>Monthly Potential Value</th>
                  </tr>
                </thead>
                <tbody>
                  {summaryRows.map((row, idx) => (
                    <tr key={idx}>
                      <td>{row.branch}</td>
                      <td>{row.customerName}</td>
                      <td>{row.kamPerson}</td>
                      <td>{row.salesPerson}</td>
                      <td>{row.manager}</td>
                      <td>{row.monthlyContractedValue}</td>
                      <td>{row.monthlyPotentialValue}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}
      </div>
    </DashboardLayout>
  );
};

export default KeyAccountsManagementPage;
