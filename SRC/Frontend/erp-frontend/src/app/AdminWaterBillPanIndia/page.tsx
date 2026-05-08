"use client";
import React, { useEffect, useState } from "react";
import {
  Grid,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
} from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };
type WaterBillRow = Record<string, any>;

const schema = Yup.object({
  branch: Yup.string().required("Branch is required"),
  propertyType: Yup.string().required("Property Type is required"),
  vendorName: Yup.string().required("Vendor Name is required"),
  billDate: Yup.string().required("Bill Date is required"),
  billingMonth: Yup.string().required("Billing Month is required"),
  receivingDate: Yup.string().required("Receiving Date is required"),
  description: Yup.string().required("Description is required"),
  staffQty: Yup.number().required("Staff quantity required"),
  labourQty: Yup.number().required("Labour quantity required"),
  rate: Yup.number().required("Rate required"),
});

export default function AdminWaterBillPage() {
  const [branches, setBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<WaterBillRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [zone, setZone] = useState("");
  const [employeeCount, setEmployeeCount] = useState("");
  const [open, setOpen] = useState(false);
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [billingDate, setBillingDate] = useState("");

  useEffect(() => {
    fetchBranches();
    fetchGridData();
  }, []);

  const fetchBranches = async () => {
    try {
      const res = await api.get("AdminWaterBillPanIndia/branches");
      const mapped = res.data.map((b: any) => ({
        label: b.branchName,
        value: b.branchCode,
      }));
      setBranches(mapped);
    } catch (err: any) {
      console.error("Error fetching branches:", err.message);
    }
  };

  const fetchGridData = async () => {
    setLoading(true);
    try {
      const res = await api.get("AdminWaterBillPanIndia/water-bills");
      setRows(res.data.data || []);
    } catch (err: any) {
      console.error("Error fetching grid:", err.message);
    } finally {
      setLoading(false);
    }
  };

  const fetchZone = async (branchCode: string) => {
    try {
      const res = await api.get(
        `AdminWaterBillPanIndia/zone/${branchCode}`,
        {}
      );
      console.log(res.data.zone);
      setZone(res.data.zone || "");
    } catch {
      setZone("");
    }
  };

  const fetchEmployeeCount = async (branchCode: string) => {
    try {
      const res = await api.get(
        `AdminWaterBillPanIndia/employee-count/${branchCode}`,
        {}
      );
      setEmployeeCount(res.data.employeeCount || "");
    } catch {
      setEmployeeCount("");
    }
  };

  const handleSave = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.post("AdminWaterBillPanIndia/save", values);
      alert(res.data?.message || "Saved successfully");
      fetchGridData();
    } catch (err: any) {
      alert("Save failed");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    try {
      const res = await api.get("AdminWaterBillPanIndia/export", {
        responseType: "blob",
      });
      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });
      const link = document.createElement("a");
      link.href = window.URL.createObjectURL(blob);
      link.setAttribute("download", "Admin_Water_Bill_Report.xls");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      alert("Export failed");
    }
  };

  const handleUpdateOpen = (row: any) => {
    setSelectedId(row.id);
    setBillingDate(row.BILL_DATE || "");
    setOpen(true);
  };

  const handleUpdate = async () => {
    if (!selectedId) return;
    setLoading(true);
    try {
      await api.put(`/AdminWaterBillPanIndia/update/${selectedId}`, {
        BILL_DATE: billingDate,
      });
      alert("Billing Date updated successfully!");
      setOpen(false);
      fetchGridData();
    } catch (err: any) {
      alert("Update failed: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Admin Water Bill (Pan India)">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            branch: "",
            propertyType: "",
            vendorName: "",
            billDate: "",
            billingMonth: "",
            receivingDate: "",
            description: "",
            staffQty: "",
            labourQty: "",
            rate: "",
            remarks: "",
          }}
          validationSchema={schema}
          onSubmit={handleSave}
        >
          {({ handleSubmit, setFieldValue, values }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      name="branch"
                      sizes="medium"
                      options={branches}
                      onChange={(e: any) => {
                        setFieldValue("branch", e.target.value);
                        fetchZone(e.target.value);
                        fetchEmployeeCount(e.target.value);
                      }}
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Zone</FieldLabel>
                    <CustomInput
                      name="zone"
                      sizes="medium"
                      value={zone}
                      disabled
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Employee Count</FieldLabel>
                    <CustomInput
                      name="employeeCount"
                      sizes="medium"
                      value={employeeCount}
                      disabled
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Property Type</FieldLabel>
                    <CustomSelect
                      name="propertyType"
                      sizes="medium"
                      options={[
                        { label: "Owned", value: "Owned" },
                        { label: "Rented", value: "Rented" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Vendor Name</FieldLabel>
                    <CustomInput name="vendorName" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Bill Date</FieldLabel>
                    <CustomDatePicker name="billDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Billing Month</FieldLabel>
                    <CustomDatePicker name="billingMonth" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Receiving Date</FieldLabel>
                    <CustomDatePicker name="receivingDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Description</FieldLabel>
                    <CustomInput name="description" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Staff Quantity</FieldLabel>
                    <CustomInput name="staffQty" type="number" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Labour Quantity</FieldLabel>
                    <CustomInput
                      name="labourQty"
                      type="number"
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Rate</FieldLabel>
                    <CustomInput name="rate" type="number" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Remarks</FieldLabel>
                    <CustomInput name="remarks" sizes="medium" />
                  </div>
                </Grid>
              </Grid>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                <Grid size={{ xs: 12, sm: 12, md: 10 }} />
                <Grid size={{ xs: 12, sm: 12, md: 1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 12, md: 1 }}>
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
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            className={styles.Main_grid}
            style={{ marginTop: 20 }}
          >
            <Grid size={{ xs: 12, sm: 12, md: 12 }} className={styles.Sub_grid}>
              <div className={styles.input_div}>
                <FieldLabel>Water Bill Data</FieldLabel>
                <Datatabel
                  Rowdata={rows.map((row) => ({
                    ...row,
                    Action: (
                      <CustomButton
                        type="button"
                        sizes="small"
                     variant="text"
                        onClick={() => handleUpdateOpen(row)}
                      >
                        Edit
                      </CustomButton>
                    ),
                  }))}
                />
              </div>
            </Grid>
          </Grid>
        )}

        <Dialog fullWidth open={open} onClose={() => setOpen(false)}>
          <Grid
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            className={styles.Main_grid}
          >
            <Grid size={{ xs: 12, sm: 12, md: 12 }} className={styles.Sub_grid}>
              <DialogTitle className="text-black">Update Billing Date</DialogTitle>
              <DialogContent>
                <div className={styles.input_div}>
                  <FieldLabel>Billing Date</FieldLabel>
                  <TextField
                    type="date"
                    size="medium"
                    fullWidth
                    value={billingDate}
                    onChange={(e) => setBillingDate(e.target.value)}
                  />
                </div>
              </DialogContent>
              <DialogActions>
                <div className={styles.Btndiv1}>
                  <CustomButton type="button" onClick={handleUpdate}>
                    Update
                  </CustomButton>
                </div>
                <div className={styles.Reset_btn}>
                  <CustomButton type="button" onClick={() => setOpen(false)}>
                    Cancel
                  </CustomButton>
                </div>
              </DialogActions>
            </Grid>
          </Grid>
        </Dialog>
      </div>
    </MainLayout>
  );
}
