"use client";
import React, { useState, useEffect } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";

export default function RejectVoucherPage() {
  const [branches, setBranches] = useState<any[]>([]);
  const [years, setYears] = useState<any[]>([]);
  const [docNos, setDocNos] = useState<any[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
  const loadData = async () => {
    try {
      const results = await Promise.allSettled([
        api.get("/FinancialGL/branches"),
        api.get("/FinancialGL/years"),
      ]);

      if (results[0].status === "fulfilled") {
        setBranches(results[0].value.data);
      } else {
        console.error("Branches API failed:", results[0].reason);
      }

      if (results[1].status === "fulfilled") {
        setYears(results[1].value.data);
      } else {
        console.error("Years API failed:", results[1].reason);
      }
    } catch (error) {
      console.error("Unexpected error:", error);
    }
  };

  loadData();
}, []);


  const schema = Yup.object({
    branch: Yup.string().required(),
    year: Yup.string().required(),
    docDate: Yup.string().required(),
    docType: Yup.string().required(),
    docNo: Yup.string().required(),
  });

const fetchDocs = async (values: any) => {
  try {
    console.log("fetchDocs called with:", values);

    const res = await api.get(
      `FinancialGL/doc-numbers?branch=${values.branch}&year=${values.year}&date=${values.docDate}&docType=${values.docType}`
    );

    setDocNos(res.data);
  } catch (error) {
    console.error("Error fetching docs:", error);
    setDocNos([]);
  }
};


const showVoucher = async (values: any) => {
  try {
    setLoading(true);

    const res = await api.post("/api/reject-voucher", {
      ...values,
      mode: "show",
    });

    setRows(res.data);
  } catch (error) {
    console.error("Error fetching vouchers:", error);
    setRows([]);
  } finally {
    setLoading(false);
  }
};
const rejectVoucher = async (values: any) => {
  try {
    setLoading(true);

    const res = await api.post("FinancialGL/reject", {
      ...values,
      mode: "reject",
      userCode: "demoUser",
    });

    alert(res.data.message || "Done");
  } catch (error: any) {
    console.error("Error rejecting voucher:", error);
    alert(error.response?.data?.message || "Something went wrong!");
  } finally {
    setLoading(false);
  }
};


  return (
    <MainLayout heading="Reject Voucher">
      {loading && <Loader />}
      <Formik
        initialValues={{
          branch: "",
          year: "",
          docDate: "",
          docType: "",
          docNo: "",
        }}
        validationSchema={schema}
        onSubmit={(v) => showVoucher(v)}
      >
        {({ handleSubmit, values, setFieldValue }) => (
          <Form onSubmit={handleSubmit}>
            <Grid
              container
              rowSpacing={2}
              columnSpacing={{ xs: 1, sm: 2, md: 0.5 }}
              className={styles.Main_grid}
            >
              <Grid size={{ xs: 12, md: 2 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect
                    name="branch"
                    sizes="medium"
                    options={branches}
                  />
                </div>
              </Grid>
              <Grid size={{ xs: 12, md: 2 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>Year</FieldLabel>
                  <CustomSelect name="year" sizes="medium" options={years} />
                </div>
              </Grid>
              <Grid size={{ xs: 12, md: 2 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>Doc Date</FieldLabel>
                  <CustomDatePicker name="docDate" sizes="medium" />
                </div>
              </Grid>
              <Grid size={{ xs: 12, md: 2 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>Doc Type</FieldLabel>
                  <CustomSelect
                    name="docType"
                    sizes="medium"
                    options={[
                      { label: "PAYVOU", value: "PAYVOU" },
                      { label: "RECVOU", value: "RECVOU" },
                      { label: "INVPRE", value: "INVPRE" },
                      { label: "GLCD", value: "GLCD" },
                      { label: "JNLVOU", value: "JNLVOU" },
                    ]}
                    onChange={(e) => {
                      const selectedDocType = (e.target as HTMLInputElement)
                        .value;
                      console.log("fetchDocs called with:", selectedDocType);

                      setFieldValue("docType", selectedDocType);

                      fetchDocs({
                        branch: values.branch,
                        year: values.year,
                        docDate: values.docDate,
                        docType: selectedDocType,
                      });
                    }}
                  />
                </div>
              </Grid>
              <Grid size={{ xs: 12, md: 2 }} className={styles.Sub_grid}>
                <div className={styles.input_div}>
                  <FieldLabel>Doc No</FieldLabel>
                  <CustomSelect name="docNo" sizes="medium" options={docNos} />
                </div>
              </Grid>
              <Grid size={{ xs: 12, md: 1.8 }} className={styles.Sub_grid}>
                <div className={styles.Btndiv1}>
                  <FieldLabel> </FieldLabel>
                  <CustomButton type="submit">Show</CustomButton>
                </div>
              </Grid>
            </Grid>
          </Form>
        )}
      </Formik>

      {rows.length > 0 && (
        <div style={{ marginTop: 20 }}>
          <Datatabel Rowdata={rows} />
          <div style={{ marginTop: 12 }}>
            <CustomButton
              onClick={() => rejectVoucher(rows[0])}
              variant="contained"
            >
              Reject
            </CustomButton>
          </div>
        </div>
      )}
    </MainLayout>
  );
}
