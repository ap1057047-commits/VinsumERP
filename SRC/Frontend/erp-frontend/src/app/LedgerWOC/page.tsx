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

const LedgerWOCPage = () => {
  const [branches, setBranches] = useState<Option[]>([]);
  const [accountSearch, setAccountSearch] = useState("");
  const [accountSuggestions, setAccountSuggestions] = useState<string[]>([]);
  const [costSearch, setCostSearch] = useState("");
  const [costSuggestions, setCostSuggestions] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Load Branches */
  useEffect(() => {
    const loadBranches = async () => {
      setLoading(true);

      /**
       * Real API later:
       * GET /api/master/branches
       */
      await new Promise((r) => setTimeout(r, 500));

      setBranches([
        { value: "", label: "ALL" },
        { value: "DEL", label: "DEL - Delhi" },
        { value: "MUM", label: "MUM - Mumbai" },
      ]);

      setLoading(false);
    };

    loadBranches();
  }, []);

  /* Account Code autocomplete */
  const searchAccount = async (text: string) => {
    setAccountSearch(text);

    if (text.length < 2) {
      setAccountSuggestions([]);
      return;
    }

    /**
     * Real API later:
     * GET /api/finance/gl/account/search?prefix=
     */
    await new Promise((r) => setTimeout(r, 300));

    setAccountSuggestions([
      "100101 > CASH ACCOUNT",
      "100102 > BANK ACCOUNT",
    ]);
  };

  /* Cost Code autocomplete */
  const searchCost = async (text: string) => {
    setCostSearch(text);

    if (text.length < 2) {
      setCostSuggestions([]);
      return;
    }

    /**
     * Real API later:
     * GET /api/finance/cost-code/search?prefix=
     */
    await new Promise((r) => setTimeout(r, 300));

    setCostSuggestions([
      "FUEL EXPENSE > CC001",
      "MAINTENANCE > CC002",
    ]);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      // ASPX validation rule
      if (!values.branch && !accountSearch) {
        setMessage("Validation : please select Branch or Account Code!");
        return;
      }

      /**
       * Real API later:
       * POST /api/finance/ledger-woc/export
       * payload: {
       *   fromMonth, toMonth, branch,
       *   accountCode, costCode
       * }
       * responseType: blob (xls)
       */
      await new Promise((r) => setTimeout(r, 1200));

      const blob = new Blob(["Mock Ledger Excel"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "LedgerWithOC.xls";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Failed to generate Ledger report!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Ledger With Opening & Closing
        </h2>

        <Formik
          initialValues={{
            fromMonth: "",
            toMonth: "",
            branch: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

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

              {/* Branch */}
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
              </div>

              {/* Account Code */}
              <div className={styles.formRow}>
                <div className={styles.autocompleteWrapper}>
                  <FieldLabel>Account Code</FieldLabel>
                  <CustomInput
                    name="accountSearch"
                    value={accountSearch}
                    onChange={(e: any) =>
                      searchAccount(e.target.value)
                    }
                  />
                  {accountSuggestions.length > 0 && (
                    <ul className={styles.autocompleteList}>
                      {accountSuggestions.map((s, i) => (
                        <li
                          key={i}
                          onClick={() => {
                            setAccountSearch(s);
                            setAccountSuggestions([]);
                          }}
                        >
                          {s}
                        </li>
                      ))}
                    </ul>
                  )}
                </div>

                <div className={styles.autocompleteWrapper}>
                  <FieldLabel>Cost Code</FieldLabel>
                  <CustomInput
                    name="costSearch"
                    value={costSearch}
                    onChange={(e: any) =>
                      searchCost(e.target.value)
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

export default LedgerWOCPage;
