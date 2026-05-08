"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  fromBranch: Yup.string().required("Please select From Branch"),
  toBranch: Yup.string().required("Please select To Branch"),
  vehicleNo: Yup.string().required("Please select Vehicle No"),
  fleetNo: Yup.string().required("Please select Fleet No"),
  date: Yup.string().required("Please select Date"),
});

export default function DummyFleetPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [vehicles, setVehicles] = useState<Option[]>([]);
  const [fleets, setFleets] = useState<Option[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const resBranches = await api.get("DummyFleet/branches");
        setBranches(
          resBranches.data?.data?.map((b: any) => ({
            label: b.branch,
            value: b.branchCode,
          })) || []
        );

        const resVehicles = await api.get("DummyFleet/vehicles");
        setVehicles(
          resVehicles.data?.data?.map((v: any) => ({
            label: v,
            value: v,
          })) || []
        );
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handleFleetFetch = async (vehicleNo: string) => {
    try {
    const res = await api.get(`DummyFleet/fleet-numbers`, {
  params: { vehicleNo },
});
      setFleets(
        res.data?.data.map((f: any) => ({
          label: f,
          value: f,
        })) || []
      );
    } catch (err: any) {
      console.error("Fleet fetch error:", err.message);
    }
  };

  const handleSave = async (values: any) => {
    setLoading(true);
    try {
      await api.post("DummyFleet/create", values);
      alert("Dummy Fleet Created Successfully ✅");
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Dummy Fleet">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromBranch: "",
            toBranch: "",
            vehicleNo: "",
            fleetNo: "",
            date: "",
          }}
          validationSchema={schema}
          
            onSubmit={async (values, { resetForm }) => {
            await handleSave(values);
            resetForm();
          }}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>From Branch</FieldLabel>
                  <CustomSelect
                    name="fromBranch"
                    options={branches}
                    sizes="medium"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Branch</FieldLabel>
                  <CustomSelect
                    name="toBranch"
                    options={branches}
                    sizes="medium"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Vehicle No</FieldLabel>
                  <CustomSelect
                    name="vehicleNo"
                    options={vehicles}
                    sizes="medium"
                    onChange={(e: any) => {
                      setFieldValue("vehicleNo", e.target.value);
                      handleFleetFetch(e.target.value);
                    }}
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Fleet No</FieldLabel>
                  <CustomSelect
                    name="fleetNo"
                    options={fleets}
                    sizes="medium"
                  />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Date</FieldLabel>
                  <CustomDatePicker name="date" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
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
      </div>
    </MainLayout>
  );
}
