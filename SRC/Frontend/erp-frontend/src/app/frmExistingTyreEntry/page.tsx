"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import { TextField } from "@mui/material";

import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import Banner from "@/components/Uiparts/Banner";
import api from "@/lib/api";
import styles from "./style.module.css";

type TyreRow = {
  tyrePosition: string;
  tyrePositionCode: string;
  tyreSerialNumber: string;
};

const schema = Yup.object({
  vehicleNo: Yup.string().required("Please select Vehicle No"),
  vehicleDate: Yup.string().required("Please select Vehicle Date"),
});

export default function ExistingTyreEntryPage() {
  const [vehicles, setVehicles] = useState<any[]>([]);
  const [tyreData, setTyreData] = useState<TyreRow[]>([]);
  const [editIndex, setEditIndex] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);
  const [banner, setBanner] = useState<{ message: string; type: "success" | "error" | "info" } | null>(null);

  const fetchVehicles = async () => {
    setLoading(true);
    try {
      const res = await api.get("ExistingTyreEntry/vehicles");
      setVehicles(
        res.data?.data?.map((v: any) => ({
          label: v || v.VAL,
          value: v || v.VAL,
        })) || []
      );
    } catch (err: any) {
      setBanner({ message: err.message || "Failed to load vehicles", type: "error" });
    } finally {
      setLoading(false);
    }
  };

  const fetchTyres = async (vehicleNo: string) => {
    if (!vehicleNo) return;
    setLoading(true);
    try {
      const res = await api.get(`ExistingTyreEntry/tyre-positions`, { params: { vehicleNo } });
      setTyreData(res.data?.data || []);
    } catch (err: any) {
      setBanner({ message: err.message || "Failed to load tyre data", type: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async (values: any) => {
    if (!values.vehicleNo) {
      setBanner({ message: "Select Vehicle first!", type: "error" });
      return;
    }
    const hasEmptyTyre = tyreData.some(
      (t) => !t.tyreSerialNumber || t.tyreSerialNumber.trim() === ""
    );
    if (hasEmptyTyre) {
      setBanner({
        message: "Please fill all tyre serial numbers before saving!",
        type: "error",
      });
      return;
    }
    const tyreSerials = tyreData.map((t) => t.tyreSerialNumber);
    setLoading(true);
    try {
      await api.post("ExistingTyreEntry/save", {
        vehicleNo: values.vehicleNo,
        vehicleDate: values.vehicleDate,
        tyres: tyreSerials,
      });
      setBanner({ message: "Record Saved Successfully!", type: "success" });
    } catch (err: any) {
      setBanner({ message: err.message || "Save failed", type: "error" });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchVehicles();
  }, []);

  return (
    <MainLayout heading="Existing Tyre Entry">
      {loading && <Loader />}
      {banner && <Banner message={banner.message} type={banner.type} />}
      <div className="p-6">
        <Formik
          initialValues={{
            vehicleNo: "",
            vehicleDate: "",
          }}
          validationSchema={schema}
          onSubmit={handleSave}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form 
            className={styles.form}
            onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle No</FieldLabel>
                    <CustomSelect
                      name="vehicleNo"
                      sizes="medium"
                      options={vehicles}
                      value={values.vehicleNo}
                      onChange={(e: any) => {
                        const val = e.target.value;
                        setFieldValue("vehicleNo", val);
                        fetchTyres(val);
                      }}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle Date</FieldLabel>
                    <CustomInput
                      name="vehicleDate"
                      type="date"
                      sizes="medium"
                      value={values.vehicleDate}
                      onChange={(e) => setFieldValue("vehicleDate", e.target.value)}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
              {tyreData.length > 0 && (
                <div style={{ marginTop: "2rem" }}>
                  <FieldLabel>Tyre Details</FieldLabel>
                  <Datatabel
                    Rowdata={tyreData.map((t, i) => ({
                      TyrePosition: t.tyrePosition,
                      TyreSerial:
                        editIndex === i ? (
                          <TextField
                            name={`serial-${i}`}
                            size="medium"
                            value={t.tyreSerialNumber || ""}
                            onChange={(e) => {
                              const updated = [...tyreData];
                              updated[i].tyreSerialNumber = e.target.value;
                              setTyreData(updated);
                            }}
                          />
                        ) : (
                          t.tyreSerialNumber || "-"
                        ),
                      Action: (
                        <div className={styles.Btndiv1}>
                          {editIndex === i ? (
                            <CustomButton
                              variant="text"
                              type="button"
                              sizes="small"
                              style={{ width: "100px" }}
                              onClick={() => setEditIndex(null)}
                            >
                              Done
                            </CustomButton>
                          ) : (
                            <CustomButton
                              style={{ width: "100px" }}
                              variant="text"
                              type="button"
                              sizes="small"
                              onClick={() => setEditIndex(i)}
                            >
                              Edit
                            </CustomButton>
                          )}
                        </div>
                      ),
                    }))}
                    total={tyreData.length}
                    page={0}
                    pageSize={10}
                  />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
