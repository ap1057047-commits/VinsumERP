"use client";

import { useState, useRef } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";
import styles from "./style.module.css";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Link from "next/link";

export default function CustomerMISReport() {
  const [branches, setBranches] = useState<any[]>([]);
  const [modes, setModes] = useState<any[]>([]);
  const [customers, setCustomers] = useState<any[]>([]); // autocomplete list
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState("");

  const searchTimeout = useRef<any>(null);

  // Load Branch + Mode at mount
  useState(() => {
    loadBranches();
    loadModes();
  });

  async function loadBranches() {
    try {
      const res = await api.get("/masters/branches");
      setBranches(res.data || []);
    } catch (err) {
      console.error(err);
    }
  }

  async function loadModes() {
    try {
      const res = await api.get("/masters/service-modes");
      setModes(res.data || []);
    } catch (err) {
      console.error(err);
    }
  }

  // ---------- CUSTOMER SEARCH (NO LODASH DEBOUNCE) ----------
  const handleCustomerSearch = (text: string, branch: string, custType: string) => {
    if (searchTimeout.current) clearTimeout(searchTimeout.current);

    if (!text || text.trim().length < 2) {
      setCustomers([]);
      return;
    }

    searchTimeout.current = setTimeout(async () => {
      try {
        const payload = {
          prefixText: text.trim(),
          branchCode: branch ?? "",
          custType: custType ?? "",
        };

        const res = await api.post("/customer/search", payload);
        setCustomers(res.data || []);
      } catch (err) {
        console.error(err);
      }
    }, 400);
  };

  // -------------------- VALIDATION --------------------
  const schema = Yup.object({
    fromDate: Yup.string().required("Enter From Date!"),
    toDate: Yup.string().required("Enter To Date!"),
  });

  // -------------------- SUBMIT → CSV DOWNLOAD --------------------
  const handleSubmit = async (values: any) => {
    setMsg("");
    setLoading(true);

    try {
      const res = await api.post(
        "/reports/customer-mis",
        values,
        { responseType: "blob" } // CSV
      );

      const blob = new Blob([res.data], { type: "text/csv" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;

      a.download = "CustomerMIS.csv";
      a.click();
      window.URL.revokeObjectURL(url);

      setMsg("Report generated!");
    } catch (err: any) {
      console.error(err);
      setMsg(err?.response?.data?.message || "Unable to generate MIS report!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer MIS Report</h2>

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            mode: "",
            stockType: "B",
            custType: "",
            branch: "",
            customer: "",
            reportType: "OLD", // OLD or NEW
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* ------------------- Dates ------------------- */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput
                    name="fromDate"
                    type="date"
                    value={values.fromDate}
                    onChange={(e) => setFieldValue("fromDate", e.target.value)}
                  />
                </div>

                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput
                    name="toDate"
                    type="date"
                    value={values.toDate}
                    onChange={(e) => setFieldValue("toDate", e.target.value)}
                  />
                </div>
              </div>

              {/* ------------------- Customer Branch ------------------- */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer Branch</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.branch}
                    onChange={(e) => setFieldValue("branch", e.target.value)}
                  >
                    <option value="">ALL</option>
                    {branches.map((b) => (
                      <option key={b.branchCode} value={b.branchCode}>
                        {b.branchCode} - {b.branchName}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Service Mode</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.mode}
                    onChange={(e) => setFieldValue("mode", e.target.value)}
                  >
                    <option value="">ALL</option>
                    {modes.map((m) => (
                      <option key={m.code} value={m.code}>{m.productName}</option>
                    ))}
                  </select>
                </div>
              </div>

              {/* ------------------- Customer Type ------------------- */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer Type</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.custType}
                    onChange={(e) => setFieldValue("custType", e.target.value)}
                  >
                    <option value="">Normal</option>
                    <option value="CORP">Corporate</option>
                    <option value="CORPALL">Corp All</option>
                  </select>
                </div>

                <div>
                  <FieldLabel>Stock Type</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.stockType}
                    onChange={(e) => setFieldValue("stockType", e.target.value)}
                  >
                    <option value="B">Both</option>
                    <option value="I">Incoming</option>
                    <option value="O">Outgoing</option>
                  </select>
                </div>
              </div>

              {/* ------------------- Customer Search ------------------- */}
              <div className={styles.searchBox}>
                <FieldLabel>Customer Search</FieldLabel>

                <input
                  className={styles.searchInput}
                  value={values.customer}
                  placeholder="Type 2 letters..."
                  onChange={(e) => {
                    setFieldValue("customer", e.target.value);
                    handleCustomerSearch(e.target.value, values.branch, values.custType);
                  }}
                />

                {customers.length > 0 && (
                  <div className={styles.autocompleteBox}>
                    {customers.map((c: string, idx) => (
                      <div
                        key={idx}
                        className={styles.autocompleteItem}
                        onClick={() => {
                          setFieldValue("customer", c);
                          setCustomers([]);
                        }}
                      >
                        {c}
                      </div>
                    ))}
                  </div>
                )}
              </div>

              {/* ------------------- Report Type ------------------- */}
              <div className={styles.formRow}>
                <CustomButton
                  type="button"
                  onClick={() => setFieldValue("reportType", "OLD")}
                >
                  OLD REPORT
                </CustomButton>

                <CustomButton
                  type="button"
                  onClick={() => setFieldValue("reportType", "NEW")}
                >
                  NEW REPORT
                </CustomButton>
              </div>

              {/* ------------------- Submit ------------------- */}
              <div className={styles.formRow}>
                <CustomButton type="submit">Download Report</CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {msg && <div className={styles.message}>{msg}</div>}
      </div>
    </DashboardLayout>
  );
}
