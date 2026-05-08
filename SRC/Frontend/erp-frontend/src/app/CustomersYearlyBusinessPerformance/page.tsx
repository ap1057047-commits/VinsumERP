"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import { useAppSelector } from "@/store/hooks";

// ------------------ TYPES ------------------
type ZoneItem = { value: string };
type BranchItem = { text: string; value: string };
type FYItem = { value: string; display: string };

type ReportRow = Record<string, string | number>;

export default function CustomersYearlyBusinessPerformance() {
  const [zones, setZones] = useState<ZoneItem[]>([]);
  const [branches, setBranches] = useState<BranchItem[]>([]);
  const [financialYears, setFinancialYears] = useState<FYItem[]>([]);
  const [records, setRecords] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const { selectedBranchCode, user } = useAppSelector((state) => state.auth);

  // ------------------ INIT LOAD ------------------
  useEffect(() => {
    loadZones();
    loadFinancialYears();
  }, []);

  // ------------------ API CALLS ------------------
  const loadZones = async () => {
    try {
      const res = await api.get(
        `/customers/yearly/zones?branchType=${user?.branchType}&branch=${selectedBranchCode}`
      );

      setZones(res.data || []);
    } catch (err) {
      console.error("Failed to load zones:", err);
    }
  };

  const loadBranches = async (zone: string) => {
    try {
      const res = await api.get(`/customers/yearly/branches?zone=${zone}`);
      setBranches(res.data || []);
    } catch (err) {
      console.error("Failed to load branches:", err);
    }
  };

  const loadFinancialYears = async () => {
    try {
      const res = await api.get("/customers/yearly/financialyear-dates");
      setFinancialYears(res.data || []);
    } catch (err) {
      console.error("Failed to load financial years:", err);
    }
  };

  const loadDatesForFY = async (fy: string, setFieldValue: any) => {
    try {
      if (!fy) return;

      const res = await api.get(
        `/customers/yearly/financialyear-dates?year=${fy}`
      );

      setFieldValue("fromDate", res.data?.fromDate || "");
      setFieldValue("toDate", res.data?.toDate || "");
    } catch (err) {
      console.error("Failed to load FY dates:", err);
    }
  };

  // ------------------ VALIDATION ------------------
  const validationSchema = Yup.object({
    fy: Yup.string().required("Please select Financial Year!"),
    fromDate: Yup.string().required("Please select From Date!"),
    toDate: Yup.string().required("Please select To Date!"),
  });

  // ------------------ SEARCH ------------------
  const doSearch = async (values: any) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const res = await api.post("/customers/yearly/search", {
        fromDate: values.fromDate,
        toDate: values.toDate,
        zone: values.zone || "",
        branch: values.branch || "",
      });

      if (res.data?.length > 0) {
        setRecords(res.data);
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

  // ------------------ JSX ------------------
  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customers Yearly Business Performance</h2>

        <Formik
          initialValues={{
            zone: "",
            branch: "",
            fy: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={doSearch}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* ---------- ROW 1 ---------- */}
              <div className={styles.formRow}>
                {/* ZONE */}
                <div>
                  <FieldLabel>Zone</FieldLabel>
                  <select
                    name="zone"
                    value={values.zone}
                    className={styles.dropdown}
                    onChange={(e) => {
                      const zone = e.target.value;
                      setFieldValue("zone", zone);

                      if (zone === "ALL" || zone === "") {
                        setBranches([]);
                        setFieldValue("branch", "");
                      } else {
                        loadBranches(zone);
                      }
                    }}
                  >
                    <option value="">ALL</option>
                    {zones.map((z, i) => (
                      <option key={i} value={z.value}>
                        {z.value}
                      </option>
                    ))}
                  </select>
                </div>

                {/* BRANCH */}
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    name="branch"
                    value={values.branch}
                    className={styles.dropdown}
                    disabled={!values.zone || values.zone === "ALL"}
                    onChange={(e) =>
                      setFieldValue("branch", e.target.value)
                    }
                  >
                    <option value="">ALL</option>
                    {branches.map((b) => (
                      <option key={b.text} value={b.text}>
                        {b.value}
                      </option>
                    ))}
                  </select>
                </div>

                {/* FINANCIAL YEAR */}
                <div>
                  <FieldLabel>Financial Year</FieldLabel>
                  <select
                    name="fy"
                    value={values.fy}
                    className={styles.dropdown}
                    onChange={(e) => {
                      const fy = e.target.value;
                      setFieldValue("fy", fy);
                      loadDatesForFY(fy, setFieldValue);
                    }}
                  >
                    <option value="">Select</option>
                    {financialYears.map((fy) => (
                      <option key={fy.value} value={fy.value}>
                        {fy.display}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* ---------- ROW 2 ---------- */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>

                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>

                <div className={styles.buttonCol}>
                  <CustomButton type="submit">Search</CustomButton>
                </div>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {/* ---------- RESULT TABLE ---------- */}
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
                      <td key={j}>{val}</td>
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
}
