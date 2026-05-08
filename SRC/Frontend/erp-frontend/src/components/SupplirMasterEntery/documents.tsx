"use client";
import React, { useRef, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import { Box } from "@mui/material";

import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomFileUpload from "@/components/Uiparts/CustomFileUploader";

import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

const FILE_SIZE = 2 * 1024 * 1024; // 2 MB
const SUPPORTED_FORMATS = ["application/pdf", "image/jpeg", "image/png"];

const schema = Yup.object({
  panNumber: Yup.string()
    .matches(/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/, "Invalid PAN")
    .required("PAN is required"),

  panCopy: Yup.mixed<File>()
    .required("PAN Copy is required")
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),

  gstin: Yup.string()
    .matches(/^[0-9A-Z]{15}$/, "Invalid GSTIN")
    .required("GSTIN is required"),

  gstCopy: Yup.mixed<File>()
    .required("GST Certificate is required")
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),

  msmeRegNo: Yup.string().nullable(),

  msmeCopy: Yup.mixed<File>()
    .nullable()
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),

  bankAccountNo: Yup.string()
    .matches(/^[0-9]{9,18}$/, "Account No must be 9–18 digits")
    .required("Bank Account No is required"),

  chequeCopy: Yup.mixed<File>()
    .required("Cancelled Cheque is required")
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),

  aadharNo: Yup.string()
    .matches(/^\d{12}$/, "Aadhar must be 12 digits")
    .nullable(),

  aadharCopy: Yup.mixed<File>()
    .nullable()
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),

  passportNo: Yup.string()
    .matches(/^[A-PR-WYa-pr-wy][1-9]\d{6}$/, "Invalid Passport")
    .nullable(),

  passportCopy: Yup.mixed<File>()
    .nullable()
    .test("fileSize", "File size must be less than 2 MB", (value) => {
      return !value || (value instanceof File && value.size <= FILE_SIZE);
    })
    .test("fileType", "Only PDF, JPG, PNG allowed", (value) => {
      return (
        !value ||
        (value instanceof File && SUPPORTED_FORMATS.includes(value.type))
      );
    }),
});


export default function DocumentsForm() {
     const [formKey, setFormKey] = useState(0);
      
  const initialValues = {
    panNumber: "",
    panCopy: null,
    gstin: "",
    gstCopy: null,
    msmeRegNo: "",
    msmeCopy: null,
    bankAccountNo: "",
    chequeCopy: null,
    aadharNo: "",
    aadharCopy: null,
    passportNo: "",
    passportCopy: null,
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    resetForm()
    console.log("Documents Form:", values);
    setTimeout(() => {
      setSubmitting(false);
       setFormKey((prev) => prev + 1);
      alert("Documents Saved");
    }, 1000);
  };
const fileRef = useRef<HTMLInputElement>(null);
  return (
    <Formik
      key={formKey}
      initialValues={initialValues}
      validationSchema={schema}
      onSubmit={handleSubmit}
    >
      {({ isSubmitting, resetForm }) => (
        <Form>
          <Grid
            container
            columns={12}
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            {/* PAN */}
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>PAN Number</FieldLabel>
                <CustomInput name="panNumber" sizes="medium" />
              </div>
            </Grid>

            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>PAN Copy</FieldLabel>
                <CustomFileUpload
                 
                  name="panCopy"
                  sizes="medium"
                  
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>
          <Grid
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            {/* GST */}
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>GSTIN</FieldLabel>
                <CustomInput name="gstin" sizes="medium" />
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>GST Certificate</FieldLabel>
                <CustomFileUpload
                 
                  name="gstCopy"
                  sizes="medium"
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>

          {/* MSME */}
          <Grid
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>MSME Reg. No</FieldLabel>
                <CustomInput name="msmeRegNo" sizes="medium" />
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>MSME Certificate</FieldLabel>
                <CustomFileUpload
                 
                  name="msmeCopy"
                  sizes="medium"
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>

          {/* Bank */}
          <Grid
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Bank Account No</FieldLabel>
                <CustomInput name="bankAccountNo" sizes="medium" />
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Cancelled Cheque</FieldLabel>
                <CustomFileUpload
                 
                  sizes="medium"
                  name="chequeCopy"
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>

          {/* Aadhar */}
          <Grid
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Aadhar Number</FieldLabel>
                <CustomInput name="aadharNo" sizes="medium" />
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Aadhar Copy</FieldLabel>
                <CustomFileUpload
                 
                  sizes="medium"
                  name="aadharCopy"
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>

          {/* Passport */}
          <Grid
            style={{ marginBottom: "20px" }}
            className={styles.Main_grid}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
          >
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Passport Number</FieldLabel>
                <CustomInput name="passportNo" sizes="medium" />
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 5.9 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Passport Copy</FieldLabel>
                <CustomFileUpload
                 
                  sizes="medium"
                  name="passportCopy"
                  accept="image/*,application/pdf"
                />
              </div>
            </Grid>
          </Grid>

          {/* Buttons */}
          <Grid
            columns={12}
            container
            rowSpacing={4}
            columnSpacing={{ xs: 12, sm: 12, md: 1 }}
            style={{
              marginTop: "32px",
              alignItems: "end",
              justifyContent: "right",
            }}
          >
            <Grid size={{ xs: 12, sm: 6, md: 1 }}>
              <div className={styles.Btndiv}>
                <CustomButton
                  type="submit"
                  sizes="medium"
                  disabled={isSubmitting}
                >
                  {isSubmitting ? <Loader /> : "Save"}
                </CustomButton>
              </div>
            </Grid>

            <Grid size={{ xs: 12, sm: 6, md: 1 }}>
              <div className={styles.Reset_btn}>
              <CustomButton
  type="button"
  onClick={() => {
    resetForm();
   setFormKey((prev) => prev + 1);
  }}
>
  Cancel
</CustomButton>
              </div>
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 0.1 }} />
          </Grid>
        </Form>
      )}
    </Formik>
  );
}
