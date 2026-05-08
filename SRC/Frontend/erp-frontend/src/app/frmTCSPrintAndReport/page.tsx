"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  fromDate: Yup.date().required("From Date required"),
  toDate: Yup.date().required("To Date required"),
  zone: Yup.string().nullable(),
  destZone: Yup.string().nullable(),
  vehicleType: Yup.string().nullable(),
  tcsStatus: Yup.string().nullable(),
});

export default function TCSPrintAndReportPage() {
  const [loading, setLoading] = useState(false);
  const [zones, setZones] = useState<Option[]>([]);
  const [destZones, setDestZones] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [destBranches, setDestBranches] = useState<Option[]>([]);
  const [vehicleTypes, setVehicleTypes] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const resZone = await api.get("TCS/zones");
        const resDestZone = await api.get("TCS/dest-zones");
        const resVeh = await api.get("TCS/vehicle-types");

        setZones(resZone.data?.map((z: any) => ({ label: z.val, value: z.val })) || []);
        setDestZones(resDestZone.data?.map((z: any) => ({ label: z.val, value: z.val })) || []);
        setVehicleTypes(resVeh.data?.map((v: any) => ({ label: v.type, value: v.code })) || []);
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("TCS/report-list", { params: values });
      setRows(res.data || []);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      const res = await api.get("TCS/export", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "TCS_Report.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="TCS Print & Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            zone: "",
            destZone: "",
            vehicleType: "",
            tcsStatus: "",
          }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid container rowSpacing={2} className={styles.Main_grid} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Zone</FieldLabel>
                  <CustomSelect name="zone" options={zones} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Dest Zone</FieldLabel>
                  <CustomSelect name="destZone" options={destZones} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Vehicle Type</FieldLabel>
                  <CustomSelect name="vehicleType" options={vehicleTypes} sizes="medium" />
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Status</FieldLabel>
                  <CustomSelect
                    name="tcsStatus"
                    options={[
                      { label: "Open", value: "Open" },
                      { label: "Close", value: "Close" },
                    ]}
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

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExport(values)}
                    >
                      Export
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <>
            <h3 className="mt-4">TCS Report</h3>
            <Datatabel Rowdata={rows} />
          </>
        )}
      </div>
    </MainLayout>
  );
}
