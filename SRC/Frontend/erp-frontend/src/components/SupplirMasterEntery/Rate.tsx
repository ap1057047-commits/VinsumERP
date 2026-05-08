"use client";
import React from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import { Box } from "@mui/material";

import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

const schema = Yup.object({
  serviceCode: Yup.string()
    .matches(/^\d+$/, "Service Code must be numeric")
    .required("Service Code is required"),

  rate: Yup.string()
    .matches(
      /^\d+(\.\d{1,2})?$/,
      "Rate must be a valid number with up to 2 decimals"
    )
    .required("Rate is required"),

  effectiveFrom: Yup.date()
    .typeError("Effective From is required")
    .required("Effective From is required"),

  effectiveTo: Yup.date()
    .typeError("Effective To is required")
    .min(Yup.ref("effectiveFrom"), "Effective To must be after Effective From")
    .required("Effective To is required"),
});

export default function RateForm() {
  const initialValues = {
    serviceCode: "",
    rate: "",
    effectiveFrom: "",
    effectiveTo: "",
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    console.log("Rate Form:", values);
    setTimeout(() => {
      setSubmitting(false);
      alert("Rate Details Saved ✅");
    }, 1000);
  };

  return (
    <Formik
      initialValues={initialValues}
      validationSchema={schema}
      onSubmit={handleSubmit}
    >
      {({ isSubmitting, resetForm }) => (
        <Form className={styles.form}>
          <Box sx={{ flexGrow: 1 }}>
            <Grid
              className={styles.Main_grid}
              container
              rowSpacing={2}
              columnSpacing={{ xs: 12, sm: 12, md: 1 }}
            >
              {/* Service Code */}
              <Grid
                size={{ xs: 12, sm: 6, md: 2.9 }}
                className={styles.Sub_grid}
              >
                <div className={styles.input_div}>
                  <FieldLabel>Service Code</FieldLabel>
                  <CustomInput
                    name="serviceCode"
                    sizes="medium"
                    placeholder="e.g. 20001"
                  />
                </div>
              </Grid>

              {/* Rate */}
              <Grid
                size={{ xs: 12, sm: 6, md: 2.9 }}
                className={styles.Sub_grid}
              >
                <div className={styles.input_div}>
                  <FieldLabel>Rate</FieldLabel>
                  <CustomInput
                    name="rate"
                    type="number"
                    sizes="medium"
                    placeholder="e.g. 1500.50"
                  />
                </div>
              </Grid>

              {/* Effective From */}
              <Grid
                size={{ xs: 12, sm: 6, md: 2.9 }}
                className={styles.Sub_grid}
              >
                <div className={styles.input_div}>
                  <FieldLabel>Effective From</FieldLabel>
                  <CustomDatePicker name="effectiveFrom" />
                </div>
              </Grid>

              {/* Effective To */}
              <Grid
                size={{ xs: 12, sm: 6, md: 2.9 }}
                className={styles.Sub_grid}
              >
                <div className={styles.input_div}>
                  <FieldLabel>Effective To</FieldLabel>
                  <CustomDatePicker name="effectiveTo" />
                </div>
              </Grid>
            </Grid>

            {/* Buttons */}
            <Grid
              container
              spacing={2}
              columns={12}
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
                    variant="contained"
                    sizes="medium"
                    onClick={() => resetForm()}
                  >
                    Cancel
                  </CustomButton>
                </div>
              </Grid>
            </Grid>
          </Box>
        </Form>
      )}
    </Formik>
  );
}
