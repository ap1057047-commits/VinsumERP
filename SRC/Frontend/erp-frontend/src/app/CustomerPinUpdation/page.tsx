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

const CustomerPinUpdation = () => {
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const validationSchema = Yup.object({
    gstin: Yup.string().required("Please enter GSTIN!"),
    pincode: Yup.string()
      .matches(/^\d{6}$/, "PINCODE must be 6 digits")
      .required("Please enter PINCODE!"),
  });

  const handleSearch = async (gstin: string) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const response = await api.get(`/Customer/e-invoice/${gstin}`);
      if (response.data && response.data.length > 0) {
        setRecords(response.data);
      } else {
        setMessage("No records found!");
      }
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to fetch data!");
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (gstin: string, pincode: string) => {
    setLoading(true);
    setMessage("");

    try {
      const payload = { gstin, pincode };
      const response = await api.put(`/Customer/e-invoice/pincode`, payload);

      if (response.data?.success) {
        setMessage("PINCODE updated successfully!");
        // Refresh table after update
        const refreshed = await api.get(`/Customer/e-invoice/${gstin}`);
        setRecords(refreshed.data || []);
      } else {
        setMessage(response.data?.message || "Update failed!");
      }
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Error while updating!");
    } finally {
      setLoading(false);
    }
  };

  const handleReload = (resetForm: () => void) => {
    resetForm();
    setRecords([]);
    setMessage("");
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer PIN Updation</h2>

        <Formik
          initialValues={{ gstin: "", pincode: "" }}
          validationSchema={validationSchema}
          onSubmit={async (values, { resetForm }) => {
            await handleUpdate(values.gstin, values.pincode);
          }}
        >
          {({ values, isSubmitting, resetForm }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>GSTIN</FieldLabel>
                  <CustomInput name="gstin" placeholder="Enter GSTIN" />
                </div>
                <CustomButton
                  style={{ marginBottom: "1rem" }}
                  type="button"
                  onClick={() => handleSearch(values.gstin)}
                >
                  Search
                </CustomButton>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Pincode</FieldLabel>
                  <CustomInput name="pincode" placeholder="Enter New PINCODE" />
                </div>
                <CustomButton
                  style={{ marginBottom: "1rem" }}
                  type="submit"
                  disabled={isSubmitting}
                >
                  Update
                </CustomButton>
                <CustomButton
                  style={{ marginBottom: "1rem" }}
                  type="button"
                  onClick={() => handleReload(resetForm)}
                >
                  Reload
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

export default CustomerPinUpdation;
