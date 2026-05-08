"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  fromBranch: Yup.string().nullable(),
  status: Yup.string().nullable(),
  tcsNo: Yup.string().nullable(),
});

export default function TCSDispatchReportPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("TCSDispatch/branches");
        const mapped = res.data?.map((b: any) => ({
          label: b.branchCode,
          value: b.branchCode,
        }));
        setBranches([{ label: "ALL", value: "" }, ...(mapped || [])]);
      } catch (err: any) {
        console.error("Branch load error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("TCSDispatch/report", {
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
      const res = await api.get("TCSDispatch/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "TCS_Dispatch_Report.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  const handleView = (referenceNo: string) => {
    window.open(
      `/TCSDispatchedPrint?REFERENCENO=${referenceNo}`,
      "popup_window",
      "width=1000,height=600,left=100,top=100,resizable=yes"
    );
  };

  return (
    <MainLayout heading="TCS Dispatch Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            fromBranch: "",
            status: "",
            tcsNo: "",
          }}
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
                  <FieldLabel>From Branch</FieldLabel>
                  <CustomSelect name="fromBranch" options={branches} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Status</FieldLabel>
                  <CustomSelect
                    name="status"
                    options={[
                      { label: "Open", value: "Open" },
                      { label: "Close", value: "Close" },
                    ]}
                    sizes="medium"
                  />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>TCS No</FieldLabel>
                  <CustomInput type="number" name="tcsNo" sizes="medium" />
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
              <FieldLabel>Dispatch Report</FieldLabel>
              <Datatabel
                Rowdata={rows}
                onRowClick={(row: any) => handleView(row.REFERENCENO)}
              />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
