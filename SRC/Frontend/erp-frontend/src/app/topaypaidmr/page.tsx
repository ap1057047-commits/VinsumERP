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
  fromDate: Yup.string().required("Validation : Enter From Date !"),
  toDate: Yup.string().required("Validation : Enter To Date !"),
});

const FodPaidMrPage = () => {
  const [branches, setBranches] = useState<Option[]>([]);
  const [grid, setGrid] = useState<GridResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Page_Load → SearchBranch */
  useEffect(() => {
    loadBranches();
  }, []);

  const loadBranches = async () => {
    setLoading(true);

    /**
     * GET /api/master/branches?active=Y
     */
    await new Promise((r) => setTimeout(r, 400));

    setBranches([
      { value: "", label: "ALL" },
      { value: "DEL", label: "Delhi > DEL" },
      { value: "MUM", label: "Mumbai > MUM" },
    ]);

    setLoading(false);
  };

  const handleSearch = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    try {
      /**
       * GET /api/reports/fod-paid-mr
       * params: { fromDate, toDate, branch }
       */
      await new Promise((r) => setTimeout(r, 900));

      // ---- MOCK GRID (same columns as ASPX) ----
      const data: GridResult = {
        columns: [
          "MR No.",
          "MR Branch",
          "MR Date",
          "Receipt Amt.",
          "Deduction Amt.",
          "Payment Type",
          "Cheque No.",
          "Cheque Date",
          "Customer Code",
          "Billing CustName",
          "DWB No.",
          "DWB Date",
          "Basis",
          "DWB Origin",
          "DWB Destination",
          "Mode",
          "Chg. Wt.",
          "Bill No.",
          "Bill Date",
          "Bill Amt.",
        ],
        rows: [
          [
            "MR001",
            "DEL",
            "10-Jan-2025",
            "15000",
            "500",
            "Bank",
            "CHQ123",
            "09-Jan-2025",
            "C001",
            "ABC LTD",
            "DWB1001",
            "08-Jan-2025",
            "PAID",
            "DEL",
            "MUM",
            "AIR",
            "120",
            "INV1001",
            "09-Jan-2025",
            "15500",
          ],
        ],
      };

      if (data.rows.length === 0) {
        setMessage("Error : No data found !");
        return;
      }

      setGrid(data);
    } catch (err: any) {
      setMessage("Error : " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExcel = async () => {
    if (!grid || grid.rows.length === 0) {
      alert("Please Search Data First !");
      return;
    }

    setLoading(true);

    try {
      /**
       * GET /api/reports/fod-paid-mr/excel
       * responseType: blob
       */
      await new Promise((r) => setTimeout(r, 700));

      const blob = new Blob(["Excel Data"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `FOD_PAID_MR_${new Date()
        .toDateString()
        .replaceAll(" ", "")}.xls`;
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Error : Failed to export Excel !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>FOD / PAID MR Register</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            branch: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.filterBox}>
              <div>
                <FieldLabel>From Date</FieldLabel>
                <CustomInput name="fromDate" type="date" />
              </div>

              <div>
                <FieldLabel>To Date</FieldLabel>
                <CustomInput name="toDate" type="date" />
              </div>

              <div>
                <FieldLabel>Branch</FieldLabel>
                <select
                  value={values.branch}
                  onChange={(e) =>
                    setFieldValue("branch", e.target.value)
                  }
                  className={styles.dropdown}
                >
                  {branches.map((b) => (
                    <option key={b.value} value={b.value}>
                      {b.label}
                    </option>
                  ))}
                </select>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Show List
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={handleExcel}
                >
                  Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* Grid */}
        {grid && (
          <div className={styles.tableWrapper}>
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

export default FodPaidMrPage;
