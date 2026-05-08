"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string()
    .required("To Date is required")
    .test(
      "after-fromDate",
      "To Date must be after From Date",
      function (value) {
        const { fromDate } = this.parent;
        return !fromDate || !value || new Date(value) >= new Date(fromDate);
      }
    ),
  reportType: Yup.string().required("Select Report Type"),
  code: Yup.string().required("Please select Customer or Branch"),
});

export default function CollectionAgePage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [customers, setCustomers] = useState<
    { label: string; value: string }[]
  >([]);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>(
    []
  );

  const fetchCustomers = async (searchTerm: string) => {
    try {
      const res = await api.get("/CollectionAge/customers", {
        params: { searchTerm },
      });
      const mapped =
        res.data?.map((x: any) => ({
          label: x.customerName,
          value: x.customerCode,
        })) || [];
      setCustomers(mapped);
    } catch {}
  };

  const fetchBranches = async (searchTerm: string) => {
    try {
      const res = await api.get("/CollectionAge/branches", {
        params: { searchTerm: "ssd" },
      });
      const mapped =
        res.data?.map((x: any) => ({
          label: x.branchName,
          value: x.branchCode,
        })) || [];
      setBranches(mapped);
    } catch {}
  };

  const fetchReport = async (values: any, resetForm: any) => {
    setLoading(true);
    try {
      const params =
        values.reportType === "Customer"
          ? {
              fromDate: values.fromDate,
              toDate: values.toDate,
              reportType: values.reportType,
              customerCode: values.code,
            }
          : {
              fromDate: values.fromDate,
              toDate: values.toDate,
              reportType: values.reportType,
              branchCode: values.code,
            };

      const res = await api.get("/CollectionAge/collection-report", { params });
      setRows(res.data?.data || []);
      resetForm();
    } catch {
      alert("No data found");
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("/CollectionAge/export", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate,
        },
        responseType: "blob",
      });
      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });
      const url = URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "CollectionAgeReport.xls");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Collection Age Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            reportType: "",
            code: "",
          }}
          validationSchema={schema}
          onSubmit={(values, { resetForm }) => fetchReport(values, resetForm)}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Report Type</FieldLabel>
                    <CustomSelect
                      name="reportType"
                      sizes="medium"
                      options={[
                        { label: "Customer", value: "Customer" },
                        { label: "Branch", value: "Branch" },
                      ]}
                      onChange={(e) => {
                        const val = e.target.value;
                        setFieldValue("reportType", val);
                        setFieldValue("code", "");
                        if (val === "Customer") fetchCustomers("");
                        if (val === "Branch") fetchBranches("");
                      }}
                    />
                  </div>
                </Grid>

                {values.reportType === "Customer" && (
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 6, md: 3 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Customer</FieldLabel>
                      <CustomSelect
                        name="code"
                        sizes="medium"
                        options={customers}
                        onChange={(e) => setFieldValue("code", e.target.value)}
                      />
                    </div>
                  </Grid>
                )}

                {values.reportType === "Branch" && (
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 6, md: 3 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Branch</FieldLabel>
                      <CustomSelect
                        name="code"
                        sizes="medium"
                        options={branches}
                        onChange={(e) => setFieldValue("code", e.target.value)}
                      />
                    </div>
                  </Grid>
                )}

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 1.5 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 1.5 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExport(values)}
                    >
                      Export Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {rows.length > 0 && (
                <div style={{ marginTop: 20 }}>
                  <Datatabel Rowdata={rows} />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
