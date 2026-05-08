"use client";
import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import {Grid} from "@mui/material";

import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomFileUpload from "@/components/Uiparts/CustomFileUploader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import styles from "./style.module.css";

type Option = { label: string; value: string };

interface FormValues {
  branch: string;
  branchId: string;
  zone: string;
  zoneId: string;
  requestDate: string;
  raisedBy: string;
  requirementId: string;
  quantity: string;
  tatDays: string;
  reason: string;
  lastServiceDate: string;
  quotation1Value: string;
  quotation2Value: string;
  quotation3Value: string;
  remarks: string;
  quotation1File?: File | null;
  quotation2File?: File | null;
  quotation3File?: File | null;
}

const schema = Yup.object({
  requirementId: Yup.string().required("Requirement is required"),
  quantity: Yup.number().typeError("Enter a number").required("Quantity is required").positive("Must be > 0"),
  tatDays: Yup.number().typeError("Enter a number").required("TAT is required").min(1, "Min 1 day"),
  reason: Yup.string().required("Reason is required"),
  quotation1Value: Yup.number().typeError("Enter a number").required("Quotation 1 value required").min(1, "Min 1"),
  quotation1File: Yup.mixed().required("Quotation 1 file is required"),
});

export default function AdminBranchRequirementPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [requirements, setRequirements] = useState<Option[]>([]);
  const [branch, setBranch] = useState<{ id: string; name: string }>({ id: "", name: "" });
  const [zone, setZone] = useState<{ id: string; name: string }>({ id: "", name: "" });
  const [userName, setUserName] = useState<string>("");

  const todayISO = new Date().toISOString().slice(0, 10);

  useEffect(() => {
    (async () => {
      setLoading(true);
      const res = await fetch("/api/admin-branch-req/init");
      const data = await res.json();
      setBranch({ id: data.branch?.id || "", name: data.branch?.name || "" });
      setZone({ id: data.zone?.id || "", name: data.zone?.name || "" });
      setUserName(data.userName || "");
      setRequirements([{ label: "Select", value: "" }, ...(data.requirements || [])]);
      setRows(data.grid || []);
      setLoading(false);
    })();
  }, []);

  const submitForm = async (values: FormValues, resetForm: () => void) => {
    setLoading(true);
    const fd = new FormData();
    fd.append("branchId", values.branchId);
    fd.append("zoneId", values.zoneId);
    fd.append("requestDate", values.requestDate);
    fd.append("raisedBy", values.raisedBy);
    fd.append("requirementId", values.requirementId);
    fd.append("quantity", values.quantity);
    fd.append("tatDays", values.tatDays);
    fd.append("reason", values.reason);
    fd.append("lastServiceDate", values.lastServiceDate || "");
    fd.append("quotation1Value", values.quotation1Value || "");
    fd.append("quotation2Value", values.quotation2Value || "");
    fd.append("quotation3Value", values.quotation3Value || "");
    fd.append("remarks", values.remarks || "");
    if (values.quotation1File) fd.append("quotation1File", values.quotation1File);
    if (values.quotation2File) fd.append("quotation2File", values.quotation2File);
    if (values.quotation3File) fd.append("quotation3File", values.quotation3File);

    const res = await fetch("/api/admin-branch-req/save", { method: "POST", body: fd });
    const data = await res.json();
    if (data.ok) {
      const init = await fetch("/api/admin-branch-req/init").then((r) => r.json());
      setRows(init.grid || []);
      resetForm();
    }
    setLoading(false);
  };

  return (
    <MainLayout heading="Branch Requirement Request">
      {/* {loading && <Loader />} */}
      <div className="p-6">
        <Formik<FormValues>
          initialValues={{
            branch: branch.name,
            branchId: branch.id,
            zone: zone.name,
            zoneId: zone.id,
            requestDate: todayISO,
            raisedBy: userName,
            requirementId: "",
            quantity: "",
            tatDays: "",
            reason: "",
            lastServiceDate: "",
            quotation1Value: "",
            quotation2Value: "",
            quotation3Value: "",
            remarks: "",
            quotation1File: null,
            quotation2File: null,
            quotation3File: null,
          }}
          enableReinitialize
          validationSchema={schema}
          onSubmit={(v, { resetForm }) => submitForm(v, resetForm)}
        >
          {({ handleSubmit, resetForm }) => (

            <Form 
        className={styles.form}
            
            onSubmit={handleSubmit}>
              <Grid className={styles.Main_grid} container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomInput name="branch" disabled sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Zone</FieldLabel>
                    <CustomInput name="zone" disabled sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Request Date</FieldLabel>
                    <CustomDatePicker name="requestDate" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Raised By</FieldLabel>
                    <CustomInput name="raisedBy" disabled sizes="medium" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Requirement</FieldLabel>
                    <CustomSelect name="requirementId" sizes="medium" options={requirements} />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quantity</FieldLabel>
                    <CustomInput name="quantity" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>TAT (Days)</FieldLabel>
                    <CustomInput name="tatDays" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 12, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Reason</FieldLabel>
                    <CustomInput name="reason" sizes="medium" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 1.9 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Last Service/Purchase Date</FieldLabel>
                    <CustomDatePicker name="lastServiceDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12 }} >
                    <div className="p-6">
                  <FieldLabel>Quotations</FieldLabel>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 5.8 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 1 Value</FieldLabel>
                    <CustomInput name="quotation1Value" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 5.8 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 1 File</FieldLabel>
                    <CustomFileUpload sizes="medium" name="quotation1File" accept="image/*,application/pdf" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 5.8}} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 2 Value</FieldLabel>
                    <CustomInput name="quotation2Value" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 5.8}} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 2 File</FieldLabel>
                    <CustomFileUpload sizes="medium" name="quotation2File" accept="image/*,application/pdf" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 5.8}} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 3 Value</FieldLabel>
                    <CustomInput name="quotation3Value" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 5.8}} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 3 File</FieldLabel>
                    <CustomFileUpload sizes="medium" name="quotation3File" accept="image/*,application/pdf" />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 12, md: 5.8 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Remarks</FieldLabel>
                    <CustomInput name="remarks" sizes="medium" />
                  </div>
                </Grid>


              </Grid>
               <Grid
               className={styles.Main_grid} 
               container spacing={1} columns={12} style={{ marginTop: "32px" }}>
                <Grid size={{ xs: 12, sm: 12, md: 10.7 }} />

                <Grid size={{ xs: 12, sm: 12, md: 1 }} >
                  <div className={styles.Btndiv1}>
                    <CustomButton type="submit" sizes="medium">Save</CustomButton>
                  </div>
                </Grid>
                </Grid>
            </Form>
          )}
        </Formik>

        <Grid container style={{ marginTop: 16 }}>
          <Grid size={{ xs: 12 }} className={styles.Sub_grid}>
            <div className={styles.input_div}>
              <FieldLabel>Branch Requirements</FieldLabel>
              <Datatabel Rowdata={rows} />
            </div>
          </Grid>
        </Grid>
      </div>
    </MainLayout>
  );
}
