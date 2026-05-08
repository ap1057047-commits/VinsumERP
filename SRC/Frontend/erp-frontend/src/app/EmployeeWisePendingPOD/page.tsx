"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";

import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import Banner from "@/components/Uiparts/Banner";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  basis: Yup.string().required("Please select Basis"),
});

export default function EmployeeWisePendingPODPage() {
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [apiStatus, setApiStatus] = useState<{
    message: string;
    msgType: "info" | "success" | "error";
  } | null>(null);

  const fetchSummary = async () => {
    setLoading(true);
    try {
      const res = await api.get("EmployeeWisePendingPOD/pending-pod-summary");
      setRows(res.data.data || []);
      setApiStatus({ message: "Data loaded successfully!", msgType: "success" });
    } catch (err: any) {
      setApiStatus({ message: err.message || "Error loading data", msgType: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (basis: string) => {
    try {
      const res = await api.get("EmployeeWisePendingPOD/export-excel", {
        params: { basis },
        responseType: "blob",
      });

      const blob = new Blob([res.data], { type: "text/csv" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "EmployeeWisePendingPOD.csv";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
    } catch (err: any) {
      setApiStatus({ message: err.message || "Export failed", msgType: "error" });
    }
  };

  useEffect(() => {
    if (apiStatus?.message) {
      const timer = setTimeout(() => setApiStatus(null), 4000);
      return () => clearTimeout(timer);
    }
  }, [apiStatus]);

  return (
    <MainLayout heading="Employee Wise Pending POD">
      {loading && <Loader />}
      {apiStatus?.message && <Banner message={apiStatus.message} type={apiStatus.msgType} />}

      <div className="p-6">
        <Formik
          initialValues={{ basis: "" }}
          validationSchema={schema}
          onSubmit={(v) => handleExport(v.basis)}
        >
          {({ setFieldValue, handleSubmit, values }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.9 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Basis</FieldLabel>
                    <CustomSelect
                      name="basis"
                      sizes="medium"
                      value={values.basis}
                      options={[
                        { label: "Summary", value: "Summary" },
                        { label: "Detail", value: "Detail" },
                      ]}
                      onChange={(e: any) => setFieldValue("basis", e.target.value)}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={fetchSummary}>
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Export to Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <div className="mt-6">
            <FieldLabel>Report Data</FieldLabel>
            <Datatabel Rowdata={rows} />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
