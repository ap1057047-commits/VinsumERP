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
  docketNo: Yup.string().required("Enter Docket Number"),
});

export default function GenerateEwayBillPage() {
  const [loading, setLoading] = useState(false);
  const [ewayDetails, setEwayDetails] = useState<any[]>([]);
  const [productDetails, setProductDetails] = useState<any[]>([]);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("GenerateEwayBillFromDocket/show", {
        params: { docketNo: values.docketNo },
      });
      setEwayDetails(res.data?.eway || []);
      setProductDetails(res.data?.products || []);
    } catch (err: any) {
      alert("Error fetching data: " + err.message);
      setEwayDetails([]);
      setProductDetails([]);
    } finally {
      setLoading(false);
    }
  };

  const handleGenerate = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.post("GenerateEwayBillFromDocket/generate", {
        docketNo: values.docketNo,
      });
      alert(`E-Way Bill ${res.data?.ewayBillNo} generated successfully ✅`);
    } catch (err: any) {
      alert("Generation error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Generate Eway Bill From Docket">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "" }}
          validationSchema={schema}
          onSubmit={handleShow}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <FieldLabel>Docket Number</FieldLabel>
                  <CustomInput name="docketNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleGenerate(values)}
                    >
                      Generate
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {ewayDetails.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>E-Way Bill Details</FieldLabel>
              <Datatabel Rowdata={ewayDetails} />
            </Grid>
          </Grid>
        )}

        {productDetails.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Product Details</FieldLabel>
              <Datatabel Rowdata={productDetails} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
