"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  zones: Yup.array().min(1, "Select at least one zone"),
  branches: Yup.array().min(1, "Select at least one branch"),
  stockType: Yup.string().required("Stock type required"),
});

export default function ConnectivityReport() {
  const [zones, setZones] = useState<any[]>([]);
  const [branches, setBranches] = useState<any[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  // Load zones on mount
  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("/connectivity/zones", {
          params: { branchType: "CRPRT", empId: "1186" },
        });
        setZones(res.data);
      } catch (err: any) {
        console.error(err.message);
      }
    })();
  }, []);

  const fetchBranches = async (zones: string[]) => {
    try {
      const res = await api.post("/connectivity/branches", {
        zones,
        branchType: "CRPRT",
        empId: "1186",
      });
      setBranches(res.data);
    } catch (err: any) {
      console.error(err.message);
    }
  };

  const fetchReport = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.post("/connectivity/report", values);
      setRows(res.data || []);
    } catch (err: any) {
      console.error(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Connectivity Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ zones: [], branches: [], stockType: "" }}
          validationSchema={schema}
          onSubmit={fetchReport}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Zone</FieldLabel>
                    <CustomSelect
                      name="zones"
                      options={zones}
                    //   isMulti
                      sizes="medium"
                      onChange={(val: any) => {
                        setFieldValue("zones", val.map((v: any) => v.value));
                        fetchBranches(val.map((v: any) => v.value));
                      }}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      name="branches"
                      options={branches}
                    //   isMulti
                      sizes="medium"
                      onChange={(val: any) =>
                        setFieldValue("branches", val.map((v: any) => v.value))
                      }
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Type of Stock</FieldLabel>
                    <CustomSelect
                      name="stockType"
                      sizes="medium"
                      options={[
                        { label: "Booking", value: "B" },
                        { label: "Hub", value: "H" },
                      ]}
                    //   onChange={(val: any) => setFieldValue("stockType", val.value)}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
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
            <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 12 }}>
              <div className={styles.input_div}>
                <FieldLabel>Connectivity Report</FieldLabel>
                <Datatabel Rowdata={rows} />
              </div>
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
