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
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object().shape({
  docketNo: Yup.string()
    .required("Docket Number is required")
    .matches(/^[A-Za-z0-9\-\/]+$/, "Only letters, numbers, - and / are allowed"),
});

export default function CcpDocketPrintPage() {
  const [loading, setLoading] = useState(false);
  const [details, setDetails] = useState<any>(null);
  const [invoices, setInvoices] = useState<any[]>([]);

  const fetchDocket = async (docketNo: string) => {
    setLoading(true);
    try {
      const res = await api.get(`/CcpDocketPrint/docket/${docketNo}`);
      setDetails(res.data);
      setInvoices(res.data.invoices || []);
    } catch {
      alert("Failed to fetch docket details");
    } finally {
      setLoading(false);
    }
  };

    const handleGenerateLabel = async (docketNo: string) => {
    if (!docketNo) {
      alert("Enter docket number");
      return;
    }
    setLoading(true);
    try {
      const res = await api.post(`/CcpDocketPrint/generate-label/${docketNo}`);
      alert(res.data?.message || "Label generated successfully");
      if (res.data?.labelUrl) {
        const fullUrl = `${process.env.NEXT_PUBLIC_BASE_URL}${res.data.labelUrl}`;
        window.open(fullUrl, "_blank");
      }
      fetchDocket(docketNo);
    } catch {
      alert("Label generation failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="CCP Docket Print">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "" }}
          validationSchema={schema}
          onSubmit={(values) => fetchDocket(values.docketNo)}
        >
          {({ values, handleSubmit, setFieldValue, resetForm }) => (
            <Form
            className={styles.form}
            onSubmit={handleSubmit}>
              <Grid container className={styles.Main_grid}
              
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Docket Number</FieldLabel>
                    <CustomInput
                      name="docketNo"
                      value={values.docketNo}
                      sizes="medium"
                      placeholder="Enter Docket No"
                      onChange={(e: any) => setFieldValue("docketNo", e.target.value)}
                    />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleGenerateLabel(values.docketNo)}
                    >
                      Generate Label
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Reset_btn}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => {
                        resetForm();
                        setDetails(null);
                        setInvoices([]);
                      }}
                    >
                      Reset
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {details && (
                <>
                  <Grid container className={styles.Main_grid} style={{ marginTop: 30 }}
                  rowSpacing={3}
                    columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                    {[
                      { label: "Docket No", name: "docketNoVal", value: details?.docketNo ?? "" },
                      { label: "Date", name: "dateVal", value: details?.date ?? "" },
                      { label: "Origin", name: "originVal", value: details?.origin ?? "" },
                      { label: "Destination", name: "destinationVal", value: details?.destination ?? "" },
                      { label: "Total Pcs", name: "totalPcsVal", value: details?.totalPcs?.toString() ?? "" },
                      { label: "Actual Weight", name: "actualWeightVal", value: details?.actualWeight?.toString() ?? "" },
                      { label: "Charge Weight", name: "chargeWeightVal", value: details?.chargeWeight?.toString() ?? "" },
                      { label: "Payment Type", name: "paymentTypeVal", value: details?.paymentType ?? "" },
                      { label: "Product Code", name: "productCodeVal", value: details?.productCode ?? "" },
                    ].map((f, i) => (
                      <Grid key={i} size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
                        <div className={styles.input_div}>
                          <FieldLabel>{f.label}</FieldLabel>
                          <CustomInput name={f.name} value={f.value} disabled sizes="medium" />
                        </div>
                      </Grid>
                    ))}
                  </Grid>

                  <Grid container className={styles.Main_grid} style={{ marginTop: 30 }}
                  rowSpacing={5}
                  
                    columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                      <h4>Consignor Details</h4>
                      {[
                        { label: "Name", name: "consignorName", value: details?.consignor?.name ?? "" },
                        { label: "Code", name: "consignorCode", value: details?.consignor?.code ?? "" },
                        { label: "Address", name: "consignorAddress", value: details?.consignor?.address ?? "" },
                        { label: "GSTIN", name: "consignorGstin", value: details?.consignor?.gstin ?? "" },
                        { label: "Mobile", name: "consignorMobile", value: details?.consignor?.mobile ?? "" },
                      ].map((f, i) => (
                        <div key={i} className={styles.input_div}>
                          <FieldLabel>{f.label}</FieldLabel>
                          <CustomInput name={f.name} value={f.value} disabled sizes="medium" />
                        </div>
                      ))}
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                      <h4>Consignee Details</h4>
                      {[
                        { label: "Name", name: "consigneeName", value: details?.consignee?.name ?? "" },
                        { label: "Code", name: "consigneeCode", value: details?.consignee?.code ?? "" },
                        { label: "Address", name: "consigneeAddress", value: details?.consignee?.address ?? "" },
                        { label: "GSTIN", name: "consigneeGstin", value: details?.consignee?.gstin ?? "" },
                        { label: "Mobile", name: "consigneeMobile", value: details?.consignee?.mobile ?? "" },
                      ].map((f, i) => (
                        <div key={i} className={styles.input_div}>
                          <FieldLabel>{f.label}</FieldLabel>
                          <CustomInput name={f.name} value={f.value} disabled sizes="medium" />
                        </div>
                      ))}
                    </Grid>
                  </Grid>

                  <div style={{ marginTop: 20 }}>
                    <h3>Invoice Details</h3>
                    <Datatabel Rowdata={invoices || []} />
                  </div>
                </>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
