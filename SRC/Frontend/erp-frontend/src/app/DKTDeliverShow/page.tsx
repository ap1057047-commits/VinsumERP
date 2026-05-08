"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  docketNo: Yup.string()
    .required("Enter DWB No")
    .matches(/^[A-Za-z0-9-]+$/, "Invalid DWB No format"),
  deliveryBranch: Yup.string().required("Select Branch"),
});

export default function DKTDeliverShowPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("DKTDeliverShow/branches");
        const mapped = res.data.map((b: any) => ({
          label: b.branchName,
          value: b.branchCode,
        }));
        setBranches(mapped || []);
      } catch (err: any) {
        console.error("Branch load error:", err.message);
      }
    })();
  }, []);

  const handleSubmit = async (
    values: any,
    { resetForm }: { resetForm: () => void }
  ) => {
    setLoading(true);
    try {
      const res = await api.post("DKTDeliverShow/mark-delivered", values);
      alert("Updated Successfully! ✅");
      resetForm();
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Docket Delivery Show">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ docketNo: "", deliveryBranch: "" }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>DWB No</FieldLabel>
                    <CustomInput name="docketNo" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Delivery Branch</FieldLabel>
                    <CustomSelect
                      name="deliveryBranch"
                      options={branches}
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "} </FieldLabel>

                    <CustomButton type="submit" sizes="medium">
                      Submit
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
