"use client";

import React, { useState, useEffect, useMemo } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

type LOAReportRow = Record<string, any>;

const routeOptions = [
  { label: "Route 1", value: "Route 1" },
  { label: "Route 2", value: "Route 2" },
  { label: "Route 3", value: "Route 3" },
];

const statusOptions = [
  { label: "Active", value: "Active" },
  { label: "Inactive", value: "Inactive" },
];

const schema = Yup.object({
  toDate: Yup.string().required("To Date is required"),
  route: Yup.string().required("Route is required"),
  branches: Yup.array().min(1, "Select at least one branch").required("Branches are required"),
});

export default function LOAReportPage() {
  const [branches, setBranches] = useState<{ label: string; value: string }[]>([]);
  const [rows, setRows] = useState<LOAReportRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<string>("");

  const loadBranches = async () => {
    const res = await fetch("/api/loa-report?mode=branches");
    const data = await res.json();
    const opts = (data ?? []).map((r: any) => ({ label: r.branch, value: r.branch }));
    setBranches(opts);
  };

  const loadGrid = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/loa-report", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    if (data?.rows) {
      setRows(data.rows);
    } else {
      setMessage("No data found.");
    }
    setLoading(false);
  };

  const deleteRow = async (row: LOAReportRow) => {
    const id = row.ID ?? row.Id ?? row.id;
    if (!id) return;
    if (!confirm("Delete this record?")) return;
    setLoading(true);
    await fetch(`/api/loa-report?id=${encodeURIComponent(id)}&userCode=demoUser`, { method: "DELETE" });
    await loadGrid({ route: "", toDate: "", branches: [] });
    setLoading(false);
  };

  const tableData = useMemo(() => {
    if (!rows?.length) return [];
    return rows.map((r) => ({
      ...r,
      Actions: (
        <CustomButton variant="secondary" sizes="small" onClick={() => deleteRow(r)}>
          Delete
        </CustomButton>
      ),
    }));
  }, [rows]);

  useEffect(() => {
    loadBranches();
  }, []);

  return (
    <MainLayout heading="LOA Report">
      {loading && <Loader />}

      <Formik
        initialValues={{
          toDate: "",
          route: "",
          branches: [],
        }}
        validationSchema={schema}
        onSubmit={loadGrid}
      >
        {({ handleSubmit, values, setFieldValue }) => (
          <Form onSubmit={handleSubmit}>
            <Grid className={styles.Main_grid} container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
              <Grid size={{ xs: 12, sm: 12, md: 2 }} />

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker
                    name="toDate"
                    sizes="medium"
                  />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Route</FieldLabel>
                  <CustomSelect
                    name="route"
                    sizes="medium"
                    options={routeOptions}
                    value={values.route}
                    onChange={(e) => setFieldValue("route", e.target.value)}
                  />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Branches</FieldLabel>
                  <CustomMultiSelect
                    name="branches"
                    label={["Select Branches"]}
                    options={branches}
                    value={values.branches}
                    onChange={(e: any) => setFieldValue("branches", e.target.value)}
                  />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 12, md: 3 }} />
              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                                  <FieldLabel> </FieldLabel>
                
                <div className={styles.Btndiv1}>

                <CustomButton type="submit" sizes="medium">
                  Show Data
                </CustomButton>
            </div>
              </Grid>
              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                                  <FieldLabel> </FieldLabel>
                
                <div className={styles.Btndiv}>
                
                <CustomButton
                  type="button"
                  sizes="medium"
                  onClick={async () => {
                    const excelRes = await fetch("/api/loa-report?mode=excel", { method: "GET" });
                    if (excelRes.ok) {
                      const blob = await excelRes.blob();
                      const url = window.URL.createObjectURL(blob);
                      const a = document.createElement("a");
                      a.href = url;
                      a.download = "LOAReport.xls";
                      a.click();
                      window.URL.revokeObjectURL(url);
                    }
                  }}
                >
                  Export to Excel
                </CustomButton>
                </div>
              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      {message && <div>{message}</div>}

      <div style={{ marginTop: 20 }}>
        <Datatabel Rowdata={tableData} />
      </div>
    </MainLayout>
  );
}
