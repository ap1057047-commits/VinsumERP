"use client";
import React, { useState, useEffect } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type ReportRow = { [key: string]: any };

export default function TmlBillingReportPage() {
  const [loading, setLoading] = useState(false);
  const [reportData, setReportData] = useState<ReportRow[]>([]);
  const [page, setPage] = useState(0);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>([]);
  const [customers, setCustomers] = useState<{ label: string; value: string }[]>([]);
  const [apiStatus, setApiStatus] = useState<{
    message: string;
    msgType: "info" | "success" | "error";
  } | null>(null);

  const initialValues = {
    fromDate: "",
    toDate: "",
    fromBranch: "",
    toBranch: "",
    billBranch: "",
    fromCustomer: "",
    toCustomer: "",
    billingCustomer: "",
  };

  const validationSchema = Yup.object({
    fromDate: Yup.string().required("From Date is required"),
    toDate: Yup.string().required("To Date is required"),
  });

  useEffect(() => {
    (async () => {
      const res = await fetch("/api/tml-billing-report?action=branches");
      const data = await res.json();
      setBranches(data || []);
    })();
  }, []);

  const handleApiCall = async (values: typeof initialValues, exportToExcel: boolean) => {
    try {
      setLoading(true);
      setApiStatus(null);

      const resp = await fetch(`/api/tml-billing-report?action=${exportToExcel ? "excel" : "report"}`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Accept: exportToExcel ? "application/vnd.ms-excel" : "application/json",
        },
        body: JSON.stringify(values),
      });

      if (!resp.ok) {
        setApiStatus({ message: `Server error ${resp.status}`, msgType: "error" });
        return;
      }

      if (exportToExcel) {
        const blob = await resp.blob();
        if (!blob || blob.size === 0) {
          setApiStatus({ message: "Empty file received.", msgType: "error" });
          return;
        }
        const url = URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = "TMLBillingReport.xlsx";
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        setApiStatus({ message: "Excel file downloaded successfully!", msgType: "success" });
      } else {
        const data = await resp.json();
        if (Array.isArray(data.rows) && data.rows.length > 0) {
          setReportData(data.rows);
          setApiStatus({ message: "Data loaded successfully!", msgType: "success" });
        } else {
          setReportData([]);
          setApiStatus({ message: "No Data Found.", msgType: "error" });
        }
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="TML Billing Report">
      {loading && <Loader />}
      <div className="p-6">
        {apiStatus?.message && (
          <div
            style={{
              color: apiStatus.msgType === "error" ? "#e20608" : "green",
              marginBottom: "1rem",
              textAlign: "center",
            }}
          >
            {apiStatus.message}
          </div>
        )}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={async (values, { setSubmitting }) => {
            try {
              await handleApiCall(values, true);
            } finally {
              setSubmitting(false);
            }
          }}
        >
          {({ values, isSubmitting, validateForm, setTouched }) => {
            const touchAll = { fromDate: true, toDate: true };

            return (
              <Form>
                <Grid
                  className={styles.Main_grid}
                  container
                  rowSpacing={1}
                  columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                >
                  <Grid size={{ xs: 12, sm: 12, md: 1 }}/>
                    
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>From Date</FieldLabel>
                      <CustomDatePicker name="fromDate" sizes="medium" />
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>To Date</FieldLabel>
                      <CustomDatePicker name="toDate" sizes="medium" />
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>From Branch</FieldLabel>
                      <CustomSelect name="fromBranch" sizes="medium" options={branches} />
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>To Branch</FieldLabel>
                      <CustomSelect name="toBranch" sizes="medium" options={branches} />
                    </div>
                  </Grid>
                  <Grid size={{ xs: 12, sm: 12, md: 1 }}/>


                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Billing Branch</FieldLabel>
                      <CustomSelect name="billBranch" sizes="medium" options={branches} />
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Billing Customer</FieldLabel>
                      <CustomSelect name="billingCustomer" sizes="medium" options={customers} />
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.Btndiv1}>
                                          <FieldLabel> {" "}</FieldLabel>

                      <CustomButton
                        sizes="medium"
                        type="button"
                        isLoading={isSubmitting}
                        disabled={isSubmitting}
                        onClick={async () => {
                          const errs = await validateForm();
                          if (Object.keys(errs).length) {
                            setTouched(touchAll);
                            return;
                          }
                          await handleApiCall(values, false);
                        }}
                      >
                        Show
                      </CustomButton>
                    </div>
                  </Grid>

                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                    <div className={styles.Btndiv}>
                      <FieldLabel> {" "}</FieldLabel>
                      <CustomButton
                        sizes="medium"
                        type="submit"
                        isLoading={isSubmitting}
                        loadingText="Exporting…"
                        disabled={isSubmitting}
                      >
                        Excel
                      </CustomButton>
                    </div>
                  </Grid>
                </Grid>
              </Form>
            );
          }}
        </Formik>

        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Report Data</FieldLabel>
          <Datatabel
            Rowdata={reportData}
            ColumnData={
              reportData.length > 0
                ? Object.keys(reportData[0]).map((key) => ({ id: key, label: key }))
                : []
            }
            total={reportData.length}
            page={page}
            pageSize={10}
            onPageChange={(p) => setPage(p)}
          />
        </div>
      </div>
    </MainLayout>
  );
}
