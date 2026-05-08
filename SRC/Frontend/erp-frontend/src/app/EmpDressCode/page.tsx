"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type DressRow = {
  Branch: string;
  ShirtSize: string;
  ShirtType: string;
  Empid: string;
  EmpName: string;
};

const schema = Yup.object({
  shirtSize: Yup.string().required("Select Size"),
  shirtType: Yup.string().required("Select Type"),
});

export default function EmpDressCodePage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<DressRow[]>([]);

  const fetchData = async () => {
    setLoading(true);
    try {
      const res = await api.get("EmpDressCode/employee-dress-data", {
        params: { branch: "BR001" },
      });
      setRows(res.data.data || []);
    } catch (err: any) {
      console.error("Fetch error:", err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleSave = async (values: any, { resetForm }: any) => {
    setLoading(true);
    try {
      await api.post("EmpDressCode/save", {
        empId: "EMP123", // TODO: from session
        shirtSize: values.shirtSize,
        shirtType: values.shirtType,
      });
      alert("Saved Successfully ✅");
      resetForm();
      fetchData();
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Employee Dress Code">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ shirtSize: "", shirtType: "" }}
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
                      <div className={styles.input_div}>

                  <FieldLabel>Shirt Size</FieldLabel>
                  <CustomSelect
                    name="shirtSize"
                    options={[
                      { label: "S", value: "S" },
                      { label: "M", value: "M" },
                      { label: "L", value: "L" },
                      { label: "XL", value: "XL" },
                      { label: "XXL", value: "XXL" },
                    ]}
                    sizes="medium"
                  />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                      <div className={styles.input_div}>

                  <FieldLabel>Shirt Type</FieldLabel>
                  <CustomSelect
                    name="shirtType"
                    options={[
                      { label: "Formal", value: "Formal" },
                      { label: "Casual", value: "Casual" },
                    ]}
                    sizes="medium"
                  />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                  <FieldLabel>{" "}</FieldLabel>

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
          <Grid className={styles.Main_grid} container style={{ marginTop: 16 }}>
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Employee Dress Records</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
