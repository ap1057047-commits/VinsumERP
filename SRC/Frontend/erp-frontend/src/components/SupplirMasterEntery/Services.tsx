"use client";
import React from "react";
import { Formik, Form, ErrorMessage } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import { Box, FormControlLabel, Checkbox } from "@mui/material";

import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

const schema = Yup.object({
  gstin: Yup.string()
    .matches(/^[0-9A-Z]{15}$/, "Invalid GSTIN format")
    .required("GSTIN is required"),
  services: Yup.array().min(1, "Select at least one service"),
});

const servicesList = [
  { code: "20001", desc: "20001 - Lorry Owner" },
  { code: "20002", desc: "20002 - Lorry Sub Contractor (Broker)" },
  { code: "20003", desc: "20003 - IT Hardware" },
  { code: "20004", desc: "20004 - IT Software" },
  { code: "20005", desc: "20005 - Communication" },
  { code: "20006", desc: "20006 - Consultancy" },
  { code: "20007", desc: "20007 - Rent" },
  { code: "20008", desc: "20008 - Vehicle Spare Parts / Tyres" },
  { code: "20009", desc: "20009 - Labour Supplier" },
  { code: "20010", desc: "20010 - Security Supplier" },
  { code: "20011", desc: "20011 - Petrol Pump" },
  { code: "20012", desc: "20012 - Stationery" },
  { code: "20013", desc: "20013 - Building / Construction Material" },
  { code: "20014", desc: "20014 - Electricity" },
  { code: "20015", desc: "20015 - Furniture" },
  { code: "20016", desc: "20016 - Other Office Equipment" },
  { code: "20017", desc: "20017 - MHE Supplier" },
  { code: "20018", desc: "20018 - Vehicle Manufacturer" },
  { code: "20019", desc: "20019 - Container Supplier" },
  { code: "20020", desc: "20020 - Packaging Raw Material" },
  { code: "20021", desc: "20021 - General Office Consumable" },
];

export default function ServicesForm() {
  const initialValues = {
    gstin: "",
    services: [] as string[],
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    console.log("Services Form:", values);
    setTimeout(() => {
      setSubmitting(false);
      alert("Services Form Submitted");
    }, 1000);
  };

  return (
    <Formik
      initialValues={initialValues}
      validationSchema={schema}
      onSubmit={handleSubmit}
    >
      {({ isSubmitting, resetForm, values, setFieldValue }) => (
        <Form 
        
        className={styles.form}
     >
          <Box sx={{ flexGrow: 1 }}>
            <Grid container spacing={1} columns={12}
               className={styles.Main_grid}>
              <Grid size={{ xs: 12, sm: 12, md: 12 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>GSTIN Number</FieldLabel>
                  <CustomInput name="gstin" sizes="medium" />
                </div>
              </Grid>
            </Grid>

            {/* Services Checkboxes */}
            <Grid container spacing={1} columns={12} 
              style={{ marginTop: "32px" }}
            >
              <Grid size={{ xs: 12 }}>
                <ErrorMessage
                  name="services"
                  component="div"
                  className={styles.error}
                />
              </Grid>

              {servicesList.map((svc) => (
                <Grid
                  key={svc.code}
                  size={{ xs: 12, sm: 12, md: 3 }}
                  className={styles.Sub_grid}
                >
                  <FormControlLabel
                    style={{ color: "#000" }}
                    className={styles.checkbox_label}
                    control={
                      <Checkbox
                        checked={values.services.includes(svc.code)}
                        onChange={(e) => {
                          if (e.target.checked) {
                            setFieldValue("services", [
                              ...values.services,
                              svc.code,
                            ]);
                          } else {
                            setFieldValue(
                              "services",
                              values.services.filter(
                                (c: string) => c !== svc.code
                              )
                            );
                          }
                        }}
                      />
                    }
                    label={svc.desc}
                  />
                </Grid>
              ))}
            </Grid>

            <Grid
              container
              spacing={1}
              style={{ marginTop: "32px" }}
            >
              <Grid size={{ xs: 12, sm: 6, md: 10 }} />

              <Grid size={{ xs: 12, sm: 6, md: 1 }} >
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
          </Box>
        </Form>
      )}
    </Formik>
  );
}
