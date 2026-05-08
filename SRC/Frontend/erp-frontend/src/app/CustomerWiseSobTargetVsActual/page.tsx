"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import styles from "./style.module.css";
import { useExportXlsx } from "@/hooks/useExportXlsx";

const toMonthNameFormat = (yyyymm: string) => {
  const year = yyyymm.substring(0, 4);
  const month = yyyymm.substring(4, 6);

  const monthNames = [
    "JAN", "FEB", "MAR", "APR", "MAY", "JUN",
    "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"
  ];

  return `${monthNames[parseInt(month) - 1]}-${year}`;
};

const CustomerWiseSobTargetVsActual = () => {
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);
  const { exportXlsx } = useExportXlsx();

  const validationSchema = Yup.object({
    month: Yup.string()
      .required("Month is required!")
      .matches(/^\d{6}$/, "Enter month in YYYYMM format (e.g. 202401)")
      .test("valid-month", "Enter a valid month (01–12)", (value) => {
        if (!value) return false;
        const month = parseInt(value.substring(4, 6));
        return month >= 1 && month <= 12;
      }),
  });

  const handleSearch = async (month: string) => {
    setMessage("");
    setLoading(true);
    setRecords([]);

    try {
      const formatted = toMonthNameFormat(month);
      const response = await api.get(
        `/customer-wise-sob-target-vs-actual/report?month=${formatted}`
      );

      if (response.data && response.data.length > 0) {
        setRecords(response.data);
      } else {
        setMessage("No data found!");
      }
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to load data!");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      exportXlsx(records, `CustomerWiseSobTargetVsActual`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
    if (!records.length) {
      setMessage("Please search data first!");
      return;
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Wise SOB Target Vs Actual</h2>

        <Formik
          initialValues={{ month: "" }}
          validationSchema={validationSchema}
          onSubmit={(values) => handleSearch(values.month)}
        >
          {({ values, isSubmitting }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Month (Format: YYYYMM e.g. 202401)</FieldLabel>
                  <CustomInput
                    name="month"
                    placeholder="e.g. 202401"
                  />
                </div>

                <CustomButton
                  type="submit"
                  style={{ marginTop: "1.5rem" }}
                  disabled={isSubmitting}
                >
                  Search
                </CustomButton>

                <CustomButton
                  type="button"
                  style={{ marginTop: "1.5rem" }}
                  onClick={() => handleExport(values)}
                >
                  Export
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {/* DATA TABLE */}
        {records.length > 0 &&
          (() => {
            const columns = Object.keys(records[0]);

            return (
              <div className={styles.tableContainer}>
                <table className={styles.table}>
                  <thead>
                    <tr>
                      {columns.map((col) => (
                        <th key={col}>{col.replace(/_/g, " ")}</th>
                      ))}
                    </tr>
                  </thead>

                  <tbody>
                    {records.map((row, idx) => (
                      <tr key={idx}>
                        {columns.map((col) => (
                          <td key={col}>{row[col]}</td>
                        ))}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            );
          })()}
      </div>
    </DashboardLayout>
  );
};

export default CustomerWiseSobTargetVsActual;
