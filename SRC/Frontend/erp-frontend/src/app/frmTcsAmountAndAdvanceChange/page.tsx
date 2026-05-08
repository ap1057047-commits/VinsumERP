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
  tcsNo: Yup.string().required("TCS No is required"),
  newTcsAmount: Yup.number()
    .typeError("Enter a valid number")
    .required("New TCS Amount is required")
    .min(0, "Must be greater than or equal to 0"),
  newAdvanceAmount: Yup.number()
    .typeError("Enter a valid number")
    .required("New Advance Amount is required")
    .min(0, "Must be greater than or equal to 0"),
});

export default function TcsAmountAndAdvanceChangePage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [liabilityHeaders, setLiabilityHeaders] = useState<any[]>([]);
  const [liabilityLines, setLiabilityLines] = useState<any[]>([]);
  const [glTransLines, setGlTransLines] = useState<any[]>([]);
  const [glTransHeaders, setGlTransHeaders] = useState<any[]>([]);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("TcsAmountAndAdvanceChange/show", {
        params: { tcsNo: values.tcsNo },
      });
      setRows(res.data?.tcsDetail || []);
      setLiabilityHeaders(res.data?.headers || []);
      setLiabilityLines(res.data?.lines || []);
      setGlTransLines(res.data?.glLines || []);
      setGlTransHeaders(res.data?.glHeaders || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    try {
      await api.post("TcsAmountAndAdvanceChange/update", values);
      alert("Update Successfully ✅");
      handleShow(values);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="TCS Amount & Advance Change">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            tcsNo: "",
            newTcsAmount: "",
            newAdvanceAmount: "",
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
              className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>TCS No</FieldLabel>
                  <CustomInput name="tcsNo" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>New TCS Amount</FieldLabel>
                  <CustomInput name="newTcsAmount" sizes="medium" type="number" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>New Advance Amount</FieldLabel>
                  <CustomInput
                    name="newAdvanceAmount"
                    sizes="medium"
                    type="number"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleShow(values)}
                    >
                      Show
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Submit
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <>
            <h3 className="mt-4">TCS Details</h3>
            <Datatabel Rowdata={rows} />
          </>
        )}
        {liabilityHeaders.length > 0 && (
          <>
            <h3 className="mt-4">Liability Headers</h3>
            <Datatabel Rowdata={liabilityHeaders} />
          </>
        )}
        {liabilityLines.length > 0 && (
          <>
            <h3 className="mt-4">Liability Lines</h3>
            <Datatabel Rowdata={liabilityLines} />
          </>
        )}
        {glTransLines.length > 0 && (
          <>
            <h3 className="mt-4">GL Trans Lines</h3>
            <Datatabel Rowdata={glTransLines} />
          </>
        )}
        {glTransHeaders.length > 0 && (
          <>
            <h3 className="mt-4">GL Trans Headers</h3>
            <Datatabel Rowdata={glTransHeaders} />
          </>
        )}
      </div>
    </MainLayout>
  );
}
