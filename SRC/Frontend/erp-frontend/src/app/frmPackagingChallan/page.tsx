"use client";
import React, { useState } from "react";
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

type Option = { label: string; value: string };

const schema = Yup.object({
  docketNo: Yup.string()
    .required("Please enter Docket Number")
    .matches(/^[0-9]+$/, "Only numbers allowed"),
  challanType: Yup.string().required("Please select Challan Type"),
});

export default function PackagingChallanPage() {
  const [loading, setLoading] = useState(false);
  const [challanTypes] = useState<Option[]>([
    { label: "With Value", value: "WITHVAL" },
    { label: "Without Value", value: "WITHOUTVAL" },
  ]);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("PackagingChallan/show", { params: values });
      console.log("Challan Data:", res.data);
      alert("Challan details fetched successfully ✅");
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Packaging Challan">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "", challanType: "" }}
          validationSchema={schema}
          onSubmit={handleShow}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <FieldLabel>Docket Number</FieldLabel>
                  <CustomInput
                    name="docketNo"
                    sizes="medium"
                    placeholder="Enter Docket No"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <FieldLabel>Challan Type</FieldLabel>
                  <CustomSelect
                    name="challanType"
                    options={challanTypes}
                    sizes="medium"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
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
