"use client";
import React, { useState, useEffect } from "react";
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
  finYear: Yup.string().required("Select Financial Year"),
  branch: Yup.string().required("Select Branch"),
  fromDate: Yup.string().required("Select From Date"),
  toDate: Yup.string().required("Select To Date"),
  docStatus: Yup.string().nullable(),
});

export default function JVPrintPage() {
  const [loading, setLoading] = useState(false);
  const [years, setYears] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res1 = await api.get("JVPrint/financial-years");
        setYears(
          res1.data?.map((y: any) => ({
            label: y.financialYear,
            value: y.value,
          })) || []
        );

        const res2 = await api.get("JVPrint/branches");
        setBranches(
          res2.data?.map((b: any) => ({
            label: b.branchName,
            value: b.branchCode,
          })) || []
        );
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("JVPrint/list", { params: values });
      setRows(res.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Journal Voucher Listing">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            finYear: "",
            branch: "",
            fromDate: "",
            toDate: "",
            docStatus: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid className={styles.Main_grid} container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Financial Year</FieldLabel>
                  <CustomSelect name="finYear" options={years} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={branches} sizes="medium" />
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
                  <FieldLabel>Status</FieldLabel>
                  <CustomSelect
                    name="docStatus"
                    sizes="medium"
                    options={[
                      { label: "All", value: "" },
                      { label: "Approved", value: "APPROVED" },
                      { label: "Unapproved", value: "UNAPPROVED" },
                    ]}
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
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

        {rows.length > 0 && (
          <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Voucher List</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
