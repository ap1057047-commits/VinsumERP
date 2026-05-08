"use client";

import { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid, MenuItem, Select } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import api from "@/lib/api";

type PartRow = {
  Id: number;
  PLANT_CODE: string;
  PART_NUMBER: string;
  PART_DESC: string;
  SUPPLIER_NAME: string;
  LENGTH: string;
  WIDTH: string;
  HEIGHT: string;
  WEIGHT: string;
  CUSTOMER_CODE: string;
};

type Customer = {
  CUSTOMER_CODE: string;
  CUSTOMER_NAME: string;
};

export default function PartMasterPage() {
  const [loading, setLoading] = useState(false);
  const [parts, setParts] = useState<PartRow[]>([]);
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [page, setPage] = useState(0);
  const [selectedIds, setSelectedIds] = useState<number[]>([]);

  const initialValues = { search: "" };
const validationSchema = Yup.object({
  search: Yup.string()
    .required("Search term is required")
    .matches(/^[A-Za-z0-9\-]+$/, "Only letters, numbers, and dashes allowed"),
});

const updateValidationSchema = Yup.object({
  CUSTOMER_CODE: Yup.string()
    .required("Customer is required")
    .matches(/^[A-Z0-9]+$/, "Customer code must be uppercase letters/numbers"),

  LENGTH: Yup.string()
    .required("Length is required")
    .matches(/^\d+(\.\d{1,2})?$/, "Length must be a valid number (up to 2 decimals)"),

  WIDTH: Yup.string()
    .required("Width is required")
    .matches(/^\d+(\.\d{1,2})?$/, "Width must be a valid number (up to 2 decimals)"),

  HEIGHT: Yup.string()
    .required("Height is required")
    .matches(/^\d+(\.\d{1,2})?$/, "Height must be a valid number (up to 2 decimals)"),

  WEIGHT: Yup.string()
    .required("Weight is required")
    .matches(/^\d+(\.\d{1,3})?$/, "Weight must be a valid number (up to 3 decimals)"),
});


const fetchParts = async (search: string) => {
  try {
    setLoading(true);
    const res = await api.get(`/Parts`, {
      params: { search },
    });
    setParts(res.data);
  } catch (error: any) {
    console.error("Error fetching parts:", error);
  } finally {
    setLoading(false);
  }
};

const fetchCustomers = async () => {
  try {
    const res = await api.get("/customers");
    setCustomers(res.data);
  } catch (error: any) {
    console.error("Error fetching customers:", error);
  }
};

useEffect(() => {
  fetchCustomers();
}, []);

// Update selected rows
const updateParts = async (payload: any) => {
  if (selectedIds.length === 0) {
    alert("Select at least one row to update");
    return;
  }

  try {
    setLoading(true);
    await api.put("/Parts", {
      ids: selectedIds,
      ...payload,
    });
    fetchParts(""); 
  } catch (error: any) {
    console.error("Error updating parts:", error);
  } finally {
    setLoading(false);
  }
};

// Upload Excel file
const uploadFile = async (file: File) => {
  const formData = new FormData();
  formData.append("file", file);

  try {
    setLoading(true);
    await api.post("Parts/upload", formData, {
      headers: { "Content-Type": "multipart/form-data" },
    });
    fetchParts(""); 
  } catch (error: any) {
    console.error("Error uploading file:", error);
  } finally {
    setLoading(false);
  }
};
  return (
    <MainLayout heading="Parts Master">
      <div className="p-6">
        {loading && <Loader />}

        {/* Search Form */}
        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={(values) => fetchParts(values.search)}
        >
          {() => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 3 }} />
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 4 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Search Part</FieldLabel>
                    <CustomInput
                      name="search"
                      placeholder="Enter part number"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {/* Parts Table */}
        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Parts Data</FieldLabel>
          <Datatabel
            Rowdata={parts}
            selectable
            onSelectionChange={(ids: number[]) => setSelectedIds(ids)}
            total={parts.length}
            page={page}
            pageSize={10}
            onPageChange={(p) => setPage(p)}
          />
        </div>

        {/* Update Selected Parts */}
        <div style={{ marginTop: "2rem" }}>
          <Formik
            initialValues={{
              CUSTOMER_CODE: "",
              LENGTH: "",
              WIDTH: "",
              HEIGHT: "",
              WEIGHT: "",
            }}
            validationSchema={updateValidationSchema} // ✅ apply validation here
            onSubmit={(values) => updateParts(values)}
          >
            {({ handleSubmit, handleChange, values }) => (
              <Form onSubmit={handleSubmit}>
                <Grid
                  container
                  rowSpacing={1}
                  columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                  className={styles.Main_grid}
                >
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Customer</FieldLabel>
                      <CustomSelect
                        name="CUSTOMER_CODE"
                        sizes="medium"
                        value={values.CUSTOMER_CODE}
                        options={[
                          { label: "Select", value: "" },
                          ...customers.map((c) => ({
                            label: c.CUSTOMER_NAME,
                            value: c.CUSTOMER_CODE,
                          })),
                        ]}
                      />
                    </div>
                  </Grid>
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Length</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="LENGTH"
                        placeholder="Length"
                      />
                    </div>
                  </Grid>
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Width</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="WIDTH"
                        placeholder="Width"
                      />
                    </div>
                  </Grid>
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Height</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="HEIGHT"
                        placeholder="Height"
                      />
                    </div>
                  </Grid>
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 12, md: 2 }}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Weight</FieldLabel>
                      <CustomInput
                        sizes="medium"
                        name="WEIGHT"
                        placeholder="Weight"
                      />
                    </div>
                  </Grid>
                  <Grid
                    size={{ xs: 12, sm: 12, md: 1.5 }}
                  >
                    <div className={styles.Btndiv}>
                      <FieldLabel> </FieldLabel>
                      <CustomButton sizes="medium" type="submit">
                        Update Selected
                      </CustomButton>
                    </div>
                  </Grid>
                </Grid>
              </Form>
            )}
          </Formik>
        </div>

        {/* Upload Excel */}
        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Upload Excel</FieldLabel>
          <input
            type="file"
            accept=".xls,.xlsx"
            onChange={(e) => {
              if (e.target.files?.[0]) {
                uploadFile(e.target.files[0]);
              }
            }}
          />
        </div>
      </div>
    </MainLayout>
  );
}
