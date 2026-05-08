"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import Loader from "@/components/Uiparts/Loader";
import Banner from "@/components/Uiparts/Banner";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  docketNo: Yup.string().required("Enter Docket Number"),
});

export default function FocDocPrintPage() {
  const [loading, setLoading] = useState(false);
  const [banner, setBanner] = useState<{
    message: string;
    type: "success" | "error" | "info";
  } | null>(null);
  const [details, setDetails] = useState<any>(null);
  const [invoiceData, setInvoiceData] = useState<any[]>([]);
  const [freightData, setFreightData] = useState<any[]>([]);
  const [packagingData, setPackagingData] = useState<any[]>([]);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("FocDocPrint/docket-details", {
        params: { docketNo: values.docketNo },
      });
      if (res.data?.message === "FOC not found") {
        setBanner({ message: "Please enter 'FOC' Docket.", type: "error" });
        setDetails(null);
        return;
      }

      setDetails(res.data?.docketDetails);
      setInvoiceData(res.data?.invoiceDetails || []);
      setFreightData(res.data?.freightDetails || []);
      setPackagingData(res.data?.packagingDetails || []);
      setBanner({ message: "Details loaded successfully", type: "success" });
    } catch (err: any) {
      setBanner({
        message: err.message || "Error fetching details",
        type: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="FOC Document Print">
      {loading && <Loader />}
      {banner && <Banner message={banner.message} type={banner.type} />}

      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "" }}
          validationSchema={schema}
          onSubmit={handleShow}
        >
          {({ values, handleChange, handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 4 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Docket Number</FieldLabel>
                    <CustomInput
                      name="docketNo"
                      placeholder="Enter Docket No"
                      sizes="medium"
                      value={values.docketNo}
                      onChange={handleChange}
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
                      Show Details
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {details && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Docket Information</FieldLabel>
            <ul style={{ paddingLeft: 20, listStyle: "disc" }}>
              <li>DWB No: {details.dwbNo}</li>
              <li>Date: {details.dwbDate}</li>
              <li>Origin: {details.origin}</li>
              <li>Destination: {details.destination}</li>
              <li>Payment Type: {details.paymentType}</li>
              <li>Material: {details.material}</li>
              <li>Packing: {details.packing}</li>
              <li>Consignor: {details.consignor}</li>
              <li>Consignee: {details.consignee}</li>
            </ul>
          </div>
        )}

        {invoiceData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Invoice Details</FieldLabel>
            <Datatabel
              Rowdata={invoiceData}
              total={invoiceData.length}
              page={0}
              pageSize={10}
            />
          </div>
        )}

        {freightData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Freight Details</FieldLabel>
            <Datatabel
              Rowdata={freightData}
              total={freightData.length}
              page={0}
              pageSize={10}
            />
          </div>
        )}

        {packagingData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Packaging Details</FieldLabel>
            <Datatabel
              Rowdata={packagingData}
              total={packagingData.length}
              page={0}
              pageSize={10}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
