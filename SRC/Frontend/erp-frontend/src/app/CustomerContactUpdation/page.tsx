"use client";

import React, { useEffect, useMemo, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import api from "@/lib/api";
import styles from "./style.module.css";
import { debounceFn } from "@/lib/common";
import { useAppSelector } from "@/store/hooks";

interface ContactRow {
  name: string;
  designation: string;
  city: string;
  address: string;
  email: string;
  mobile: string;
  remarks: string;
  isNew: boolean;
}

interface FormValues {
  customer: string;
  contacts: ContactRow[];
}

const validationSchema = Yup.object({
  customer: Yup.string().required("Please select Customer"),
});

const emptyRow: ContactRow = {
  name: "",
  designation: "",
  city: "",
  address: "",
  email: "",
  mobile: "",
  remarks: "",
  isNew: true,
};

const CustomerContactUpdation = () => {
  const { selectedBranchCode, userDetail } =
    useAppSelector((state) => state.auth);

  const [customers, setCustomers] =
    useState<{ val: string; text: string }[]>([]);

  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const [customerLocked, setCustomerLocked] = useState(false);

  const [citySuggestions, setCitySuggestions] = useState<string[]>([]);
  const [activeCityIndex, setActiveCityIndex] =
    useState<number | null>(null);

  useEffect(() => {
    fetchCustomers();
  }, [selectedBranchCode]);

  const fetchCustomers = async () => {
    try {
      const res = await api.get(
        `/customer-contact/dropdown?branch=${selectedBranchCode}`
      );
      setCustomers(res.data || []);
    } catch {
      setMessage("Failed to load customer list");
    }
  };

  const fetchCitiesAPI = async (txt: string, index: number) => {
    if (txt.trim().length < 2) {
      setCitySuggestions([]);
      return;
    }

    setActiveCityIndex(index);

    try {
      const res = await api.get(
        `/customer-contact/search-city?prefix=${encodeURIComponent(txt)}`
      );
      setCitySuggestions(res.data || []);
    } catch {
      setCitySuggestions([]);
    }
  };

  const fetchCities = useMemo(
    () => debounceFn(fetchCitiesAPI, 300),
    []
  );

  const handleShow = async (
    customer: string,
    setFieldValue: any
  ) => {
    try {
      if (!customer) {
        setMessage("Please select Customer!");
        return;
      }

      setLoading(true);
      setMessage("");

      const res = await api.get(
        `/customer-contact/list?customerCode=${customer}`
      );

      const list: ContactRow[] = (res.data || []).map((row: any) => ({
        name: row.name || "",
        designation: row.designation || "",
        city: row.sittinG_CITY || "",
        address: row.sittinG_ADDRESS || "",
        email: row.email || "",
        mobile: row.mobilE_NO || "",
        remarks: row.remarks || "",
        isNew: row.newline === "Y",
      }));

      setFieldValue("contacts", list);
      setCustomerLocked(true);
    } catch {
      setMessage("Failed to load contact list");
    } finally {
      setLoading(false);
    }
  };

  const handleAddRow = (
    values: FormValues,
    setFieldValue: any
  ) => {
    const last = values.contacts[values.contacts.length - 1];

    if (!last.name.trim()) {
      setMessage("Validation: Please Enter Name!");
      return;
    }

    if (!last.mobile.trim() || last.mobile.length !== 10) {
      setMessage("Validation: Please Enter Mobile!");
      return;
    }

    setMessage("");
    setFieldValue("contacts", [...values.contacts, { ...emptyRow }]);
  };

  const handleSave = async (values: FormValues) => {
    try {
      if (!values.customer) {
        setMessage("Please select Customer!");
        return;
      }

      const saveRows = values.contacts.filter(
        (r) => r.isNew && (r.name || r.mobile || r.city)
      );

      for (let r of saveRows) {
        if (!r.name.trim()) {
          setMessage("Validation: Please Enter Name!");
          return;
        }

        if (!r.mobile || r.mobile.length !== 10) {
          setMessage("Validation: Please Check Mobile Number!");
          return;
        }
      }

      if (saveRows.length === 0) {
        setMessage("No new rows to save!");
        return;
      }

      setLoading(true);
      setMessage("");

      const apiRows = saveRows.map((r) => ({
        name: r.name,
        designation: r.designation,
        sittinG_CITY: r.city,
        sittinG_ADDRESS: r.address,
        email: r.email,
        mobilE_NO: r.mobile,
        remarks: r.remarks,
        srno: 0,
        newline: "Y",
      }));

      const payload = {
        customerCode: values.customer,
        userCode: userDetail?.userCode,
        rows: apiRows,
      };

      await api.post("/customer-contact/save", payload);

      setMessage("Saved Successfully!");

      setTimeout(() => {
        window.location.reload();
      }, 1200);
    } catch (err: any) {
      setMessage(err.response?.data?.message || "Save failed!");
    } finally {
      setLoading(false);
    }
  };

  const initialValues: FormValues = {
    customer: "",
    contacts: [],
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Contact Updation</h2>

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSave}
        >
          {({ values, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Select Customer</FieldLabel>
                  <select
                    className={styles.dropdown}
                    name="customer"
                    value={values.customer}
                    disabled={customerLocked}
                    onChange={(e) =>
                      setFieldValue("customer", e.target.value)
                    }
                  >
                    <option value="">Select</option>
                    {customers.map((c) => (
                      <option key={c.val} value={c.val}>
                        {c.text}
                      </option>
                    ))}
                  </select>
                </div>

                <CustomButton
                  style={{ marginTop: "22px" }}
                  type="button"
                  disabled={customerLocked}
                  onClick={() =>
                    handleShow(values.customer, setFieldValue)
                  }
                >
                  Show
                </CustomButton>
              </div>

              {loading && <Loader />}
              {message && <div className={styles.message}>{message}</div>}

              {values.contacts.length > 0 && (
                <div className={styles.tableContainer}>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>Name</th>
                        <th>Designation</th>
                        <th>Sitting City</th>
                        <th>Sitting Address</th>
                        <th>Email</th>
                        <th>Mobile</th>
                        <th>Remarks</th>
                      </tr>
                    </thead>

                    <tbody>
                      {values.contacts.map((row, index) => (
                        <tr key={index}>
                          <td>
                            <CustomInput
                              name={`contacts[${index}].name`}
                              disabled={!row.isNew}
                            />
                          </td>

                          <td>
                            <CustomInput
                              name={`contacts[${index}].designation`}
                              disabled={!row.isNew}
                            />
                          </td>

                          <td style={{ position: "relative" }}>
                            <CustomInput
                              name={`contacts[${index}].city`}
                              disabled={!row.isNew}
                              onChange={(e: any) => {
                                setFieldValue(
                                  `contacts[${index}].city`,
                                  e.target.value
                                );
                                fetchCities(e.target.value, index);
                              }}
                            />

                            {activeCityIndex === index &&
                              citySuggestions.length > 0 && (
                                <div
                                  className={styles.cityDropdown}
                                >
                                  {citySuggestions.map(
                                    (city, i) => (
                                      <div
                                        key={i}
                                        className={
                                          styles.cityItem
                                        }
                                        onClick={() => {
                                          setFieldValue(
                                            `contacts[${index}].city`,
                                            city
                                          );
                                          setCitySuggestions([]);
                                        }}
                                      >
                                        {city}
                                      </div>
                                    )
                                  )}
                                </div>
                              )}
                          </td>

                          <td>
                            <CustomInput
                              name={`contacts[${index}].address`}
                              disabled={!row.isNew}
                            />
                          </td>

                          <td>
                            <CustomInput
                              name={`contacts[${index}].email`}
                              disabled={!row.isNew}
                            />
                          </td>

                          <td>
                            <CustomInput
                              name={`contacts[${index}].mobile`}
                              disabled={!row.isNew}
                            />
                          </td>

                          <td>
                            <CustomInput
                              name={`contacts[${index}].remarks`}
                              disabled={!row.isNew}
                            />
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {values.contacts.length > 0 && (
                <>
                  <div style={{ marginTop: "16px" }}>
                    <CustomButton
                      type="button"
                      onClick={() =>
                        handleAddRow(values, setFieldValue)
                      }
                    >
                      Add Row
                    </CustomButton>
                  </div>

                  <div className={styles.buttonRow}>
                    <CustomButton type="submit">
                      Save
                    </CustomButton>
                  </div>
                </>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </DashboardLayout>
  );
};

export default CustomerContactUpdation;
