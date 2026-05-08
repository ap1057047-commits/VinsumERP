"use client";
import React, { useEffect, useMemo, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import DashboardLayout from "@/components/DashboardLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

type PreviewResponse = {
  docketDetails?: Array<{
    dwbNo?: string;
    dwbDate?: string;
    origin?: string;
    destination?: string;
    status?: string;
  }>;
  customerInfo?: Array<{
    consignor?: string;
    consignee?: string;
    billCustomer?: string;
  }>;
};

const schema = Yup.object({
  issueToBranch: Yup.string().required("Please select Branch"),
  docketNo: Yup.string()
    .required("Please enter Docket No")
    .matches(/^[A-Za-z0-9-]+$/, "Only letters, numbers and dashes allowed"),
});

export default function DocketReIssuePage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [previewLoading, setPreviewLoading] = useState(false);
  const [preview, setPreview] = useState<PreviewResponse | null>(null);
  const [previewError, setPreviewError] = useState<string | null>(null);

  const summary = useMemo(() => preview?.docketDetails?.[0], [preview]);
  const customer = useMemo(() => preview?.customerInfo?.[0], [preview]);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("DocketReIssue/branches");
        const mapped: Option[] =
          res.data?.map((b: any) => ({
            label: `${b.branchName}`,
            value: b.branchCode,
          })) || [];
        setBranches(mapped);
      } catch (err: any) {
        alert("Error loading branches: " + err.message);
      }
    })();
  }, []);

  const fetchPreview = async (docketNo: string) => {
    setPreview(null);
    setPreviewError(null);

    const trimmed = docketNo.trim();
    if (!trimmed) {
      setPreviewError("Enter a docket number first.");
      return;
    }

    setPreviewLoading(true);
    try {
      const res = await api.get(
        `enquiry/docket/${encodeURIComponent(trimmed)}`
      );
      setPreview(res.data ?? null);
    } catch (err: any) {
      setPreviewError(
        err.response?.data?.error ??
          err.message ??
          "Failed to fetch docket details."
      );
    } finally {
      setPreviewLoading(false);
    }
  };

  const handleSave = async (
    values: { issueToBranch: string; docketNo: string },
    resetForm: () => void
  ) => {
    setLoading(true);
    try {
      await api.post("DocketReIssue/reissue", values);
      alert("Docket Re-Issued Successfully ✅");
      resetForm();
      setPreview(null);
      setPreviewError(null);
    } catch (err: any) {
      alert("Re-Issue failed: " + err.message);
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
            <h2>Docket Re-Issue</h2>
            <p>Re-issue a docket to selected branch</p>
          </div>

          <Formik
            initialValues={{ issueToBranch: "", docketNo: "" }}
            validationSchema={schema}
            onSubmit={async (values, { resetForm }) => {
              await handleSave(values, resetForm);
            }}
          >
            {({ handleSubmit, handleChange, handleBlur, values }) => (
              <Form className={styles.form} onSubmit={handleSubmit}>
                <Grid
                  container
                  rowSpacing={2}
                  columnSpacing={{ xs: 1, sm: 2, md: 2 }}
                  className={styles.Main_grid}
                >
                  {/* Branch Dropdown */}
                  <Grid item xs={12} sm={6} md={3} className={styles.Sub_grid}>
                    <div className={styles.input_div}>
                      <FieldLabel>Branch</FieldLabel>
                      <CustomSelect name="issueToBranch" options={branches} />
                    </div>
                  </Grid>

                  {/* Docket Input */}
                  <Grid item xs={12} sm={6} md={3} className={styles.Sub_grid}>
                    <div className={styles.input_div}>
                      <FieldLabel>Docket No</FieldLabel>
                      <CustomInput
                        name="docketNo"
                        placeholder="Enter Docket No"
                        value={values.docketNo}
                        onChange={(event) => {
                          setPreview(null);
                          setPreviewError(null);
                          handleChange(event);
                        }}
                        onBlur={handleBlur}
                      />
                    </div>
                  </Grid>

                  {/* Show Button */}
                  <Grid item xs={12} sm={6} md={2} className={styles.Sub_grid}>
                    <div className={styles.actionsRow}>
                      <CustomButton
                        type="button"
                        size="small"
                        disabled={previewLoading || !values.docketNo.trim()}
                        onClick={() => fetchPreview(values.docketNo)}
                      >
                        {previewLoading ? "Loading..." : "Show"}
                      </CustomButton>
                    </div>
                  </Grid>

                  {/* Save Button */}
                  <Grid item xs={12} sm={6} md={2} className={styles.Sub_grid}>
                    <div className={styles.actionsRow}>
                      <CustomButton type="submit" size="small">
                        Save
                      </CustomButton>
                    </div>
                  </Grid>
                </Grid>

                {previewError && (
                  <div
                    style={{
                      marginTop: "1rem",
                      color: "#d32f2f",
                      fontWeight: 500,
                    }}
                  >
                    {previewError}
                  </div>
                )}

                {summary && (
                  <div
                    className={styles.sectionCard}
                    style={{ marginTop: "1rem" }}
                  >
                    <h3 style={{ marginBottom: "0.75rem" }}>Preview</h3>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Docket No:</strong> {summary.dwbNo ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Booking Date:</strong> {summary.dwbDate ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Origin:</strong> {summary.origin ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Destination:</strong>{" "}
                      {summary.destination ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Status:</strong> {summary.status ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Consignor:</strong>{" "}
                      {customer?.consignor ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Consignee:</strong>{" "}
                      {customer?.consignee ?? "-"}
                    </div>
                    <div style={{ marginBottom: "0.5rem" }}>
                      <strong>Bill Customer:</strong>{" "}
                      {customer?.billCustomer ?? "-"}
                    </div>
                  </div>
                )}
              </Form>
            )}
          </Formik>
        </div>
      </div>
    </DashboardLayout>
  );
}
