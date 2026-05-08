"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import styles from "./style.module.css";
import api from "@/lib/api";

type FleetRow = {
  FLEET_NO: string;
  ORIGIN: string;
  DESTINATION: string;
  FLEET_DATE: string;
  VEHICLE_NO: string;
  DRIVER_NAME: string;
  DRIVER_NO: string;
  FLEET_WEIGHT: number;
  STARTING_KM: number;
  CLOSING_KM: number;
  OPERATION_CLOSE_STATUS: string;
  FINAL_CLOSE_STATUS: string;
  REMARK: string;
  ADVANCE_DIESEL: number;
  TOLL: number;
  PARKING: number;
  DRIVER_EXPENSE: number;
  [key: string]: any;
};

const schema = Yup.object({
  fromDate: Yup.string().required("From date required"),
  toDate: Yup.string().required("To date required"),
});

export default function FleetReportPage() {
  const [rows, setRows] = useState<FleetRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>(
    []
  );

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("rptFleetReport/branches");
        const mapped = res.data.data.map((b: any) => ({
          label: b.branchName,
          value: b.branchCode,
        }));
        setBranches(mapped || []);
      } catch (err: any) {
        console.error("Error fetching branches:", err.message);
      }
    })();
  }, []);

  const fetchReport = async (values: {
    fromDate: string;
    toDate: string;
    origin?: string;
    destination?: string;
  }) => {
    setLoading(true);
    try {
      const res = await api.get("rptFleetReport/report", {
        params: values,
      });
      setRows(res.data.rows || []);
    } catch (err: any) {
      console.error("Error fetching report:", err.message);
    } finally {
      setLoading(false);
    }
  };

  const exportFleetReport = async (params: {
    fromDate: string;
    toDate: string;
    origin?: string;
    destination?: string;
  }) => {
    try {
      const res = await api.get("rptFleetReport/export-excel", {
        params,
        responseType: "blob",
      });

      const blob = new Blob([res.data], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute(
        "download",
        `FleetReport_${params.fromDate}_${params.toDate}.xlsx`
      );
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      console.error("Error exporting report:", err.message);
    }
  };

  return (
    <MainLayout heading="Fleet Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            origin: "",
            destination: "",
          }}
          validationSchema={schema}
          onSubmit={(v) => fetchReport(v)}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker sizes="medium" name="fromDate" />
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker sizes="medium" name="toDate" />
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Origin</FieldLabel>
                    <CustomSelect sizes="medium" name="origin" options={branches} />
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Destination</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="destination"
                      options={branches}
                    />
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1 }}
                >
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => exportFleetReport(values)}
                    >
                      Export Report
                    </CustomButton>
                  </div>
                </Grid>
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
            <Grid
              className={styles.Sub_grid}
              size={{ xs: 12, sm: 12, md: 12 }}
            >
              <div className={styles.input_div}>
                <FieldLabel>Fleet Report</FieldLabel>
                <Datatabel Rowdata={rows} />
              </div>
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
