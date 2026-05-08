"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomFileUpload from "@/components/Uiparts/CustomFileUploader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string | number };

type BranchReqRow = {
  id: number;
  requestDate: string;
  branch: string;
  zone: string;
  requestRaisedBy: string;
  requirement: string;
  quantity: number;
  tat: string;
  reasonOfRequirement: string;
  lastServiceAndPurchase: string;
  quotation1: number;
  quotation2: number;
  quotation3: number;
  branchQuotationFile1?: string;
  branchQuotationFile2?: string;
  branchQuotationFile3?: string;
  remarks: string;
  status: string;
};

const schema = Yup.object({
  requestDate: Yup.string().required("Required"),
  branch: Yup.string().required("Required"),
  zone: Yup.string().required("Required"),
  requestRaisedBy: Yup.string().required("Required"),
  requirementId: Yup.number()
    .typeError("Select requirement")
    .required("Required"),
  quantity: Yup.number()
    .typeError("Enter quantity")
    .integer("Invalid")
    .min(1, "Min 1")
    .required("Required"),
  tat: Yup.string().required("Required"),
  reasonOfRequirement: Yup.string().required("Required"),
  lastServiceAndPurchase: Yup.string().required("Required"),
  quotation1: Yup.number()
    .typeError("Enter amount")
    .min(0, "Invalid")
    .required("Required"),
  quotation2: Yup.number().typeError("Enter amount").min(0, "Invalid"),
  quotation3: Yup.number().typeError("Enter amount").min(0, "Invalid"),
  remarks: Yup.string().required("Required"),
});

