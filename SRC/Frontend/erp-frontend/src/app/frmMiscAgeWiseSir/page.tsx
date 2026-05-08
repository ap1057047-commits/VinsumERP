"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  branch: Yup.string().required("Please select branch"),
  reportType: Yup.string().required("Please select report type"),
  fromDate: Yup.string().when("reportType", {
    is: "VRC",
    then: (schema) => schema.required("From date is required"),
    otherwise: (schema) => schema.nullable(),
  }),
  toDate: Yup.string().when("reportType", {
    is: "VRC",
    then: (schema) => schema.required("To date is required"),
    otherwise: (schema) => schema.nullable(),
  }),
});

export default function MiscAgeWiseSirPage() {
  const [branches, setBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const reportTypes: Option[] = [
    { label: "Outstanding", value: "VOB" },
    { label: "UnSubmitted Bills", value: "VUSB" },
    { label: "Received Collection", value: "VRC" },
  ];

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("MiscAgeWiseSir/branches");
        const mapped =
          res.data?.data?.map((b: any) => ({
            label: `${b.branchCode} > ${b.branchName}`,
            value: b.branchCode,
          })) || [];
        setBranches(mapped);
      } catch (err: any) {
        console.error("Branch load error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("MiscAgeWiseSir/report", {
        params: values,
      });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("MiscAgeWiseSir/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "MiscAgeWiseSirReport.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="Misc Age Wise Sir">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            branch: "",
            reportType: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={branches} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Report Type</FieldLabel>
                  <CustomSelect name="reportType" options={reportTypes} sizes="medium" />
                </Grid>

                {values.reportType === "VRC" && (
                  <>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                      <FieldLabel>From Date</FieldLabel>
                      <CustomDatePicker name="fromDate" sizes="medium" />
                    </Grid>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                      <FieldLabel>To Date</FieldLabel>
                      <CustomDatePicker name="toDate" sizes="medium" />
                    </Grid>
                  </>
                )}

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
          <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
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
