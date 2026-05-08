"use client";
import React, { useEffect, useState } from "react";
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

const CustomerMISPackaging = () => {
  const [customers, setCustomers] = useState<
    { label: string; value: string }[]
  >([]);
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const { exportXlsx } = useExportXlsx();

  useEffect(() => {
    const fetchCustomers = async () => {
      try {
        setLoading(true);
        const res = await api.get("/Customer/pan?IsCodeWise=false");
        const data = res.data || [];

        const options = data.map((c: any) => ({
          label: c.text,
          value: c.value,
        }));

        setCustomers(options);
      } catch (err: any) {
        console.error("Error fetching customers:", err);
        setMessage(
          err.response?.data?.message || "Failed to fetch customer list!"
        );
      } finally {
        setLoading(false);
      }
    };

    fetchCustomers();
  }, []);

  const validationSchema = Yup.object({
    fromDate: Yup.string().required("Please select From Date!"),
    toDate: Yup.string().required("Please select To Date!"),
    customerPan: Yup.string().required("Please select Customer!"),
  });

  const handleSearch = async (values: any) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const res = await api.get(
        `/Report/packaging-review?IsCodeWise=false&FromDate=${values.fromDate}&ToDate=${values.toDate}&PanNumber=${values.customerPan}`
      );

      if (res.data && res.data.length > 0) {
        setRecords(res.data);
      } else {
        setMessage("No records found for selected customer!");
      }
    } catch (err: any) {
      console.error("Error fetching report:", err);
      setMessage(err.response?.data?.message || "Failed to fetch report data!");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      exportXlsx(records, `CustomerMISPackaging`);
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
        <h2 className={styles.title}>Customer MIS (Packaging)</h2>

        <Formik
          initialValues={{ fromDate: "", toDate: "", customerPan: "" }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, isSubmitting, resetForm, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    name="customerPan"
                    value={values.customerPan}
                    onChange={(e) =>
                      setFieldValue("customerPan", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select Customer</option>
                    {customers.map((c, i) => (
                      <option key={`${c.value}-${i}`} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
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

export default CustomerMISPackaging;