export default function BranchRequirementPage() {
  const [loading, setLoading] = useState(false);
  const [branchCode, setBranchCode] = useState<string>("");
  const [branchName, setBranchName] = useState<string>("");
  const [zone, setZone] = useState<string>("");
  const [requirements, setRequirements] = useState<Option[]>([]);
  const [rows, setRows] = useState<BranchReqRow[]>([]);
  const [page, setPage] = useState(0);
  const [pageSize] = useState(10);
  const [total, setTotal] = useState(0);
  const [userCode, setUserCode] = useState<string>("");

  useEffect(() => {
    const bc = sessionStorage.getItem("BranchCode") || "";
    const uc = sessionStorage.getItem("UserCode") || "";
    setBranchCode(bc);
    setUserCode(uc);
  }, []);

  useEffect(() => {
    (async () => {
      setLoading(true);
      try {
        const b = await api.get(`BranchRequirement/branch/${branchCode}`);
        const z = await api.get(`BranchRequirement/zone/${branchCode}`);
        setBranchName(b?.data?.data?.branchName || "");
        setZone(z?.data?.data || "");
      } finally {
        setLoading(false);
      }
    })();
  }, [branchCode]);

  useEffect(() => {
    (async () => {
      setLoading(true);
      try {
        const res = await api.get("BranchRequirement/requirements");
        const opts =
          res?.data?.data?.map((r: any) => ({
            label: r.requirement,
            value: r.requirementId,
          })) || [];
        setRequirements(opts);
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  const fetchGrid = async (p = 0) => {
    if (!branchCode) return;
    setLoading(true);
    try {
      const res = await api.get(
        `BranchRequirement/branch-requirements/${branchCode}`,
        {
          params: { pageNumber: p + 1, pageSize },
        }
      );
      setRows(res?.data?.data || []);
      const countHeader = res?.headers?.["x-total-count"];
      setTotal(
        countHeader
          ? Number(countHeader)
          : (res?.data?.data?.length || 0) + p * pageSize
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchGrid(page);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [branchCode, page]);

  const handleSubmit = async (values: any, withFiles: boolean) => {
    setLoading(true);
    try {
      if (withFiles) {
        const fd = new FormData();
        fd.append("RequestDate", values.requestDate);
        fd.append("Branch", values.branch);
        fd.append("Zone", values.zone);
        fd.append("RequestRaisedBy", values.requestRaisedBy);
        fd.append("RequirementId", String(values.requirementId));
        fd.append("Quantity", String(values.quantity));
        fd.append("TAT", values.tat);
        fd.append("ReasonOfRequirement", values.reasonOfRequirement);
        fd.append("LastServiceAndPurchase", values.lastServiceAndPurchase);
        fd.append("Quotation1", String(values.quotation1 ?? 0));
        fd.append("Quotation2", String(values.quotation2 ?? 0));
        fd.append("Quotation3", String(values.quotation3 ?? 0));
        if (values.branchQuotationFile1)
          fd.append("BranchQuotationFile1", values.branchQuotationFile1);
        if (values.branchQuotationFile2)
          fd.append("BranchQuotationFile2", values.branchQuotationFile2);
        if (values.branchQuotationFile3)
          fd.append("BranchQuotationFile3", values.branchQuotationFile3);
        fd.append("Remarks", values.remarks);
        fd.append("UserCode", userCode || "");
        const res = await api.post("/BranchRequirement/save-with-files", fd, {
          headers: { "Content-Type": "multipart/form-data" },
        });
        alert(res?.data?.message || "Saved");
      } else {
        const payload = {
          requestDate: values.requestDate,
          branch: values.branch,
          zone: values.zone,
          requestRaisedBy: values.requestRaisedBy,
          requirementId: Number(values.requirementId),
          quantity: Number(values.quantity),
          tat: values.tat,
          reasonOfRequirement: values.reasonOfRequirement,
          lastServiceAndPurchase: values.lastServiceAndPurchase,
          quotation1: Number(values.quotation1 ?? 0),
          quotation2: Number(values.quotation2 ?? 0),
          quotation3: Number(values.quotation3 ?? 0),
          branchQuotationFile1: "",
          branchQuotationFile2: "",
          branchQuotationFile3: "",
          remarks: values.remarks,
          userCode: userCode || "",
        };
        const res = await api.post("/BranchRequirement/save", payload, {
          headers: { "Content-Type": "application/json" },
        });
        alert(res?.data?.message || "Saved");
      }
      await fetchGrid(page);
    } catch (e: any) {
      alert(e?.response?.data?.message || "Save failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Branch Requirement">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          enableReinitialize
          initialValues={{
            requestDate: new Date().toISOString().slice(0, 10),
            branch: branchName || "",
            zone: zone || "",
            requestRaisedBy: userCode || "",
            requirementId: "",
            quantity: "",
            tat: "",
            reasonOfRequirement: "",
            lastServiceAndPurchase: "",
            quotation1: "",
            quotation2: "",
            quotation3: "",
            branchQuotationFile1: null as File | null,
            branchQuotationFile2: null as File | null,
            branchQuotationFile3: null as File | null,
            remarks: "",
          }}
          validationSchema={schema}
          onSubmit={async (v) => handleSubmit(v, true)}
        >
          {({ handleSubmit, setFieldValue, values }) => (
            <Form className={styles?.form} onSubmit={handleSubmit}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Request Date</FieldLabel>
                    <CustomInput
                      name="requestDate"
                      type="date"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomInput name="branch" sizes="medium" disabled />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Zone</FieldLabel>
                    <CustomInput name="zone" sizes="medium" disabled />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Request Raised By</FieldLabel>
                    <CustomInput
                      name="requestRaisedBy"
                      sizes="medium"
                      disabled
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Requirement</FieldLabel>
                    <CustomSelect
                      name="requirementId"
                      sizes="medium"
                      options={requirements}
                      onChange={(opt: any) =>
                        setFieldValue("requirementId", opt?.value ?? "")
                      }
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quantity</FieldLabel>
                    <CustomInput name="quantity" type="number" sizes="medium" />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>TAT</FieldLabel>
                    <CustomInput name="tat" type="date" sizes="medium" />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Reason of Requirement</FieldLabel>
                    <CustomInput name="reasonOfRequirement" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Last Service & Purchase</FieldLabel>
                    <CustomInput
                      name="lastServiceAndPurchase"
                      type="date"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2.9 }}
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
                rowSpacing={4}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
                style={{ marginTop: "32px" }}
              >
                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 1</FieldLabel>
                    <CustomInput
                      name="quotation1"
                      type="number"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation File 1</FieldLabel>
                    <CustomFileUpload
                      name="branchQuotationFile1"
                      sizes="medium"
                      accept="image/*,application/pdf"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 2</FieldLabel>
                    <CustomInput
                      name="quotation2"
                      type="number"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation File 2</FieldLabel>
                    <CustomFileUpload
                      name="branchQuotationFile2"
                      sizes="medium"
                      accept="image/*,application/pdf"
                    />
                  </div>
                </Grid>
                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation 3</FieldLabel>
                    <CustomInput
                      name="quotation3"
                      type="number"
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 6, md: 5.8 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Quotation File 3</FieldLabel>
                    <CustomFileUpload
                      name="branchQuotationFile3"
                      sizes="medium"
                      accept="image/*,application/pdf"
                    />
                  </div>
                </Grid>
              </Grid>

              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
                style={{ marginTop: "32px" }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 9.7 }} />
                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save With Files
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="button" sizes="medium">
                      Save (JSON)
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <Grid
          container
          rowSpacing={2}
          columnSpacing={{ xs: 1, sm: 2, md: 1 }}
          className={styles.Main_grid}
          style={{ marginTop: 20 }}
        >
          <Grid size={{ xs: 12 }} className={styles.Sub_grid}>
            <div className={styles.input_div}>
              <FieldLabel>Branch Requirements</FieldLabel>
              <Datatabel
                Rowdata={rows}
                page={page}
                pageSize={pageSize}
                total={total}
                onPageChange={(p) => setPage(p)}
              />
            </div>
          </Grid>
        </Grid>
      </div>
    </MainLayout>
  );
}
