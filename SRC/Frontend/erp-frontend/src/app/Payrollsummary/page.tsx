"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";

type GridResult = {
  columns: string[];
  rows: string[][];
};

const validationSchema = Yup.object({
  month: Yup.string().required("Enter Month"),
  year: Yup.string().required("Enter Year"),
  reportType: Yup.string().required("Select Report Type"),
});

const PayrollSummaryPage = () => {
  const [grid, setGrid] = useState<GridResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleSearch = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    try {
      /**
       * POST /api/payroll/summary
       * body: { month, year, reportType }
       */
      await new Promise((r) => setTimeout(r, 900));

      // ---- MOCK DATA (dynamic grid like ASPX) ----
      if (values.reportType === "1") {
        setGrid({
          columns: [
            "Branch",
            "Basic",
            "HRA",
            "Conveyance",
            "SpecialAllowance",
            "Others",
            "Gross",
            "ProvidentFund",
            "ESI",
            "TDS",
            "TotalDeduction",
            "NetSalary",
          ],
          rows: [
            [
              "DEL",
              "250000",
              "120000",
              "20000",
              "50000",
              "10000",
              "450000",
              "18000",
              "12000",
              "22000",
              "52000",
              "398000",
            ],
          ],
        });
      } else {
        setGrid({
          columns: [
            "Branch",
            "LIB",
            "BANK",
            "CASH",
            "UNPAID",
            "DIFF",
          ],
          rows: [
            ["DEL", "500000", "420000", "50000", "10000", "20000"],
          ],
        });
      }
    } catch (err: any) {
      setMessage("Error : " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExcel = async () => {
    if (!grid || grid.rows.length === 0) {
      setMessage("Validation : Please Search Data First !");
      return;
    }

    setLoading(true);

    try {
      /**
       * GET /api/payroll/summary/excel
       */
      await new Promise((r) => setTimeout(r, 700));

      const blob = new Blob(["Payroll Summary"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `Payroll_Summary_${new Date()
        .toDateString()
        .replaceAll(" ", "")}.xls`;
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Error exporting Excel !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Payroll Summary</h2>

        {message && <div className={styles.message}>{message}</div>}

        <Formik
          initialValues={{
            month: "",
            year: "",
            reportType: "1",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.filterBox}>
              <div>
                <FieldLabel>Month</FieldLabel>
                <CustomInput
                  name="month"
                  placeholder="MM"
                />
              </div>

              <div>
                <FieldLabel>Year</FieldLabel>
                <CustomInput
                  name="year"
                  placeholder="YYYY"
                />
              </div>

              <div>
                <FieldLabel>Report Type</FieldLabel>
                <select
                  className={styles.dropdown}
                  value={values.reportType}
                  onChange={(e) =>
                    setFieldValue("reportType", e.target.value)
                  }
                >
                  <option value="1">
                    Salary Component Summary
                  </option>
                  <option value="2">
                    Salary Payment Summary
                  </option>
                </select>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Search
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={handleExcel}
                >
                  Excel
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() =>
                    window.location.href =
                      "/reports/day-book"
                  }
                >
                  Back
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

export default PayrollSummaryPage;
