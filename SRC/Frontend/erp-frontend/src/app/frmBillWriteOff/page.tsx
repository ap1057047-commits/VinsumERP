"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
groupInvoiceNo: Yup.string()
  .transform((v) => (v == null ? "" : String(v).trim()))
  .required("Invoice number is required")
  .min(3, "Invoice number must be at least 3 characters")
  .max(25, "Invoice number cannot exceed 25 characters")
  .matches(/^[A-Za-z0-9\/-]+$/, "Only letters, numbers, /, and - are allowed"),
  
  remark: Yup.string()
    .transform((v) => (v == null ? "" : String(v).trim()))
    .required("Remark required")
    .matches(/^[A-Za-z0-9\s.,-]{3,100}$/, "Remark must be 3–100 valid characters"),
  noteType: Yup.string().required("Note Type required"),
  reason: Yup.string().required("Reason required"),
});

export default function BillWriteOffPage() {
  const [noteTypes, setNoteTypes] = useState<{ label: string; value: string }[]>([]);
  const [reasons, setReasons] = useState<{ label: string; value: string }[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const res1 = await api.get("BillWriteOff/note-types");
        if (res1.data?.success) {
          const mapped = res1.data.data.map((n: string) => ({ label: n, value: n }));
          setNoteTypes(mapped);
        }
        const res2 = await api.get("BillWriteOff/reasons");
        if (res2.data?.success) {
          const mapped = res2.data.data.map((r: string) => ({ label: r, value: r }));
          setReasons(mapped);
        }
      } catch (err: any) {
        console.error(err.message);
      }
    })();
  }, []);

  const handleWriteOff = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.post("/BillWriteOff/create-credit-note", values, {
        headers: { "Content-Type": "application/json" },
      });
      alert(res.data.message || "Write-Off successful");
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Bill Write-Off">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            groupInvoiceNo: "",
            remark: "",
            noteType: "",
            reason: "",
          }}
          validationSchema={schema}
          onSubmit={handleWriteOff}
        >
          {({ setFieldValue, handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Group Invoice No</FieldLabel>
                    <CustomInput
                      name="groupInvoiceNo"
                      sizes="medium"
                      placeholder="Enter Invoice No"
                      onChange={(e: any) => setFieldValue("groupInvoiceNo", e.target.value)}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Remark</FieldLabel>
                    <CustomInput
                      name="remark"
                      sizes="medium"
                      placeholder="Enter Remark"
                      onChange={(e: any) => setFieldValue("remark", e.target.value)}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Note Type</FieldLabel>
                    <CustomSelect
                      name="noteType"
                      sizes="medium"
                      options={noteTypes}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Reason</FieldLabel>
                    <CustomSelect
                      name="reason"
                      sizes="medium"
                      options={reasons}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Write-Off
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
