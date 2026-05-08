"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import DashboardLayout from "@/components/DashboardLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  billNo: Yup.string().required("Enter Bill Number"),
  materialCode: Yup.string().required("Select Material"),
});

export default function DocketMaterialPage() {
  const [loading, setLoading] = useState(false);
  const [materials, setMaterials] = useState<Option[]>([]);
  const [billLocked, setBillLocked] = useState(false);
  const [message, setMessage] = useState<string>("");

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("/DocketMaterial/materials");
        const mapped: Option[] =
          res.data?.map((m: any) => ({
            label: m.description || m.code,
            value: m.code,
        }));
        setMaterials(mapped || []);
      } catch (err: any) {
        console.error("Material load error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any, { setFieldValue }: any) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get(`/DocketMaterial/bill/${values.billNo}`);
      if (res.data) {
        setFieldValue("materialCode", res.data.currentMaterial);
        setBillLocked(true);
        setMessage(`Loaded current material for bill ${values.billNo}.`);
      }
    } catch (err: any) {
      setMessage(err.response?.data?.message || err.message || "Failed to fetch bill details.");
      setBillLocked(false);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (values: any, { resetForm }: any) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.put("/DocketMaterial/update-material", values);
      setMessage(res.data?.message || "Material updated successfully.");
      resetForm();
      setBillLocked(false);
    } catch (err: any) {
      setMessage(err.response?.data?.message || err.message || "Update failed.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      {loading && <Loader />}
      <div className="p-6">
        <div className={styles.sectionCard}>
          <div className={styles.sectionHeader}>
            <h2>Docket Material Update</h2>
            <p>Search bill and update material</p>
          </div>
          {message && (
            <div
              className={`${styles.messageBanner} ${
                message.toLowerCase().includes("fail") || message.toLowerCase().includes("error")
                  ? styles.error
                  : styles.success
              }`}
            >
              {message}
            </div>
          )}
        <Formik
          initialValues={{ billNo: "", materialCode: "" }}
          validationSchema={schema}
          onSubmit={billLocked ? handleUpdate : handleSearch}
        >
          {({ handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>
                  <FieldLabel>Docket No.</FieldLabel>
                  <CustomInput
                    name="billNo"
                    type="text"
                    disabled={billLocked}
                  />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>

                  <FieldLabel>Material</FieldLabel>
                  <CustomSelect
                    name="materialCode"
                    options={materials}
                  />
                  </div>

                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.actionsRow}>
                  <CustomButton type="submit" size="small">
                    {billLocked ? "Update" : "Select"}
                  </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
      </div>
      </div>
    </DashboardLayout>
  );
}
