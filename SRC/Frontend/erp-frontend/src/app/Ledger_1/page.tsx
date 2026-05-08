"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  fromDate: Yup.string().required("From Date required"),
  toDate: Yup.string().required("To Date required"),
  finYear: Yup.string().required("Select Financial Year"),
  searchType: Yup.string().required("Select Search Type"),
});

export default function LedgerReportPage() {
  const [loading, setLoading] = useState(false);
  const [finYears, setFinYears] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("Ledger/financial-years");
        setFinYears(
          res.data?.map((f: any) => ({
            label: f.text,
            value: f.value,
          })) || []
        );
      } catch (err: any) {
        console.error("Financial years load error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("Ledger/report", { params: values });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("Ledger/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "LedgerReport.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="Ledger Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            finYear: "",
            fromDate: "",
            toDate: "",
            searchType: "",
            accountCode: "",
            branch: "",
            costCode: "",
            dateType: "DD",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid  className={styles.Main_grid} container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Financial Year</FieldLabel>
                  <CustomSelect name="finYear" options={finYears} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Date Type</FieldLabel>
                  <CustomSelect
                    name="dateType"
                    options={[
                      { label: "Approval Date", value: "AD" },
                      { label: "Doc Date", value: "DD" },
                    ]}
                    sizes="medium"
                  />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Search Type</FieldLabel>
                  <CustomSelect
                    name="searchType"
                    options={[
                      { label: "Branch", value: "Branch" },
                      { label: "Account", value: "Account" },
                      { label: "Cost Code", value: "CostCode" },
                    ]}
                    sizes="medium"
                  />
                </Grid>
                {values.searchType === "Branch" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomInput name="branch" sizes="medium" />
                  </Grid>
                )}
                {values.searchType === "Account" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                    <FieldLabel>Account Code</FieldLabel>
                    <CustomInput name="accountCode" sizes="medium" />
                  </Grid>
                )}
                {values.searchType === "CostCode" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <FieldLabel>Cost Code</FieldLabel>
                    <CustomInput name="costCode" sizes="medium" />
                  </Grid>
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
          <Grid container style={{ marginTop: 16 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>Ledger Data</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
