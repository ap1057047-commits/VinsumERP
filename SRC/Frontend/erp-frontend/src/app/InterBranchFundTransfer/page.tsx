"use client";
import React, { useEffect, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  finYear: Yup.string().required("Select Financial Year"),
  branch: Yup.string().required("Select Branch"),
  docType: Yup.string().required("Select Document Type"),
  docDate: Yup.string().required("Select Document Date"),
  toBranch: Yup.string().required("Select To Branch"),
  payMode: Yup.string().required("Select Payment Mode"),
  amount: Yup.number().required("Enter Amount").positive(),
  narration: Yup.string().required("Enter Narration"),
  payType: Yup.string().nullable(),
  chqNo: Yup.string().when("payMode", {
    is: (val: string) => val === "BANK",
    then: (s) => s.required("Cheque/Ref No required"),
  }),
  chqDate: Yup.string().when("payMode", {
    is: (val: string) => val === "BANK",
    then: (s) => s.required("Cheque/Ref Date required"),
  }),
});

export default function InterBranchFundTransferPage() {
  const [loading, setLoading] = useState(false);
  const [finYears, setFinYears] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [docTypes, setDocTypes] = useState<Option[]>([]);
  const [banks, setBanks] = useState<Option[]>([]);

  // load dropdowns
  useEffect(() => {
    (async () => {
      try {
        const fy = await api.get("InterBranchFundTransfer/financial-years");
        const br = await api.get("InterBranchFundTransfer/branches");
        const dt = await api.get("InterBranchFundTransfer/doc-types");

        setFinYears(
          fy.data?.map((x: any) => ({ label: x.text, value: x.value })) || []
        );
        setBranches(
          br.data?.map((b: any) => ({ label: b.branchName, value: b.branchCode })) || []
        );
        setDocTypes(
          dt.data?.map((d: any) => ({ label: d.docDetails, value: d.docType })) || []
        );
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handlePayModeChange = async (payMode: string) => {
    try {
      const res = await api.get("InterBranchFundTransfer/banks", {
        params: { payMode },
      });
      setBanks(res.data?.map((x: any) => ({ label: x.desc, value: x.code })) || []);
    } catch (err: any) {
      console.error("Bank load error:", err.message);
    }
  };

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setLoading(true);
    try {
      const res = await api.post("InterBranchFundTransfer/save", values);
      alert(`Document No: ${res.data.docNo}, Fund transferred successfully ✅`);
      resetForm();
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Inter Branch Fund Transfer">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            finYear: "",
            branch: "",
            docType: "",
            docDate: "",
            toBranch: "",
            payMode: "",
            payType: "",
            bank: "",
            chqNo: "",
            chqDate: "",
            amount: "",
            narration: "",
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit} className={styles.Main_grid}>
              <Grid container rowSpacing={2} className={styles.form} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Financial Year</FieldLabel>
                  <CustomSelect name="finYear" options={finYears} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={branches} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Doc Type</FieldLabel>
                  <CustomSelect name="docType" options={docTypes} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Doc Date</FieldLabel>
                  <CustomDatePicker name="docDate" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>To Branch</FieldLabel>
                  <CustomSelect name="toBranch" options={branches} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Pay Mode</FieldLabel>
                  <CustomSelect
                    name="payMode"
                    options={[
                      { label: "Select", value: "" },
                      { label: "BANK", value: "BANK" },
                      { label: "CASH", value: "CASH" },
                    ]}
                    sizes="medium"
                    onChange={(e: any) => {
                      setFieldValue("payMode", e.target.value);
                      handlePayModeChange(e.target.value);
                    }}
                  />
                </Grid>

                {values.payMode === "BANK" && (
                  <>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>Bank</FieldLabel>
                      <CustomSelect name="bank" options={banks} sizes="medium" />
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>Pay Type</FieldLabel>
                      <CustomSelect
                        name="payType"
                        sizes="medium"
                        options={[
                          { label: "NEFT", value: "N" },
                          { label: "Cheque", value: "C" },
                          { label: "IMPS", value: "I" },
                          { label: "RTGS", value: "R" },
                        ]}
                      />
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>
                        {values.payType === "C" ? "Cheque No" :
                         values.payType === "N" ? "NEFT No" :
                         values.payType === "I" ? "IMPS No" :
                         values.payType === "R" ? "RTGS No" : "Ref No"}
                      </FieldLabel>
                      <CustomInput name="chqNo" sizes="medium" />
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>
                        {values.payType === "C" ? "Cheque Date" :
                         values.payType === "N" ? "NEFT Date" :
                         values.payType === "I" ? "IMPS Date" :
                         values.payType === "R" ? "RTGS Date" : "Ref Date"}
                      </FieldLabel>
                      <CustomDatePicker name="chqDate" sizes="medium" />
                    </Grid>
                  </>
                )}

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <FieldLabel>Amount</FieldLabel>
                  <CustomInput name="amount" sizes="medium" type="number" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <FieldLabel>Narration</FieldLabel>
                  <CustomInput name="narration" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
                    </CustomButton>
                  </div>
                </Grid>

              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
