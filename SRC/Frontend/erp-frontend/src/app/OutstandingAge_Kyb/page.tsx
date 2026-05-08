"use client";

import React, { useEffect, useMemo, useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type OutstandingRow = Record<string, any>;

const schema = Yup.object({
  zone: Yup.string().required("Zone is required"),
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  reportType: Yup.string().required("Report Type is required"),
});

const reportTypeOptions = [
  { label: "Branch Summary", value: "BranchSUM" },
  { label: "Customer Summary", value: "CustomerSUM" },
];

export default function OutstandingAgePage() {
  const [zones, setZones] = useState<{ label: string; value: string }[]>([]);
  const [rows, setRows] = useState<OutstandingRow[]>([]);
  const [loading, setLoading] = useState(false);

  const loadZones = async () => {
    const res = await fetch("/api/outstanding-age?mode=zones");
    const data = await res.json();
    const opts = (data ?? []).map((z: any) => ({ label: z.zone, value: z.zone }));
    setZones(opts);
  };

  const loadGrid = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/outstanding-age", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setRows(data?.rows ?? []);
    setLoading(false);
  };

  useEffect(() => {
    loadZones();
  }, []);

  const tableData = useMemo(() => {
    if (!rows?.length) return [];
    return rows.map((r) => ({
      ...r,
    }));
  }, [rows]);

  return (
    <MainLayout heading="Outstanding Age Report">
      {loading && <Loader />}

      <Formik
        initialValues={{
          zone: "",
          fromDate: "",
          toDate: "",
          reportType: "",
        }}
        validationSchema={schema}
        onSubmit={(values) => loadGrid(values)}
      >
        {({ handleSubmit, values }) => (
          <Form onSubmit={handleSubmit}>
            <Grid
              className={styles.Main_grid}
              container
              rowSpacing={2}
              columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            >

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Zone</FieldLabel>
                  <CustomSelect name="zone" sizes="medium" options={zones} />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5}}>
                <div className={styles.input_div}>
                  <FieldLabel>Report Type</FieldLabel>
                  <CustomSelect
                    name="reportType"
                    sizes="medium"
                    options={reportTypeOptions}
                  />
                </div>
              </Grid>

             

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.Btndiv}>
                  <FieldLabel> </FieldLabel>
                  <CustomButton type="submit" sizes="medium">
                    Show
                  </CustomButton>
                </div>
              </Grid>
               <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.Btndiv1}>
                  <FieldLabel> </FieldLabel>
                 
                  <CustomButton
                    type="button"
                    sizes="medium"
                    onClick={() =>
                      loadGrid({ ...values, exportExcel: true })
                    }
                  >
                    Export
                  </CustomButton>
                  
                </div>
              </Grid>
               <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.Btndiv}>
                  <FieldLabel> </FieldLabel>
                  
                  
                  <CustomButton
                    type="button"
                    sizes="medium"
                    variant="secondary"
                    onClick={() => {
                      setRows([]);
                    }}
                  >
                    Reset
                  </CustomButton>
                </div>
              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      <div style={{ marginTop: 20 }}>
        <Datatabel Rowdata={tableData} />
      </div>
    </MainLayout>
  );
}
