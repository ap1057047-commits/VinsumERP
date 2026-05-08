"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import "./style.css";
import DashboardLayout from "@/components/DashboardLayout";

export default function LeaveReport() {
  /* ================= COLUMNS ================= */
  const allColumns: string[] = [
    "Branch",
    "Department",
    "Employee Id",
    "Employee Name",
    "Leave Type",
    "Entry Source",
    "Status",
    "From Date",
    "To Date",
    "LOP Days",
    "Remaining Leave Balance",
    "User Remarks",
    "Approver Name",
    "Approver Remarks",
    "Approved On",
    "Comp Off Date",
  ];

  /* ================= STATE ================= */
  const [visibleCols, setVisibleCols] = useState<string[]>(allColumns);
  const [showCols, setShowCols] = useState<boolean>(false);

  /* ================= HANDLERS ================= */
  const toggleColumn = (col: string) => {
    setVisibleCols((prev) =>
      prev.includes(col)
        ? prev.filter((c) => c !== col)
        : [...prev, col]
    );
  };

  const copyToClipboard = () => {
    navigator.clipboard.writeText(visibleCols.join("\t"));
    alert("Copied to clipboard");
  };

  /* ================= VALIDATION ================= */
  const validationSchema = Yup.object({
    branch: Yup.string().required("Branch is required"),
    fromDate: Yup.string().required("From date is required"),
    toDate: Yup.string().required("To date is required"),
  });

  /* ================= JSX ================= */
  return (
    <DashboardLayout>
    <div className="attendance-page">
      {/* ================= HEADER ================= */}
      <header className="attendance-header">
        <div>
          <h1>Leave Report</h1>
          <span className="sub-title">Module Code: 2.2.1</span>
        </div>

        <div className="header-actions">
          <button className="btn-outline">
            Download User Manual
          </button>
        </div>
      </header>

      {/* ================= FILTER ================= */}
      <section className="filter-card">
        <h3>Primary Information</h3>

        <Formik
          initialValues={{
            branch: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={(values) => {
            console.log("Filter Values:", values);
          }}
        >
          {({ resetForm, errors, touched }) => (
            <Form>
              <div className="filter-grid three-col">
                <div className="field">
                  <label>Branch</label>
                  <select name="branch">
                    <option value="">Select Branch</option>
                    <option value="ALL">ALL</option>
                    <option value="GGCO">GGCO</option>
                  </select>
                  {touched.branch && errors.branch && (
                    <small className="error">{errors.branch}</small>
                  )}
                </div>

                <div className="field">
                  <label>From Date</label>
                  <input type="date" name="fromDate" />
                  {touched.fromDate && errors.fromDate && (
                    <small className="error">{errors.fromDate}</small>
                  )}
                </div>

                <div className="field">
                  <label>To Date</label>
                  <input type="date" name="toDate" />
                  {touched.toDate && errors.toDate && (
                    <small className="error">{errors.toDate}</small>
                  )}
                </div>
              </div>

              <div className="filter-actions">
                <button type="submit" className="btn-primary">
                  Submit
                </button>
                <button
                  type="button"
                  className="btn-secondary"
                  onClick={() => resetForm()}
                >
                  Clear
                </button>
              </div>
            </Form>
          )}
        </Formik>
      </section>

      {/* ================= TOOLBAR ================= */}
      <div className="emp-toolbar">
        <div className="emp-toolbar-group">
          {/* Column Visibility */}
          <div className="emp-dropdown">
            <button
              className="btn-secondary-outline"
              onClick={() => setShowCols((prev) => !prev)}
            >
              Column visibility <span className="caret">▼</span>
            </button>

            {showCols && (
              <div className="emp-dropdown-menu">
                {allColumns.map((col) => (
                  <label key={col}>
                    <input
                      type="checkbox"
                      checked={visibleCols.includes(col)}
                      onChange={() => toggleColumn(col)}
                    />
                    {col}
                  </label>
                ))}
              </div>
            )}
          </div>

          {/* Actions */}
          <button
            className="btn-secondary-outline"
            onClick={copyToClipboard}
          >
            Copy
          </button>

          <button className="btn-excel-sm">Excel</button>
          <button className="btn-csv-sm">CSV</button>
        </div>
      </div>

      {/* ================= TABLE ================= */}
      <section className="table-section">
        <div className="table-container scroll-x">
          <table className="wide-table">
            <thead>
              <tr>
                {allColumns.map(
                  (col) =>
                    visibleCols.includes(col) && (
                      <th key={col}>{col}</th>
                    )
                )}
              </tr>
            </thead>

            <tbody>
              <tr>
                <td
                  colSpan={visibleCols.length}
                  className="no-data"
                >
                  No leave records found
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>
    </div>
    </DashboardLayout>
  );
}
