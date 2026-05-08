"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import { useAppSelector } from "@/store/hooks";

type Option = {
  value: string;
  label: string;
};

type CityOption = {
  value: string;
  text: string;
};

type BranchOption = {
  code: string;
  label: string;
};

const CsCodeRequest = () => {
  const { userDetail, selectedBranchCode } = useAppSelector((s) => s.auth);

  const [branches, setBranches] = useState<BranchOption[]>([]);
  const [states, setStates] = useState<Option[]>([]);
  const [cities, setCities] = useState<CityOption[]>([]);
  const [customerSearch, setCustomerSearch] = useState("");
  const [customerSuggestions, setCustomerSuggestions] = useState<string[]>([]);
  const [selectedCustomerCode, setSelectedCustomerCode] = useState(""); // hdnCustCode

  const freightBasisOptions: Option[] = [
    { value: "", label: "Select" },
    { value: "P", label: "Per KG" },
    { value: "F", label: "Flat" }
  ];
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const customerTypes: Option[] = [
    { value: "", label: "Select" },
    { value: "R", label: "Retail" },
    { value: "W", label: "Whole Sale" },
    { value: "C", label: "Corporate" },
  ];

  const contractCustomerOptions: Option[] = [
    { value: "", label: "Select" },
    { value: "Y", label: "Yes" },
    { value: "N", label: "No" },
  ];

  const modeOptions: Option[] = [
    { value: "R", label: "Road" },
    { value: "A", label: "Air" },
    { value: "T", label: "Train" },
    { value: "S", label: "Sea" },
  ];

  const billPodOptions: Option[] = [
    { value: "", label: "Select" },
    { value: "W", label: "With POD" },
    { value: "N", label: "Without POD" },
  ];

  const deliverySystemOptions: Option[] = [
    { value: "", label: "Select" },
    { value: "DIRECT", label: "Direct Delivery" },
    { value: "HUB", label: "Hub & Spoke" },
  ];

  const validationSchema = Yup.object({
    requestDate: Yup.string().required("Request Date is required"),
    requestBranch: Yup.string().required("Request Branch is required"),
    customerName: Yup.string().required("Customer Name is required"),
    panNumber: Yup.string().required("PAN Number is required"),
    gstNumber: Yup.string()
      .length(15, "GSTIN must be 15 characters")
      .required("GSTIN is required"),
    customerType: Yup.string().required("Customer Type is required"),
    contractCustomer: Yup.string().required("Contract Customer is required"),
    state: Yup.string().required("State is required"),
    city: Yup.string().required("City is required"),
    pinCode: Yup.string().required("PIN Code is required"),
    email: Yup.string().email("Invalid email").required("Email is required"),
    bookingBranch: Yup.string().required("Booking Branch is required"),
    minLoad: Yup.string().required("Min Load is required"),
    product: Yup.string().required("Product is required"),
    freightBasis: Yup.string().required("Freight Basis is required"),
    creditTerms: Yup.string().required("Credit Terms is required"),
    responsibleBranches: Yup.array()
      .min(1, "Select at least one Responsible Branch")
      .of(Yup.string()),
    modes: Yup.array()
      .min(1, "Select at least one Mode")
      .of(Yup.string()),
    deliveryBranches: Yup.array()
      .min(1, "Select at least one Delivery Branch")
      .of(Yup.string()),
  });

  useEffect(() => {
    const init = async () => {
      setLoading(true);
      const res = await api.get("/cscode/init");

      setBranches(res.data.branches.map((b:any)=>({
        code: b.code,
        label: `${b.code} > ${b.name}`
      })));

      setStates([
        { value: "", label: "[Select State]" },
        ...res.data.states.map((s:any)=>({
          value: s.stateCode,
          label: s.stateName
        }))
      ]);

      setLoading(false);
    };

    init();
  }, []);

  const handleStateChange = async (stateValue: string,setFieldValue: any) => {
    setFieldValue("state", stateValue);
    setFieldValue("city", "");
    setFieldValue("pinCode", "");
    setCities([]);

    if (!stateValue) return;

    setLoading(true);
    const res = await api.get(
      `/cscode/cities?state=${stateValue.split(">")[0]}`
    );

    setCities([{ value: "", text: "[Select City]" }, ...res.data]);
    setLoading(false);
  };

  const handleCityChange = (value: string,setFieldValue: any) => {
    setFieldValue("city", value);

    if (!value) {
      setFieldValue("pinCode", "");
      return;
    }

    const parts = value.split("|");
    const pinCode = parts[2];

    setFieldValue("pinCode", pinCode);
  };

  const handleCustomerSelect = async (value: string, setFieldValue: any) => {
    const parts = value.split(" > ");

    const customerCode = parts[2];
    setSelectedCustomerCode(customerCode);

    setCustomerSearch(parts[0]);
    setCustomerSuggestions([]);

    const res = await api.get(
      `/cscode/customers/detail/${customerCode}`
    );

    if (res.data === "N") return;

    const d = res.data.split(">");

    setFieldValue("customerName", d[2]);
    setFieldValue("customerType", d[3]);
    setFieldValue("panNumber", d[4]);
    setFieldValue("gstNumber", d[5]);
    setFieldValue("address", d[6]);
    setFieldValue("state", d[8]);
    await handleStateChange(d[8], setFieldValue);
    setFieldValue("city", d[7]);
    handleCityChange(d[7], setFieldValue);
    setFieldValue("email", d[11]);
  };

  const handleCustomerSearch = async (text: string) => {
    setCustomerSearch(text);

    if (text.length < 3) {
      setCustomerSuggestions([]);
      return;
    }

    const res = await api.get(
      `/cscode/customers/search?prefix=${encodeURIComponent(text)}`
    );

    setCustomerSuggestions(res.data || []);
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      const payload = {
        userCode: userDetail?.userCode,
        corpCustCode: selectedCustomerCode || "",
        requestBranch: values.requestBranch,
        customerName: values.customerName,
        panNumber: values.panNumber,
        gstNumber: values.gstNumber,
        customerType: values.customerType,
        contractCustomer: values.contractCustomer,

        responsibleBranches: (values.responsibleBranches || []).join(","),
        modes: (values.modes || []).join(","),
        deliveryBranches: (values.deliveryBranches || []).join(","),

        address: values.address,
        state: values.state,
        city: values.city,
        pinCode: values.pinCode,
        email: values.email,
        bookingBranch: values.bookingBranch,

        minLoad: values.minLoad,
        product: values.product,
        freightBasis: values.freightBasis,
        creditTerms: values.creditTerms,
        remarks: values.remarks
      };

      await api.post("/cscode/save", payload);

      setMessage("Record Saved Successfully!");
      setTimeout(() => window.location.reload(), 800);
    } catch (err: any) {
      setMessage(err?.response?.data?.message || "Failed to save CS Code Request!");
    } finally {
      setLoading(false);
    }
  };

  const today = new Date().toISOString().slice(0, 10);
  const defaultBranch =
    selectedBranchCode || userDetail?.branch || userDetail?.branchCode || "";

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer CS Code Request</h2>

        <Formik
          initialValues={{
            requestDate: today,
            requestBranch: defaultBranch,
            customerName: "",
            panNumber: "",
            gstNumber: "",
            customerType: "",
            contractCustomer: "",
            // multi-selects
            responsibleBranches: [] as string[],
            modes: [] as string[],
            deliveryBranches: [] as string[],
            // address
            address: "",
            state: "",
            city: "",
            pinCode: "",
            email: "",
            bookingBranch: "",
            minLoad: "",
            product: "",
            freightBasis: "",
            creditTerms: "",
            remarks: "",
            // LD details
            ldName: "",
            ldDesignation: "",
            ldEmail: "",
            ldContactNo: "",
            // ABD details
            abdName: "",
            abdDesignation: "",
            abdEmail: "",
            abdContactNo: "",
            // Billing
            copyMainToBilling: false,
            billingAddress: "",
            billingPinCode: "",
            billingEmail: "",
            hsnCode: "",
            billPod: "",
            billingRequirement: "",
            deliverySystem: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue, resetForm, isSubmitting }) => (
            <Form>
              {/* Request info row */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Request Date</FieldLabel>
                  <CustomInput name="requestDate" type="date" disabled />
                </div>
                <div>
                  <FieldLabel>Request Branch</FieldLabel>
                  <CustomInput name="requestBranch" disabled />
                </div>
              </div>

              {/* Customer basic details */}
              <div className={styles.sectionHeader}>Customer Details</div>
              <div className={styles.formRow}>
                <div className={styles.autocompleteWrapper}>
                <FieldLabel>Customer Name</FieldLabel>

                <CustomInput
                  name="customerName"
                  value={customerSearch}
                  onChange={(e: any) => {
                    handleCustomerSearch(e.target.value);
                    setFieldValue("customerName", e.target.value);
                  }}
                />

                {customerSuggestions.length > 0 && (
                  <ul className={styles.autocompleteList}>
                    {customerSuggestions.map((s, idx) => (
                      <li
                        key={idx}
                        onClick={() => handleCustomerSelect(s, setFieldValue)}
                      >
                        {s}
                      </li>
                    ))}
                  </ul>
                )}
              </div>
                <div>
                  <FieldLabel>PAN Number</FieldLabel>
                  <CustomInput name="panNumber" />
                </div>
                <div>
                  <FieldLabel>GST Number</FieldLabel>
                  <CustomInput name="gstNumber" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer Type</FieldLabel>
                  <select
                    name="customerType"
                    value={values.customerType}
                    onChange={(e) =>
                      setFieldValue("customerType", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {customerTypes.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <FieldLabel>Contract Customer</FieldLabel>
                  <select
                    name="contractCustomer"
                    value={values.contractCustomer}
                    onChange={(e) =>
                      setFieldValue("contractCustomer", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {contractCustomerOptions.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Multi-selects: Responsible, Mode, Delivery branches */}
              <div className={styles.sectionHeader}>
                Branch / Mode Information
              </div>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Responsible Branch(es)</FieldLabel>
                  <select
                    multiple
                    className={styles.multiSelect}
                    value={values.responsibleBranches}
                    onChange={(e) => {
                      const selected = Array.from(
                        e.target.selectedOptions
                      ).map((o) => o.value);
                      setFieldValue("responsibleBranches", selected);
                    }}
                  >
                    {branches.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                  <div className={styles.hint}>
                    Hold Ctrl / Cmd to select multiple
                  </div>
                </div>

                <div>
                  <FieldLabel>Mode(s)</FieldLabel>
                  <select
                    multiple
                    className={styles.multiSelect}
                    value={values.modes}
                    onChange={(e) => {
                      const selected = Array.from(
                        e.target.selectedOptions
                      ).map((o) => o.value);
                      setFieldValue("modes", selected);
                    }}
                  >
                    {modeOptions.map((m) => (
                      <option key={m.value} value={m.value}>
                        {m.label}
                      </option>
                    ))}
                  </select>
                  <div className={styles.hint}>
                    Hold Ctrl / Cmd to select multiple
                  </div>
                </div>

                <div>
                  <FieldLabel>Booking Branch</FieldLabel>
                  <select
                    name="bookingBranch"
                    value={values.bookingBranch}
                    onChange={(e) =>
                      setFieldValue("bookingBranch", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">[Select]</option>
                    {branches.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Delivery Branch(es)</FieldLabel>
                  <select
                    multiple
                    className={styles.multiSelect}
                    value={values.deliveryBranches}
                    onChange={(e) => {
                      const selected = Array.from(
                        e.target.selectedOptions
                      ).map((o) => o.value);
                      setFieldValue("deliveryBranches", selected);
                    }}
                  >
                    {branches.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                  <div className={styles.hint}>
                    Hold Ctrl / Cmd to select multiple
                  </div>
                </div>
              </div>

              {/* Address block */}
              <div className={styles.sectionHeader}>Address</div>
              <div className={styles.formRow}>
                <div className={styles.fullWidth}>
                  <FieldLabel>Address</FieldLabel>
                  <textarea
                    className={styles.textarea}
                    name="address"
                    value={values.address}
                    onChange={(e) => setFieldValue("address", e.target.value)}
                  />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>State</FieldLabel>
                  <select
                    name="state"
                    value={values.state}
                    onChange={(e) =>
                      handleStateChange(e.target.value, setFieldValue)
                    }
                    className={styles.dropdown}
                  >
                    {states.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>City</FieldLabel>
                  <select
                    name="city"
                    value={values.city}
                    onChange={(e) => handleCityChange(e.target.value, setFieldValue)}
                    className={styles.dropdown}
                  >
                    {cities.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.text}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Pincode</FieldLabel>
                  <CustomInput name="pinCode" disabled />
                </div>

                <div>
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="email" />
                </div>
              </div>

              {/* Commercial info */}
              <div className={styles.sectionHeader}>Commercial Details</div>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Min Load</FieldLabel>
                  <CustomInput name="minLoad" />
                </div>
                <div>
                  <FieldLabel>Product</FieldLabel>
                  <CustomInput name="product" />
                </div>
                <div>
                  <FieldLabel>Freight Basis</FieldLabel>
                  <select
                    name="freightBasis"
                    value={values.freightBasis}
                    onChange={(e) =>
                      setFieldValue("freightBasis", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {freightBasisOptions.map((fb) => (
                      <option key={fb.value} value={fb.value}>
                        {fb.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <FieldLabel>Credit Terms</FieldLabel>
                  <CustomInput name="creditTerms" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.fullWidth}>
                  <FieldLabel>Remarks</FieldLabel>
                  <textarea
                    className={styles.textarea}
                    name="remarks"
                    value={values.remarks}
                    onChange={(e) => setFieldValue("remarks", e.target.value)}
                  />
                </div>
              </div>

              {/* LD & ABD Contacts */}
              <div className={styles.sectionHeader}>
                Logistic / Accountable Contacts
              </div>
              <div className={styles.formRow}>
                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>Logistic Decision (LD)</div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="ldName" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="ldDesignation" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="ldEmail" />
                  <FieldLabel>Contact No</FieldLabel>
                  <CustomInput name="ldContactNo" />
                </div>

                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>
                    Accounts / Billing (ABD)
                  </div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="abdName" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="abdDesignation" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="abdEmail" />
                  <FieldLabel>Contact No</FieldLabel>
                  <CustomInput name="abdContactNo" />
                </div>
              </div>

              {/* Billing block */}
              <div className={styles.sectionHeader}>Billing Details</div>
              <div className={styles.formRow}>
                <label className={styles.checkboxLabel}>
                  <input
                    type="checkbox"
                    checked={values.copyMainToBilling}
                    onChange={(e) => {
                      const checked = e.target.checked;
                      setFieldValue("copyMainToBilling", checked);
                      if (checked) {
                        setFieldValue("billingAddress", values.address);
                        setFieldValue("billingPinCode", values.pinCode);
                        setFieldValue("billingEmail", values.email);
                      }
                    }}
                  />
                  Same as main address
                </label>
              </div>

              <div className={styles.formRow}>
                <div className={styles.fullWidth}>
                  <FieldLabel>Billing Address</FieldLabel>
                  <textarea
                    className={styles.textarea}
                    name="billingAddress"
                    value={values.billingAddress}
                    onChange={(e) =>
                      setFieldValue("billingAddress", e.target.value)
                    }
                  />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Billing Pincode</FieldLabel>
                  <CustomInput name="billingPinCode" />
                </div>
                <div>
                  <FieldLabel>Billing Email</FieldLabel>
                  <CustomInput name="billingEmail" />
                </div>
                <div>
                  <FieldLabel>HSN Code</FieldLabel>
                  <CustomInput name="hsnCode" />
                </div>
                <div>
                  <FieldLabel>Bill POD</FieldLabel>
                  <select
                    name="billPod"
                    value={values.billPod}
                    onChange={(e) => setFieldValue("billPod", e.target.value)}
                    className={styles.dropdown}
                  >
                    {billPodOptions.map((b) => (
                      <option key={b.value} value={b.value}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.fullWidth}>
                  <FieldLabel>Special Billing Requirement</FieldLabel>
                  <textarea
                    className={styles.textarea}
                    name="billingRequirement"
                    value={values.billingRequirement}
                    onChange={(e) =>
                      setFieldValue("billingRequirement", e.target.value)
                    }
                  />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Delivery System</FieldLabel>
                  <select
                    name="deliverySystem"
                    value={values.deliverySystem}
                    onChange={(e) =>
                      setFieldValue("deliverySystem", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {deliverySystemOptions.map((d) => (
                      <option key={d.value} value={d.value}>
                        {d.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Buttons */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Save
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => {
                    resetForm();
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
      </div>
    </DashboardLayout>
  );
};

export default CsCodeRequest;
