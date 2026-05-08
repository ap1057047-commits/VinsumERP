"use client";
import React, { useState } from "react";
import { Grid, Dialog, DialogTitle, DialogContent } from "@mui/material";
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
  level: Yup.string().required("Approval level required"),
});

export default function ConvenienceApproval() {
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [details, setDetails] = useState<any | null>(null);
  const [open, setOpen] = useState(false);

  const levels = [
    { label: "Level 1", value: "L1" },
    { label: "Level 2", value: "L2" },
    { label: "Level 3", value: "L3" },
    { label: "Level 4", value: "L4" },
  ];

  const fetchRequests = async (values: { level: string }) => {
    setLoading(true);
    try {
      const res = await api.get(`/ConvenienceApproval/pending-requests`, {
        params: { level: values.level },
      });
      setRows(res.data?.data || []);
    } catch {
      alert("Failed to fetch requests");
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async (row: any) => {
    setLoading(true);
    try {
      await api.post(`/ConvenienceApproval/approve`, {
        requestNo: row.requestNo,
        userCode: "1186",
        remarks: "Approved via UI",
        level: row.level,
      });
      alert("Approved successfully");
      fetchRequests({ level: row.level });
    } catch {
      alert("Approval failed");
    } finally {
      setLoading(false);
    }
  };

  const handleReject = async (row: any) => {
    setLoading(true);
    try {
      await api.post(`/ConvenienceApproval/reject`, {
        requestNo: row.requestNo,
        userCode: "1186",
        remarks: "Rejected via UI",
        level: row.level,
      });
      alert("Rejected successfully");
      fetchRequests({ level: row.level });
    } catch {
      alert("Rejection failed");
    } finally {
      setLoading(false);
    }
  };

  const handleDetails = async (requestNo: string) => {
    setLoading(true);
    try {
      const res = await api.get(
        `/ConvenienceApproval/request-details/${requestNo}`
      );
      setDetails(res.data?.data);
      setOpen(true);
    } catch {
      alert("Failed to load details");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Convenience Approvals">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ level: "" }}
          validationSchema={schema}
          onSubmit={fetchRequests}
        >
          {({ handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Approval Level</FieldLabel>
                    <CustomSelect
                      name="level"
                      options={levels}
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Requests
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
                <FieldLabel>Approval Requests</FieldLabel>
                <Datatabel
                  Rowdata={rows.map((row) => ({
                    ...row,
                    Details: (
                      <div className={styles.Btndiv1}>
                        <CustomButton
                          sizes="small"
                          variant="text"
                          onClick={() => handleDetails(row.requestNo)}
                        >
                          View
                        </CustomButton>
                      </div>
                    ),
                    Approve: (
                      <div className={styles.Btndiv}>
                        <CustomButton
                          sizes="small"
                          onClick={() => handleApprove(row)}
                        >
                          Approve
                        </CustomButton>
                      </div>
                    ),
                    Reject: (
                      <div className={styles.Reset_btn}>
                        <CustomButton
                          sizes="small"
                          variant="text"
                          onClick={() => handleReject(row)}
                        >
                          Reject
                        </CustomButton>
                      </div>
                    ),
                  }))}
                />
              </div>
            </Grid>
          </Grid>
        )}
      </div>

      <Dialog
        open={open}
        onClose={() => setOpen(false)}
        maxWidth="md"
        fullWidth
      >
        <DialogTitle>Request Details</DialogTitle>
        <DialogContent dividers>
          {details ? (
            <>
              <Grid
                container
                spacing={2}
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                style={{ marginTop: 32 }}
              >
                {Object.entries(details).map(([key, value]) => {
                  if (
                    key === "expenses" &&
                    Array.isArray(value) &&
                    value.length > 0
                  ) {
                    return (
                      <Grid
                        size={{ xs: 12, sm: 12, md: 12 }}
                        key={key}
                        style={{ marginTop: "42px" }}
                        className={styles.Sub_grid}
                      >
                        <h4 style={{ marginBottom: 10, color: "#000" }}>
                          Expense Details
                        </h4>
                        <Datatabel
                          Rowdata={value.map((v: any) => ({ ...v }))}
                        />
                      </Grid>
                    );
                  } else if (typeof value !== "object") {
                    return (
                      <Grid size={{ xs: 12, sm: 12, md: 12 }} key={key}>
                        <strong>{key}:</strong> {String(value)}
                      </Grid>
                    );
                  } else {
                    return null;
                  }
                })}
              </Grid>
              <Grid
                container
                spacing={2}
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                style={{ marginTop: 32 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 10 }} />

                <Grid size={{ xs: 12, sm: 12, md: 2 }}>
                  <div style={{ textAlign: "right", marginTop: 20 }}>
                    <div className={styles.Reset_btn}>
                      <CustomButton
                        sizes="medium"
                        onClick={() => setOpen(false)}
                      >
                        Close
                      </CustomButton>
                    </div>
                  </div>
                </Grid>
              </Grid>
            </>
          ) : (
            <p>No details found.</p>
          )}
        </DialogContent>
      </Dialog>
    </MainLayout>
  );
}
