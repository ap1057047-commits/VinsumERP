"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  docketNo: Yup.string()
    .required("Please enter Docket Number")
    .matches(/^[A-Za-z0-9-]+$/, "Only letters, numbers, and dashes allowed"),
  actualWeight: Yup.number()
    .typeError("Enter a valid number")
    .positive("Must be greater than 0")
    .required("Enter Actual Weight"),
  chargeWeight: Yup.number()
    .typeError("Enter a valid number")
    .positive("Must be greater than 0")
    .required("Enter Chargeable Weight")
    .test(
      "cw-gte-aw",
      "Charge Weight cannot be less than Actual Weight",
      function (val) {
        return val !== undefined && val >= this.parent.actualWeight;
      }
    ),
  totalPkgs: Yup.number()
    .typeError("Enter a valid number")
    .integer("Packages must be a whole number")
    .positive("Must be greater than 0")
    .required("Enter Packages"),
});


export default function DocketUpdatePage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [locked, setLocked] = useState(false);

  const handleSearch = async (values: any, setFieldValue: any) => {
    setLoading(true);
    try {
      const res = await api.get("DocketUpdate/search", {
        params: { docketNo: values.docketNo },
      });

      if (res.data) {
        setFieldValue("actualWeight", res.data.actualWeight || "");
        setFieldValue("chargeWeight", res.data.chargeWeight || "");
        setFieldValue("totalPkgs", res.data.totalPkgs || "");
        setRows(res.data?.tableData || []);
        setLocked(true);
      } else {
        alert("No record found for this Docket No");
      }
    } catch (err: any) {
      alert("Error: " + err.message);
      setLocked(false);
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async (values: any, resetForm: any) => {
    setLoading(true);
    try {
      await api.put("DocketUpdate/update", values);
      alert("Successfully Updated ✅");
      resetForm();
      setRows([]);
      setLocked(false);
    } catch (err: any) {
      alert("Save error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Docket Update">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            docketNo: "",
            actualWeight: "",
            chargeWeight: "",
            totalPkgs: "",
          }}
          validationSchema={
            locked
              ? schema
              : Yup.object({ docketNo: Yup.string().required("Enter Docket No") })
          }
          onSubmit={async (values, { setFieldValue, resetForm }) => {
            if (!locked) {
              await handleSearch(values, setFieldValue);
            } else {
              await handleSave(values, resetForm);
            }
          }}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.7 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Docket Number</FieldLabel>
                    <CustomInput
                      name="docketNo"
                      sizes="medium"
                      value={values.docketNo}
                      disabled={locked}
                      placeholder="Enter Docket No"
                    />
                  </div>
                </Grid>

                {locked && (
                  <>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.7 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Actual Weight</FieldLabel>
                        <CustomInput
                          name="actualWeight"
                          sizes="medium"
                          value={values.actualWeight}
                          placeholder="Enter Actual Weight"
                        />
                      </div>
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.7 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Chargeable Weight</FieldLabel>
                        <CustomInput
                          name="chargeWeight"
                          sizes="medium"
                          value={values.chargeWeight}
                          placeholder="Enter Chargeable Weight"
                        />
                      </div>
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.7 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Packages</FieldLabel>
                        <CustomInput
                          name="totalPkgs"
                          sizes="medium"
                          value={values.totalPkgs}
                          placeholder="Enter Packages"
                        />
                      </div>
                    </Grid>
                  </>
                )}

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      {locked ? "Save" : "Search"}
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Search Result</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
