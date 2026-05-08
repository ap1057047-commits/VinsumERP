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

type AccountOption = {
  value: string;
  label: string;
};

const validationSchema = Yup.object({
  accountCode: Yup.string().required("Please Select Bank Account"),
  accountNo: Yup.string().required("Please Select Account Number"),
  fromDate: Yup.string().required("Please Enter From Date"),
  toDate: Yup.string().required("Please Enter To Date"),
});

const BankStatementPage = () => {
  const [accountCodes, setAccountCodes] = useState<AccountOption[]>([]);
  const [accountNos, setAccountNos] = useState<AccountOption[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  // Load bank account codes on page load
  useEffect(() => {
    const loadAccountCodes = async () => {
      setLoading(true);

      /**
       * Real API later:
       * GET /api/finance/bank/accounts
       */
      await new Promise((r) => setTimeout(r, 600));

      setAccountCodes([
        { value: "100101", label: "100101 > HDFC BANK" },
        { value: "100102", label: "100102 > ICICI BANK" },
      ]);

      setLoading(false);
    };

    loadAccountCodes();
  }, []);

  const loadAccountNumbers = async (accountCode: string) => {
    setAccountNos([]);
    if (!accountCode) return;

    setLoading(true);

    /**
     * Real API later:
     * GET /api/finance/bank/accounts/{accountCode}/numbers
     */
    await new Promise((r) => setTimeout(r, 500));

    setAccountNos([
      { value: "1234567890", label: "1234567890" },
      { value: "9876543210", label: "9876543210" },
    ]);

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      /**
       * Real API later:
       * POST /api/finance/bank-statement/export
       * payload: { accountCode, accountNo, fromDate, toDate }
       * responseType: blob (xls)
       */
      await new Promise((r) => setTimeout(r, 1200));

      const blob = new Blob(["Mock Bank Statement"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "BankStatement.xls";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Failed to generate bank statement!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Bank Statement</h2>

        <Formik
          initialValues={{
            accountCode: "",
            accountNo: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* Error message */}
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              {/* Filters */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Bank Account</FieldLabel>
                  <select
                    value={values.accountCode}
                    onChange={(e) => {
                      const val = e.target.value;
                      setFieldValue("accountCode", val);
                      setFieldValue("accountNo", "");
                      loadAccountNumbers(val);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {accountCodes.map((a) => (
                      <option key={a.value} value={a.value}>
                        {a.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Account Number</FieldLabel>
                  <select
                    value={values.accountNo}
                    onChange={(e) =>
                      setFieldValue("accountNo", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {accountNos.map((a) => (
                      <option key={a.value} value={a.value}>
                        {a.label}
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
                  Print / Export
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

export default BankStatementPage;
