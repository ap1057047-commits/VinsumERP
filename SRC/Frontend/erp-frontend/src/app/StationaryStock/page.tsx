"use client";

import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import { useState } from "react";

export default function StationaryStock() {
  const [loading, setLoading] = useState(false);

  const initialValues = {
    fromSeries: "",
    toSeries: "",
    type: "",
  };

  const validationSchema = Yup.object({
    fromSeries: Yup.string().length(8, "Must be 8 digits").required("Required"),
    toSeries: Yup.string().length(8, "Must be 8 digits").required("Required"),
    type: Yup.string().required("Required"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/stationary-stock", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        ...values,
        branchType: "CRPRT", // TODO: Replace with session
        branch: "HQ", // TODO: Replace with session branch
        userCode: "USER123", // TODO: Replace with logged user
      }),
    });
    const data = await res.json();
    setLoading(false);
    if (data.success) {
      alert(data.message);
    } else {
      alert(data.error || "Error");
    }
  };

  return (
    <MainLayout heading="Stationary Stock">
      <div className="p-6">
        {loading && <Loader />}

        <Formik initialValues={initialValues} validationSchema={validationSchema} onSubmit={handleSubmit}>
          {() => (
            <Form>
              <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Series :</FieldLabel>
                    <CustomInput name="fromSeries" placeholder="Enter From Series" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Series :</FieldLabel>
                    <CustomInput name="toSeries" placeholder="Enter To Series" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Stationary Type :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="type"
                      options={[
                        { value: "", label: "[Select]" },
                        { value: "G", label: "GTA" },
                        { value: "N", label: "Non-GTA" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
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
