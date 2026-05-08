"use client";
import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import Loader from "@/components/Uiparts/Loader";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import api from "@/lib/api";

const CustomerGSTPage = () => {
  const [customers, setCustomers] = useState<any[]>([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const validationSchema = Yup.object({
    gstNumberInput: Yup.string().required("Please enter GST Number!"),
  });

  const handleSearch = async (values: { gstNumberInput: string }) => {
    const gstNumber = values.gstNumberInput.trim().toLowerCase();
    setError("");
    setCustomers([]);
    setLoading(true);

    try {
      const { data: customerRes } = await api.get(`/Customer/gst/${gstNumber}`);
      if (!customerRes || customerRes.length === 0) {
        setError("No customer found for this GST Number!");
      } else {
        setCustomers(customerRes);
      }
    } catch (error) {
      console.log("Error while searching customers", error);
      setError("Something went wrong!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer GST Lookup</h2>

        <Formik
          initialValues={{ gstNumberInput: "" }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ isSubmitting }) => (
            <Form>
              <div className={styles.searchBox}>
                <CustomInput
                  name="gstNumberInput"
                  placeholder="Enter GST number"
                />
                <CustomButton
                  style={{ marginBottom: "1rem" }}
                  type="submit"
                  disabled={isSubmitting}
                >
                  Search
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {error && <div className={styles.error}>{error}</div>}

        {customers.length > 0 &&
          (() => {
            const columns = Object.keys(customers[0]);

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
                    {customers.map((row, i) => (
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

export default CustomerGSTPage;
