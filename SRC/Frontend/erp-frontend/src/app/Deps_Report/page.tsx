"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const reportSchema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string()
    .required("To Date is required")
    .test("is-after", "To Date must be after From Date", function (value) {
      const { fromDate } = this.parent;
      return !fromDate || !value || new Date(value) >= new Date(fromDate);
    }),
  fromBranch: Yup.string().required("From Branch is required"),
  toBranch: Yup.string().required("To Branch is required"),
});

const removeSchema = Yup.object({
  dwbNo: Yup.string()
    .required("DWB No is required")
    .matches(/^[A-Za-z0-9-]+$/, "Invalid DWB No format"),
  remarks: Yup.string()
    .required("Remarks are required")
    .min(3, "Remarks must be at least 3 characters"),
});

export default function DepsReportPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [toBranches, setToBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    fetchBranches();
  }, []);

  const fetchBranches = async () => {
    try {
      const res = await api.get("DepsReport/branches");
      const mapped = res.data?.map((b: any) => ({
        label: `${b.branchName}`,
        value: b.branchCode,
      }));
      setBranches(mapped || []);
      setToBranches(mapped || []);
    } catch (err: any) {
      alert("Error loading branches: " + err.message);
    }
  };

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("DepsReport/report", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate,
          fromBranch: values.fromBranch,
          toBranch: values.toBranch,
        },
      });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error fetching report: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    if (!values.fromDate || !values.toDate) {
      alert("Please select From Date and To Date before exporting");
      return;
    }

    try {
      const res = await api.get("DepsReport/export", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate,
          fromBranch: values.fromBranch,
          toBranch: values.toBranch,
        },
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "DepsReport.xlsx");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  const handleRemove = async (values: { dwbNo: string; remarks: string }) => {
    setLoading(true);
    try {
      await api.post("DepsReport/remove-deps", values);
      alert("Removed successfully ✅");

      const res = await api.get("DepsReport/report");
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error removing DWB: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="DEPS Report">
      {loading && <Loader />}
      <div className="p-6">
        {/* 🔹 Report Filter Form */}
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            fromBranch: "",
            toBranch: "",
          }}
          validationSchema={reportSchema}
          onSubmit={async (values, { resetForm }) => {
            await handleSearch(values);
            resetForm();
          }}
        >
          {({ handleSubmit, values, resetForm }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                className={styles.Main_grid}
              >
                <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Branch</FieldLabel>
                    <CustomSelect
                      name="fromBranch"
                      options={branches}
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Branch</FieldLabel>
                    <CustomSelect
                      name="toBranch"
                      options={toBranches}
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={async () => {
                        await handleExport(values);
                        resetForm();
                      }}
                    >
                      Export
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {/* 🔹 Data Table */}
        {rows.length > 0 && (
          <Grid container style={{ marginTop: 24 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>DEPS Report Data</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}

        {/* 🔹 Remove DWB Section */}
        <div style={{ marginTop: 40, marginBottom: "20px" }}>
          <div style={{ marginBottom: "20px" }}>
            <FieldLabel>Remove DWB Entry</FieldLabel>
          </div>

          <Formik
            initialValues={{
              dwbNo: "",
              remarks: "",
            }}
            validationSchema={removeSchema}
            onSubmit={async (values, { resetForm }) => {
              await handleRemove(values);
              resetForm();
            }}
          >
            {({ handleSubmit, values, setFieldValue }) => (
              <Form className={styles.form} onSubmit={handleSubmit}>
                <Grid
                  container
                  rowSpacing={2}
                  columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                  className={styles.Main_grid}
                >
                  {/* DWB No */}
                  <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>DWB No</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="dwbNo"
                        placeholder="Enter DWB No"
                        value={values.dwbNo}
                        onChange={(e: any) =>
                          setFieldValue("dwbNo", e.target.value)
                        }
                      />
                    </div>
                  </Grid>

                  {/* Remarks */}
                  <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Remarks</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="remarks"
                        placeholder="Enter Remarks"
                        value={values.remarks}
                        onChange={(e: any) =>
                          setFieldValue("remarks", e.target.value)
                        }
                      />
                    </div>
                  </Grid>

                  {/* Remove Button */}
                  <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                    <div className={styles.Btndiv}>
                      <FieldLabel> </FieldLabel>
                      <CustomButton type="submit" sizes="medium">
                        Remove
                      </CustomButton>
                    </div>
                  </Grid>
                </Grid>
              </Form>
            )}
          </Formik>
        </div>
      </div>
    </MainLayout>
  );
}
