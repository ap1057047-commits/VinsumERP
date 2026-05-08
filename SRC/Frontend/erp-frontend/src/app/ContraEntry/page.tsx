"use client";
import React, { useState, useEffect } from "react";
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
import { log } from "console";

type Option = { label: string; value: string };

const schema = Yup.object({
  finYear: Yup.string().required("Select Financial Year"),
  docType: Yup.string().required("Select Document Type"),
  docDate: Yup.string().required("Select Document Date"),
  amount: Yup.number().required("Enter Amount").positive(),
  debitAcc: Yup.string().required("Select Debit Account"),
  creditAcc: Yup.string().required("Select Credit Account"),
  narration: Yup.string().required("Enter Narration"),
  payType: Yup.string().nullable(),
  chqNo: Yup.string().when("creditAcc", {
    is: (val: string) => val && !val.toUpperCase().includes("CASH"),
    then: (schema) => schema.required("Cheque/Ref No required"),
  }),
  chqDate: Yup.string().when("creditAcc", {
    is: (val: string) => val && !val.toUpperCase().includes("CASH"),
    then: (schema) => schema.required("Cheque/Ref Date required"),
  }),
});

export default function ContraEntryPage() {
  const [loading, setLoading] = useState(false);
  const [finYears, setFinYears] = useState<Option[]>([]);
  const [debitAccounts, setDebitAccounts] = useState<Option[]>([]);
  const [creditAccounts, setCreditAccounts] = useState<Option[]>([]);
  console.log("finYears>>", finYears);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("ContraEntry/financial-years");
        const mapped = res.data.map((b: any) => ({
          label: b.financialYear,
          value: b.value,
        }));
        setFinYears(mapped || []);
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("ContraEntry/accounts");
        const mapped = res.data.map((b: any) => ({
          label: b.accountDesc,
          value: b.accountCode,
        }));
        setDebitAccounts(mapped || []);
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const fetchCreditAccounts = async (event: any) => {
    const debitValue = event?.target?.value;
    console.log("fetchCreditAccounts >>", debitValue);

    try {
      const res = await api.get(`/ContraEntry/credit-accounts/${debitValue}`);
      const mapped = res.data.map((b: any) => ({
        label: b.accountDesc,
        value: b.accountCode,
      }));
      setCreditAccounts(mapped || []);
    } catch (err: any) {
      console.error("Credit accounts error:", err.message);
    }
  };
  const handleSubmit = async (
    values: any,
    { resetForm }: { resetForm: () => void }
  ) => {
    setLoading(true);
    try {
      const res = await api.post("ContraEntry/transfer", values);
      resetForm();
      alert(
        `Document No: ${res.data.documentNo}, Fund transferred successfully!`
      );
    } catch (err: any) {
      alert("Error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Contra Entry">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            finYear: "",
            docType: "",
            docDate: "",
            amount: "",
            debitAcc: "",
            creditAcc: "",
            payType: "",
            chqNo: "",
            chqDate: "",
            narration: "",
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={4}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Financial Year</FieldLabel>
                  <CustomSelect
                    name="finYear"
                    options={finYears}
                    sizes="medium"
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Doc Type</FieldLabel>
                  <CustomSelect
                    name="docType"
                    options={[
                      { label: "Cash Withdrawal", value: "GLCW" },
                      { label: "Bank Contra/Transfer", value: "GLBC" },
                      { label: "Cash Deposit", value: "GLCD" },
                    ]}
                    sizes="medium"
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Doc Date</FieldLabel>
                  <CustomDatePicker name="docDate" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Amount</FieldLabel>
                  <CustomInput name="amount" sizes="medium" type="number" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Debit Account</FieldLabel>
                  <CustomSelect
                    name="debitAcc"
                    options={debitAccounts}
                    sizes="medium"
                    onChange={(val: any) => {
                      fetchCreditAccounts(val);
                    }}
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Credit Account</FieldLabel>
                  <CustomSelect
                    name="creditAcc"
                    options={creditAccounts}
                    sizes="medium"
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Pay Type</FieldLabel>
                  <CustomSelect
                    name="payType"
                    options={[
                      { label: "NEFT", value: "N" },
                      { label: "Cheque", value: "C" },
                      { label: "IMPS", value: "I" },
                      { label: "RTGS", value: "R" },
                    ]}
                    sizes="medium"
                  />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>
                    {values.payType === "N"
                      ? "NEFT Number"
                      : values.payType === "C"
                      ? "Cheque No"
                      : values.payType === "I"
                      ? "IMPS No"
                      : values.payType === "R"
                      ? "RTGS No"
                      : "Ref No"}
                  </FieldLabel>
                  <CustomInput name="chqNo" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>
                    {values.payType === "N"
                      ? "NEFT Date"
                      : values.payType === "C"
                      ? "Cheque Date"
                      : values.payType === "I"
                      ? "IMPS Date"
                      : values.payType === "R"
                      ? "RTGS Date"
                      : "Ref Date"}
                  </FieldLabel>
                  <CustomDatePicker name="chqDate" sizes="medium" />
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2.9 }}
                >
                  <FieldLabel>Narration</FieldLabel>
                  <CustomInput name="narration" sizes="medium" />
                </Grid>
              </Grid>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                style={{marginTop:"40px"}}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Btndiv}
                  size={{ xs: 12, sm: 12, md: 10.7 }}
                />
                <Grid
                  className={styles.Btndiv}
                  size={{ xs: 12, sm: 12, md: 1 }}
                >
                  <CustomButton type="submit" sizes="medium">
                    Submit
                  </CustomButton>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
