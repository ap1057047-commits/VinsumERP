"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  billNo: Yup.string().required("Bill No is required"),
});

export default function PodDownloadByBillPage() {
  const [loading, setLoading] = useState(false);

  const handleDownload = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("PODDownloadByBill/download", {
        params: { billNo: values.billNo },
        responseType: "blob",
      });

      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "POD_Files.zip");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Download error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="POD Download By Bill">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ billNo: "" }}
          validationSchema={schema}
          onSubmit={handleDownload}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 4 }}
                >
                  <FieldLabel>Bill No</FieldLabel>
                  <CustomInput
                    name="billNo"
                    sizes="medium"
                    placeholder="Enter Bill No (comma separated)"
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Download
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
