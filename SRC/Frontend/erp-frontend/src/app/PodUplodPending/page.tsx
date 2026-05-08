"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import styles from "./style.module.css";

type ReportRow = {
  DWB_NO: string;
  DWB_DATE: string;
  ZONE: string;
  ORIGIN: string;
  DESTINATION: string;
  DELIVERY_TIME: string;
  DELIVERY_BRN: string;
  PAYMENT_TYPE: string;
};

const schema = Yup.object({
  fromDate: Yup.string().required("From date required"),
  toDate: Yup.string().required("To date required"),
  zones: Yup.array().min(1, "Select at least one zone"),
  branches: Yup.array().min(1, "Select at least one branch"),
});

export default function PodUploadPendingPage() {
  const [zones, setZones] = useState<{ label: string; value: string }[]>([]);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>([]);
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    (async () => {
      const res = await fetch("/api/pod-upload-pending?action=zones");
      const data = await res.json();
      setZones(data || []);
    })();
  }, []);

  const fetchBranches = async (zones: string[]) => {
    const res = await fetch("/api/pod-upload-pending?action=branches", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ zones }),
    });
    const data = await res.json();
    setBranches(data || []);
  };

  const fetchReport = async (values: any) => {
    if (!values.fromDate || !values.toDate || values.zones.length === 0 || values.branches.length === 0) {
      alert("Please fill all required fields before showing report.");
      return;
    }
    setLoading(true);
    try {
      const res = await fetch("/api/pod-upload-pending?action=report", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(values),
      });
      const result = await res.json();
      setRows(result.rows || []);
    } finally {
      setLoading(false);
    }
  };

  const exportExcel = async (values: any) => {
    if (!values.fromDate || !values.toDate || values.zones.length === 0 || values.branches.length === 0) {
      alert("Please fill all required fields before exporting Excel.");
      return;
    }
    const res = await fetch("/api/pod-upload-pending?action=excel", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const blob = await res.blob();
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = url;
    link.download = "POD_Upload_Pending_Report.xls";
    link.click();
  };

  return (
    <MainLayout heading="POD Upload Pending">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ fromDate: "", toDate: "", zones: [], branches: [] }}
          validationSchema={schema}
          onSubmit={(v) => fetchReport(v)}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1 }}/>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker sizes="small" name="fromDate" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker sizes="small" name="toDate" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Zones</FieldLabel>
                    <CustomMultiSelect
                      name="zones"
                      sizes="small"
                      value={values.zones}
                      options={zones}
                      onChange={(e) => {
                        const selected = e.target.value as string[];
                        setFieldValue("zones", selected);
                        fetchBranches(selected);
                      }}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branches</FieldLabel>
                    <CustomMultiSelect
                      sizes="small"
                      name="branches"
                      value={values.branches}
                      options={branches}
                      onChange={(e) => {
                        setFieldValue("branches", e.target.value as string[]);
                      }}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="small">Show Report</CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="small"
                      onClick={() => exportExcel(values)}
                    >
                      Export Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 12 }}>
              <div className={styles.input_div}>
                <FieldLabel>Report</FieldLabel>
                <Datatabel Rowdata={rows} />
              </div>
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
