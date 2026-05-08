"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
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
import api from "@/lib/api";

type ReportRow = {
  DWBNO: string;
  PaymentType: string;
  ProductCode: string;
  DWBDate: string;
  Zone: string;
  Origin: string;
  Destination: string;
  CNorName: string;
  CNeeName: string;
  ChargableWeight: number;
  TotalCharge: number;
  Status: string;
};

const branches = [
  { label: "B1", value: "B1" },
  { label: "B2", value: "B2" },
];

const basisOptions = [
  { label: "To Pay", value: "T" },
  { label: "Paid", value: "P" },
  { label: "Both", value: "B" },
];

const validationSchema = Yup.object().shape({
  toDate: Yup.string().required("Till Date is required"),
  branch: Yup.string().required(),
  basis: Yup.string().required(),
});

export default function PendingToPayPaidPage() {
  const [data, setData] = useState<ReportRow[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchReport = async (values: {
    toDate: string;
    branch: string;
    basis: string;
  }) => {
    setLoading(true);
    try {
    const res = await api.post(`Reports/pending-paid`, values);
    setData(res.data); // axios auto-parses JSON
  } catch (err) {
    console.error(err);
  } finally {
    setLoading(false);
  }
  };

  return (
    <MainLayout heading="Pending To Pay / Paid Report">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={{ toDate: "", branch: "ALL", basis: "T" }}
          validationSchema={validationSchema}
          onSubmit={(values) => fetchReport(values)}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                 <Grid
                  size={{ xs: 12, sm: 12, md: 2 }}
                ></Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Till Date</FieldLabel>
                    <CustomDatePicker sizes="medium" name="toDate" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="branch"
                      options={branches}
                      includeAllOption
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Basis</FieldLabel>
                    <CustomSelect
                      name="basis"
                      sizes="medium"
                      options={basisOptions}
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles?.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton sizes="medium" type="submit">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: 20 }}>
          <Datatabel Rowdata={data} />
        </div>
      </div>
    </MainLayout>
  );
}
