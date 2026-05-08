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
  docketNo: Yup.string().required("Enter Docket No"),
});

export default function InvUpdateOprPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [locked, setLocked] = useState(false);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("InvUpdateOpr/search", {
        params: { docketNo: values.docketNo },
      });
      setRows(res.data?.data || []);
      setLocked(true);
    } catch (err: any) {
      alert("Search Error: " + err.message);
      setRows([]);
      setLocked(false);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    try {
      await api.post("InvUpdateOpr/update", {
        docketNo: values.docketNo,
        items: rows,
      });
      alert("Docket Updated Successfully ✅");
      setRows([]);
      setLocked(false);
    } catch (err: any) {
      alert("Update Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Invoice Update Operation">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "" }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Docket No</FieldLabel>
                  <CustomInput
                    name="docketNo"
                    sizes="medium"
                    disabled={locked}
                  />
                </Grid>

                {!locked && (
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 6, md: 2 }}
                  >
                    <div className={styles.Btndiv}>
                      <FieldLabel>{""}</FieldLabel>
                      <CustomButton type="submit" sizes="medium">
                        Search
                      </CustomButton>
                    </div>
                  </Grid>
                )}

                {locked && (
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 6, md: 2 }}
                  >
                    <div className={styles.Btndiv}>
                      <FieldLabel>{""}</FieldLabel>
                      <CustomButton
                        type="button"
                        sizes="medium"
                        // onClick={() => handleSubmit(values)}
                      >
                        Update
                      </CustomButton>
                    </div>
                  </Grid>
                )}
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Invoice Details</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
