"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
});

export default function PendingDRSListPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("PendingDRSList/report", {
        params: { fromDate: values.fromDate },
      });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Search error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("PendingDRSList/export", {
        params: { fromDate: values.fromDate },
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "DRSPendingReport.xls");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Pending DRS List">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ fromDate: "" }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExport(values)}
                    >
                      Export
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
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Report</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
