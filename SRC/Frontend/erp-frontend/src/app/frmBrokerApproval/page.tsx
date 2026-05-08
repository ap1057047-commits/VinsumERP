"use client";
import React, { useState, useEffect } from "react";
import { Grid, Dialog, DialogTitle, DialogContent, DialogActions } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import api from "@/lib/api";
import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import styles from "./style.module.css";

interface BrokerForm {
  id: number;
  requestDate: string;
  branch: string;
  brokerName: string;
  address: string;
  mobileNo: string;
  emailId: string;
  remarks: string;
}

const schema = Yup.object().shape({
  remarks: Yup.string()
    .trim()
    .required("Remarks are required")
    .min(3, "Minimum 3 characters")
    .max(250, "Maximum 250 characters"),
});

export default function BrokerApprovalPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [selected, setSelected] = useState<any>(null);
  const [dialogOpen, setDialogOpen] = useState(false);

  const fetchData = async () => {
    setLoading(true);
    try {
      const res = await api.get("/BrokerApproval/pending-requests");
      setRows(res.data?.data || res.data || []);
    } catch (err) {
      console.error("Error fetching brokers:", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const handleApprove = async (values: BrokerForm) => {
    setLoading(true);
    try {
      const res = await api.post("/BrokerApproval/approve", JSON.stringify(values.id), {
        headers: { "Content-Type": "application/json" },
      });
      alert(res.data?.message || "Broker approved successfully");
      setDialogOpen(false);
      fetchData();
    } catch (err) {
      alert("Approval failed");
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleReject = async (values: BrokerForm) => {
    setLoading(true);
    try {
      const res = await api.post("/BrokerApproval/reject", JSON.stringify(values.id), {
        headers: { "Content-Type": "application/json" },
      });
      alert(res.data?.message || "Broker rejected successfully");
      setDialogOpen(false);
      fetchData();
    } catch (err) {
      alert("Rejection failed");
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleRowClick = (row: any) => {
    setSelected(row);
    setDialogOpen(true);
  };

  return (
    <MainLayout heading="Broker Approval">
      {loading && <Loader />}
      <div className="p-6">
        <Grid container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
          <Grid size={{ xs: 12 }}>
            <FieldLabel>Pending Broker Requests</FieldLabel>
            <Datatabel Rowdata={rows} onRowClick={handleRowClick} />
          </Grid>
        </Grid>

        <Dialog
          open={dialogOpen}
          onClose={() => setDialogOpen(false)}
          maxWidth="md"
          fullWidth
        >
          <DialogTitle>Broker Details</DialogTitle>
          <DialogContent dividers>
            {selected && (
              <Formik<BrokerForm>
                initialValues={{
                  id: selected.id || 0,
                  requestDate: selected.requestDate || "",
                  branch: selected.branch || "",
                  brokerName: selected.brokerName || "",
                  address: selected.address || "",
                  mobileNo: selected.mobileNo || "",
                  emailId: selected.emailId || "",
                  remarks: "",
                }}
                validationSchema={schema}
                onSubmit={handleApprove}
              >
                {({ handleSubmit, values }) => (
                  <Form onSubmit={handleSubmit}>
                    <Grid container rowSpacing={2} columnSpacing={{ xs: 1, sm: 2, md: 2 }}>
                      {[
                        { label: "Request Date", name: "requestDate" },
                        { label: "Branch", name: "branch" },
                        { label: "Broker Name", name: "brokerName" },
                        { label: "Address", name: "address" },
                        { label: "Mobile No", name: "mobileNo" },
                        { label: "Email ID", name: "emailId" },
                      ].map((f, i) => (
                        <Grid size={{ xs: 12, sm: 6, md: 3 }} key={i}>
                          <div className={styles.input_div}>
                            <FieldLabel>{f.label}</FieldLabel>
                            <CustomInput
                              name={f.name}
                              value={(values as any)[f.name]}
                              disabled
                              sizes="medium"
                            />
                          </div>
                        </Grid>
                      ))}

                      <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                        <div className={styles.input_div}>
                          <FieldLabel>Remarks</FieldLabel>
                          <CustomInput name="remarks" sizes="medium" />
                        </div>
                      </Grid>
                    </Grid>

                    <DialogActions>
                      <div className={styles.Btndiv}>
                        <CustomButton type="submit" sizes="medium">
                          Approve
                        </CustomButton>
                      </div>
                      <div className={styles.Reset_btn}>
                        <CustomButton
                          type="button"
                          sizes="medium"
                          onClick={() => handleReject(values)}
                        >
                          Reject
                        </CustomButton>
                      </div>
                    </DialogActions>
                  </Form>
                )}
              </Formik>
            )}
          </DialogContent>
        </Dialog>
      </div>
    </MainLayout>
  );
}
