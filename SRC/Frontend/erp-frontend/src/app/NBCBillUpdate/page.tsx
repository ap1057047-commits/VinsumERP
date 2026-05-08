"use client";

import React, { useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

const schema = Yup.object({
  billNo: Yup.string().required("Bill Number is required"),
  anexureDesc: Yup.string().required("Description is required"),
  rate: Yup.string().required("Rate is required"),
  quantity: Yup.string().required("Quantity is required"),
});

export default function NBCBillUpdatePage() {
  const [gridData, setGridData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [billAmount, setBillAmount] = useState<string>("");

  const handleSearch = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/nbc-bill-update", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ billNo: values.billNo }),
    });
    const data = await res.json();
    if (data?.rows) {
      setGridData(data.rows);
      setBillAmount(data.rows[0]?.billAmount || "");
    }
    setLoading(false);
  };

  const handleUpdate = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/nbc-bill-update?mode=update", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        billNo: values.billNo,
        anexureDesc: values.anexureDesc,
        rate: values.rate,
        quantity: values.quantity,
      }),
    });
    if (res.ok) {
      alert("Submitted Successfully!");
    } else {
      alert("Error updating the bill.");
    }
    setLoading(false);
  };

  return (
    <MainLayout heading="NBC Bill Update">
      {loading && <Loader />}

      <Formik
        initialValues={{
          billNo: "",
          anexureDesc: "",
          rate: "",
          quantity: "",
        }}
        validationSchema={schema}
        onSubmit={async (values) => {
          if (!gridData.length) {
            await handleSearch(values);
          } else {
            await handleUpdate(values);
          }
        }}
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
                  <FieldLabel>Anexure Description</FieldLabel>
                  <CustomInput name="billNo" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Anexure Description</FieldLabel>
                  <CustomInput name="anexureDesc" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Rate</FieldLabel>
                  <CustomInput name="rate" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Quantity</FieldLabel>
                  <CustomInput name="quantity" sizes="medium" />
                </div>
              </Grid>

              <Grid size={{ xs: 12, sm: 12, md: 12 }} />

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.Btndiv1}>
                <CustomButton type="submit" sizes="medium">
                  {gridData.length ? "Update" : "Search"}
                </CustomButton>
                </div>
              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      {gridData.length > 0 && (
        <div>
          <h4>Bill Amount: {billAmount}</h4>
          <table>
            <thead>
              <tr>
                <th>DWB No</th>
                <th>Customer Code</th>
                <th>Customer Name</th>
                <th>Origin</th>
                <th>Destination</th>
                <th>Bill Amount</th>
              </tr>
            </thead>
            <tbody>
              {gridData.map((row, index) => (
                <tr key={index}>
                  <td>{row.dwbno}</td>
                  <td>{row.customerCode}</td>
                  <td>{row.customerName}</td>
                  <td>{row.origin}</td>
                  <td>{row.destination}</td>
                  <td>{row.billAmount}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </MainLayout>
  );
}
