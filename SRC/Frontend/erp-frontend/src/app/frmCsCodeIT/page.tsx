"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

type RequestItem = {
  requestNo: string;
  requestDate: string;
  requestBranch: string;
  customerName: string;
  panNumber?: string;
  gstin?: string;
  customerType?: string;
};

type RequestDetail = {
  requestNo: string;
  requestDate: string;
  requestBranch: string;

  customerName: string;
  address: string;
  city: string;
  state: string;
  pin: string;

  contactPerson: string;
  phone: string;
  email: string;

  panNumber: string;
  gstin: string;
  customerType: string;

  bookingBranch: string;
  responsibleBranches: string[];
  deliveryBranches: string[];
  transportModes: string[];

  creditDays: string;
  remarks: string;
};

const detailSchema = Yup.object({
  customerName: Yup.string().required("Enter Customer Name"),
  panNumber: Yup.string().required("Enter PAN"),
  gstin: Yup.string().required("Enter GSTIN"),
  bookingBranch: Yup.string().required("Select Booking Branch"),
  responsibleBranches: Yup.array().of(Yup.string()).min(1, "Select at least 1 Responsible Branch"),
  deliveryBranches: Yup.array().of(Yup.string()).min(1, "Select at least 1 Delivery Branch"),
  transportModes: Yup.array().of(Yup.string()).min(1, "Select at least 1 Mode"),
});

