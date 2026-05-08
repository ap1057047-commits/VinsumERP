"use client";
import React, { useEffect, useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

export default function TMLBillingReport() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<{ value: string; label: string }[]>([]);
  const [customers, setCustomers] = useState<{ value: string; label: string }[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    const fetchOptions = async () => {
      setLoading(true);
      const res = await fetch("/api/reports/tml-billing-report");
      const data = await res.json();
      setBranches(data.branches || []);
      setCustomers(data.customers || []);
      setLoading(false);
    };
    fetchOptions();
  }, []);

  const schema = Yup.object({
    fromDate: Yup.string().required("From Date is required"),
    toDate: Yup.string().required("To Date is required"),
  });

  const handleSubmit = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/reports/tml-billing-report", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setRows(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="TML Billing Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            fromBranch: "",
            toBranch: "",
            billBranch: "",
            fromCustomer: "",
            toCustomer: "",
            billingCustomer: "",
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>


                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Branch</FieldLabel>
                    <CustomSelect name="fromBranch" sizes="medium" options={branches} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Branch</FieldLabel>
                    <CustomSelect name="toBranch" sizes="medium" options={branches} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Bill Branch</FieldLabel>
                    <CustomSelect name="billBranch" sizes="medium" options={branches} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Customer</FieldLabel>
                    <CustomSelect name="fromCustomer" sizes="medium" options={customers} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Customer</FieldLabel>
                    <CustomSelect name="toCustomer" sizes="medium" options={customers} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Billing Customer</FieldLabel>
                    <CustomSelect name="billingCustomer" sizes="medium" options={customers} />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: 20 }}>
          <Datatabel
            Rowdata={rows}
            ColumnData={Object.keys(rows[0] || {}).map((key) => ({
              id: key,
              label: key,
            }))}
            total={rows.length}
            page={0}
            pageSize={10}
          />
        </div>
      </div>
    </MainLayout>
  );
}
