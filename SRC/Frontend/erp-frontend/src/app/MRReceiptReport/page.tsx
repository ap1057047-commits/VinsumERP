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

const validationSchema = Yup.object({
  fromDate: Yup.string().required("Validation: Please Enter From Date !"),
  toDate: Yup.string().required("Validation: Please Enter To Date !"),
});

const MRReceiptReportPage = () => {
  const [branches, setBranches] = useState<Option[]>([]);
  const [customers, setCustomers] = useState<Option[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  // Load branches on page load
  useEffect(() => {
    const loadBranches = async () => {
      setLoading(true);

      /**
       * Real API later:
       * GET /api/master/branches
       */
      await new Promise((r) => setTimeout(r, 600));

      setBranches([
        { value: "", label: "Select ALL" },
        { value: "DEL", label: "DEL - Delhi" },
        { value: "MUM", label: "MUM - Mumbai" },
      ]);

      setLoading(false);
    };

    loadBranches();
  }, []);

  const loadCustomers = async (branchCode: string) => {
    setCustomers([{ value: "", label: "Select ALL" }]);

    if (!branchCode) return;

    setLoading(true);

    /**
     * Real API later:
     * GET /api/master/customers?branch={branchCode}
     */
    await new Promise((r) => setTimeout(r, 600));

    setCustomers([
      { value: "1001", label: "ABC LOGISTICS - 1001" },
      { value: "1002", label: "XYZ TRADERS - 1002" },
    ]);

    setLoading(false);
  };

  const handleExport = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      /**
       * Real API later:
       * GET /api/reports/mr-receipt/export
       * params: { branch, customer, fromDate, toDate }
       * responseType: blob (csv)
       */
      await new Promise((r) => setTimeout(r, 1000));

      const blob = new Blob(["Mock CSV Data"], {
        type: "text/csv",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "MrReceiptReport.csv";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Failed to generate MR Receipt Report !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>MR Receipt Report</h2>

        <Formik
          initialValues={{
            branch: "",
            customer: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleExport}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* Message */}
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              {/* Filters */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    value={values.branch}
                    onChange={(e) => {
                      const val = e.target.value;
                      setFieldValue("branch", val);
                      setFieldValue("customer", "");
                      loadCustomers(val);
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

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>

                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>
              </div>

              {/* Action */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Export to CSV
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default MRReceiptReportPage;
