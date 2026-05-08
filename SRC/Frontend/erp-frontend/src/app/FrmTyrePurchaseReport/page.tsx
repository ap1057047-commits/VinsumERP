"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  search: Yup.string().nullable(),
  fromDate: Yup.string().when("search", {
    is: (val: string) => !val || val.trim() === "",
    then: (schema) => schema.required("From date required"),
    otherwise: (schema) => schema.nullable(),
  }),
  toDate: Yup.string().when("search", {
    is: (val: string) => !val || val.trim() === "",
    then: (schema) => schema.required("To date required"),
    otherwise: (schema) => schema.nullable(),
  }),
});


export default function TyrePurchaseReportPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("TyrePurchaseReport/search", {
        params: values,
      });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Search error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("TyrePurchaseReport/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "Tyre_Purchase_Report.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="Tyre Purchase Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ fromDate: "", toDate: "", search: "" }}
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
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Search (Vehicle No / Tyre Serial)</FieldLabel>
                  <CustomInput name="search" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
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
