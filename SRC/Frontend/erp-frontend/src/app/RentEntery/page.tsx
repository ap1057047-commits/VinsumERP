"use client";
import React, { useEffect, useMemo, useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type RentRow = Record<string, any>;

const categoryOptions = [
  { label: "Residential", value: "Residential" },
  { label: "Commercial", value: "Commercial" },
  { label: "Warehouse", value: "Warehouse" },
];

const statusOptions = [
  { label: "Active", value: "Active" },
  { label: "Inactive", value: "Inactive" },
];

const schema = Yup.object({
  branch: Yup.string().required("Branch is required"),
  ownerName: Yup.string().required("Owner name is required"),
  address: Yup.string().required("Address is required"),
  panNo: Yup.string().required("PAN is required"),
  mobile: Yup.string().required("Mobile is required"),
  category: Yup.string().required("Category is required"),
  status: Yup.string().required("Status is required"),
  bankName: Yup.string().required("Bank name is required"),
  accNo: Yup.string().required("Account no is required"),
  ifsc: Yup.string().required("IFSC is required"),
});

export default function RentEntryModulePage() {
  const [branches, setBranches] = useState<{label: string; value: string}[]>([]);
  const [rows, setRows] = useState<RentRow[]>([]);
  const [loading, setLoading] = useState(false);

  const loadBranches = async () => {
    const res = await fetch("/api/rent-entry-module?mode=branches");
    const data = await res.json();
    const opts = (data ?? []).map((r: any) => ({ label: r.branch, value: r.branch }));
    setBranches(opts);
  };

  const loadGrid = async () => {
    const res = await fetch("/api/rent-entry-module?mode=grid");
    const data = await res.json();
    setRows(data ?? []);
  };

  useEffect(() => {
    loadBranches();
    loadGrid();
  }, []);

  const deleteRow = async (row: RentRow) => {
    const id = row.ID ?? row.Id ?? row.id;
    if (!id) return;
    if (!confirm("Delete this record?")) return;
    setLoading(true);
    await fetch(`/api/rent-entry-module?id=${encodeURIComponent(id)}&userCode=demoUser`, { method: "DELETE" });
    await loadGrid();
    setLoading(false);
  };

  const tableData = useMemo(() => {
    if (!rows?.length) return [];
    return rows.map((r) => ({
      ...r,
      Actions: (
        <CustomButton variant="contained" sizes="small" onClick={() => deleteRow(r)}>
          Delete
        </CustomButton>
      ),
    }));
  }, [rows]);

  const saveData = async (values: any) => {
    setLoading(true);
    const res = await fetch("/api/rent-entry-module", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ ...values, userCode: "demoUser" }),
    });
    setLoading(false);
    if (res.ok) {
      alert("Saved successfully");
      await loadGrid();
    } else {
      const err = await res.json().catch(() => ({}));
      alert(err?.error || "Failed to save");
    }
  };

  return (
    <MainLayout heading="Rent Entry Module">
      {loading && <Loader />}

      <Formik
        initialValues={{
          branch: "",
          ownerName: "",
          address: "",
          panNo: "",
          gstin: "",
          mobile: "",
          category: "",
          status: "",
          bankName: "",
          accNo: "",
          ifsc: "",
        }}
        validationSchema={schema}
        onSubmit={saveData}
      >
        {({ handleSubmit }) => (
          <Form onSubmit={handleSubmit}>
            <Grid
              className={styles.Main_grid}
              container
              rowSpacing={2}
              columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            >
              <Grid  size={{ xs: 12, sm: 12, md: 2 }}/>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" sizes="medium" options={branches} />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Owner Name</FieldLabel>
                  <CustomInput name="ownerName" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Address</FieldLabel>
                  <CustomInput name="address" sizes="medium" />
                </div>
              </Grid>
              <Grid  size={{ xs: 12, sm: 12, md: 2 }}/>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>PAN No</FieldLabel>
                  <CustomInput name="panNo" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>GSTIN</FieldLabel>
                  <CustomInput name="gstin" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Mobile No</FieldLabel>
                  <CustomInput name="mobile" sizes="medium" />
                </div>
              </Grid>
              <Grid  size={{ xs: 12, sm: 12, md: 2 }}/>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Leasing Category</FieldLabel>
                  <CustomSelect name="category" sizes="medium" options={categoryOptions} />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Status</FieldLabel>
                  <CustomSelect name="status" sizes="medium" options={statusOptions} />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Bank Name</FieldLabel>
                  <CustomInput name="bankName" sizes="medium" />
                </div>
              </Grid>
              <Grid  size={{ xs: 12, sm: 12, md: 2 }}/>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Account No</FieldLabel>
                  <CustomInput name="accNo" sizes="medium" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.input_div}>
                  <FieldLabel>IFSC</FieldLabel>
                  <CustomInput name="ifsc" sizes="medium" />
                </div>
              </Grid>
              <Grid  size={{ xs: 12, sm: 12, md: 12 }}/>
              <Grid  size={{ xs: 12, sm: 12, md: 5 }}/>


              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                <div className={styles.Btndiv1}>
                  <FieldLabel> </FieldLabel>
                  <CustomButton type="submit" sizes="medium">Save</CustomButton>
                </div>
              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      <div style={{ marginTop: 20 }}>
        <Datatabel Rowdata={tableData} />
      </div>
    </MainLayout>
  );
}
