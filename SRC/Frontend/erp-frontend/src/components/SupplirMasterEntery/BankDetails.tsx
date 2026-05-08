"use client";
import React from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Box } from "@mui/material";

import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

const schema = Yup.object({
  bankName: Yup.string().required("Bank Name is required"),
  branch: Yup.string().required("Branch is required"),
  accountNo: Yup.string()
    .matches(/^[0-9]{9,18}$/, "Account No must be 9–18 digits")
    .required("Account No is required"),
  ifsc: Yup.string()
    .matches(/^[A-Z]{4}0[A-Z0-9]{6}$/, "Invalid IFSC Code")
    .required("IFSC Code is required"),
  accountType: Yup.string()
    .oneOf(["Savings", "Current"], "Invalid Account Type")
    .required("Account Type is required"),
});

export default function BankForm() {
  const initialValues = {
    bankName: "",
    branch: "",
    accountNo: "",
    ifsc: "",
    accountType: "Savings",
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    resetForm()
    console.log("Bank Details:", values);
    setTimeout(() => {
      setSubmitting(false);
      alert("Bank Details Saved");
    }, 1000);
  };

  return (
    <Formik
      initialValues={initialValues}
      validationSchema={schema}
      onSubmit={handleSubmit}
    >
      {({ isSubmitting, resetForm }) => (
        <Form
        className={styles.form}
        >
            <Grid  
             className={styles.Main_grid}
            container spacing={1} columnSpacing={{ xs: 12, sm: 12, md: 1 }}>
              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Bank Name</FieldLabel>
                <CustomInput name="bankName" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Branch</FieldLabel>
                <CustomInput name="branch" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Account No</FieldLabel>
                <CustomInput name="accountNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>IFSC Code</FieldLabel>
                <CustomInput name="ifsc" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Account Type</FieldLabel>
                <CustomSelect
                  name="accountType"
                  sizes="medium"
                  options={[
                    { value: "Savings", label: "Savings" },
                    { value: "Current", label: "Current" },
                  ]}
                />
                </div>
              </Grid>
            </Grid>

            {/* Buttons */}
            <Grid
              container
              spacing={1}
              columns={12}
              style={{ marginTop: "32px" }}
            >
              <Grid size={{ xs: 12, sm: 6, md: 10 }}/>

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
        </Form>
      )}
    </Formik>
  );
}
