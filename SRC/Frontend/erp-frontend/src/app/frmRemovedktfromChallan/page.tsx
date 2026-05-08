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

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  challanNo: Yup.string().required("Challan No is required"),
});

export default function RemoveDktFromChallanPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("RemovedktfromChallan/search", {
        params: { challanNo: values.challanNo },
      });
      setRows(res.data?.rows || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (values: any) => {
    setLoading(true);
    try {
      await api.post("RemovedktfromChallan/delete", {
        challanNo: values.challanNo,
        selectedDockets: rows.filter((r) => r.isChecked).map((r) => r.dwbno),
      });
      alert("Delete Successfully ✅");
      setRows([]);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Remove Docket From Challan">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ challanNo: "" }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid container className={styles.Main_grid} rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <FieldLabel>Challan No</FieldLabel>
                  <CustomInput name="challanNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                {rows.length > 0 && (
                  <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                    <div className={styles.Btndiv}>
                      <FieldLabel>{""}</FieldLabel>
                      <CustomButton
                        type="button"
                        sizes="medium"
                        onClick={() => handleDelete(values)}
                      >
                        Delete
                      </CustomButton>
                    </div>
                  </Grid>
                )}
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <div style={{ marginTop: 20 }}>
            <FieldLabel>Dockets in Challan</FieldLabel>
            <Datatabel
              Rowdata={rows}
            //   selectable
            //   onRowSelect={(updatedRows: any[]) => setRows(updatedRows)}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
