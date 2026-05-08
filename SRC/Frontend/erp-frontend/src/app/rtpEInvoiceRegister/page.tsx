"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";

type InvoiceRow = {
  groupinvnumber: string;
  branch: string;
  invoicedate: string;
  einvoicedate: string;
  invoice_type: string;
  customercode: string;
  customername: string;
  billamount: number;
  tax1: number;
  tax2: number;
  tax3: number;
  totalamount: number;
  ackno: string;
  einvoicepdf: string;
  irn: string;
};

export default function EInvoiceRegister() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<InvoiceRow[]>([]);
  const [page, setPage] = useState(0);
  const [divMsg, setDivMsg] = useState("");

  const initialValues = {
    fromDate: "",
    toDate: "",
  };

  const validationSchema = Yup.object({
    fromDate: Yup.string().required("From Date is required"),
    toDate: Yup.string().required("To Date is required"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    if (!values.fromDate || !values.toDate) {
      setDivMsg("Validation: Please select both From and To Date!");
      return;
    }
    setLoading(true);
    try {
      const res = await api.get("EInvoiceRegister/register", {
        params: values,
      });
      setTableData(res.data || []);
      setDivMsg(
        res.data && res.data.length > 0
          ? ""
          : "No records found for selected date range!"
      );
    } catch (err: any) {
      setDivMsg("Error fetching data: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleExcel = async (values: typeof initialValues) => {
    if (!values.fromDate || !values.toDate) {
      alert("Please select From and To Dates before export!");
      return;
    }
    setLoading(true);
    try {
      const res = await api.get("EInvoiceRegister/export-excel", {
        params: values,
        responseType: "blob",
      });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", "EInvoiceRegister.xlsx");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      alert("Error exporting Excel: " + err.message);
    } finally {
      setLoading(false);
    }
  };
  const handleDownloadPDF = async (pdfUrl: string, invoiceNumber: string) => {
    setLoading(true);
    try {
      const res = await api.get(`EInvoiceRegister/download/${invoiceNumber}`, {
        params: { pdfUrl },
        responseType: "blob",
      });

      const blob = new Blob([res.data], { type: "application/pdf" });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute("download", `${invoiceNumber}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err: any) {
      console.error(err);
      alert("Error downloading PDF: " + (err.message || "Unknown error"));
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="E-Invoice Register">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values }) => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>From Date :</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 3 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>To Date :</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 12, md: 2 }}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleExcel(values)}
                    >
                      Export Excel
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Invoice Records</FieldLabel>
            <Datatabel
              Rowdata={tableData.map((row) => ({
                ...row,
                Action: (
                  <CustomButton
                    type="button"
                    sizes="small"
                    onClick={() =>
                      handleDownloadPDF(row.einvoicepdf, row.groupinvnumber)
                    }
                  >
                    Download PDF
                  </CustomButton>
                ),
              }))}
              total={tableData.length}
              page={page}
              pageSize={10}
              onPageChange={(p) => setPage(p)}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
