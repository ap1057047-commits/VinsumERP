"use client";

import React, { useState, useEffect } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";

const validationSchema = Yup.object({
  type: Yup.string().required("Please select Type!"),
  basis: Yup.string().required("Please select Basis!"),
  fromDate: Yup.string()
    .required("Please select From Date!")
    .test(
      "valid-from-date",
      "From Date cannot be in the future!",
      (value) => !value || new Date(value) <= new Date()
    ),
  toDate: Yup.string()
    .required("To Date cannot be empty!")
    .test(
      "valid-to-date",
      "To Date cannot be in the future!",
      (value) => !value || new Date(value) <= new Date()
    )
    .test(
      "range-check",
      "To Date must be greater than or equal to From Date!",
      function (value) {
        const { fromDate } = this.parent;
        if (!fromDate || !value) return true;
        return new Date(value) >= new Date(fromDate);
      }
    ),
});

export default function ZoneBranchCustomerPerformance() {
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);
  const [htmlData, setHtmlData] = useState("");

  const autoCalcToDate = (basis: string, fromDate: string) => {
    if (!basis || !fromDate) return "";

    let d = new Date(fromDate);

    if (basis === "Weekly") d.setDate(d.getDate() + 6);
    if (basis === "Monthly") d.setMonth(d.getMonth() + 1);
    if (basis === "Quarterly") d.setMonth(d.getMonth() + 3);

    return d.toISOString().split("T")[0];
  };

  const handleSearch = async (values: any, setFieldValue: any) => {
    setHtmlData("");
    setMessage("");

    try {
      await validationSchema.validate(values);
    } catch (e: any) {
      setMessage(e.message);
      return;
    }

    const f = new Date(values.fromDate);
    const t = new Date(values.toDate);
    const diffDays = Math.floor((t.getTime() - f.getTime()) / (1000 * 60 * 60 * 24));

    if (values.basis === "Weekly" && diffDays !== 6) {
      setMessage("Weekly basis must be exactly a 7-day range!");
      return;
    }
    if (values.basis === "Monthly" && (diffDays < 28 || diffDays > 31)) {
      setMessage("Monthly basis must be between 28 and 31 days!");
      return;
    }
    if (values.basis === "Quarterly" && (diffDays < 89 || diffDays > 92)) {
      setMessage("Quarterly basis must be between 89 and 92 days!");
      return;
    }

    setLoading(true);

    try {
      const payload = {
        type: values.type,
        basis: values.basis,
        fromDate: values.fromDate,
        toDate: values.toDate,
      };

      const res = await api.post(`/zone-customer-performance/search`, payload);

      if (Array.isArray(res.data) && res.data.length > 0) {

        const rows = res.data;
        const cols = Object.keys(rows[0]);

        const baseUrl = window.location.origin;

        const html = `
          <table>
            <thead>
              <tr>
                ${cols.map(c => `<th>${c.replace(/_/g, " ")}</th>`).join("")}
              </tr>
            </thead>

            <tbody>
              ${rows
                .map(row => {
                  return `
                    <tr>
                      ${cols.map((c, idx) => {
                        if (idx === 0) {

                          const zone = row[c];
                          const from = values.fromDate;
                          const to = values.toDate;
                          const basis = values.type;
                          const interval =
                            values.basis === "Weekly" ? "W" :
                            values.basis === "Monthly" ? "M" : "Q";

                          const link = `${window.location.origin}/BranchWisePerformance?cellNo=1&Zone=${zone}&FrDt=${from}&ToDt=${to}&interval=${interval}&Basis=${basis}`;

                          return `<td class="linkCell"><a href="${link}" target="_blank">${zone}</a></td>`;
                        }

                        return `<td>${row[c]}</td>`;
                      }).join("")}
                    </tr>
                  `;
                })
                .join("")}
            </tbody>
          </table>
        `;

        setHtmlData(html);

      } else {
        setMessage("No Data Found!");
      }
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Error occurred!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Zone / Branch / Customer Performance</h2>

        <Formik
          initialValues={{
            type: "",
            basis: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={() => {}}
        >
          {({ values, setFieldValue, isSubmitting }) => (
            <Form>
              {/* --- TYPE RADIO --- */}
              <div className={styles.formRow}>
                <FieldLabel>Type</FieldLabel>
                <div className={styles.radioGroup}>
                  <label>
                    <input
                      type="radio"
                      name="type"
                      value="Booking"
                      checked={values.type === "Booking"}
                      onChange={(e) => {
                        setFieldValue("type", e.target.value);
                        setHtmlData("");
                      }}
                    />
                    Booking
                  </label>

                  <label>
                    <input
                      type="radio"
                      name="type"
                      value="Delivery"
                      checked={values.type === "Delivery"}
                      onChange={(e) => {
                        setFieldValue("type", e.target.value);
                        setHtmlData("");
                      }}
                    />
                    Delivery
                  </label>
                </div>
              </div>

              {/* --- BASIS RADIO --- */}
              <div className={styles.formRow}>
                <FieldLabel>Basis</FieldLabel>
                <div className={styles.radioGroup}>
                  {["Weekly", "Monthly", "Quarterly"].map((b) => (
                    <label key={b}>
                      <input
                        type="radio"
                        name="basis"
                        value={b}
                        checked={values.basis === b}
                        onChange={(e) => {
                          const val = e.target.value;
                          setFieldValue("basis", val);
                          setFieldValue("fromDate", "");
                          setFieldValue("toDate", "");
                          setHtmlData("");
                        }}
                      />
                      {b}
                    </label>
                  ))}
                </div>
              </div>

              {/* --- DATE FIELDS --- */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput
                    type="date"
                    name="fromDate"
                    value={values.fromDate}
                    onChange={(e: any) => {
                      const v = e.target.value;
                      setFieldValue("fromDate", v);
                      setFieldValue("toDate", autoCalcToDate(values.basis, v));
                    }}
                  />
                </div>

                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput
                    type="date"
                    name="toDate"
                    value={values.toDate}
                  />
                </div>
              </div>

              {/* --- SEARCH BUTTON --- */}
              <div className={styles.buttonRow}>
                <CustomButton
                  type="button"
                  onClick={() => handleSearch(values, setFieldValue)}
                >
                  Search
                </CustomButton>

                <CustomButton
                  type="button"
                  onClick={() => {
                    setFieldValue("type", "");
                    setFieldValue("basis", "");
                    setFieldValue("fromDate", "");
                    setFieldValue("toDate", "");
                    setHtmlData("");
                    setMessage("");
                  }}
                >
                  Reset
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {/* --- Render dynamic HTML returned by backend --- */}
        {htmlData && (
          <div
            className={styles.tableWrapper}
            dangerouslySetInnerHTML={{ __html: htmlData }}
          />
        )}
      </div>
    </DashboardLayout>
  );
}
