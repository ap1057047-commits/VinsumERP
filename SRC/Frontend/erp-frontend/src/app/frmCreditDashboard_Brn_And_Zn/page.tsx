"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  branch: Yup.string().required("Branch is required"),
});

export default function CreditDashboard() {
  const [loading, setLoading] = useState(false);
  const [dashboard, setDashboard] = useState<any>(null);

  const fetchDashboard = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("CreditDashboard/dashboard-data", {
        params: { branch: values.branch },
      });
      setDashboard(res.data?.data || null);
    } finally {
      setLoading(false);
    }
  };

  const renderSection = (title: string, data: any[]) => (
    data?.length > 0 && (
      <Grid
        size={{ xs: 12, sm: 12, md: 4 }}
        style={{ marginTop: 16 }}
      >
        <div className={styles.input_div}>
          <FieldLabel>{title}</FieldLabel>
          <div className={styles.dataBox}>
            {data.map((item, idx) => (
              <div key={idx} className={styles.dataRow}>
                <div className={styles.dashboardGroup}>
                  <span >Age Group</span>
                <span>{item.ageGroup}</span>
                </div>
                 <div className={styles.dashboardGroup}>
                  <span >Ammount</span>
                <strong>{item.amount}</strong>
                </div>

              </div>
            ))}
          </div>
        </div>
      </Grid>
    )
  );

  return (
    <MainLayout heading="Credit Dashboard (Branch Wise)">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ branch: "" }}
          validationSchema={schema}
          onSubmit={fetchDashboard}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch Code</FieldLabel>
                    <CustomInput
                      name="branch"
                      sizes="medium"
                      placeholder="Enter Branch Code"
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {dashboard && (
                <Grid
                  container
                  className={styles.Main_grid}
                  rowSpacing={2}
                  columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                  style={{ marginTop: 16 }}
                >
                  {renderSection("Outstanding Age Wise", dashboard.outstandingAgeWise)}
                  {renderSection("Collection Previous Month", dashboard.collectionPreviousMonth)}
                  {renderSection("Collection Current Month", dashboard.collectionCurrentMonth)}
                  {renderSection("Pending Advice", dashboard.pendingAdvice)}
                  {renderSection("Delivered UnBilled", dashboard.deliveredUnBilled)}
                  {renderSection("UnDelivered UnBilled", dashboard.unDeliveredUnBilled)}
                </Grid>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
