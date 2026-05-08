"use client";
import React, { useEffect, useState } from "react";
import { Grid, Checkbox, FormControlLabel } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object({
  toDate: Yup.string().required("To Date is required"),
  routeNo: Yup.string().required("Select Route"),
  branches: Yup.array().min(1, "Select at least one Branch"),
});

export default function CommingStockReport() {
  const [routes, setRoutes] = useState<any[]>([]);
  const [branches, setBranches] = useState<any[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    fetchRoutes();
  }, []);

  const fetchRoutes = async () => {
    try {
      const res = await api.get("/CommingStockReport/routes");
      const mapped = res.data?.map((r: any) => ({
        label: r.routeName,
        value: r.routeNo,
      }));
      setRoutes(mapped || []);
    } catch {
      alert("Failed to load routes");
    }
  };

  const fetchBranches = async (routeNo: string) => {
    try {
      const res = await api.get(
        `/CommingStockReport/route-branches/${routeNo}`
      );
      const mapped = res.data?.map((b: any) => ({
        label: b.branchCode,
        value: b.branchCode,
      }));
      setBranches(mapped || []);
    } catch {
      alert("Failed to load branches");
    }
  };

  const fetchReport = async (values: any) => {
    setLoading(true);
    try {
      const payload = {
        toDate: values.toDate,
        routeNo: values.routeNo,
        branches: values.branches.join(","), // send multiple branches as comma-separated
      };
      const res = await api.get("CommingStockReport/stock-report", {
        params: payload,
      });
      setRows(res.data?.data || []);
    } catch {
      alert("No data found");
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    setLoading(true);
    try {
      const payload = {
        toDate: values.toDate,
        routeNo: values.routeNo,
        branches: values.branches.join(","),
      };
      const res = await api.get("/CommingStockReport/export", {
        params: payload,
        responseType: "blob",
      });
      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });
      const link = document.createElement("a");
      link.href = URL.createObjectURL(blob);
      link.download = `CommingStockReport_${new Date()
        .toISOString()
        .slice(0, 10)}.xls`;
      link.click();
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Coming Stock Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            toDate: "",
            routeNo: "",
            branches: [] as string[],
          }}
          validationSchema={schema}
          onSubmit={fetchReport}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 3.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 3.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Route</FieldLabel>
                    <CustomSelect
                      name="routeNo"
                      sizes="medium"
                      options={routes}
                      value={values.routeNo}
                      onChange={(e: any) => {
                        const val = e.target.value;
                        setFieldValue("routeNo", val);
                        fetchBranches(val);
                        setFieldValue("branches", []);
                      }}
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3.9 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Branches</FieldLabel>
                    <div className={styles.branchList}>
                      {branches.length > 0 ? (
                        branches.map((b) => (
                          <FormControlLabel
                            key={b.value}
                            control={
                              <Checkbox
                                checked={values.branches.includes(b.value)}
                                onChange={(e) => {
                                  const checked = e.target.checked;
                                  if (checked) {
                                    setFieldValue("branches", [
                                      ...values.branches,
                                      b.value,
                                    ]);
                                  } else {
                                    setFieldValue(
                                      "branches",
                                      values.branches.filter(
                                        (x: string) => x !== b.value
                                      )
                                    );
                                  }
                                }}
                              />
                            }
                            label={b.label}
                          />
                        ))
                      ) : (
                        <p style={{ fontSize: "13px", color: "#888" }}>
                          Select route to load branches
                        </p>
                      )}
                    </div>
                  </div>
                </Grid>
              </Grid>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                style={{ marginTop: "40px" }}
              >
                  <Grid
                  
                  size={{ xs: 12, sm: 6, md: 9.9 }}
                />
                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExport(values)}
                    >
                      Export Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
              {rows.length > 0 && (
                <div style={{ marginTop: 20 }}>
                  <Datatabel Rowdata={rows} />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
