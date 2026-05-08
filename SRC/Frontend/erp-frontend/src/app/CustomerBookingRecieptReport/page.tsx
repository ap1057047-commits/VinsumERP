"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  reportType: Yup.string().required("Report Type is required"),
});

export default function CustomerBookingReceiptReportPage() {
  const [loading, setLoading] = useState(false);
  const [reportType, setReportType] = useState("");
  const [rows, setRows] = useState<any[]>([]);

  const handleSearch = async (values: any,{ resetForm }: any) => {
    setLoading(true);
    try {
      const res = await api.get("CustomerBookingReceiptReport/report", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate,
          reportType: values.reportType,
          customerCode: values.customerCode || "",
          branchCode: values.branchCode || "",
        },
      });
      setRows(res.data?.data || []);
    } catch (err: any) {
      alert("Error fetching report: " + err.message);
    } finally {
        resetForm()
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Customer Booking Receipt Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            reportType: "",
            customerCode: "",
            branchCode: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, setFieldValue, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                className={styles.Main_grid}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker
                      name="fromDate"
                 sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker
                      name="toDate"
                 sizes="medium"
             
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Report Type</FieldLabel>
                    <CustomSelect
                      name="reportType"
                      options={[
                        { label: "Customer", value: "Customer" },
                        { label: "Branch", value: "Branch" },
                      ]}
                      sizes="medium"
                      onChange={(e: any) => {
                        setFieldValue("reportType", e.target.value);
                        setReportType(e.target.value);
                      }}
                    />
                  </div>
                </Grid>

                {reportType === "Customer" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Customer Code</FieldLabel>
                      <CustomInput
                 sizes="medium"

                        name="customerCode"
                        placeholder="Enter customer code"
                        value={values.customerCode}
                        onChange={(e: any) =>
                          setFieldValue("customerCode", e.target.value)
                        }
                      />
                    </div>
                  </Grid>
                )}

                {reportType === "Branch" && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                    <div className={styles.input_div}>
                      <FieldLabel>Branch Code</FieldLabel>
                      <CustomInput
                        name="branchCode"
                 sizes="medium"

                        placeholder="Enter branch code"
                        value={values.branchCode}
                        onChange={(e: any) =>
                          setFieldValue("branchCode", e.target.value)
                        }
                      />
                    </div>
                  </Grid>
                )}

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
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
          <Grid container style={{ marginTop: 16 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>Booking Receipt Report</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
