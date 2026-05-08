"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type VoucherRow = {
  branchCode: string;
  docType: string;
  docDate: string;
  docNo: string;
  payMode: string;
  debit: number;
  credit: number;
  entryBy: string;
  docStatus: string;
  print: string;
};

export default function VoucherPrintAccount() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<VoucherRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    branchCode: "",
    financialYear: "",
    docType: "",
    docStatus: "",
    fromDate: "",
    toDate: "",
    docNo: "",
  };

  const validationSchema = Yup.object({
    branchCode: Yup.string().required("Branch is required"),
    financialYear: Yup.string().required("Financial Year is required"),
    docType: Yup.string().required("Document Type is required"),
    fromDate: Yup.date().required("From Date is required"),
    toDate: Yup.date().required("To Date is required"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/voucher-print-account", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="Voucher Print Account">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {() => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1 }} />
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="branchCode"
                      options={[
                        { value: "", label: "Select" },
                        { value: "BR001", label: "BR001 - Head Office" },
                        { value: "BR002", label: "BR002 - Depot" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Financial Year :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="financialYear"
                      options={[
                        { value: "2023", label: "2023" },
                        { value: "2022", label: "2022" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Doc Type :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="docType"
                      options={[
                        { value: "", label: "Select" },
                        { value: "PAY", label: "Payment" },
                        { value: "RCV", label: "Receipt" },
                        { value: "JV", label: "Journal Voucher" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Status :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="docStatus"
                      options={[
                        { value: "", label: "All" },
                        { value: "A", label: "Approved" },
                        { value: "P", label: "Pending" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date :</FieldLabel>
                    <CustomDatePicker sizes="medium" name="fromDate" />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 12, md: 1 }} />

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date :</FieldLabel>
                    <CustomDatePicker sizes="medium" name="toDate" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Doc No :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="docNo"
                      options={[
                        { value: "", label: "[Select]" },
                        { value: "1001", label: "1001" },
                        { value: "1002", label: "1002" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Voucher Records</FieldLabel>
          <Datatabel
            Rowdata={tableData.map((item) => ({
              branchCode: item.branchCode,
              docType: item.docType,
              docDate: item.docDate,
              docNo: item.docNo,
              payMode: item.payMode,
              debit: item.debit,
              credit: item.credit,
              entryBy: item.entryBy,
              docStatus: item.docStatus,
              print: item.print,
            }))}
            ColumnData={[
              { id: "branchCode", label: "Branch" },
              { id: "docType", label: "Doc Type" },
              { id: "docDate", label: "Doc Date" },
              { id: "docNo", label: "Doc No" },
              { id: "payMode", label: "Pay Mode" },
              { id: "debit", label: "Debit" },
              { id: "credit", label: "Credit" },
              { id: "entryBy", label: "Entry By" },
              { id: "docStatus", label: "Status" },
              { id: "print", label: "Print" },
            ]}
            total={tableData.length}
            page={page}
            pageSize={10}
            onPageChange={(p) => setPage(p)}
          />
        </div>
      </div>
    </MainLayout>
  );
}
