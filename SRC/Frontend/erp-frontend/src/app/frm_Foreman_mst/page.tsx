"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  foremanId: Yup.string().required("Select or Add Foreman"),
  foremanName: Yup.string().required("Enter Foreman Name"),
  fatherName: Yup.string().required("Enter Father Name"),
  dob: Yup.string().nullable(),
  mobile: Yup.string().nullable(),
  panNo: Yup.string().required("Enter PAN No"),
  cardLast4: Yup.string().required("Enter Card Last 4 Digits"),
  acNo: Yup.string().required("Enter Account No"),
  ifsc: Yup.string().required("Enter IFSC"),
  bankName: Yup.string().required("Enter Bank Name"),
  active: Yup.string().required("Select Active Status"),
});

export default function ForemanMasterPage() {
  const [loading, setLoading] = useState(false);
  const [foremanList, setForemanList] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("ForemanMaster/list");
        const mapped = res.data?.map((f: any) => ({
          label: `${f.id} - ${f.foremanName}`,
          value: f.id,
        }));
        setForemanList([{ label: "[Add New]", value: "404" }, ...(mapped || [])]);
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handleShow = async () => {
    setLoading(true);
    try {
      const res = await api.get("ForemanMaster/show");
      setRows(res.data || []);
    } catch (err: any) {
      alert("Error loading foremen: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async (values: any, { resetForm }: any) => {
    setLoading(true);
    try {
      if (values.foremanId === "404") {
        await api.post("ForemanMaster/create", values);
        alert("Foreman created successfully ✅");
      } else {
        await api.put(`ForemanMaster/update/${values.foremanId}`, values);
        alert("Foreman updated successfully ✅");
      }
      resetForm();
      handleShow();
    } catch (err: any) {
      alert("Save error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Foreman Master">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            foremanId: "",
            foremanName: "",
            fatherName: "",
            dob: "",
            mobile: "",
            panNo: "",
            cardLast4: "",
            acNo: "",
            ifsc: "",
            bankName: "",
            active: "",
          }}
          validationSchema={schema}
          onSubmit={handleSave}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Foreman</FieldLabel>
                  <CustomSelect name="foremanId" options={foremanList} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Foreman Name</FieldLabel>
                  <CustomInput name="foremanName" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Father Name</FieldLabel>
                  <CustomInput name="fatherName" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>PAN No</FieldLabel>
                  <CustomInput name="panNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Card Last 4 Digits</FieldLabel>
                  <CustomInput name="cardLast4" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Account No</FieldLabel>
                  <CustomInput name="acNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>IFSC</FieldLabel>
                  <CustomInput name="ifsc" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Bank Name</FieldLabel>
                  <CustomInput name="bankName" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Active</FieldLabel>
                  <CustomSelect
                    name="active"
                    sizes="medium"
                    options={[
                      { label: "YES", value: "Y" },
                      { label: "NO", value: "N" },
                    ]}
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={handleShow}>
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Foreman List</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
