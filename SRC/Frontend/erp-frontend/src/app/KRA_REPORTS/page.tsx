"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";

type Option = {
  value: string;
  label: string;
};

type GridData = {
  columns: string[];
  rows: string[][];
};

const validationSchema = Yup.object({
  empCode: Yup.string().required(
    "Validation: Please enter Employee Code !"
  ),
});

const KRAReportsPage = () => {
  const [employees, setEmployees] = useState<Option[]>([]);
  const [grid, setGrid] = useState<GridData | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Load Employee dropdown (getEmpCode) */
  useEffect(() => {
    loadEmployees();
  }, []);

  const loadEmployees = async () => {
    setLoading(true);

    /**
     * Real API later:
     * GET /api/hr/kra/employees
     */
    await new Promise((r) => setTimeout(r, 400));

    setEmployees([
      { value: "", label: "--Select--" },
      { value: "1001", label: "1001 - Amit Kumar" },
      { value: "1002", label: "1002 - Neha Sharma" },
    ]);

    setLoading(false);
  };

  const handleShow = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    try {
      /**
       * Real API later:
       * GET /api/hr/kra/report?empCode=
       */
      await new Promise((r) => setTimeout(r, 700));

      // ---- MOCK RESULT (dynamic like ASPX) ----
      const data = {
        columns: ["EMP CODE", "EMP NAME", "DESIGNATION", "KRA"],
        rows: [
          [
            values.empCode,
            "Amit Kumar",
            "Manager",
            "Improve delivery performance",
          ],
        ],
      };

      if (data.rows.length === 0) {
        setMessage("--No Data Found--");
        return;
      }

      setGrid(data);
    } catch {
      setMessage("Error while fetching KRA data !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>KRA Reports</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <Formik
          initialValues={{ empCode: "" }}
          validationSchema={validationSchema}
          onSubmit={handleShow}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.formBox}>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Employee Code</FieldLabel>
                  <select
                    value={values.empCode}
                    onChange={(e) =>
                      setFieldValue("empCode", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {employees.map((e) => (
                      <option key={e.value} value={e.value}>
                        {e.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Show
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

export default KRAReportsPage;
