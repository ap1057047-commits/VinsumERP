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

type Option = { label: string; value: string };

const schema = Yup.object({
  empId: Yup.string().required("Please select an Employee"),
  branch: Yup.string().required("Please select a Branch"),
});

export default function DressAssignApprovalPage() {
  const [loading, setLoading] = useState(false);
  const [employees, setEmployees] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [stockRows, setStockRows] = useState<any[]>([]);
  const [dressRows, setDressRows] = useState<any[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res1 = await api.get("DressAssignApproval/employees");
        const mapped =
          res1.data?.map((e: any) => ({
            label: e.empId,
            value: e.empId,
          })) || [];
        setEmployees(mapped);
      } catch (err: any) {
        alert("Error loading employees: " + err.message);
      }
    })();
  }, []);

  useEffect(() => {
    (async () => {
      try {
        const res2 = await api.get("DressAssignApproval/branches");
        const mapped =
          res2.data?.map((b: any) => ({
            label: b.branch,
            value: b.branch,
          })) || [];
        setBranches(mapped);
      } catch (err: any) {
        alert("Error loading branches: " + err.message);
      }
    })();
  }, []);

  useEffect(() => {
    (async () => {
      try {
        const res3 = await api.get("DressAssignApproval/shirt-stock");
        setStockRows(res3.data || []);
      } catch (err: any) {
        alert("Error loading stock: " + err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("DressAssignApproval/dress-details", {
        params: values,
      });
      const mapped = (res.data || []).map((row: any) => ({
        ...row,
        selected: false,
      }));
      setDressRows(mapped);
    } catch (err: any) {
      alert("Error fetching details: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSave = async () => {
    const selectedRows = dressRows.filter((r) => r.selected);
    if (selectedRows.length === 0) {
      alert("Please select at least one row before saving");
      return;
    }
    setLoading(true);
    try {
      await api.post("DressAssignApproval/assign-dress", { data: selectedRows });
      alert("Selected records saved successfully ✅");
      setDressRows([]);
    } catch (err: any) {
      alert("Save error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    try {
      const res = await api.get("DressAssignApproval/export", {
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "Uniform_Assigned.xlsx");
      document.body.appendChild(link);
      link.click();
    } catch (err: any) {
      alert("Export error: " + err.message);
    }
  };

  return (
    <MainLayout heading="Dress Assign Approval">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ empId: "", branch: "" }}
          validationSchema={schema}
          onSubmit={async (values, { resetForm }) => {
            await handleSearch(values);
            resetForm();
          }}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Employee</FieldLabel>
                    <CustomSelect name="empId" options={employees} sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect name="branch" options={branches} sizes="medium" />
                  </div>
                </Grid>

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
                    <CustomButton type="button" sizes="medium" onClick={handleSave}>
                      Save
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={handleExport}>
                      Export
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {stockRows.length > 0 && (
          <Grid container className={styles.Main_grid} style={{ marginTop: 20 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>Uniform Stock</FieldLabel>
              <Datatabel Rowdata={stockRows} />
            </Grid>
          </Grid>
        )}

        {dressRows.length > 0 && (
          <Grid container className={styles.Main_grid} style={{ marginTop: 20 }}>
            <Grid size={{ xs: 12 }}>
              <FieldLabel>Dress Assignment</FieldLabel>
              <Datatabel
                Rowdata={dressRows.map((row, i) => ({
                  ...row,
                  select: (
                    <Checkbox
                      checked={row.selected}
                      onChange={() => {
                        const updated = [...dressRows];
                        updated[i].selected = !updated[i].selected;
                        setDressRows(updated);
                      }}
                    />
                  ),
                }))}
              />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
