"use client";
import React, { useEffect, useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";   
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

export default function PODUploadPendingReport() {
  const [loading, setLoading] = useState(false);
  const [zones, setZones] = useState<{ label: string; value: string }[]>([]);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    const fetchZones = async () => {
      setLoading(true);
      const res = await fetch("/api/reports/pod-upload-pending?mode=zones");
      const data = await res.json();
      setZones(data || []);
      setLoading(false);
    };
    fetchZones();
  }, []);

  const schema = Yup.object({
    zone: Yup.string().required("Zone is required"),
    branches: Yup.string().required("Branch is required"),
    fromDate: Yup.string().required("From Date is required"),
    toDate: Yup.string().required("To Date is required"),
  });

  const handleZoneChange = async (zone: string, setFieldValue: any) => {
    setLoading(true);
    const res = await fetch(`/api/reports/pod-upload-pending?mode=branches&zone=${encodeURIComponent(zone)}`);
    const data = await res.json();
    setBranches(data || []);
    setFieldValue("branches", "");
    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/reports/pod-upload-pending", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setRows(data.data || []);
    setLoading(false);
  };

  const handleExport = (values: any) => {
    const query = new URLSearchParams(values).toString();
    window.open(`/api/reports/pod-upload-pending/export?${query}`, "_blank");
  };

  return (
    <MainLayout heading="POD Document Upload Pending Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ zone: "", branches: "", fromDate: "", toDate: "" }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Zone</FieldLabel>
                    <CustomSelect
                      name="zone"
                      sizes="medium"
                      options={zones}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      name="branches"
                      sizes="medium"
                      options={branches}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExport(values)}
                    >
                      Export to Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: 20 }}>
          <Datatabel
            Rowdata={rows}
            ColumnData={Object.keys(rows[0] || {}).map((key) => ({
              id: key,
              label: key,
            }))}
            total={rows.length}
            page={0}
            pageSize={10}
          />
        </div>
      </div>
    </MainLayout>
  );
}
