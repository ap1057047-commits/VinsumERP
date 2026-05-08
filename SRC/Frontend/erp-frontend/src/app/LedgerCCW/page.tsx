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
import api from "@/lib/api";

type Option = {
  value: string;
  label: string;
};

const validationSchema = Yup.object({
  fromMonth: Yup.string().required("Validation : From Month is not selected !"),
  toMonth: Yup.string().required("Validation : To Month is not selected !"),
  branch: Yup.string().required("Validation : Please select Branch!"),
});

const LedgerCCWPage = () => {
  const [branches, setBranches] = useState<Option[]>([]);
  const [costSearch, setCostSearch] = useState("");
  const [costSuggestions, setCostSuggestions] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    const loadBranches = async () => {
      setLoading(true);

      const res = await api.get(`/Branch/dropdown`)
      if (res?.data?.length === 0) {
        setMessage("--No Data Found--");
        return;
      }
      setBranches(res.data);
      setLoading(false);
    };

    loadBranches();
  }, []);

  const searchCostCode = async (text: string) => {
    setCostSearch(text);

    if (text.length < 2) {
      setCostSuggestions([]);
      return;
    }

    const res = await api.get(`/codeCodeWise/cost-code/search?prefix=${text}`)
    setCostSuggestions(res.data);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      const formatMonth = (val: string) => {
        const [year, month] = val.split("-");
        return `${month}-${year}`;
      };

      const response = await api.post(
        "/codeCodeWise/ledger-ccw/export",
        {
          fromMonth: formatMonth(values.fromMonth),
          toMonth: formatMonth(values.toMonth),
          branch: values.branch,
          costCode: values.costCode || null,
        },
        {
          responseType: "blob",
        }
      );

      const blob = new Blob([response.data], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "LedgerWithOC.xlsx";
      document.body.appendChild(a);
      a.click();

      a.remove();
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error("Ledger export failed:", error);
      setMessage("Failed to generate Ledger report!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Account Code & Cost Code Wise Ledger
        </h2>

        <Formik
          initialValues={{
            fromMonth: "",
            toMonth: "",
            branch: "",
            costCode: "",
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

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Month</FieldLabel>
                  <CustomInput
                    name="fromMonth"
                    type="month"
                  />
                </div>

                <div>
                  <FieldLabel>To Month</FieldLabel>
                  <CustomInput
                    name="toMonth"
                    type="month"
                  />
                </div>
              </div>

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

                <div className={styles.autocompleteWrapper}>
                  <FieldLabel>Cost Code</FieldLabel>
                  <CustomInput
                    name="costCode"
                    onChange={(e: any) => {
                      searchCostCode(e.target.value);
                      setFieldValue("costCode", e.target.value);
                    }}
                  />

                  {costSuggestions.length > 0 && (
                    <ul className={styles.autocompleteList}>
                      {costSuggestions.map((s, idx) => (
                        <li
                          key={idx}
                          onClick={() => {
                            setCostSearch(s);
                            setFieldValue("costCode", s);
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

              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={loading}>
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

export default LedgerCCWPage;
