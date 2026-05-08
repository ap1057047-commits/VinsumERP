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
import CustomSelect from "@/components/Uiparts/CustomSelect";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  docketNo: Yup.string()
    .required("Please enter Docket Number")
    .matches(/^[A-Za-z0-9-]+$/, "Invalid Docket Number format"),
  printType: Yup.string().required("Please select Print Type"),
});

export default function DocketPrintPage() {
  const [loading, setLoading] = useState(false);
  const [details, setDetails] = useState<any | null>(null);
  const [charges, setCharges] = useState<any[]>([]);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("DocketPrintNew/docket-details", {
        params: { docketNo: values.docketNo, printType: values.printType },
      });
      setDetails(res.data?.data || null);
      setCharges(res.data?.data?.charges || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Docket Print">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "", printType: "" }}
          validationSchema={schema}
          onSubmit={async (values, { resetForm }) => {
            await handleSearch(values);
            resetForm();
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
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Docket No</FieldLabel>
                    <CustomInput
                      name="docketNo"
                      sizes="medium"
                      value={values.docketNo}
                      placeholder="Enter Docket No"
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Print Type</FieldLabel>
                    <CustomSelect
                      name="printType"
                      sizes="medium"
                      value={values.printType}
                      options={[
                        { label: "Select", value: "" },
                        { label: "Docket Copy", value: "DOCKET" },
                        { label: "LR Copy", value: "LR" },
                        { label: "Invoice Copy", value: "INVOICE" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {details && (
          <div style={{ marginTop: "30px" }}>
            <FieldLabel>Docket Details</FieldLabel>
            <ul style={{ listStyle: "none", padding: 0, marginTop: "10px" }}>
              <li>
                <strong>DWB No:</strong> {details.dwbno}
              </li>
              <li>
                <strong>DWB Date:</strong> {details.dwbDate}
              </li>
              <li>
                <strong>Product Code:</strong> {details.productCode}
              </li>
              <li>
                <strong>Payment Type:</strong> {details.paymentType}
              </li>
              <li>
                <strong>Origin:</strong> {details.origin}
              </li>
              <li>
                <strong>Destination:</strong> {details.destination}
              </li>
              <li>
                <strong>Consignor Name:</strong> {details.consignorName}
              </li>
              <li>
                <strong>Consignee Name:</strong> {details.consigneeName}
              </li>
              <li>
                <strong>Total Pcs:</strong> {details.totalPcs}
              </li>
              <li>
                <strong>Actual Weight:</strong> {details.actualWeight}
              </li>
              <li>
                <strong>Chargable Weight:</strong> {details.chargableWeight}
              </li>
              <li>
                <strong>Total Amount:</strong> {details.totalAmount}
              </li>
            </ul>
            {charges.length > 0 && (
              <div style={{ marginTop: "30px" }}>
                <FieldLabel>Charges</FieldLabel>
                <Datatabel Rowdata={charges} />
              </div>
            )}
          </div>
        )}
      </div>
    </MainLayout>
  );
}
