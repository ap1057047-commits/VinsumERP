"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import DashboardLayout from "@/components/DashboardLayout";

import api from "@/lib/api";
import styles from "./style.module.css";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

const schema = Yup.object({
  docketNo: Yup.string()
      .required("Enter DWB No")
      .matches(/^[A-Za-z0-9-]+$/, "Invalid DWB No format"),
});

export default function DocketDeletePage() {
  const [loading, setLoading] = useState(false);
  const [docketData, setDocketData] = useState<any>(null);
  const [infoMessage, setInfoMessage] = useState<string | null>(null);
  const [deleteReason, setDeleteReason] = useState("");

  const handleSearch = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get(`/DocketDeleteOpr/docket/${values.docketNo}`);
      setDocketData(res.data);
      setInfoMessage(res.data?.message || null);
      setDeleteReason("");
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!docketData) return;
    if (docketData.isDeleted) {
      alert("This docket is already marked as deleted.");
      return;
    }

    if (!window.confirm(`Delete docket ${docketData.docketNo}? This action cannot be undone.`)) {
      return;
    }

    setLoading(true);
    try {
      const res = await api.delete(`/DocketDeleteOpr/docket/${docketData.docketNo}`, {
        params: deleteReason ? { reason: deleteReason } : undefined,
      });
      alert(res.data?.message || "Docket Deleted Successfully ✅");
      setDocketData(null);
      setDeleteReason("");
      setInfoMessage(null);
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      {loading && <Loader />}
      <div className="p-6">
        <div className={styles.sectionCard}>
          <div className={styles.sectionHeader}>
            <h2>Docket Delete Operation</h2>
            <p>Search a DWB and delete if required</p>
          </div>
        <Formik
          initialValues={{ docketNo: "" }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                  
                  <FieldLabel>DWB No</FieldLabel>
                  <CustomInput name="docketNo"  />
                </div>
                </Grid>


                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.actionsRow}>
                    <CustomButton type="submit" size="small">Search</CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
        </div>

      {docketData && (
  <div className="mt-6">
    <h3 className="font-bold mb-3">Docket Details</h3>
    {infoMessage && (
      <div className="mb-4 rounded border border-amber-300 bg-amber-50 p-3 text-sm text-amber-800">
        {infoMessage}
      </div>
    )}
    <Grid container spacing={2}>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Docket No:</strong> {docketData.docketNo}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Date:</strong> {docketData.docketDate}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>From:</strong> {docketData.from}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>To:</strong> {docketData.to}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Mode:</strong> {docketData.mode}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Basis:</strong> {docketData.basis}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Bill Customer:</strong> {docketData.billCustomer}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Delivery Customer:</strong> {docketData.deliveryCustomer}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Total Pcs:</strong> {docketData.totalPcs}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Charge Weight:</strong> {docketData.chargeWeight}
      </Grid>
      <Grid size={{ xs: 12, sm: 12, md: 2 }}>
        <strong>Delivery Time:</strong> {docketData.deliveryTime}
      </Grid>
    </Grid>

    <div className="mt-4">
      <h4 className="font-semibold mb-2">Invoice Details</h4>
      <Datatabel Rowdata={docketData.invoiceDetails || []} />
    </div>

    {!docketData.isDeleted && (
      <div className="mt-4">
        <FieldLabel>Reason (optional)</FieldLabel>
        <textarea
          value={deleteReason}
          onChange={(e) => setDeleteReason(e.target.value)}
          rows={3}
          className="w-full rounded border border-gray-300 p-2 text-sm"
          placeholder="Provide a short reason for deleting this docket"
        />
      </div>
    )}

    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }} style={{ marginTop: "20px" }}>
      <div className={styles.actionsRowSingle}>
        <CustomButton
          onClick={handleDelete}
          size="small"
          disabled={loading || docketData.isDeleted}
        >
          Delete Docket
        </CustomButton>
      </div>
    </Grid>
  </div>
)}

      </div>
    </DashboardLayout>
  );
}
