"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import "./style.css";
import DashboardLayout from "@/components/DashboardLayout";

export default function EmployeeMasterReport() {
  const allColumns = [
    "Profile", "Zone", "Branch", "Department", "Designation", "Role",
    "Employee ID", "Employee Name", "Blood Group", "DOB", "DOJ",
    "Anniversary Date", "Religion", "Gender", "Active Status",
    "Hr Reason", "Resign Date", "Payroll Status", "Marital Status",
    "Personal Email", "Official Email", "Personal Mobile", "Official Mobile",
    "Aadhar No", "PAN No", "Passport", "PF Applicable", "UAN No",
    "ESI Applicable", "ESI No", "Mediclaim No", "Current Address",
    "Current State", "Current City", "Current Pincode",
    "Permanent Address", "Permanent State", "Permanent City",
    "Permanent Pincode", "Bank Branch", "Bank Name", "IFSC Code",
    "Account No", "Employee Type", "Supervisor ID", "Supervisor Name",
    "Manager ID", "Manager Name", "Shift Description", "Shift From",
    "Shift To", "Punch Access"
  ];

  const [visibleCols, setVisibleCols] = useState<string[]>(allColumns);
  const [showCols, setShowCols] = useState(false);

  const toggleColumn = (col: string) => {
    setVisibleCols(prev =>
      prev.includes(col)
        ? prev.filter(c => c !== col)
        : [...prev, col]
    );
  };

  const copyToClipboard = () => {
    navigator.clipboard.writeText(visibleCols.join("\t"));
    alert("Copied to clipboard");
  };

  const validationSchema = Yup.object({
    branch: Yup.string().required("Branch is required"),
  });

  return (
    <DashboardLayout>
    <div className="attendance-page">

      {/* ================= HEADER ================= */}
      <header className="attendance-header">
        <div>
          <h1>Emp Master Report</h1>
          <span className="sub-title">Module Code: 2.2.1</span>
        </div>
      </header>

      {/* ================= FILTER ================= */}
      <section className="filter-card">
        <h3>Primary Information</h3>

        <Formik
          initialValues={{ branch: "" }}
          validationSchema={validationSchema}
          onSubmit={(values) => {
            console.log("Submit values:", values);
          }}
        >
          {({ resetForm, errors, touched }) => (
            <Form>
              <div className="filter-grid">
                <div className="field">
                  <label>Branch</label>
                  <select name="branch">
                    <option value="">Select branch</option>
                    <option value="GGCO">GGCO-GURGAON CORPORATE</option>
                  </select>
                  {touched.branch && errors.branch && (
                    <small style={{ color: "red" }}>{errors.branch}</small>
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

          <div className="emp-dropdown">
            <button
              className="btn-secondary-outline"
              onClick={() => setShowCols(prev => !prev)}
            >
              Column visibility <span className="caret">▼</span>
            </button>

            {showCols && (
              <div className="emp-dropdown-menu">
                {allColumns.map(col => (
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
        <div className="table-title">
          Employee Master Details
        </div>

        <div className="table-container">
          <table className="wide-table">
            <thead>
              <tr>
                {allColumns.map(col =>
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
                  No employee records found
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
