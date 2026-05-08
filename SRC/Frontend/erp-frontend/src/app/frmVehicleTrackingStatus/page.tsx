"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

export default function VehicleTrackingStatusPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);

  const handleShow = async () => {
    setLoading(true);
    try {
      const res = await api.get("VehicleTrackingStatus/list");
      setRows(res.data || []);
    } catch (err: any) {
      alert("Error loading data: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Vehicle Tracking Status">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{}}
          validationSchema={Yup.object({})}
          onSubmit={handleShow}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Vehicle Tracking Data</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
