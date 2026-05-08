"use client";
import React, { useState, useEffect } from "react";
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
  searchType: Yup.string().required("Select Report Type"),
});

export default function GSTBillRegisterPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [states, setStates] = useState<Option[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("GSTBillRegister/states");
        const mapped = res.data?.map((s: any) => ({
          label: s.statename,
          value: s.stateno,
        })) || [];
        setStates(mapped);
      } catch (err: any) {
        console.error("Error loading states:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("GSTBillRegister/report", { params: values });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("GSTBillRegister/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "GSTBillRegister.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="GST Bill Register">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            searchType: "",
            customer: "",
            branch: "",
            state: "",
            mode: "",
            type: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid className={styles.Main_grid} container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Report Type</FieldLabel>
                  <CustomSelect
                    name="searchType"
                    sizes="medium"
                    options={[
                      { label: "Customer", value: "Customer" },
                      { label: "Branch", value: "Branch" },
                      { label: "State", value: "State" },
                      { label: "Mode", value: "Mode" },
                      { label: "Summary", value: "Summary" },
                    ]}
                  />
                </Grid>

                {values.searchType === "Customer" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <FieldLabel>Customer</FieldLabel>
                    <CustomInput name="customer" sizes="medium" />
                  </Grid>
                )}

                {values.searchType === "Branch" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomInput name="branch" sizes="medium" />
                  </Grid>
                )}

                {values.searchType === "State" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <FieldLabel>State</FieldLabel>
                    <CustomSelect name="state" sizes="medium" options={states} />
                  </Grid>
                )}

                {values.searchType === "Mode" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <FieldLabel>Mode</FieldLabel>
                    <CustomSelect
                      name="mode"
                      sizes="medium"
                      options={[
                        { label: "Air", value: "A" },
                        { label: "Courier", value: "C" },
                        { label: "Train", value: "T" },
                        { label: "Pickup", value: "P" },
                      ]}
                    />
                  </Grid>
                )}

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Invoice Type</FieldLabel>
                  <CustomSelect
                    name="type"
                    sizes="medium"
                    options={[
                      { label: "Cancel", value: "C" },
                      { label: "Supplementary", value: "S" },
                      { label: "Regular", value: "R" },
                      { label: "Debit Note", value: "D" },
                    ]}
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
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
            <Grid  size={{ xs: 12, sm: 6, md: 2 }}>
              <FieldLabel>Report</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
