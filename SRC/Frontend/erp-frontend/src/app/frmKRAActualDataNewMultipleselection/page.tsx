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
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  kraNumbers: Yup.array().min(1, "Please select at least one KRA"),
  zone: Yup.string().required("Zone is required"),
  branch: Yup.string().required("Branch is required"),
  dmw: Yup.string().nullable(),
});

export default function KRAActualDataMultipleSelectionPage() {
  const [loading, setLoading] = useState(false);
  const [zones, setZones] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [kraNumbers, setKraNumbers] = useState<Option[]>([]);
  const [dmws] = useState<Option[]>([
    { label: "All", value: "" },
    { label: "Daily", value: "D" },
    { label: "Weekly", value: "W" },
    { label: "Monthly", value: "M" },
  ]);
  const [reportData, setReportData] = useState<any>(null);

  useEffect(() => {
    (async () => {
      try {
        const [resZones, resKra] = await Promise.all([
          api.get("KRAActualData/zones"),
          api.get("KRAActualData/kra-numbers"),
        ]);

        setZones(
          resZones.data?.data?.map((z: any) => ({ label: z, value: z })) || []
        );

        setKraNumbers(
          resKra.data?.data?.map((k: any) => ({
            label: k.heading || k.label,
            value: k.id || k.value,
          })) || []
        );
      } catch (err: any) {
        console.error("Init load error:", err.message);
      }
    })();
  }, []);

  const fetchBranches = async (zone: string) => {
    try {
      const res = await api.get("KRAActualData/branches", { params: { zone } });
      setBranches(
        res.data?.data?.map((b: any) => ({
          label: b.branch || b.name,
          value: b.branchCode || b.code,
        })) || []
      );
    } catch (err: any) {
      console.error("Branches load error:", err.message);
    }
  };

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("KRAActualData/report", { params: values });
      setReportData(res.data.data || null);
    } catch (err: any) {
      alert("Error fetching report: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="KRA Actual Data - Multiple Selection">
      {loading && <Loader />}

      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            kraNumbers: [],
            zone: "",
            branch: "",
            dmw: "",
          }}
          validationSchema={schema}
           onSubmit={async (values, { resetForm }) => {
            await handleSearch(values);
            resetForm();
          }}
        >
          {({ values, handleSubmit, setFieldValue }) => (
            <Form onSubmit={handleSubmit}
            
            
            
            className={styles.form}>
              <Grid
                container
                rowSpacing={2}
                className={styles.Main_grid}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>From Date</FieldLabel>
                  <CustomDatePicker name="fromDate" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>To Date</FieldLabel>
                  <CustomDatePicker name="toDate" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>KRA Numbers</FieldLabel>
                  <CustomMultiSelect
                    name="kraNumbers"
                    sizes="medium"
                    options={kraNumbers}
                    value={values.kraNumbers}
                    onChange={(e: any) => {
                      const selectedValues = e.target.value as string[];
                      setFieldValue("kraNumbers", selectedValues);
                    }}
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>Zone</FieldLabel>
                  <CustomSelect
                    name="zone"
                    options={zones}
                    sizes="medium"
                    value={values.zone}
                    onChange={(e: any) => {
                      const val = e.target.value;
                      setFieldValue("zone", val);
                      fetchBranches(val);
                    }}
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect
                    name="branch"
                    options={branches}
                    sizes="medium"
                    value={values.branch}
                    onChange={(e: any) =>
                      setFieldValue("branch", e.target.value)
                    }
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 1.9 }}
                >
                  <FieldLabel>DMW</FieldLabel>
                  <CustomSelect
                    name="dmw"
                    options={dmws}
                    sizes="medium"
                    value={values.dmw}
                    onChange={(e: any) => setFieldValue("dmw", e.target.value)}
                  />
                </Grid>
              </Grid>
              <Grid
                className={styles.Main_grid}
                container
                style={{ marginTop: 50 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 10.7 }} />
                <Grid size={{ xs: 12, sm: 12, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {reportData && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 50 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>{reportData.heading}</FieldLabel>
              <Datatabel Rowdata={reportData.rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
