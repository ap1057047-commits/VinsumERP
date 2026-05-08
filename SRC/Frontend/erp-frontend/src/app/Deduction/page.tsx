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

const validationSchema = Yup.object({
  fromDate: Yup.string().required("Please Select From Date"),
  toDate: Yup.string().required("Please Select To Date"),
});

const DeductionReportPage = () => {
  const [htmlTable, setHtmlTable] = useState<string>("");
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleSearch = async (values: any) => {
    setMessage("");
    setHtmlTable("");
    setLoading(true);

    try {
      /**
       * POST /api/reports/deduction
       * body: { fromDate, toDate }
       *
       * Response:
       *  - HTML string (table)
       *  - OR empty
       */
      await new Promise((r) => setTimeout(r, 900));

      // ---- MOCK HTML (backend will generate EXACT same HTML) ----
      const html = `
        <table id="tblActual" class="display" width="100%">
          <thead>
            <tr>
              <th>Customer Code</th>
              <th>Customer Name</th>
              <th>Bill Branch</th>
              <th>Zone</th>
              <th>Invoice Number</th>
              <th>Invoice Date</th>
              <th>Invoice Value</th>
              <th>Cr Note Number</th>
              <th>CRN Date</th>
              <th>Cr Note Value</th>
              <th>Note Type</th>
              <th>Reason</th>
              <th>Remarks</th>
              <th>Narration</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>C001</td>
              <td>ABC LTD</td>
              <td>DEL</td>
              <td>NORTH</td>
              <td>INV1001</td>
              <td>10/01/2025</td>
              <td>50000</td>
              <td>CRN9001</td>
              <td>11/01/2025</td>
              <td>2500</td>
              <td>D</td>
              <td>Rate Difference</td>
              <td>Approved</td>
              <td>Adjustment</td>
            </tr>
          </tbody>
        </table>
      `;

      if (!html) {
        setMessage("--No Data Found--");
        return;
      }

      setHtmlTable(html);
    } catch (err: any) {
      setMessage("Error while loading data !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Deduction Report</h2>

        {message && (
          <div className={styles.message}>{message}</div>
        )}

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {() => (
            <Form className={styles.filterBox}>
              <div>
                <FieldLabel>From Date</FieldLabel>
                <CustomInput name="fromDate" type="date" />
              </div>

              <div>
                <FieldLabel>To Date</FieldLabel>
                <CustomInput name="toDate" type="date" />
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Search
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* HTML Table Output */}
        {htmlTable && (
          <div
            className={styles.tableWrapper}
            dangerouslySetInnerHTML={{ __html: htmlTable }}
          />
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default DeductionReportPage;
