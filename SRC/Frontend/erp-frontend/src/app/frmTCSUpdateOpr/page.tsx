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

const schema = Yup.object({
  tcsNo: Yup.string().required("Enter TCS No"),
  vehicleType: Yup.string().required("Select Vehicle Type"),
  vehicleNo: Yup.string().required("Select Vehicle No"),
  driverName: Yup.string().required("Enter Driver Name"),
  ownerName: Yup.string().required("Enter Owner Name"),
  ownerNo: Yup.string().required("Enter Owner No"),
  weight: Yup.string().required("Enter Weight"),
  toBranch: Yup.string().required("Select Branch"),
});

export default function TCSUpdateOprPage() {
  const [loading, setLoading] = useState(false);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("TCSUpdateOpr/show", { params: values });
      console.log("Show Result:", res.data);
      alert("TCS details loaded ✅");
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (values: any) => {
    setLoading(true);
    try {
      await api.put("TCSUpdateOpr/update", values);
      alert(`TCS No ${values.tcsNo} updated successfully ✅`);
    } catch (err: any) {
      alert("Update error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (values: any) => {
    setLoading(true);
    try {
      await api.delete(`TCSUpdateOpr/delete/${values.tcsNo}`);
      alert(`TCS No ${values.tcsNo} deleted successfully ❌`);
    } catch (err: any) {
      alert("Delete error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="TCS Update Operation">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            tcsNo: "",
            vehicleType: "",
            vehicleNo: "",
            driverName: "",
            ownerName: "",
            ownerNo: "",
            weight: "",
            toBranch: "",
          }}
          validationSchema={schema}
          onSubmit={handleShow}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid container rowSpacing={2} className={styles.Main_grid} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>TCS No</FieldLabel>
                  <CustomInput name="tcsNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Vehicle Type</FieldLabel>
                  <CustomSelect
                    name="vehicleType"
                    options={[
                      { label: "MO", value: "MO" },
                      { label: "VO", value: "VO" },
                    ]}
                    sizes="medium"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Vehicle No</FieldLabel>
                  <CustomInput name="vehicleNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Driver Name</FieldLabel>
                  <CustomInput name="driverName" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Owner Name</FieldLabel>
                  <CustomInput name="ownerName" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Owner No</FieldLabel>
                  <CustomInput name="ownerNo" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Weight</FieldLabel>
                  <CustomInput name="weight" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Branch</FieldLabel>
                  <CustomInput name="toBranch" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleUpdate(values)}
                    >
                      Update
                    </CustomButton>
                  </div>
                </Grid>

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

              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
