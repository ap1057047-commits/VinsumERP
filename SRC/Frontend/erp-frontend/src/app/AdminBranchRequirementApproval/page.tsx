"use client";
import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid, MenuItem, Select } from "@mui/material";

import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomFileUpload from "@/components/Uiparts/CustomFileUploader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import styles from "./style.module.css";
import api from "@/lib/api";

interface ApprovalForm {
  requestID: string;
  branch: string;
  zone: string;
  requirement: string;
  reason: string;
  quantity: string;
  adminTAT: string;
  adminPriority: string;
  adminQuot1: string;
  adminQuot2: string;
  adminQuot3: string;
  savings: string;
  lrNo: string;
  remarks: string;
  adminFile1?: File | null;
  adminFile2?: File | null;
  adminFile3?: File | null;
  requestDate?: string;
  raisedBy?: string;
}

const schema = Yup.object().shape({
  requestID: Yup.string().required("Request ID is required"),
  quantity: Yup.string().matches(/^[0-9]+$/, "Quantity must be numeric"),
  adminTAT: Yup.string().required("Admin TAT is required"),
  adminPriority: Yup.string().required("Priority is required"),
  adminQuot1: Yup.string().required("Quotation 1 is required"),
  savings: Yup.string().matches(/^[0-9]*$/, "Savings must be numeric"),
  lrNo: Yup.string().required("LR No is required"),
});

export default function AdminBranchRequirementApprovalPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [selected, setSelected] = useState<any>(null);
  const [message, setMessage] = useState("");
  const [status, setStatus] = useState("PENDING");

  const fetchData = async (st: string) => {
    setLoading(true);
    try {
      const res = await api.get(
        `AdminBranchRequirementApproval/requirements?requestStatus=${st}`
      );
      setRows(res.data?.data || []);
    } catch (err: any) {
      setMessage("Failed to fetch data");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData(status);
  }, [status]);

  const submitDecision = async (
    values: ApprovalForm,
    action: "APPROVE" | "REJECT"
  ) => {
    const formData = new FormData();
    Object.entries(values).forEach(([k, v]) => {
      if (v !== null && v !== undefined) formData.append(k, v as any);
    });
    formData.append("action", action);

    setLoading(true);
    try {
      const res = await api.post(
        "AdminBranchRequirementApproval/approve",
        formData,
        {
          headers: { "Content-Type": "multipart/form-data" },
        }
      );
      setMessage(res.data?.message || "");
      setSelected(null);
      fetchData(status);
    } finally {
      setLoading(false);
    }
  };

  const handleRowClick = async (row: any) => {
    setLoading(true);
    try {
      const res = await api.get(
        `/AdminBranchRequirementApproval/requirements/${row.requestId}`
      );
      const details = res.data?.data;
      setSelected(details || row);
    } finally {
      setLoading(false);
    }
  };

  const exportExcel = async () => {
    try {
      const res = await api.get(
        `/AdminBranchRequirementApproval/export?requestStatus=${status}`,
        { responseType: "blob" }
      );
      const blob = new Blob([res.data], {
        type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
      });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", `BranchRequirement_${status}.xlsx`);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch {
      setMessage("Failed to export Excel");
    }
  };

  const downloadFile = async (
    requestId: number,
    fileType: string,
    fileName: string
  ) => {
    try {
      const res = await api.get(
        `/AdminBranchRequirementApproval/download-file?requestId=${requestId}&fileType=${fileType}`,
        { responseType: "blob" }
      );
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", fileName);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch {
      setMessage("File download failed");
    }
  };

  return (
    <MainLayout heading="Branch Requirement Approval">
      {loading && <Loader />}
      <div className="p-6">
        {message && (
          <div style={{ background: "yellow", padding: 8, marginBottom: 12 }}>
            {message}
          </div>
        )}

        <Grid
          container
          rowSpacing={2}
          columnSpacing={{ xs: 1, sm: 2, md: 1 }}
          className={styles.Main_grid}
        >
          <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
            <div className={styles.input_div}>
              <FieldLabel>Status</FieldLabel>
              <Select
                value={status}
                onChange={(e) => setStatus(e.target.value)}
              >
                <MenuItem value="PENDING">Pending</MenuItem>
                <MenuItem value="APPROVED">Approved</MenuItem>
                <MenuItem value="REJECTED">Rejected</MenuItem>
              </Select>
            </div>
          </Grid>
          <Grid size={{ xs: 12, sm: 6, md: 2.9 }} className={styles.Sub_grid}>
            <div className={styles.Btndiv}>
              <FieldLabel>
                <span> </span>
              </FieldLabel>

              <CustomButton onClick={exportExcel} sizes="medium">
                Export to Excel
              </CustomButton>
            </div>
          </Grid>
        </Grid>

        <Grid
          container
          className={styles.Main_grid}
          rowSpacing={2}
          columnSpacing={{ xs: 1, sm: 2, md: 1 }}
          style={{ marginTop: 12 }}
        >
          <Grid size={{ xs: 12 }} className={styles.Sub_grid}>
            <div className={styles.input_div}>
              <FieldLabel>Requests</FieldLabel>
              <Datatabel Rowdata={rows} onRowClick={handleRowClick} />
            </div>
          </Grid>
        </Grid>

        {selected && (
          <Formik<ApprovalForm>
            initialValues={{
              requestID: String(selected.RequestID || selected.requestId || ""),
              branch: String(selected.BranchCode || selected.branchCode || ""),
              zone: String(selected.Zone || selected.zone || ""),
              requirement: String(
                selected.Requirement || selected.requirement || ""
              ),
              reason: String(
                selected.ReasonOfRequirement || selected.reason || ""
              ),
              quantity: String(selected.Quantity || selected.quantity || ""),
              adminTAT: String(selected.AdminTAT || ""),
              adminPriority: String(selected.AdminPriority || ""),
              adminQuot1: String(selected.AdminQuotation1 || ""),
              adminQuot2: String(selected.AdminQuotation2 || ""),
              adminQuot3: String(selected.AdminQuotation3 || ""),
              savings: String(selected.Savings || ""),
              lrNo: String(selected.LRNo || ""),
              remarks: String(selected.Remarks || ""),
              requestDate: String(selected.RequestDate || ""),
              raisedBy: String(selected.RaisedBy || ""),
              adminFile1: null,
              adminFile2: null,
              adminFile3: null,
            }}
            validationSchema={schema}
            onSubmit={(values) => submitDecision(values, "APPROVE")}
          >
            {({ handleSubmit, values }) => (
              <Form className={styles?.form} onSubmit={handleSubmit}>
                <Grid
                  container
                  rowSpacing={2}
                  columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                  className={styles.Main_grid}
                  style={{ marginTop: 16 }}
                >
                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Quantity</FieldLabel>
                      <CustomInput name="quantity" sizes="medium" />
                    </div>
                  </Grid>
                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Admin TAT</FieldLabel>
                      <CustomInput name="adminTAT" type="date" sizes="medium" />
                    </div>
                  </Grid>
                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Priority</FieldLabel>
                      <CustomSelect
                        name="adminPriority"
                        sizes="medium"
                        options={[
                          { label: "Select", value: "" },
                          { label: "High", value: "High" },
                          { label: "Medium", value: "Medium" },
                          { label: "Low", value: "Low" },
                        ]}
                      />
                    </div>
                  </Grid>

                  <Grid size={{ xs: 12 }}>
                    <FieldLabel>Admin Quotations</FieldLabel>
                  </Grid>

                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Admin Quotation 1</FieldLabel>
                      <CustomInput name="adminQuot1" sizes="medium" />
                      <CustomFileUpload
                        name="adminFile1"
                        sizes="medium"
                        accept="image/*,application/pdf"
                      />
                      <div className={styles.Btndiv}>
                        <CustomButton
                          type="button"
                          sizes="small"
                          onClick={() =>
                            downloadFile(
                              Number(selected.requestID),
                              "AdminQuot1",
                              "Admin_Quotation1.pdf"
                            )
                          }
                        >
                          Download Quot 1
                        </CustomButton>
                      </div>
                    </div>
                  </Grid>

                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Admin Quotation 2</FieldLabel>
                      <CustomInput name="adminQuot2" sizes="medium" />
                      <CustomFileUpload
                        name="adminFile2"
                        sizes="medium"
                        accept="image/*,application/pdf"
                      />
                      <div className={styles.Btndiv}>
                        <CustomButton
                          type="button"
                          sizes="small"
                          onClick={() =>
                            downloadFile(
                              Number(selected.requestID),
                              "AdminQuot2",
                              "Admin_Quotation2.pdf"
                            )
                          }
                        >
                          Download Quot 2
                        </CustomButton>
                      </div>
                    </div>
                  </Grid>

                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Admin Quotation 3</FieldLabel>
                      <CustomInput name="adminQuot3" sizes="medium" />
                      <CustomFileUpload
                        name="adminFile3"
                        sizes="medium"
                        accept="image/*,application/pdf"
                      />
                      <div className={styles.Btndiv}>
                        <CustomButton
                          type="button"
                          sizes="small"
                          onClick={() =>
                            downloadFile(
                              Number(selected.requestID),
                              "AdminQuot3",
                              "Admin_Quotation3.pdf"
                            )
                          }
                        >
                          Download Quot 3
                        </CustomButton>
                      </div>
                    </div>
                  </Grid>

                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>Savings</FieldLabel>
                      <CustomInput name="savings" sizes="medium" />
                    </div>
                  </Grid>
                  <Grid
                    size={{ xs: 12, sm: 6, md: 2.9 }}
                    className={styles.Sub_grid}
                  >
                    <div className={styles.input_div}>
                      <FieldLabel>LR No</FieldLabel>
                      <CustomInput name="lrNo" sizes="medium" />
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
                  className={styles.Main_grid}
                  rowSpacing={2}
                  columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                  style={{ marginTop: 12 }}
                >
                  <Grid size={{ xs: 12, sm: 12, md: 10 }} />
                  <Grid size={{ xs: 12, sm: 12, md: 1 }}>
                    <div className={styles.Btndiv1}>
                      <CustomButton type="submit" sizes="medium">
                        Approve
                      </CustomButton>
                    </div>
                  </Grid>
                  <Grid size={{ xs: 12, sm: 12, md: 1 }}>
                    <div className={styles.Reset_btn}>
                      <CustomButton
                        type="button"
                        sizes="medium"
                        onClick={() => submitDecision(values, "REJECT")}
                      >
                        Reject
                      </CustomButton>
                    </div>
                  </Grid>
                </Grid>
              </Form>
            )}
          </Formik>
        )}
      </div>
    </MainLayout>
  );
}
