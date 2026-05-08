"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";
import api from "@/lib/api";

interface Branch {
  branch_Code: string;
  branch: string;
}

interface Customer {
  customeR_CODE: string;
  customeR_NAME: string;
  branch: string;
   _selected?: boolean;
  controllinG_BRANCH?: string;
}

interface ControllingOption {
  value: string;
}

interface CustomerOption {
  value: string;
  name: string;
}

const CustomerControllingBranch = () => {
  const [branches, setBranches] = useState<Branch[]>([]);
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [controllingOptions, setControllingOptions] = useState<
    ControllingOption[]
  >([]);
  const [customerOptions, setCustomerOptions] = useState<CustomerOption[]>([]);

  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const validationSchema = Yup.object({
    branch: Yup.string(),
    customer: Yup.string(),
  });

  const loadBranches = async () => {
    try {
      const res = await api.get("/customer-controlling/branches");
      setBranches(res.data || []);
    } catch (err) {
      console.error(err);
    }
  };

  const loadCustomersForBranch = async (branchCode: string) => {
    try {
      const res = await api.get(
        `/customer-controlling/customers-dropdown?branchCode=${branchCode}`
      );
      return res.data || [];
    } catch (err) {
      console.error(err);
      return [];
    }
  };

  const loadGrid = async (branch: string, customer: string) => {
    setLoading(true);
    setMessage("");

    try {
      const res = await api.get(
        `/customer-controlling/list?branch=${branch}&customerCode=${customer}`
      );
      setCustomers(res.data || []);

      const controllingRes = await api.get(
        `/customer-controlling/controlling-options`
      );
      setControllingOptions(controllingRes.data || []);
    } catch (err) {
      console.error(err);
      setMessage("Failed to load data!");
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async () => {
    setLoading(true);
    setMessage("");

    try {
      const selectedRows = customers.filter((x: any) => x._selected);

      if (selectedRows.length === 0) {
        setMessage("Validation: Please select at least one row!");
        setLoading(false);
        return;
      }

      for (const row of selectedRows) {
        if (!row.controllinG_BRANCH) {
          setMessage("Validation: Select controlling branch for all checked!");
          setLoading(false);
          return;
        }
      }

      const payload = selectedRows.map((r) => ({
        customeR_CODE: r.customeR_CODE,
        controllinG_BRANCH: r.controllinG_BRANCH,
      }))

      await api.put("/customer-controlling/update", payload);

      setMessage("Saved Successfully!");
    } catch (err) {
      console.error(err);
      setMessage("Update failed!");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadBranches();
  }, []);

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Controlling Branch</h2>

        <Formik
          initialValues={{ branch: "", customer: "" }}
          validationSchema={validationSchema}
          onSubmit={async () => {}}
        >
          {({ values, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    name="branch"
                    className={styles.dropdown}
                    value={values.branch}
                    onChange={async (e) => {
                    const val = e.target.value;

                    setFieldValue("branch", val);
                    setFieldValue("customer", "");

                    const cust = await loadCustomersForBranch(val);
                    setCustomerOptions(cust);
                  }}
                  >
                    <option value="">ALL</option>
                    {branches.map((b) => (
                      <option key={b.branch_Code} value={b.branch_Code}>
                        {b.branch_Code} - {b.branch}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    name="customer"
                    className={styles.dropdown}
                    value={values.customer}
                    onChange={(e) => setFieldValue("customer", e.target.value)}
                  >
                    <option value="">ALL</option>

                    {customerOptions.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.name}
                      </option>
                    ))}
                  </select>
                </div>

                <CustomButton
                  type="button"
                  onClick={() => loadGrid(values.branch, values.customer)}
                  style={{ marginTop: "24px" }}
                >
                  Show
                </CustomButton>
              </div>

              {customers.length > 0 && (
                <div className={styles.tableContainer}>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>Select</th>
                        <th>Customer Code</th>
                        <th>Customer Name</th>
                        <th>Branch</th>
                        <th>Controlling Branch</th>
                      </tr>
                    </thead>
                    <tbody>
                      {customers.map((row, idx) => (
                        <tr key={idx}>
                          <td>
                            <input
                              type="checkbox"
                              checked={row._selected || false}
                              onChange={(e) => {
                                const copy = [...customers];
                                copy[idx]._selected = e.target.checked;
                                setCustomers(copy);
                              }}
                            />
                          </td>
                          <td>{row.customeR_CODE}</td>
                          <td>{row.customeR_NAME}</td>
                          <td>{row.branch}</td>
                          <td>
                            <select
                              className={styles.dropdown}
                              value={
                                row.controllinG_BRANCH
                              }
                              onChange={(e) => {
                                const copy = [...customers];
                                copy[idx].controllinG_BRANCH = e.target.value;
                                setCustomers(copy);
                              }}
                            >
                              <option value="">Select</option>
                              {controllingOptions.map((o, i) => (
                                <option key={i} value={o.value}>
                                  {o.value}
                                </option>
                              ))}
                            </select>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {customers.length > 0 && (
                <div className={styles.buttonRow}>
                  <CustomButton type="button" onClick={handleSave}>
                    Submit
                  </CustomButton>
                </div>
              )}
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}
      </div>
    </DashboardLayout>
  );
};

export default CustomerControllingBranch;
