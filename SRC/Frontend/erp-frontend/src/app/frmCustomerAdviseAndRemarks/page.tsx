"use client";
import React, { useState, useEffect } from "react";
import { Grid, Checkbox } from "@mui/material";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

// --------------------- TYPES ---------------------
interface ReportRow {
  [key: string]: any; // dynamic columns
  selected: boolean;
}

interface FormValues {
  branch: string;
  customer: string;
  rows: ReportRow[];
}

type Option = { label: string; value: string };

// --------------------- VALIDATION ---------------------
const schema = Yup.object({
  branch: Yup.string().required("Branch is required"),
  customer: Yup.string().required("Customer is required"),
});

// --------------------- COMPONENT ---------------------
export default function CustomerAdviseRemarksPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [customers, setCustomers] = useState<Option[]>([]);

  // ------------- LOAD BRANCHES -------------
  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("CustomerAdviseAndRemarks/branches");
        const mapped = res.data?.data?.map((b: string) => ({
          label: b,
          value: b,
        }));
        setBranches(mapped || []);
      } catch (err: any) {
        alert("Error loading branches: " + err.message);
      }
    })();
  }, []);

  // ------------- FETCH CUSTOMERS -------------
  const fetchCustomers = async (branch: string) => {
    try {
      const res = await api.get("CustomerAdviseAndRemarks/customers", {
        params: { branch },
      });
      const mapped = res.data?.data?.map((c: any) => ({
        label: `${c.text}`,
        value: c.customerCode,
      }));
      setCustomers(mapped || []);
    } catch (err: any) {
      alert("Error loading customers: " + err.message);
    }
  };

  // ------------- FETCH REPORT -------------
  const handleSearch = async (
    values: FormValues,
    setFieldValue: (field: string, value: any) => void
  ) => {
    setLoading(true);
    try {
      const res = await api.get("CustomerAdviseAndRemarks/report", {
        params: { branch: values.branch, customer: values.customer },
      });
      const mappedData: ReportRow[] =
        res.data?.data?.map((r: any) => ({
          ...r,
          selected: false,
        })) || [];
        console.log(mappedData);
        
      setFieldValue("rows", mappedData);
    } catch (err: any) {
      alert("Error fetching report: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  // ------------- SAVE -------------
  const handleSave = async (values: FormValues) => {
    const selected = values.rows.filter((r) => r.selected);
    if (selected.length === 0) {
      alert("Please select at least one row to save ✅");
      return;
    }
    try {
      await api.post("CustomerAdviseAndRemarks/save", selected);
      alert("Saved successfully ✅");
    } catch (err: any) {
      alert("Save error: " + err.message);
    }
  };

  // ------------- DELETE -------------
  const handleDelete = async (
    values: FormValues,
    setFieldValue: (field: string, value: any) => void
  ) => {
    const selected = values.rows.filter((r) => r.selected);
    if (selected.length === 0) {
      alert("Please select at least one row to delete ❌");
      return;
    }
    if (!window.confirm("Are you sure you want to delete selected rows?"))
      return;
    try {
      await api.post("CustomerAdviseAndRemarks/delete", selected);
      alert("Deleted successfully ❌");
      const remaining = values.rows.filter((r) => !r.selected);
      setFieldValue("rows", remaining);
    } catch (err: any) {
      alert("Delete error: " + err.message);
    }
  };

  // ------------- CLEAR ALL -------------
  const handleClearAll = async (
    setFieldValue: (field: string, value: any) => void
  ) => {
    if (!window.confirm("Are you sure you want to clear all data?")) return;
    try {
      await api.post("CustomerAdviseAndRemarks/clear-all");
      alert("All data cleared successfully 🚮");
      setFieldValue("rows", []);
    } catch (err: any) {
      alert("Clear error: " + err.message);
    }
  };

  // ------------- EXPORT -------------
  const handleExport = async () => {
    try {
      const res = await api.get("CustomerAdviseAndRemarks/export-excel", {
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "CustomerAdviceRemarks.csv");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  // --------------------- RENDER ---------------------
  return (
    <MainLayout heading="Customer Advise & Remarks">
      {loading && <Loader />}
      <div className="p-6">
        <Formik<FormValues>
          initialValues={{ branch: "", customer: "", rows: [] }}
          validationSchema={schema}
          onSubmit={(values, { setFieldValue }) =>
            handleSearch(values, setFieldValue)
          }
        >
          {({ values, handleSubmit, setFieldValue }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                {/* Branch */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      name="branch"
                      options={branches}
                      sizes="medium"
                      onChange={(e: any) => {
                        fetchCustomers(e.target.value);
                        setFieldValue("branch", e.target.value);
                      }}
                    />
                  </div>
                </Grid>

                {/* Customer */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Customer</FieldLabel>
                    <CustomSelect
                      name="customer"
                      options={customers}
                      sizes="medium"
                      onChange={(e: any) =>
                        setFieldValue("customer", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                {/* Buttons */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleSave(values)}
                    >
                      Save
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Reset_btn}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleDelete(values, setFieldValue)}
                    >
                      Delete
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Reset_btn}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleClearAll(setFieldValue)}
                    >
                      Clear All
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={handleExport}
                    >
                      Export
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {/* ---------- Table Section ---------- */}
              {values.rows.length > 0 && (
                <div style={{ marginTop: 32 }}>
                  <FieldArray name="rows">
                    {() => (
                      <Datatabel
                        Rowdata={values.rows.map((r, i) => ({
                          ...r,
                          select: (
                            <Checkbox
                              checked={r.selected}
                              onChange={() =>
                                setFieldValue(`rows.${i}.selected`, !r.selected)
                              }
                            />
                          ),
                        }))}
                      />
                    )}
                  </FieldArray>
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
