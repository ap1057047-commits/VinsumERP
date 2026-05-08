"use client";

import React, { useState, useEffect } from "react";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";

import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";

// -------------------- TYPES --------------------
type BranchOption = { code: string; label: string };
type CustomerOption = { value: string; label: string };
type VisitRow = {
  branch: string;
  customer: string;
  address: string;
  visitDate: string;
  mobile: string;
  remarks: string;
};

// -------------------- VALIDATION --------------------
const rowValidation = Yup.object({
  branch: Yup.string().required("Please Select Branch!"),
  customer: Yup.string().required("Please Select Customer!"),
  address: Yup.string().required("Please Enter Customer Address!"),
  visitDate: Yup.string().required("Please Enter Visit Date!"),
  remarks: Yup.string().required("Please Enter Remarks!"),
});

const pageValidation = Yup.object({
  visitedBy: Yup.string().required("Visited By is required!"),
});

// -------------------- PAGE COMPONENT --------------------
export default function CustomerVisitFeedbackEntry() {
  const [employeeInfo, setEmployeeInfo] = useState({
    code: "",
    name: "",
    branch: "",
    date: "",
  });

  const [branchList, setBranchList] = useState<BranchOption[]>([]);
  const [customerList, setCustomerList] = useState<CustomerOption[]>([]);

  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  // -------------------- LOAD EMPLOYEE INFO --------------------
  useEffect(() => {
    const load = async () => {
      try {
        const emp = await api.get("/common/session-user"); // <-- you replace
        setEmployeeInfo({
          code: emp.data.code,
          name: emp.data.name,
          branch: emp.data.branch,
          date: new Date().toISOString().slice(0, 10),
        });

        const branchRes = await api.get("/visit/branches");
        setBranchList(
          branchRes.data.map((b: any) => ({
            code: b.branchCode,
            label: `${b.branchCode} > ${b.branchName}`,
          }))
        );
      } catch (e) {
        console.error(e);
      }
    };
    load();
  }, []);

  // -------------------- LOAD CUSTOMERS BY BRANCH --------------------
  const fetchCustomers = async (branchCode: string) => {
    try {
      const res = await api.get(
        `/visit/customers?branch=${encodeURIComponent(branchCode)}`
      );

      setCustomerList(
        res.data.map((c: any) => ({
          value: c.value,
          label: c.label,
        }))
      );
    } catch (err) {
      console.error(err);
      setCustomerList([]);
    }
  };

  // -------------------- SEARCH EMPLOYEE AUTOCOMPLETE --------------------
  const searchEmployee = async (query: string) => {
    if (!query.trim()) return [];

    const res = await api.get(
      `/visit/search-employee?prefix=${encodeURIComponent(query)}`
    );
    return res.data || [];
  };

  // -------------------- SUBMIT --------------------
  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      // ASPX: flagSubmit false => no rows saved = alert message
      let validAny = false;

      for (let r of values.rows) {
        if (!r.branch) continue;
        validAny = true;
        await rowValidation.validate(r);
      }

      if (!validAny) {
        setMessage("Record Not Saved, Enter Something!");
        setLoading(false);
        return;
      }

      const payload = {
        visitedBy: values.visitedBy.split(">")[0].trim(),
        createdBy: employeeInfo.code,
        rows: values.rows
          .filter((r: VisitRow) => r.branch)
          .map((r: VisitRow) => ({
            branch: r.branch,
            customerCode: r.customer.split(">")[0].trim(),
            address: r.address,
            visitDate: r.visitDate,
            mobile: r.mobile,
            remarks: r.remarks,
          })),
      };

      await api.post("/visit/save", payload);

      setMessage("Saved Successfully!");
    } catch (err: any) {
      console.error(err);
      setMessage(
        err?.response?.data?.message || "Error while saving visit feedback!"
      );
    } finally {
      setLoading(false);
    }
  };

  // -------------------- UI --------------------
  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Visit Feedback Entry</h2>

        {/* EMPLOYEE INFO HEADER */}
        <div className={styles.infoRow}>
          <div>Employee Code: {employeeInfo.code}</div>
          <div>Name: {employeeInfo.name}</div>
          <div>Branch: {employeeInfo.branch}</div>
          <div>Date: {employeeInfo.date}</div>
        </div>

        <Formik
          initialValues={{
            visitedBy: "",
            rows: [
              {
                branch: "",
                customer: "",
                address: "",
                visitDate: "",
                mobile: "",
                remarks: "",
              },
            ],
          }}
          validationSchema={pageValidation}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* ----------- VISITED BY ------------ */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Visited By</FieldLabel>
                  <CustomInput
                    name="visitedBy"
                    placeholder="Search Employee"
                    onChange={async (e: any) => {
                      const v = e.target.value;
                      setFieldValue("visitedBy", v);
                    }}
                  />
                </div>
              </div>

              {/* ----------- GRID ROWS ------------ */}
              <FieldArray name="rows">
                {({ push, remove }) => (
                  <>
                    {values.rows.map((row: VisitRow, index: number) => (
                      <div key={index} className={styles.rowCard}>
                        {/* Branch */}
                        <div>
                          <FieldLabel>Branch</FieldLabel>
                          <select
                            className={styles.dropdown}
                            value={row.branch}
                            onChange={async (e) => {
                              const val = e.target.value;
                              setFieldValue(`rows[${index}].branch`, val);
                              setFieldValue(`rows[${index}].customer`, "");
                              if (val) await fetchCustomers(val);
                            }}
                          >
                            <option value="">[Select]</option>
                            {branchList.map((b) => (
                              <option key={b.code} value={b.code}>
                                {b.label}
                              </option>
                            ))}
                          </select>
                        </div>

                        {/* Customer */}
                        <div>
                          <FieldLabel>Customer</FieldLabel>
                          <select
                            className={styles.dropdown}
                            value={row.customer}
                            onChange={(e) =>
                              setFieldValue(
                                `rows[${index}].customer`,
                                e.target.value
                              )
                            }
                          >
                            <option value="">Select</option>
                            {customerList.map((c) => (
                              <option key={c.value} value={c.value}>
                                {c.label}
                              </option>
                            ))}
                          </select>
                        </div>

                        {/* Address */}
                        <div>
                          <FieldLabel>Address</FieldLabel>
                          <CustomInput
                            name={`rows.${index}.address`}
                            placeholder="Customer Address"
                          />
                        </div>

                        {/* Visit Date */}
                        <div>
                            <FieldLabel>Visit Date</FieldLabel>

                            <input
                                type="date"
                                name={`rows.${index}.visitDate`}
                                max={employeeInfo.date}
                                value={row.visitDate}
                                onChange={(e) =>
                                setFieldValue(`rows.${index}.visitDate`, e.target.value)
                                }
                                className={styles.dateInput}
                            />
                        </div>

                        {/* Mobile */}
                        <div>
                          <FieldLabel>Mobile No</FieldLabel>
                          <CustomInput
                            name={`rows.${index}.mobile`}
                            placeholder="Optional"
                          />
                        </div>

                        {/* Remarks */}
                        <div className={styles.fullWidth}>
                          <FieldLabel>Remarks</FieldLabel>
                          <CustomInput
                            name={`rows.${index}.remarks`}
                            placeholder="Enter visit remarks"
                          />
                        </div>

                        {/* DELETE BUTTON */}
                        {index > 0 && (
                          <button
                            type="button"
                            className={styles.deleteBtn}
                            onClick={() => remove(index)}
                          >
                            Delete
                          </button>
                        )}
                      </div>
                    ))}

                    {/* ADD ROW BUTTON */}
                    <CustomButton
                      type="button"
                      onClick={() =>
                        push({
                          branch: "",
                          customer: "",
                          address: "",
                          visitDate: "",
                          mobile: "",
                          remarks: "",
                        })
                      }
                    >
                      + Add Row
                    </CustomButton>
                  </>
                )}
              </FieldArray>

              {/* SUBMIT BUTTON */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit">Submit</CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}
      </div>
    </DashboardLayout>
  );
}
