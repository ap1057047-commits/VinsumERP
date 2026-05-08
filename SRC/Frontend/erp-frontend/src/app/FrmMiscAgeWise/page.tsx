"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  reportType: Yup.string().required("Please select a report type"),
  fromDate: Yup.date().nullable().when("reportType", {
    is: (val: string) => val !== "OB" && val !== "OF" && val !== "USB",
    then: (schema) => schema.required("From Date is required"),
  }),
  toDate: Yup.date().nullable().when("reportType", {
    is: (val: string) => val !== "OB" && val !== "OF" && val !== "USB",
    then: (schema) => schema.required("To Date is required"),
  }),
  branch: Yup.string().nullable(),
  customer: Yup.string().nullable(),
  serviceMode: Yup.string().nullable(),
});

export default function FrmMiscAgeWisePage() {
  const [loading, setLoading] = useState(false);
  const [reportTypes] = useState<Option[]>([
    { label: "OB", value: "OB" },
    { label: "OF", value: "OF" },
    { label: "USB", value: "USB" },
    { label: "ODAS", value: "ODAS" },
    { label: "RCB", value: "RCB" },
    { label: "RCA", value: "RCA" },
    { label: "TSB", value: "TSB" },
    { label: "TDB", value: "TDB" },
    { label: "VOB", value: "VOB" },
    { label: "VUSB", value: "VUSB" },
    { label: "VRC", value: "VRC" },
  ]);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      console.log("Form submitted", values);
      // call API here
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Misc Age Wise Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            reportType: "",
            fromDate: "",
            toDate: "",
            branch: "",
            customer: "",
            serviceMode: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <FieldLabel>Report Type</FieldLabel>
                  <CustomSelect name="reportType" options={reportTypes} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={[]} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Customer</FieldLabel>
                  <CustomSelect name="customer" options={[]} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Service Mode</FieldLabel>
                  <CustomSelect name="serviceMode" options={[]} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
