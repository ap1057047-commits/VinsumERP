"use client";
import React from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Box } from "@mui/material";

const schema = Yup.object({
  panNo: Yup.string()
    .matches(/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/, "Invalid PAN")
    .required("PAN is required"),
  tanNo: Yup.string()
    .matches(/^[A-Z]{4}[0-9]{5}[A-Z]{1}$/, "Invalid TAN")
    .required("TAN is required"),
  aadharNo: Yup.string().matches(/^\d{12}$/, "Must be 12 digits").nullable(),
  passportNo: Yup.string()
    .matches(/^[A-PR-WYa-pr-wy][1-9]\d{6}$/, "Invalid Passport")
    .nullable(),
  supplierCode: Yup.string().required("Supplier Code is required"),
  supplierNamePan: Yup.string().required("Supplier Name (PAN) is required"),
  supplierNameNonPan: Yup.string().nullable(),
  companyType: Yup.string().required("Company Type is required"),
  contractFrom: Yup.date().required("Contract From required"),
  msme: Yup.string().oneOf(["Y", "N"]).required(),
  msmeRegNo: Yup.string().when("msme", {
    is: (val: string) => val === "Y",
    then: (schema) => schema.required("MSME Reg. No required"),
    otherwise: (schema) => schema.notRequired(),
  }),
  msmeValidUpto: Yup.date().nullable(),
  address: Yup.string().required("Address is required"),
  city: Yup.string().required("City is required"),
  state: Yup.string().required("State is required"),
  pinCode: Yup.string()
    .matches(/^\d{6}$/, "Must be 6 digits")
    .required("PIN Code required"),
  country: Yup.string().required("Country is required"),
  stdCode: Yup.string().matches(/^\d{3,5}$/, "STD must be 3-5 digits").nullable(),
  landline1: Yup.string().matches(/^\d{6,10}$/, "Must be 6-10 digits").nullable(),
  landline2: Yup.string().matches(/^\d{6,10}$/, "Must be 6-10 digits").nullable(),
  faxNo: Yup.string().matches(/^\d{6,12}$/, "Must be 6-12 digits").nullable(),
  mobile: Yup.string()
    .matches(/^[6-9]\d{9}$/, "Must be 10 digits starting 6-9")
    .required("Mobile required"),
  email: Yup.string().email("Invalid Email").required("Email required"),
  dealingPerson: Yup.string().required("Dealing Person required"),
  status: Yup.string().oneOf(["A", "I"]).required(),
  blacklisted: Yup.string().oneOf(["Y", "N"]).required(),
  blacklistReason: Yup.string().when("blacklisted", {
    is: (val: string) => val === "Y",
    then: (schema) => schema.required("Reason required"),
    otherwise: (schema) => schema.notRequired(),
  }),
});

export default function GeneralForm() {
  const initialValues = {
    panNo: "",
    tanNo: "",
    aadharNo: "",
    passportNo: "",
    supplierCode: "",
    supplierNamePan: "",
    supplierNameNonPan: "",
    companyType: "",
    contractFrom: "",
    msme: "N",
    msmeRegNo: "",
    msmeValidUpto: "",
    address: "",
    city: "",
    state: "",
    pinCode: "",
    country: "",
    stdCode: "",
    landline1: "",
    landline2: "",
    faxNo: "",
    mobile: "",
    email: "",
    dealingPerson: "",
    status: "A",
    blacklisted: "N",
    blacklistReason: "",
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    console.log(values);
    setTimeout(() => {
      setSubmitting(false);
      alert("Form Submitted");
    }, 1000);
  };

  return (
    <Formik initialValues={initialValues} validationSchema={schema} onSubmit={handleSubmit}>
      {({ isSubmitting, resetForm }) => (
        <Form  className={styles.form}>
            <Grid  
            className={styles.Main_grid}
            container rowSpacing={2} columnSpacing={{ xs: 12, sm: 12, md: 1 }}>
              <Grid size={{ xs: 12, sm: 6, md: 2.9  }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>PAN No</FieldLabel>
                <CustomInput name="panNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>TAN No</FieldLabel>
                <CustomInput name="tanNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Aadhar No</FieldLabel>
                <CustomInput name="aadharNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Passport No</FieldLabel>
                <CustomInput name="passportNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Supplier Code</FieldLabel>
                <CustomInput name="supplierCode" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Supplier Name (PAN)</FieldLabel>
                <CustomInput name="supplierNamePan" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Supplier Name (Non-PAN)</FieldLabel>
                <CustomInput name="supplierNameNonPan" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Company Type</FieldLabel>
                <CustomInput name="companyType" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Contract From</FieldLabel>
                <CustomDatePicker name="contractFrom" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>MSME</FieldLabel>
                <CustomSelect
                  name="msme"
                  sizes="medium"
                  options={[
                    { value: "Y", label: "Yes" },
                    { value: "N", label: "No" },
                  ]}
                />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>MSME Reg. No</FieldLabel>
                <CustomInput name="msmeRegNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>MSME Valid Upto</FieldLabel>
                <CustomDatePicker name="msmeValidUpto" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>City</FieldLabel>
                <CustomInput name="city" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>State</FieldLabel>
                <CustomInput name="state" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>PIN Code</FieldLabel>
                <CustomInput name="pinCode" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Country</FieldLabel>
                <CustomInput name="country" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>STD Code</FieldLabel>
                <CustomInput name="stdCode" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Landline 1</FieldLabel>
                <CustomInput name="landline1" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Landline 2</FieldLabel>
                <CustomInput name="landline2" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Fax No</FieldLabel>
                <CustomInput name="faxNo" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <FieldLabel>Mobile No</FieldLabel>
                <CustomInput name="mobile" sizes="medium" />
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Email ID</FieldLabel>
                <CustomInput name="email" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Dealing Person</FieldLabel>
                <CustomInput name="dealingPerson" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Status</FieldLabel>
                <CustomSelect
                  name="status"
                  sizes="medium"
                  options={[
                    { value: "A", label: "Active" },
                    { value: "I", label: "Inactive" },
                  ]}
                />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Blacklisted</FieldLabel>
                <CustomSelect
                  name="blacklisted"
                  sizes="medium"
                  options={[
                    { value: "N", label: "No" },
                    { value: "Y", label: "Yes" },
                  ]}
                />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 12, md: 4 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Address</FieldLabel>
                <CustomInput name="address" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>

                <FieldLabel>Blacklist Reason</FieldLabel>
                <CustomInput name="blacklistReason" sizes="medium" />
                </div>
              </Grid>
            </Grid>

            {/* Button Row */}
            <Grid container spacing={1} columns={12} style={{ marginTop: "32px" }}>
              <Grid size={{ xs: 12, sm: 6, md: 10 }} />

              <Grid size={{ xs: 12, sm: 6, md: 1 }} >
                <div className={styles.Btndiv}>
                  <CustomButton type="submit" sizes="medium" disabled={isSubmitting}>
                    {isSubmitting ? <Loader /> : "Save"}
                  </CustomButton>
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 6, md: 1 }} >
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
