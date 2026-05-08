"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";

const validationSchema = Yup.object({
  reportType: Yup.string().required("Please Select Report Type"),
  joinDate: Yup.string().required("Please Enter Joining Date !!"),
});

const AppraisalReportNewPage = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleExport = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      const res = await api.get(
        "hrms/appraisal-report-new/export",
        {
          params: {
            reportType: values.reportType,
            joinDate: values.joinDate,
          },
          responseType: "blob",
        }
      );

      const blob = new Blob([res.data], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download =
        values.reportType === "P"
          ? "Pending_Appraisal_Report.xlsx"
          : "Final_Appraisal_Report.xlsx";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (err: any) {
      setMessage(
        err?.response?.data?.message ||
        "Validation : No Data Found To Export !"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Employee Appraisal Report</h2>

        <Formik
          initialValues={{
            reportType: "P",
            joinDate: "2022-09-30",
          }}
          validationSchema={validationSchema}
          onSubmit={handleExport}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Report Type</FieldLabel>
                  <select
                    name="reportType"
                    value={values.reportType}
                    onChange={(e) =>
                      setFieldValue("reportType", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="P">Pending Appraisal</option>
                    <option value="F">Final Appraisal</option>
                  </select>
                </div>

                <div>
                  <FieldLabel>Joining Date</FieldLabel>
                  <CustomInput
                    name="joinDate"
                    type="date"
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Export to Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default AppraisalReportNewPage;