export default function CsCodeITPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<RequestItem[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [modes, setModes] = useState<Option[]>([]);
  const [selected, setSelected] = useState<RequestDetail | null>(null);

  useEffect(() => {
    loadList();
    loadBranches();
    loadModes();
  }, []);

  const loadList = async () => {
    setLoading(true);
    try {
      const res = await api.get("CustomerCodeIT/pending-requests");
      setRows(res.data?.data || []);
    } catch (e: any) {
      alert("Error loading requests: " + e.message);
    } finally {
      setLoading(false);
    }
  };

  const loadBranches = async () => {
    try {
      const res = await api.get("CustomerCodeIT/branches");
      const mapped: Option[] =
        res.data?.data?.map((b: any) => ({ label: b.text ?? b.name ?? b.branchName, value: b.val ?? b.code ?? b.branchCode })) || [];
      setBranches(mapped);
    } catch (e: any) {
      alert("Error loading branches: " + e.message);
    }
  };

  const loadModes = async () => {
    try {
      const res = await api.get("CsCodeIT/modes");
      const mapped: Option[] =
        res.data?.data?.map((m: any) => ({ label: m.text ?? m.name, value: m.val ?? m.code })) || [];
      setModes(mapped);
    } catch (e: any) {
      alert("Error loading modes: " + e.message);
    }
  };

  const openDetail = async (requestNo: string) => {
    setLoading(true);
    try {
      const res = await api.get("CsCodeIT/details", { params: { requestNo } });
      const d = res.data?.data;
      const detail: RequestDetail = {
        requestNo: d.requestNo,
        requestDate: d.requestDate,
        requestBranch: d.requestBranch,
        customerName: d.customerName || "",
        address: d.address || "",
        city: d.city || "",
        state: d.state || "",
        pin: d.pin || "",
        contactPerson: d.contactPerson || "",
        phone: d.phone || "",
        email: d.email || "",
        panNumber: d.panNumber || "",
        gstin: d.gstin || "",
        customerType: d.customerType || "",
        bookingBranch: d.bookingBranch || "",
        responsibleBranches: d.responsibleBranches || [],
        deliveryBranches: d.deliveryBranches || [],
        transportModes: d.transportModes || [],
        creditDays: d.creditDays || "",
        remarks: d.remarks || "",
      };
      setSelected(detail);
    } catch (e: any) {
      alert("Error loading details: " + e.message);
    } finally {
      setLoading(false);
    }
  };

  const approve = async (values: RequestDetail) => {
    setLoading(true);
    try {
      await api.post("CsCodeIT/approve", values);
      alert("Customer approved successfully");
      setSelected(null);
      loadList();
    } catch (e: any) {
      alert("Approval failed: " + e.message);
    } finally {
      setLoading(false);
    }
  };

  const reject = async (requestNo: string) => {
    if (!window.confirm("Reject this request?")) return;
    setLoading(true);
    try {
      await api.post("CsCodeIT/reject", { requestNo });
      alert("Request rejected");
      setSelected(null);
      loadList();
    } catch (e: any) {
      alert("Rejection failed: " + e.message);
    } finally {
      setLoading(false);
    }
  };

  const exportList = async () => {
    setLoading(true);
    try {
      const res = await api.get("CsCodeIT/export", { responseType: "blob" });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const a = document.createElement("a");
      a.href = url;
      a.setAttribute("download", "CustomerCodeITRequests.xlsx");
      document.body.appendChild(a);
      a.click();
      a.remove();
    } catch (e: any) {
      alert("Export failed: " + e.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Customer Code IT Approval">
      {loading && <Loader />}
      <div className="p-6">
        {!selected && (
          <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>Pending Requests</FieldLabel>
              <Datatabel
                Rowdata={(rows || []).map((r) => ({
                  ...r,
                  action: (
                    <CustomButton sizes="small" type="button" onClick={() => openDetail(r.requestNo)}>
                      View
                    </CustomButton>
                  ),
                }))}
              />
            </Grid>
            <Grid size={{ xs: 12, sm: 6, md: 2 }}>
              <div className={styles.Btndiv}>
                <FieldLabel> </FieldLabel>
                <CustomButton type="button" sizes="medium" onClick={exportList}>
                  Export
                </CustomButton>
              </div>
            </Grid>
          </Grid>
        )}

        {selected && (
          <div style={{ marginTop: 24 }}>
            <Formik<RequestDetail>
              enableReinitialize
              initialValues={selected}
              validationSchema={detailSchema}
              onSubmit={(vals) => approve(vals)}
            >
              {({ values, setFieldValue, handleSubmit }) => (
                <Form onSubmit={handleSubmit} className={styles.form}>
                  <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Request No</FieldLabel>
                        <CustomInput name="requestNo" sizes="medium" disabled />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Request Date</FieldLabel>
                        <CustomDatePicker name="requestDate" sizes="medium" disabled />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Request Branch</FieldLabel>
                        <CustomInput name="requestBranch" sizes="medium" disabled />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Customer Name</FieldLabel>
                        <CustomInput name="customerName" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Address</FieldLabel>
                        <CustomInput name="address" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>City</FieldLabel>
                        <CustomInput name="city" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>State</FieldLabel>
                        <CustomInput name="state" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>PIN</FieldLabel>
                        <CustomInput name="pin" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>PAN</FieldLabel>
                        <CustomInput name="panNumber" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>GSTIN</FieldLabel>
                        <CustomInput name="gstin" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Customer Type</FieldLabel>
                        <CustomSelect
                          name="customerType"
                          options={[
                            { label: "Regular", value: "R" },
                            { label: "Contract", value: "C" },
                          ]}
                          sizes="medium"
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Contact Person</FieldLabel>
                        <CustomInput name="contactPerson" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Phone</FieldLabel>
                        <CustomInput name="phone" sizes="medium" />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Email</FieldLabel>
                        <CustomInput name="email" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Booking Branch</FieldLabel>
                        <CustomSelect name="bookingBranch" options={branches} sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Responsible Branches</FieldLabel>
                        <CustomMultiSelect
                          name="responsibleBranches"
                          options={branches}
                          value={values.responsibleBranches}
                          onChange={(val: any) => setFieldValue("responsibleBranches", val)}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Delivery Branches</FieldLabel>
                        <CustomMultiSelect
                          name="deliveryBranches"
                          options={branches}
                          value={values.deliveryBranches}
                          onChange={(val: any) => setFieldValue("deliveryBranches", val)}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Transport Modes</FieldLabel>
                        <CustomMultiSelect
                          name="transportModes"
                          options={modes}
                          value={values.transportModes}
                          onChange={(val: any) => setFieldValue("transportModes", val)}
                        />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Credit Days</FieldLabel>
                        <CustomInput name="creditDays" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12 }}>
                      <div className={styles.input_div}>
                        <FieldLabel>Remarks</FieldLabel>
                        <CustomInput name="remarks" sizes="medium" />
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.Btndiv}>
                        <FieldLabel> </FieldLabel>
                        <CustomButton type="submit" sizes="medium">
                          Approve
                        </CustomButton>
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.Btndiv}>
                        <FieldLabel> </FieldLabel>
                        <CustomButton type="button" sizes="medium" onClick={() => reject(values.requestNo)}>
                          Reject
                        </CustomButton>
                      </div>
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.Btndiv}>
                        <FieldLabel> </FieldLabel>
                        <CustomButton type="button" sizes="medium" onClick={() => setSelected(null)}>
                          Back
                        </CustomButton>
                      </div>
                    </Grid>
                  </Grid>
                </Form>
              )}
            </Formik>
          </div>
        )}
      </div>
    </MainLayout>
  );
}
