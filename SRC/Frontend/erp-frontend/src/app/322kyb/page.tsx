"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";

type Option = {
  value: string;
  label: string;
};

type GridResult = {
  columns: string[];
  rows: string[][];
};

const validationSchema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
});

const Billing322ReportPage = () => {
  const [zones, setZones] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [customers, setCustomers] = useState<Option[]>([]);
  const [grid, setGrid] = useState<GridResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    loadInit();
  }, []);

  const loadInit = async () => {
    setLoading(true);

    // mock init
    await new Promise((r) => setTimeout(r, 400));

    setZones([
      { value: "ALL", label: "ALL" },
      { value: "NORTH", label: "NORTH" },
      { value: "SOUTH", label: "SOUTH" },
    ]);

    setBranches([{ value: "", label: "[ALL]" }]);
    setCustomers([{ value: "", label: "All Customer" }]);

    setLoading(false);
  };

  const loadBranches = async (zone: string) => {
    setLoading(true);

    await new Promise((r) => setTimeout(r, 300));

    setBranches([
      { value: "", label: "[ALL]" },
      { value: "DEL", label: "DEL - Delhi" },
      { value: "MUM", label: "MUM - Mumbai" },
    ]);

    setLoading(false);
  };

  const loadCustomers = async (branch: string) => {
    setLoading(true);

    await new Promise((r) => setTimeout(r, 300));

    setCustomers([
      { value: "", label: "All Customer" },
      { value: "1001", label: "ABC LTD - 1001" },
      { value: "1002", label: "XYZ PVT - 1002" },
    ]);

    setLoading(false);
  };

  const handleSearch = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    await new Promise((r) => setTimeout(r, 800));

    setGrid({
      columns: [
        "Branch",
        "Customer Code",
        "Customer Name",
        "Invoice Amount",
        "Outstanding Amount",
      ],
      rows: [
        ["DEL", "1001", "ABC LTD", "120000", "45000"],
        ["MUM", "1002", "XYZ PVT", "95000", "30000"],
      ],
    });

    setLoading(false);
  };

  const handleExcel = async () => {
    setLoading(true);

    await new Promise((r) => setTimeout(r, 600));

    const blob = new Blob(["Excel Data"], {
      type: "application/vnd.ms-excel",
    });

    const url = window.URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = "322_Billing_MIS.xls";
    a.click();
    window.URL.revokeObjectURL(url);

    setLoading(false);
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>322 – Billing MIS Report</h2>

        {message && <div className={styles.message}>{message}</div>}

        <Formik
          initialValues={{
            reportType: "Summary",
            reportOption: "UnBilled",
            zone: "ALL",
            branch: "",
            customer: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.filterBox}>
              {/* Report Type */}
              <div className={styles.row}>
                <FieldLabel>Report Type</FieldLabel>
                <label>
                  <input
                    type="radio"
                    checked={values.reportType === "Summary"}
                    onChange={() =>
                      setFieldValue("reportType", "Summary")
                    }
                  />{" "}
                  Summary
                </label>
              </div>

              {/* Report Option */}
              <div className={styles.row}>
                <FieldLabel>Report Option</FieldLabel>
                {[
                  "UnBilled",
                  "UnSubmitBill",
                  "CancelBill",
                  "OutstandingBill",
                  "UnAdjustedAmount",
                  "BillSubmission",
                  "OUTSTANDINGCOLLECTION",
                ].map((r) => (
                  <label key={r}>
                    <input
                      type="radio"
                      checked={values.reportOption === r}
                      onChange={() =>
                        setFieldValue("reportOption", r)
                      }
                    />{" "}
                    {r}
                  </label>
                ))}
              </div>

              {/* Zone / Branch / Customer */}
              <div className={styles.gridRow}>
                <div>
                  <FieldLabel>Zone</FieldLabel>
                  <select
                    value={values.zone}
                    onChange={(e) => {
                      setFieldValue("zone", e.target.value);
                      setFieldValue("branch", "");
                      setFieldValue("customer", "");
                      loadBranches(e.target.value);
                    }}
                    className={styles.dropdown}
                  >
                    {zones.map((z) => (
                      <option key={z.value} value={z.value}>
                        {z.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Bill Branch</FieldLabel>
                  <select
                    value={values.branch}
                    onChange={(e) => {
                      setFieldValue("branch", e.target.value);
                      setFieldValue("customer", "");
                      loadCustomers(e.target.value);
                    }}
                    className={styles.dropdown}
                  >
                    {branches.map((b) => (
                      <option key={b.value} value={b.value}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    value={values.customer}
                    onChange={(e) =>
                      setFieldValue("customer", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {customers.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Dates */}
              <div className={styles.gridRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>
                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>
              </div>

              {/* Buttons */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit">Search</CustomButton>
                <CustomButton type="button" onClick={handleExcel}>
                  Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* Grid */}
        {grid && (
          <div className={styles.tableFixHead}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {grid.columns.map((c) => (
                    <th key={c}>{c}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {grid.rows.map((r, i) => (
                  <tr key={i}>
                    {r.map((v, j) => (
                      <td key={j}>{v}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default Billing322ReportPage;
