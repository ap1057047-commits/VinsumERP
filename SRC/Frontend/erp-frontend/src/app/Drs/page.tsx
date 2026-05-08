"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import DownloadIcon from "@mui/icons-material/Download";
import RestartAltIcon from "@mui/icons-material/RestartAlt";

import FieldLabel from "@/components/Uiparts/FieldLabel";
import Banner from "@/components/Uiparts/Banner";
import Loader from "@/components/Uiparts/Loader";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import styles from "@/components/Layout/style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import { API_BASE_URL } from "@/config/api";

type MsgType = "info" | "success" | "error";
type FormValues = { fromDate: string };

const pendingDrsSchema = Yup.object({
  fromDate: Yup.string()
    .required("Enter From Date")
    .matches(/^\d{4}-\d{2}-\d{2}$/, "Use YYYY-MM-DD"),
});

export default function PendingDRSReport(): React.JSX.Element {
  const [message, setMessage] = useState("");
  const [msgType, setMsgType] = useState<MsgType>("info");
  const [isLoading, setIsLoading] = useState(false);

  const handleExcelExport = async (fromDate: string) => {
    try {
      setIsLoading(true);
      setMessage("");

      const response = await fetch(
        `${API_BASE_URL}PendingDrs/export`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Accept: "application/json, application/vnd.ms-excel",
          },
          cache: "no-store",
          body: JSON.stringify({ fromDate }),
        }
      );

      const contentType = response.headers.get("content-type") ?? "";

      if (!response.ok) {
        if (contentType.includes("application/json")) {
          const err = await response.json().catch(() => ({}));
          setMessage(
            err.error ||
              `Server error: ${response.status} ${response.statusText}`
          );
          setMsgType("error");
        } else {
          setMessage(`Server error: ${response.status} ${response.statusText}`);
          setMsgType("error");
        }
        return;
      }

      if (contentType.includes("application/json")) {
        const data = await response.json();
        if (data?.error) {
          setMessage(data.error);
          setMsgType("error");
          return;
        }
        if (data?.noData) {
          setMessage("Validation: No Data Found To Export!");
          setMsgType("error");
          return;
        }
        setMessage("Done.");
        setMsgType("success");
        return;
      }

      const blob = await response.blob();
      if (!blob || blob.size === 0) {
        setMessage("Empty file received from server.");
        setMsgType("error");
        return;
      }

      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.download = "DRSPendingReport.xls";
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);

      setMessage("Excel file downloaded successfully!");
      setMsgType("success");
    } catch (e: unknown) {
      setMessage(`Error: ${(e as Error)?.message || String(e)}`);
      setMsgType("error");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    
    <Formik<FormValues>
      initialValues={{ fromDate: "" }}
      validationSchema={pendingDrsSchema}
      onSubmit={async (values) => {
        await handleExcelExport(values.fromDate);
      }}
      validateOnBlur
      validateOnChange
    >
      {({ handleSubmit, resetForm, isSubmitting }) => (
        <DashboardLayout>
          {message ? <Banner message={message} type={msgType} /> : null}

          <Form onSubmit={handleSubmit}>
            <div style={{ padding: 24 }}>
              <Grid
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 3 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                  <div className={styles.label}>
                    <FieldLabel>From Date</FieldLabel>
                  </div>
                  <CustomDatePicker name="fromDate" />
                </Grid>

                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                  <div className={styles.btndiv}>
                    <CustomButton
                      size="large"
                      type="submit"
                      icon={<DownloadIcon />}
                      isLoading={isLoading || isSubmitting}
                      loadingText="Exporting…"
                      disabled={isLoading || isSubmitting}
                      className={styles.container_btn_file}
                    >
                      Excel
                    </CustomButton>

                    <CustomButton
                      size="large"
                      type="button"
                      variant="secondary"
                      icon={<RestartAltIcon />}
                      disabled={isLoading}
                      className={styles.Reset_btn}
                      onClick={() => {
                        resetForm({ values: { fromDate: "" } });
                        setMessage("");
                      }}
                    >
                      Reload
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </div>
          </Form>

          {isLoading && <Loader />}
        </DashboardLayout>
      )}
    </Formik>
  );
}
