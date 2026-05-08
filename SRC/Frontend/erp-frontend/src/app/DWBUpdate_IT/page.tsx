"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  docketNo: Yup.string().required("Please enter Docket Number"),
  packing: Yup.string().required("Please select Packing"),
  material: Yup.string().required("Please select Material"),
  productCode: Yup.string().required("Please select Product Code"),
  serviceType: Yup.string().required("Please select Service Type"),
  paymentBasis: Yup.string().required("Please select Payment Basis"),
  customer: Yup.string().required("Please select Customer"),
  codAmount: Yup.number()
    .typeError("COD Amount must be a number")
    .min(0, "COD Amount cannot be negative")
    .required("Enter COD Amount"),
  remarks: Yup.string()
    .trim()
    .required("Remarks are required")
    .max(200, "Remarks cannot exceed 200 characters"),
});

export default function DWBUpdateITPage() {
  const [loading, setLoading] = useState(false);
  const [packingOptions, setPackingOptions] = useState<any[]>([]);
  const [materialOptions, setMaterialOptions] = useState<any[]>([]);
  const [productOptions, setProductOptions] = useState<any[]>([]);
  const [serviceOptions, setServiceOptions] = useState<any[]>([]);
  const [paymentOptions, setPaymentOptions] = useState<any[]>([]);
  const [customerOptions, setCustomerOptions] = useState<any[]>([]);
  const [pincodeOptions, setPincodeOptions] = useState<any[]>([]);
  const [details, setDetails] = useState<any>(null);

  const fetchPacking = async () => {
    try {
      const res = await api.get("DWBUpdateIT/packing-materials");
      setPackingOptions(
        res.data?.map((p: any) => ({
          label: p.description,
          value: p.code,
        })) || []
      );
    } catch (err: any) {
      alert("Error loading packing materials: " + err.message);
    }
  };

  const fetchMaterials = async () => {
    try {
      const res = await api.get("DWBUpdateIT/materials");
      setMaterialOptions(
        res.data?.map((m: any) => ({
          label: m.description,
          value: m.code,
        })) || []
      );
    } catch (err: any) {
      alert("Error loading materials: " + err.message);
    }
  };

  const fetchProducts = async () => {
    try {
      const res = await api.get("DWBUpdateIT/product-codes");
      setProductOptions(
        res.data?.map((m: any) => ({
          label: m.productName,
          value: m.value,
        })) || []
      );
    } catch (err: any) {
      alert("Error loading product codes: " + err.message);
    }
  };

  const fetchServiceTypes = async (productCode: string) => {
    if (!productCode) return;
    try {
      const res = await api.get(`DWBUpdateIT/service-types/${productCode}`);
      setServiceOptions(
        res.data?.map((s: any) => ({
          label: s.serviceType
    ,
          value: s.serviceType
,
        })) || []
      );
    } catch (err: any) {
      alert("Error loading service types: " + err.message);
    }
  };

  const fetchPaymentBasis = async () => {
    try {
      const res = await api.get("DWBUpdateIT/payment-basis");
      setPaymentOptions(
        res.data?.map((p: any) => ({
          label: p.description,
          value: p.code,
        })) || []
      );
    } catch (err: any) {
      alert("Error loading payment basis: " + err.message);
    }
  };

const fetchCustomers = async (branch?: string, searchTerm?: string) => {
  try {
    const params = new URLSearchParams();
    if (branch) params.append("branch", branch);
    if (searchTerm) params.append("searchTerm", searchTerm);

    const res = await api.get(`DWBUpdateIT/customers?${params.toString()}`);
    setCustomerOptions(
      res.data?.map((c: any) => ({
        label: c.name,
        value: c.code || c.id,
      })) || []
    );
  } catch (err: any) {
    alert("Error loading customers: " + err.message);
  }
};

  const fetchPincodes = async (deliveryBranch: string) => {
    if (!deliveryBranch) return;
    try {
      const res = await api.get(`DWBUpdateIT/pincodes/${deliveryBranch}`);
      setPincodeOptions(
        res.data?.map((p: any) => ({
          label: p.pincode,
          value: p.pincode,
        })) || []
      );
    } catch {
      setPincodeOptions([]);
    }
  };

const handleSearch = async (values: any, setFieldValue: any) => {
  if (!values.docketNo.trim()) {
    alert("Enter a valid Docket Number");
    return;
  }

  setLoading(true);
  try {
    const res = await api.get(`DWBUpdateIT/docket/${values.docketNo}`);
    const data = res.data;
    setDetails(data);

    setFieldValue("packing", data.packing || "");
    setFieldValue("material", data.material || "");
    setFieldValue("productCode", data.productCode || "");
    setFieldValue("serviceType", data.serviceType || "");
    setFieldValue("paymentBasis", data.paymentBasis || "");
    setFieldValue("customer", data.customer || "");
    setFieldValue("codAmount", data.codAmount || "");
    setFieldValue("remarks", data.remarks || "");

    await fetchServiceTypes(data.productCode);
    await fetchPincodes(data.deliveryBranch);
    await fetchCustomers(data.bookingBranch || data.deliveryBranch);

    alert("Docket details loaded ✅");
  } catch (err: any) {
    alert("No record found or error: " + err.message);
    setDetails(null);
  } finally {
    setLoading(false);
  }
};

  const handleUpdate = async (values: any) => {
    setLoading(true);
    try {
      await api.put(`DWBUpdateIT/update/${values.docketNo}`, values);
      alert("Docket updated successfully ✅");
      setDetails(null);
    } catch (err: any) {
      alert("Update error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchPacking();
    fetchMaterials();
    fetchProducts();
    fetchPaymentBasis();
    fetchCustomers();
  }, []);

  return (
    <MainLayout heading="DWB Update IT">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            docketNo: "",
            packing: "",
            material: "",
            productCode: "",
            serviceType: "",
            paymentBasis: "",
            customer: "",
            codAmount: "",
            remarks: "",
          }}
          validationSchema={schema}
          onSubmit={() => {}}
        >
          {({ handleSubmit, setFieldValue, values }) => (
            <Form
              className={styles.form}
              onSubmit={async (e) => {
                e.preventDefault();
                if (!details) {
                  await handleSearch(values, setFieldValue);
                } else {
                  await handleUpdate(values);
                }
              }}
            >
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                className={styles.Main_grid}
              >
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Docket No</FieldLabel>
                    <CustomInput
                      name="docketNo"
                      sizes="medium"
                      placeholder="Enter Docket No"
                      disabled={!!details}
                      value={values.docketNo}
                    />
                  </div>
                </Grid>

                {details && (
                  <>
                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Packing</FieldLabel>
                        <CustomSelect
                          name="packing"
                          sizes="medium"
                          options={packingOptions}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Material</FieldLabel>
                        <CustomSelect
                          name="material"
                          sizes="medium"
                          options={materialOptions}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Product Code</FieldLabel>
                        <CustomSelect
                          name="productCode"
                          sizes="medium"
                          options={productOptions}
                       
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Service Type</FieldLabel>
                        <CustomSelect
                          name="serviceType"
                          sizes="medium"
                          options={serviceOptions}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Payment Basis</FieldLabel>
                        <CustomSelect
                          name="paymentBasis"
                          sizes="medium"
                          options={paymentOptions}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Customer</FieldLabel>
                        <CustomSelect
                          name="customer"
                          sizes="medium"
                          options={customerOptions}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>COD Amount</FieldLabel>
                        <CustomInput
                          name="codAmount"
                          sizes="medium"
                          placeholder="Enter COD Amount"
                          value={values.codAmount}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Remarks</FieldLabel>
                        <CustomInput
                          name="remarks"
                          sizes="medium"
                          placeholder="Enter Remarks"
                          value={values.remarks}
                        />
                      </div>
                    </Grid>
                  </>
                )}

                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      {details ? "Update" : "Search"}
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {details && (
          <div style={{ marginTop: 30 }}>
            <FieldLabel>Docket Summary</FieldLabel>
            <ul style={{ paddingLeft: 20, listStyle: "disc" }}>
              <li>Booking Branch: {details.bookingBranch}</li>
              <li>Delivery Branch: {details.deliveryBranch}</li>
              <li>Product: {details.productCode}</li>
              <li>Service: {details.serviceType}</li>
              <li>Payment Basis: {details.paymentBasis}</li>
              <li>Total Packages: {details.totalPkgs}</li>
              <li>Total Amount: ₹{details.totalAmount}</li>
              {pincodeOptions.length > 0 && (
                <li>
                  Delivery Pincodes:{" "}
                  {pincodeOptions.map((p) => p.label).join(", ")}
                </li>
              )}
            </ul>
          </div>
        )}
      </div>
    </MainLayout>
  );
}
