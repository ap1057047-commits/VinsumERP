"use client";
import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { useExportXlsx } from "@/hooks/useExportXlsx";

const CustomerBookingAnalysis = () => {
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const { exportXlsx } = useExportXlsx();

  const validationSchema = Yup.object({
    effectiveDate: Yup.string().required("Please select Effective Date!"),
    fromDate: Yup.string().required("Please select From Date!"),
    toDate: Yup.string().required("Please select To Date!"),
  });

  const handleSearch = async (values: any) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const res = await api.get(
        `Customer/booking-analysis?EffectiveDate=${values.effectiveDate}&FromDate=${values.fromDate}&ToDate=${values.toDate}`
      );
      if (res.data && res.data.length > 0) {
        setRecords(res.data);
      } else {
        setMessage("No records found for selected dates!");
      }
    } catch (err: any) {
      console.error("Error fetching data:", err);
      setMessage(err.response?.data?.message || "Failed to fetch report data!");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      exportXlsx(records, `frmCustomerBookingAnalysis`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
  };

  const handleReset = (resetForm: () => void) => {
    resetForm();
    setRecords([]);
    setMessage("");
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Booking Analysis</h2>

        <Formik
          initialValues={{
            effectiveDate: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, isSubmitting, resetForm }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput
                    name="fromDate"
                    type="date"
                    placeholder="From Date"
                  />
                </div>
                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput
                    name="toDate"
                    type="date"
                    placeholder="To Date"
                  />
                </div>
                <div>
                  <FieldLabel>Effective Date</FieldLabel>
                  <CustomInput
                    name="effectiveDate"
                    type="date"
                    placeholder="Effective Date"
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Search
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => handleExport(values)}
                  disabled={!records.length}
                >
                  Export Excel
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => handleReset(resetForm)}
                >
                  Reset
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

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
                    {records.map((row, i) => (
                      <tr key={i}>
                        {columns.map((col) => (
                          <td key={col}>{row[col]?.toString()}</td>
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

export default CustomerBookingAnalysis;
