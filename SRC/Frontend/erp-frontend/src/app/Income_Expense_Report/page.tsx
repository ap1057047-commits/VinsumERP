"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";

type Option = {
  value: string;
  label: string;
};

const validationSchema = Yup.object({
  financialYear: Yup.string().required("Select Financial Year"),
  category: Yup.string().required("Select Category"),
});

const IncomeExpenseReportPage = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [htmlReport, setHtmlReport] = useState<string>("");

  const [years, setYears] = useState<Option[]>([]);
  const [branches, setBranches] = useState<Option[]>([]);
  const [states, setStates] = useState<Option[]>([]);
  const [zones, setZones] = useState<Option[]>([]);

  /* Page_Load equivalent */
  useEffect(() => {
    init();
  }, []);

  const init = async () => {
    setLoading(true);

    /**
     * APIs later:
     * GET /api/master/financial-years
     * GET /api/master/branches
     * GET /api/master/states
     * GET /api/master/zones
     */
    await new Promise((r) => setTimeout(r, 500));

    setYears([
      { value: "2324", label: "2023-24" },
      { value: "2223", label: "2022-23" },
      { value: "2122", label: "2021-22" },
    ]);

    setBranches([
      { value: "ALL", label: "[ALL...]" },
      { value: "DEL", label: "DEL > Delhi" },
      { value: "MUM", label: "MUM > Mumbai" },
    ]);

    setStates([
      { value: "ALL", label: "[ALL...]" },
      { value: "DL", label: "DL > Delhi" },
      { value: "MH", label: "MH > Maharashtra" },
    ]);

    setZones([
      { value: "ALL", label: "[ALL...]" },
      { value: "NORTH", label: "NORTH" },
      { value: "WEST", label: "WEST" },
    ]);

    setLoading(false);
  };

  const handleShow = async (values: any) => {
    setMessage("");
    setHtmlReport("");
    setLoading(true);

    try {
      /**
       * POST /api/reports/income-expense
       * body: values
       *
       * Response:
       *  - ED  -> Excel file
       *  - else -> HTML string
       */

      await new Promise((r) => setTimeout(r, 1000));

      if (values.category === "ED") {
        // Excel-only case
        const blob = new Blob(["Expense Details"], {
          type: "application/vnd.ms-excel",
        });
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = `ExpenseDetails_${Date.now()}.xls`;
        a.click();
        window.URL.revokeObjectURL(url);
        return;
      }

      // ---- MOCK HTML (backend will generate EXACT table like ASPX) ----
      setHtmlReport(`
        <table border="1" width="100%">
          <tr style="background:#676666;color:white;font-weight:bold">
            <td colspan="19">Income & Expense Report</td>
          </tr>
          <tr>
            <td>Schedule</td><td>Account</td><td>Apr</td><td>May</td>
            <td>Jun</td><td>Jul</td><td>Aug</td><td>Sep</td>
            <td>Oct</td><td>Nov</td><td>Dec</td><td>Jan</td>
            <td>Feb</td><td>Mar</td><td>Total</td>
          </tr>
          <tr>
            <td>Revenue</td><td>4001</td><td>12000</td><td>15000</td>
            <td>14000</td><td>13000</td><td>16000</td><td>17000</td>
            <td>18000</td><td>19000</td><td>20000</td><td>21000</td>
            <td>22000</td><td>23000</td><td>231000</td>
          </tr>
        </table>
      `);
    } catch (err: any) {
      setMessage("Error generating report");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Income & Expense Report</h2>

        {message && <div className={styles.message}>{message}</div>}

        <Formik
          initialValues={{
            financialYear: "",
            category: "BW",
            branch: "ALL",
            state: "ALL",
            zone: "ALL",
          }}
          validationSchema={validationSchema}
          onSubmit={handleShow}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.filterBox}>
              <div>
                <FieldLabel>Financial Year</FieldLabel>
                <select
                  className={styles.dropdown}
                  value={values.financialYear}
                  onChange={(e) =>
                    setFieldValue("financialYear", e.target.value)
                  }
                >
                  <option value="">[Select]</option>
                  {years.map((y) => (
                    <option key={y.value} value={y.value}>
                      {y.label}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <FieldLabel>Category</FieldLabel>
                <select
                  className={styles.dropdown}
                  value={values.category}
                  onChange={(e) =>
                    setFieldValue("category", e.target.value)
                  }
                >
                  <option value="BW">Branch Wise</option>
                  <option value="ABW">All Branch Wise</option>
                  <option value="SW">State Wise</option>
                  <option value="ZW">Zone Wise</option>
                  <option value="ED">Expense Details</option>
                </select>
              </div>

              {values.category === "BW" && (
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.branch}
                    onChange={(e) =>
                      setFieldValue("branch", e.target.value)
                    }
                  >
                    {branches.map((b) => (
                      <option key={b.value} value={b.value}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>
              )}

              {values.category === "SW" && (
                <div>
                  <FieldLabel>State</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.state}
                    onChange={(e) =>
                      setFieldValue("state", e.target.value)
                    }
                  >
                    {states.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>
              )}

              {values.category === "ZW" && (
                <div>
                  <FieldLabel>Zone</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.zone}
                    onChange={(e) =>
                      setFieldValue("zone", e.target.value)
                    }
                  >
                    {zones.map((z) => (
                      <option key={z.value} value={z.value}>
                        {z.label}
                      </option>
                    ))}
                  </select>
                </div>
              )}

              <div className={styles.buttonRow}>
                <CustomButton type="submit">Show</CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* HTML report output */}
        {htmlReport && (
          <div
            className={styles.reportWrapper}
            dangerouslySetInnerHTML={{ __html: htmlReport }}
          />
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default IncomeExpenseReportPage;
