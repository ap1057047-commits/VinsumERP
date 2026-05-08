"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

const schema = Yup.object({
  macAddress: Yup.string().required("MAC Address is required"),
  description: Yup.string().required("Description is required"),
  status: Yup.string().required("Status is required"),
});

export default function MacAddressPage() {
  const [loading, setLoading] = useState(false);
  const [macAddresses, setMacAddresses] = useState<string[]>([]);

  const handleSearch = async (macAddress: string) => {
    setLoading(true);
    const res = await fetch(`/api/mac-address?macAddress=${macAddress}`, {
      method: "GET",
    });
    const data = await res.json();
    if (data) {
      setMacAddresses(data);
    }
    setLoading(false);
  };

  const handleSave = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/mac-address", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    if (res.ok) {
      alert("Successfully saved!");
    } else {
      alert("Error saving data.");
    }
    setLoading(false);
  };

  const handleUpdate = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/mac-address?mode=update", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    if (res.ok) {
      alert("Successfully updated!");
    } else {
      alert("Error updating data.");
    }
    setLoading(false);
  };

  return (
    <MainLayout heading="MAC Address Management">
      {loading && <Loader />}

      <Formik
        initialValues={{
          macAddress: "",
          description: "",
          status: "Y",
        }}
        validationSchema={schema}
        onSubmit={async (values) => {
          if (macAddresses.length === 0) {
            await handleSave(values);
          } else {
            await handleUpdate(values);
          }
        }}
      >
        {({ handleSubmit, values, setFieldValue }) => (
          <Form onSubmit={handleSubmit}>
            <Grid
              className={styles.Main_grid}
              container
              rowSpacing={2}
              columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            >
              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>MAC Address</FieldLabel>
                  <CustomInput
                    name="macAddress"
                    sizes="medium"
                    onBlur={() => handleSearch(values.macAddress)}
                  />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Description</FieldLabel>
                  <CustomInput name="description" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Status</FieldLabel>
                  <CustomSelect
                    name="status"
                    sizes="medium"
                    options={[
                      { label: "Active", value: "Y" },
                      { label: "Inactive", value: "N" },
                    ]}
                  />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2.5 }}>
                <div className={styles.Btndiv}>
                <CustomButton type="submit" sizes="medium">
                  {macAddresses.length === 0 ? "Save" : "Update"}
                </CustomButton>
                </div>

              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      {macAddresses.length > 0 && (
        <div>
          <h4>Found MAC Address</h4>
          <p>{macAddresses[0]}</p>
        </div>
      )}
    </MainLayout>
  );
}
