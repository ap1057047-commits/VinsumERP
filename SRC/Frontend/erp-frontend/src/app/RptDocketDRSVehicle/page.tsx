"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";
import { useExportXlsx } from "@/hooks/useExportXlsx";

const validationSchema = Yup.object({
  fromDate: Yup.string().required("Please Enter From Date !!"),
  toDate: Yup.string().required("Please Enter To Date !!"),
});

type ReportRow = {
  [key: string]: string;
};

const RptDocketDRSVehiclePage = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [rows, setRows] = useState<ReportRow[]>([]);
  const [columns, setColumns] = useState<string[]>([]);

  const { exportXlsx } = useExportXlsx();
 
  const handleShow = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      const res = await api.get(
        "Report/docket-drs-vehicle",
        {
          params: {
            fromDate: values.fromDate,
            toDate: values.toDate,
          },
        }
      );

      setRows(res.data.data);
      setColumns(Object.keys(res.data.data[0] || {}));
    } catch (err: any) {
      setMessage(err?.response?.data?.message || "No data found !");
      setRows([]);
      setColumns([]);
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      exportXlsx(rows, `ROUTE_VS_DRS_Report_${values.fromDate}_${values.toDate}`);
    } catch (err: any) {
      console.error("Export error:", err);
      setMessage(err.response?.data?.message || "Failed to export Excel!");
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>ROUTE vs DRS Vehicle Report</h2>

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleShow}
        >
          {({ values }) => (
            <Form>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>

                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Show
                </CustomButton>

                <CustomButton
                  type="button"
                  onClick={() => handleExport(values)}
                >
                  Export to Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}

        {rows.length > 0 && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {columns.map((col) => (
                    <th key={col}>
                      {col.replace(/_/g, " ")}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row, idx) => (
                  <tr key={idx}>
                    {columns.map((col) => (
                      <td key={col}>{row[col]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
};

export default RptDocketDRSVehiclePage;
