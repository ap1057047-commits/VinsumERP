"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomFileUpload from "@/components/Uiparts/CustomFileUploader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  excelFile: Yup.mixed<File>()
    .required("Please upload an Excel file")
    .test("fileType", "Only Excel files allowed (.xls, .xlsx)", (value) => {
      if (!value) return false;
      if (!(value instanceof File)) return false;
      const validTypes = [
        "application/vnd.ms-excel",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      ];
      return validTypes.includes(value.type);
    }),
  docketList: Yup.string()
    .trim()
    .matches(/^[A-Za-z0-9,\s-]*$/, "Invalid characters in DWB list"),
});

export default function DwbDataUploadPage() {
  const [loading, setLoading] = useState(false);
  const [summary, setSummary] = useState<{ validRows: number; invalidRows: number } | null>(null);
  const [validatedFile, setValidatedFile] = useState<File | null>(null);

  const handleValidate = async (file: File) => {
    const formData = new FormData();
    formData.append("file", file);
    setLoading(true);
    try {
      const res = await api.post("DwbDataUpload/validate", formData, {
        headers: { "Content-Type": "multipart/form-data" },
      });
      setSummary({
        validRows: res.data?.validRows || 0,
        invalidRows: res.data?.invalidRows || 0,
      });
      setValidatedFile(file);
      alert(res.data?.message || "Validation completed ✅");
    } catch (err: any) {
      alert("Error validating file: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleUpload = async () => {
    if (!validatedFile) {
      alert("Please validate Excel before uploading!");
      return;
    }
    const formData = new FormData();
    formData.append("file", validatedFile);
    setLoading(true);
    try {
      await api.post("DwbDataUpload/upload", formData, {
        headers: { "Content-Type": "multipart/form-data" },
      });
      alert("Data uploaded successfully ✅");
      setSummary(null);
      setValidatedFile(null);
    } catch (err: any) {
      alert("Upload error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDownload = async (docketList: string) => {
    if (!docketList.trim()) {
      alert("Enter DWB numbers first");
      return;
    }
    setLoading(true);
    try {
      const res = await api.get("DwbDataUpload/download-template", {
        params: { docketList },
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "DwbDataDownload.xlsx");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      alert("Download error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="DWB Data Upload">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ excelFile: null, docketList: "" }}
          validationSchema={schema}
          onSubmit={async (values, { setSubmitting }) => {
            if (values.excelFile) {
              await handleValidate(values.excelFile);
            }
            setSubmitting(false);
          }}
        >
          {({ handleSubmit, setFieldValue, values, isValid }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }} className={styles.Main_grid}>
                <Grid size={{ xs: 12, sm: 6, md: 4 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Upload Excel File</FieldLabel>
                    <CustomFileUpload name="excelFile" accept=".xls,.xlsx" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium" disabled={!isValid || !values.excelFile}>
                      Validate
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="button" sizes="medium" disabled={!validatedFile} onClick={handleUpload}>
                      Upload
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              <Grid container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }} className={styles.Main_grid} style={{ marginTop: 24 }}>
                <Grid size={{ xs: 12, sm: 6, md: 4 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Docket List (comma-separated)</FieldLabel>
                    <CustomInput
                      name="docketList"
                      sizes="medium"
                      placeholder="e.g., 1001, 1002, 1003"
                      value={values.docketList}
                      onChange={(e: any) => setFieldValue("docketList", e.target.value)}
                    />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      disabled={!values.docketList.trim()}
                      onClick={() => handleDownload(values.docketList)}
                    >
                      Download List
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {summary && (
          <div style={{ marginTop: 24 }}>
            <FieldLabel>Validation Summary</FieldLabel>
            <ul style={{ paddingLeft: 20, listStyle: "disc" }}>
              <li>✅ Valid Rows: {summary.validRows}</li>
              <li>❌ Invalid Rows: {summary.invalidRows}</li>
            </ul>
          </div>
        )}
      </div>
    </MainLayout>
  );
}
