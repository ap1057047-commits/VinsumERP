"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import { useAppSelector } from "@/store/hooks";

type MenuRow = {
  srno: number;
  forM_URL: string;
  menU_DISPLAY_NAME: string;
  status: string;
};

type CustomerOption = {
  val: string;
  text: string;
};

export default function CustomerPortalLogin() {
  const {userDetail} = useAppSelector((state) => state.auth);
  const [customerType, setCustomerType] = useState<"N" | "O">("N");
  const [customerList, setCustomerList] = useState<CustomerOption[]>([]);
  const [menuRows, setMenuRows] = useState<MenuRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const validationSchema = Yup.object({
    customerCode: Yup.string().required("Select Customer"),
    loginId: Yup.string().required("Login ID required"),
    password: Yup.string().required("Password required"),
    valid: Yup.string().required("Validity required"),
  });

  const fetchCustomers = async (type: "N" | "O") => {
    setLoading(true);
    try {

      const res = await api.get(`/portal/customers/list?type=${type}`);
      setCustomerList(res.data || []);
    } catch {
      setCustomerList([]);
    } finally {
      setLoading(false);
    }
  };

  const handleCustomerTypeChange = (type: "N" | "O") => {
    setCustomerType(type);
    setCustomerList([]);
    setMenuRows([]);
    fetchCustomers(type);
  };

  useEffect(() => {
    handleCustomerTypeChange('N')
  }, [])

  const handleCustomerSelect = async (
    code: string,
    setFieldValue: any,
    type: "N" | "O"
  ) => {
    setMessage("");
    if (!code) return;

    setLoading(true);
    try {
      const res = await api.get(`/portal/customers/${code}?type=${type}`);

      if (type === "O") {
        setFieldValue("loginId", res.data.loginId);
        setFieldValue("password", res.data.password);
        setFieldValue("valid", res.data.valid);
      } else {
        setFieldValue("loginId", "");
        setFieldValue("password", "");
        setFieldValue("valid", "Y");
      }

      setMenuRows(res.data.menu || []);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      const payload = {
        type: customerType,
        corpCustCode: values.customerCode,
        loginId: values.loginId,
        password: values.password,
        valid: values.valid,
        createdBy: userDetail?.userCode,
        menus: menuRows.map((m) => ({
          srno: m.srno,
          forM_URL: m.forM_URL,
          status: m.status,
          menU_DISPLAY_NAME: m.menU_DISPLAY_NAME
        })),
      };

      await api.post("/portal/customer-login/save", payload);

      setMessage("Submitted Successfully!");
    } catch (err: any) {
      setMessage(err.response?.data?.message || "Submission failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Portal Login</h2>

        <Formik
          initialValues={{
            customerCode: "",
            loginId: "",
            password: "",
            valid: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <label className={styles.radioLabel}>
                  <input
                    type="radio"
                    checked={customerType === "N"}
                    onChange={() => handleCustomerTypeChange("N")}
                  />
                  New Customer
                </label>

                <label className={styles.radioLabel}>
                  <input
                    type="radio"
                    checked={customerType === "O"}
                    onChange={() => handleCustomerTypeChange("O")}
                  />
                  Existing Customer
                </label>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Select Customer</FieldLabel>
                  <select
                    name="customerCode"
                    className={styles.dropdown}
                    value={values.customerCode}
                    onChange={(e) => {
                      setFieldValue("customerCode", e.target.value);
                      handleCustomerSelect(
                        e.target.value,
                        setFieldValue,
                        customerType
                      );
                    }}
                  >
                    <option value="">Select</option>
                    {customerList.map((c,idx) => (
                      <option key={`${c.val}-${idx}`} value={c.val}>
                        {c.text}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Login ID</FieldLabel>
                  <CustomInput name="loginId" />
                </div>

                <div>
                  <FieldLabel>Password</FieldLabel>
                  <CustomInput name="password" type="text" />
                </div>

                <div>
                  <FieldLabel>Valid</FieldLabel>
                  <select
                    name="valid"
                    value={values.valid}
                    onChange={(e) => setFieldValue("valid", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="Y">YES</option>
                    <option value="N">NO</option>
                  </select>
                </div>
              </div>

              {menuRows.length > 0 && (
                <div className={styles.tableContainer}>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>SRNO</th>
                        <th>FORM URL</th>
                        <th>MENU NAME</th>
                        <th>Status</th>
                      </tr>
                    </thead>
                    <tbody>
                      {menuRows.map((row, idx) => (
                        <tr key={`${row}-${idx}`}>
                          <td>{row.srno}</td>
                          <td>{row.forM_URL}</td>
                          <td>{row.menU_DISPLAY_NAME}</td>

                          <td>
                            <select
                              className={styles.dropdownSmall}
                              value={row.status}
                              onChange={(e) => {
                                const updated = [...menuRows];
                                updated[idx].status = e.target.value;
                                setMenuRows(updated);
                              }}
                            >
                              <option value="">DISABLE</option>
                              <option value="ENABLE">ENABLE</option>
                            </select>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              <div className={styles.buttonRow}>
                <CustomButton type="submit">Submit</CustomButton>
              </div>

              {message && <div className={styles.message}>{message}</div>}
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
}
