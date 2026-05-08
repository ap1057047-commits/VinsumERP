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

const ExistvsLostCustomer = () => {
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);
  const { exportXlsx } = useExportXlsx();

  const validationSchema = Yup.object({
    reportType: Yup.string().required("Please select Type!"),
    fromDate: Yup.string().required("Please select From Date!"),
    toDate: Yup.string().required("Please select To Date!"),
  });

  const handleSearch = async (values: any) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const res = await api.get(
        `/Report/existing-vs-lost?reportType=${values.reportType}&fromDate=${values.fromDate}&toDate=${values.toDate}`
      );
      const data = res.data || [];
      if (data.length > 0) {
        setRecords(data);
      } else {
        setMessage("No records found for selected filters!");
      }
    } catch (err: any) {
      console.error("Error fetching report:", err);
      setMessage(err.response?.data?.message || "Failed to fetch data!");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      exportXlsx(records, `frmExistvsLostCustomer`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
    if (!records.length) {
      setMessage("Please search data first!");
      return;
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
        <h2 className={styles.title}>Existing vs Lost Customer Report</h2>

        <Formik
          initialValues={{ reportType: "", fromDate: "", toDate: "" }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, isSubmitting, resetForm, setFieldValue }) => (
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
                  <FieldLabel>Report Type</FieldLabel>
                  <select
                    name="reportType"
                    value={values.reportType}
                    onChange={(e) => setFieldValue("reportType", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select Type</option>
                    <option value="Booking">Booking</option>
                    <option value="Delivery">Delivery</option>
                  </select>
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

        {records.length > 0 && (
          <div className={styles.tableContainer}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(records[0]).map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {records.map((row, i) => (
                  <tr key={i}>
                    {Object.values(row).map((val, j) => (
                      <td key={j}>{val?.toString()}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
};

export default ExistvsLostCustomer;
