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

type GridResult = {
  columns: string[];
  rows: string[][];
};

const validationSchema = Yup.object({
  docketNos: Yup.string().required("Please Enter Docket No !"),
});

const DocketEnlistingInvoicePage = () => {
  const [grid, setGrid] = useState<GridResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleSearch = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    try {
      /**
       * POST /api/reports/docket-enlisting-invoice
       * body: { docketNos }
       */
      await new Promise((r) => setTimeout(r, 800));

      // ---- MOCK RESULT (dynamic like ASPX) ----
      const data: GridResult = {
        columns: [
          "DWB NO",
          "DWB DATE",
          "ORIGIN",
          "DESTINATION",
          "INV NO",
          "INV DATE",
          "CNOR PART",
          "CNEE PART",
          "QNTY",
        ],
        rows: [
          [
            "DWB1001",
            "10-Jan-2025",
            "DEL",
            "MUM",
            "INV001, INV002",
            "09-Jan-2025, 10-Jan-2025",
            "CP001, CP002",
            "CE001, CE002",
            "5, 3",
          ],
        ],
      };

      if (data.rows.length === 0) {
        setMessage("--No Data Found--");
        return;
      }

      setGrid(data);
    } catch {
      setMessage("Error while fetching data !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Docket Enlisting – Invoice Details
        </h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <Formik
          initialValues={{ docketNos: "" }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {() => (
            <Form className={styles.formBox}>
              <div className={styles.formRow}>
                <div className={styles.fullWidth}>
                  <FieldLabel>
                    Docket No (Comma Separated)
                  </FieldLabel>
                  <CustomInput
                    name="docketNos"
                    placeholder="Ex: DWB001, DWB002"
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Search
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* Grid */}
        {grid && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {grid.columns.map((c) => (
                    <th key={c}>{c}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {grid.rows.map((r, i) => (
                  <tr key={i}>
                    {r.map((v, j) => (
                      <td key={j}>{v}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default DocketEnlistingInvoicePage;
