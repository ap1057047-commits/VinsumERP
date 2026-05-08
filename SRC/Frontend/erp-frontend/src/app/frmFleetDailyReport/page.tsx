"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import Banner from "@/components/Uiparts/Banner";
import api from "@/lib/api";
import styles from "./style.module.css";

type FleetRow = {
  [key: string]: any;
};

const schema = Yup.object({
  dateType: Yup.string().required("Select Date Type"),
});

export default function FleetDailyReportPage() {
  const [rows, setRows] = useState<FleetRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [banner, setBanner] = useState<{ message: string; type: "success" | "error" | "info" } | null>(null);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const params =
        values.dateType === "frmdt"
          ? { dateType: values.dateType, fromDate: values.singleDate, toDate: "" }
          : { dateType: values.dateType, fromDate: values.fromDate, toDate: values.toDate };
      const res = await api.get("FleetDailyReport/report", { params });
      setRows(res.data?.data || []);
      setBanner({ message: "Report loaded successfully", type: "success" });
    } catch (err: any) {
      setBanner({ message: err.message || "Failed to load report", type: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const params =
        values.dateType === "frmdt"
          ? { dateType: values.dateType, fromDate: values.singleDate, toDate: "" }
          : { dateType: values.dateType, fromDate: values.fromDate, toDate: values.toDate };
      const res = await api.get("FleetDailyReport/export-excel", {
        params,
        responseType: "blob",
      });
      const blob = new Blob([res.data], { type: "application/vnd.ms-excel" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "FleetDailyReport.xls";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
    } catch (err: any) {
      setBanner({ message: err.message || "Export failed", type: "error" });
    }
  };

  return (
    <MainLayout heading="Fleet Daily Report">
      {loading && <Loader />}
      {banner && <Banner message={banner.message} type={banner.type} />}
      <div className="p-6">
        <Formik
          initialValues={{
            dateType: "",
            fromDate: "",
            toDate: "",
            singleDate: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form 
            className={styles.form}
            
            onSubmit={handleSubmit}>
              <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.9 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Date Type</FieldLabel>
                    <CustomSelect
                      name="dateType"
                      sizes="medium"
                      value={values.dateType}
                      onChange={(e: any) => {
                        setFieldValue("dateType", e.target.value);
                        setRows([]);
                      }}
                      options={[
                        { label: "Single Date", value: "frmdt" },
                        { label: "Date Range", value: "bothdt" },
                      ]}
                    />
                  </div>
                </Grid>

                {values.dateType === "frmdt" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.9 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Date</FieldLabel>
                      <CustomDatePicker
                        name="singleDate"
                        sizes="medium"
                      />
                    </div>
                  </Grid>
                )}

                {values.dateType === "bothdt" && (
                  <>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.9 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>From Date</FieldLabel>
                        <CustomDatePicker
                          name="fromDate"
                          sizes="medium"
                        />
                      </div>
                    </Grid>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.9 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>To Date</FieldLabel>
                        <CustomDatePicker
                          name="toDate"
                          sizes="medium"
                        />
                      </div>
                    </Grid>
                  </>
                )}

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={() => handleExport(values)}>
                      Export Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {rows.length > 0 && (
                <div style={{ marginTop: "2rem" }}>
                  <FieldLabel>Fleet Daily Report</FieldLabel>
                  <Datatabel Rowdata={rows} total={rows.length} page={0} pageSize={10} />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
