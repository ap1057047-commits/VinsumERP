"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { useExportXlsx } from "@/hooks/useExportXlsx";

type Option = { val: string; text: string };
type CustomerOption = { value: string; text: string };

export default function CustomerContractRpt() {
  const [zones, setZones] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [customers, setCustomers] = useState<CustomerOption[]>([]);
  const [summaryData, setSummaryData] = useState<any[]>([]);
  const [detailData, setDetailData] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const { exportXlsx } = useExportXlsx();

  useEffect(() => {
    const loadZones = async () => {
      try {
        const res = await api.get("/customer-contract/zones");
        setZones(res.data || []);
      } catch {
        setZones([]);
      }
    };
    loadZones();
  }, []);

  const loadBranches = async (zone: string) => {
    try {
      const res = await api.get(`/customer-contract/branches?zone=${zone}`);
      setBranches(res.data || []);
    } catch {
      setBranches([]);
    }
  };

  const loadCustomers = async (branch: string) => {
    try {
      const res = await api.get(`/customer-contract/customers?branch=${branch}`);
      setCustomers(res.data || []);
    } catch {
      setCustomers([]);
    }
  };

  const fetchSummary = async (values: any) => {
    setLoading(true);
    setMessage("");
    setDetailData([]);
    setSummaryData([]);

    try {
      const payload = {
        zone: values.zone,
        branch: values.branch,
        customerCode: values.customer
      }
      const res = await api.post(
        `/customer-contract/summary`,
        payload
      );

      setSummaryData(res.data || []);
      if (!res.data?.length) setMessage("No records found!");
    } catch (err: any) {
      setMessage(err.response?.data?.message || "Failed to load summary!");
    } finally {
      setLoading(false);
    }
  };

  const fetchDetail = async (values: any) => {
    setLoading(true);
    setMessage("");
    setDetailData([]);
    setSummaryData([]);

    try {
      const payload = {
        zone: values.zone,
        branch: values.branch,
        customerCode: values.customer,
      };

      const res = await api.post("/customer-contract/detail", payload);

      if (res.data?.length > 0) {
        setDetailData(res.data);
      } else {
        setMessage("No detail data!");
      }
    } catch (err: any) {
      setMessage(err.response?.data?.message || "Failed to load detail report!");
    } finally {
      setLoading(false);
    }
  };

  const downloadSummaryExcel = async (values: any) => {
    try {
      exportXlsx(summaryData, `${values.customer}_ContractRptSummary`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
  };

  const downloadDetailExcel = async (values: any) => {
    try {
      exportXlsx(detailData, `${values.customer}_ContractRptDetail`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
  };

  const validationSchema = Yup.object({
    zone: Yup.string().required("Select Zone"),
    branch: Yup.string().required("Select Branch"),
    customer: Yup.string().required("Select Customer")
  });

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Contract Report</h2>

        <Formik
          initialValues={{
            zone: "",
            branch: "",
            customer: ""
          }}
          validationSchema={validationSchema}
          onSubmit={() => {}}
        >
          {({ values, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Zone</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.zone}
                    name="zone"
                    onChange={(e) => {
                      const v = e.target.value;
                      setFieldValue("zone", v);
                      setFieldValue("branch", "");
                      setFieldValue("customer", "");
                      loadBranches(v);
                    }}
                  >
                    <option value="">Select</option>
                    {zones.map((z) => (
                      <option key={z.val} value={z.val}>
                        {z.text}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.branch}
                    onChange={(e) => {
                      const v = e.target.value;
                      setFieldValue("branch", v);
                      setFieldValue("customer", "");
                      loadCustomers(v);
                    }}
                  >
                    <option value="">Select</option>
                    {branches.map((b) => (
                      <option key={b.val} value={b.val}>
                        {b.text}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.customer}
                    onChange={(e) => setFieldValue("customer", e.target.value)}
                  >
                    <option value="">Select</option>
                    {customers.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.text}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="button" onClick={() => fetchSummary(values)}>
                  Show Summary
                </CustomButton>

                <CustomButton type="button" onClick={() => downloadSummaryExcel(values)}>
                  Summary Excel
                </CustomButton>

                <CustomButton type="button" onClick={() => fetchDetail(values)}>
                  Show Detail
                </CustomButton>

                <CustomButton type="button" onClick={() => downloadDetailExcel(values)}>
                  Detail Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {summaryData.length > 0 && (
          <div className={styles.tableContainer}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(summaryData[0]).map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {summaryData.map((row, i) => (
                  <tr key={i}>
                    {Object.keys(row).map((col) => (
                      <td key={col}>{row[col]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {detailData.length > 0 && (
          <div className={styles.tableFixHead}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(detailData[0]).map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {detailData.map((row, i) => (
                  <tr key={i}>
                    {Object.keys(row).map((col) => (
                      <td key={col}>{row[col] ?? ""}</td>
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
