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
  fromMonth: Yup.string().required("Select From Month"),
  toMonth: Yup.string().required("Select To Month"),
  branch: Yup.string().required("Select Branch"),
  reportType: Yup.string().nullable(),
  customerCode: Yup.string().nullable(),
  mode: Yup.string().required("Select Mode"),
});

export default function LedgerCustomerReportPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [reportTypes, setReportTypes] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const resBranches = await api.get("LedgerCustomer/branches");
        const resTypes = await api.get("LedgerCustomer/report-types");

        setBranches(
          resBranches.data?.map((b: any) => ({
            label: b.branch,
            value: b.branchCode,
          })) || []
        );

        setReportTypes(
          resTypes.data?.map((r: any) => ({
            label: r.text,
            value: r.value,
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
      const res = await api.get("LedgerCustomer/report", { params: values });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("LedgerCustomer/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "CustomerLedger.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="Customer Ledger Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromMonth: "",
            toMonth: "",
            branch: "",
            reportType: "ALL",
            customerCode: "",
            mode: "OLD",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>From Month</FieldLabel>
                  <CustomDatePicker name="fromMonth" sizes="medium"  />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Month</FieldLabel>
                  <CustomDatePicker name="toMonth" sizes="medium"  />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={branches} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Report Type</FieldLabel>
                  <CustomSelect name="reportType" options={reportTypes} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Customer Code</FieldLabel>
                  <CustomInput name="customerCode" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Mode</FieldLabel>
                  <CustomSelect
                    name="mode"
                    options={[
                      { label: "Old", value: "OLD" },
                      { label: "New", value: "NEW" },
                    ]}
                    sizes="medium"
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
              <FieldLabel>Ledger Report</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
