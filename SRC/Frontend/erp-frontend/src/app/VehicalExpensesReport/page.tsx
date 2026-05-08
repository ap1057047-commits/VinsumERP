"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";

type ReportRow = {
  vehicleNo: string;
  expenseDate: string;
  amount: number;
};

export default function OwnVehicleExpReport() {
  const [loading, setLoading] = useState(false);
  const [reportData, setReportData] = useState<ReportRow[]>([]);
  const [page, setPage] = useState(0);
  const [apiStatus, setApiStatus] = useState<{
    message: string;
    msgType: "info" | "success" | "error";
  } | null>(null);

  const initialValues = {
    vehicleNo: "",
    fromDate: "",
    toDate: "",
  };

const validationSchema = Yup.object({
  vehicleNo: Yup.string()
    .required("Vehicle No is required")
    .matches(/^[A-Z0-9-]+$/, "Only uppercase letters, numbers, and dashes allowed"),

  fromDate: Yup.date()
    .required("From Date is required")
    .typeError("Invalid date"),

  toDate: Yup.date()
    .required("To Date is required")
    .typeError("Invalid date")
    .min(Yup.ref("fromDate"), "To Date cannot be before From Date"),
});
const handleApiCall = async (
  values: typeof initialValues,
  exportToExcel: boolean
) => {
  try {
    setLoading(true);
    setApiStatus(null);

    console.log("🚀 Calling API with:", values, "Excel:", exportToExcel);

    const resp = await api.post("FleetExpenses/search", values, {
      responseType: exportToExcel ? "blob" : "json",
      headers: {
        Accept: exportToExcel
          ? "application/vnd.ms-excel"
          : "application/json",
      },
    });

    if (exportToExcel) {
      const blob = resp.data as Blob;
      if (!blob || blob.size === 0) {
        setApiStatus({ message: "Empty file received.", msgType: "error" });
        return;
      }
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "VehicleExpenseReport.xlsx";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      URL.revokeObjectURL(url);
      setApiStatus({
        message: "Excel file downloaded successfully!",
        msgType: "success",
      });
    } else {
      const data = resp.data;
      if (Array.isArray(data) && data.length > 0) {
        setReportData(data);
        setApiStatus({
          message: "Data loaded successfully!",
          msgType: "success",
        });
      } else {
        setReportData([]);
        setApiStatus({ message: "No Data Found.", msgType: "info" });
      }
    }
  } catch (error: any) {
    console.error("🔥 API call failed:", error);
    setApiStatus({
      message:
        error.response?.data?.message ||
        "Unexpected error occurred while fetching data.",
      msgType: "error",
    });
  } finally {
    setLoading(false);
  }
};


  return (
    <MainLayout heading="Own Vehicle Expense Report">
      <div className="p-6">
        {loading && <Loader />}

      

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={async (values, { setSubmitting }) => {
            try {
              await handleApiCall(values, true); // export
            } finally {
              setSubmitting(false);
            }
          }}
        >
          {({ values, isSubmitting, resetForm, validateForm, setTouched }) => {
            const touchAll = {
              vehicleNo: true,
              fromDate: true,
              toDate: true,
            };

            return (
              <Form>
                <Grid
                  className={styles.Main_grid}
                  container
                  rowSpacing={1}
                  columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                >
                  <Grid size={{ xs: 12, sm: 12, md: 2 }}></Grid>

                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Vehicle No :</FieldLabel>
                      <CustomInput
                        name="vehicleNo"
                        placeholder="Enter vehicle number"
                        sizes="medium"
                      />
                    </div>
                  </Grid>

                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>From Date :</FieldLabel>
                      <CustomDatePicker name="fromDate" sizes="medium" />
                    </div>
                  </Grid>

                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>To Date :</FieldLabel>
                      <CustomDatePicker name="toDate" sizes="medium" />
                    </div>
                  </Grid>

                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 1 }}
                  >
                    <div className={styles.Btndiv1}>
                      <FieldLabel>{" "} </FieldLabel>
                      <CustomButton
                        sizes="medium"
                        type="submit"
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

                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 1 }}
                  >
                    <div className={styles.Btndiv}>
                                           <FieldLabel>{"  "} </FieldLabel>

                      <CustomButton
                        sizes="medium"
                        type="submit"
                        isLoading={isSubmitting}
                        loadingText="Exporting…"
                        disabled={isSubmitting}
                        className={styles.excelBtn}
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
