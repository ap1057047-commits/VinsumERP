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
  fromMonth: Yup.string().required("Validation : From Month is not selected !"),
  toMonth: Yup.string().required("Validation : To Month is not selected !"),
});

const PayrollLedgerPage = () => {
  const [branches, setBranches] = useState<Option[]>([]);
  const [accounts, setAccounts] = useState<Option[]>([]);
  const [costSearch, setCostSearch] = useState("");
  const [costSuggestions, setCostSuggestions] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Initial Load */
  useEffect(() => {
    loadInit();
  }, []);

  const loadInit = async () => {
    setLoading(true);

    /**
     * Real APIs later:
     * GET /api/master/branches
     * GET /api/finance/payroll/accounts
     */
    await new Promise((r) => setTimeout(r, 500));

    setBranches([
      { value: "", label: "ALL" },
      { value: "DEL", label: "DEL - Delhi" },
      { value: "MUM", label: "MUM - Mumbai" },
    ]);

    setAccounts([
      { value: "", label: "[ALL]" },
      { value: "60221W", label: "60221W > Bank A" },
      { value: "60146S", label: "60146S > Bank B" },
      { value: "60239H", label: "60239H > Bank C" },
    ]);

    setLoading(false);
  };

  /* Cost Code Autocomplete */
  const searchCostCode = async (text: string) => {
    setCostSearch(text);

    if (text.length < 2) {
      setCostSuggestions([]);
      return;
    }

    /**
     * GET /api/finance/cost-code/search?prefix=
     */
    await new Promise((r) => setTimeout(r, 300));

    setCostSuggestions([
      "Salary Expense > CC001",
      "Wages Expense > CC002",
    ]);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      /**
       * POST /api/finance/payroll/ledger/export
       * responseType: blob (xls)
       */
      await new Promise((r) => setTimeout(r, 1200));

      const blob = new Blob(["Payroll Ledger Excel"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "PayrollLedger.xls";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Failed to generate payroll ledger!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Payroll Ledger</h2>

        {message && <div className={styles.message}>{message}</div>}

        <Formik
          initialValues={{
            fromMonth: "",
            toMonth: "",
            branch: "",
            accountCode: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* Month */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Month</FieldLabel>
                  <CustomInput name="fromMonth" type="month" />
                </div>
                <div>
                  <FieldLabel>To Month</FieldLabel>
                  <CustomInput name="toMonth" type="month" />
                </div>
              </div>

              {/* Branch / Account */}
              <div className={styles.formRow}>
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

                <div>
                  <FieldLabel>Account Code</FieldLabel>
                  <select
                    value={values.accountCode}
                    onChange={(e) =>
                      setFieldValue("accountCode", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {accounts.map((a) => (
                      <option key={a.value} value={a.value}>
                        {a.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Cost Code */}
              <div className={styles.formRow}>
                <div className={styles.autocompleteWrapper}>
                  <FieldLabel>Cost Code</FieldLabel>
                  <CustomInput
                    name="costSearch"
                    value={costSearch}
                    onChange={(e: any) =>
                      searchCostCode(e.target.value)
                    }
                  />
                  {costSuggestions.length > 0 && (
                    <ul className={styles.autocompleteList}>
                      {costSuggestions.map((s, i) => (
                        <li
                          key={i}
                          onClick={() => {
                            setCostSearch(s);
                            setCostSuggestions([]);
                          }}
                        >
                          {s}
                        </li>
                      ))}
                    </ul>
                  )}
                </div>
              </div>

              {/* Action */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Print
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

export default PayrollLedgerPage;
