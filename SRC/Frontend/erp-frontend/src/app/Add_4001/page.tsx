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

interface CustomerOption {
  customerCode: string;
  display: string;
}

interface SelectOption {
  label: string;
  value: string;
}

interface FormValues {
  customerSelect: string;

  customerName: string;
  customerPAN: string;
  gstin: string;
  customerType: string;
  regType: string;
  taxApplicable: string;
  isActive: string;
  fcmFlag: string;
  billPartyStatus: string;
  billingBase: string;
  billWithoutPod: string;

  address: string;
  country: string;
  state: string;
  city: string;
  pinCode: string;
  website: string;

  dealingPerson1: string;
  email1: string;
  landline1: string;
  mobile1: string;

  dealingPerson2: string;
  email2: string;
  landline2: string;
  mobile2: string;

  cft: string;
  creditDays: string;
  vendorCode: string;
}

const buildCftOptions = (): SelectOption[] => {
  const opts: SelectOption[] = [{ label: "Select", value: "" }];
  for (let i = 15.0; i > 0.0 + 1e-9; i -= 0.1) {
    const val = i.toFixed(2);
    opts.push({ label: val, value: val });
  }
  return opts;
};

const cftOptions = buildCftOptions();

const FrmAdd4001Customer = () => {
  const {userDetail} = useAppSelector((state) => state.auth);
  const [customerOptions, setCustomerOptions] = useState<CustomerOption[]>([]);
  const [countries, setCountries] = useState<SelectOption[]>([]);
  const [states, setStates] = useState<SelectOption[]>([]);
  const [cities, setCities] = useState<SelectOption[]>([]);
  const [pincodes, setPincodes] = useState<SelectOption[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [lastUpdatedBy, setLastUpdatedBy] = useState<string | null>(null);
  const [lastUpdatedOn, setLastUpdatedOn] = useState<string | null>(null);

  const validationSchema = Yup.object({
    customerSelect: Yup.string().required("Please select Customer or *** Add New ***!"),

    customerName: Yup.string().required("Customer Name required!"),
    customerPAN: Yup.string()
      .required("Customer PAN required!")
      .matches(
        /^([A-Za-z]){5}([0-9]){4}([A-Za-z]){1}$/,
        "Invalid PAN format!"
      ),
    gstin: Yup.string()
      .required("Customer GSTIN required!")
      .length(15, "GSTIN must be 15 characters!"),

    address: Yup.string().required("Address required!"),
    country: Yup.string().required("Country required!"),
    state: Yup.string().required("State required!"),
    city: Yup.string().required("City required!"),
    pinCode: Yup.string().required("Pincode required!"),

    dealingPerson1: Yup.string().required("Dealing Person 1 required!"),
    email1: Yup.string()
      .required("Email 1 required!")
      .email("Invalid Email 1!"),

    landline1: Yup.string().test(
      "contact1",
      "At least one Contact No. required!",
      function (value) {
        const { mobile1 } = this.parent as FormValues;
        if (!value && !mobile1) return false;
        if (value && value.length > 0 && value.length < 10) {
          return this.createError({ message: "Landline 1 must be at least 10 digits!" });
        }
        return true;
      }
    ),
    mobile1: Yup.string().test(
      "contact1len",
      "Mobile 1 must be at least 10 digits!",
      function (value) {
        if (value && value.length > 0 && value.length < 10) {
          return false;
        }
        return true;
      }
    ),

    landline2: Yup.string().test(
      "landline2len",
      "Landline 2 must be at least 10 digits!",
      (value) => !value || value.length === 0 || value.length >= 10
    ),
    mobile2: Yup.string().test(
      "mobile2len",
      "Mobile 2 must be at least 10 digits!",
      (value) => !value || value.length === 0 || value.length >= 10
    ),

    cft: Yup.string().required("Select CFT!"),

    creditDays: Yup.string().test(
      "creditDaysNumber",
      "Credit Days must be a non-negative number!",
      (value) => {
        if (!value) return true;
        const n = Number(value);
        return !isNaN(n) && n >= 0;
      }
    ),
  });

  const initialValues: FormValues = {
    customerSelect: "",

    customerName: "",
    customerPAN: "",
    gstin: "",
    customerType: "0",
    regType: "R",
    taxApplicable: "Y",
    isActive: "Y",
    fcmFlag: "N",
    billPartyStatus: "Y",
    billingBase: "BASIC",
    billWithoutPod: "N",

    address: "",
    country: "",
    state: "",
    city: "",
    pinCode: "",
    website: "",

    dealingPerson1: "",
    email1: "",
    landline1: "",
    mobile1: "",

    dealingPerson2: "",
    email2: "",
    landline2: "",
    mobile2: "",

    cft: "",
    creditDays: "",
    vendorCode: "",
  };

  useEffect(() => {
    const loadDropdowns = async () => {
      try {
        setMessage("");

        const res = await api.get("/customer-master/init");
        const data = res.data;

        const customers = data.customers;
        setCustomerOptions([
          { customerCode: "", display: "[Select Customer]" },
          { customerCode: "NEW", display: "*** Add New ***" },
          ...customers.map((c: any) => ({
            customerCode: c.customerCode,
            display: `${c.customerCode} - ${c.customerName}`,
          })),
        ]);

        const countries = data.countries;
        setCountries([
          { label: "[Select Country]", value: "" },
          ...countries.map((c: any) => ({
            label: c.countryName,
            value: c.countryCode + "|" + c.countryName,
          })),
        ]);
      } catch (err: any) {
        console.error(err);
        setMessage(err.response?.data?.message || "Failed to load dropdowns!");
      }
    };

    loadDropdowns();
  }, []);

  const loadStates = async (countryVal: string) => {
    if (!countryVal) {
      setStates([]);
      return;
    }
    const res = await api.get(`/customer-master/states?countryCode=${encodeURIComponent(countryVal)}`);
    const data = res.data || [];
    setStates([
      { label: "[Select State]", value: "" },
      ...data.map((s: any) => ({
        label: `${s.stateCode} > ${s.stateName}`,
        value: `${s.stateCode}>${s.stateName}`,
      })),
    ]);
  };

  const loadCities = async (stateVal: string, countryVal: string) => {
    if (!stateVal) {
      setCities([]);
      return;
    }
    const res = await api.get(`/customer-master/cities?state=${encodeURIComponent(stateVal)}&countryCode=${countryVal}`);
    const data = res.data || [];
    setCities([
      { label: "[Select City]", value: "" },
      ...data.map((c: any) => ({
        label: `${c.cityName}`,
        value: `${c.cityCode}`,
      })),
    ]);
  };

  const loadPincodes = async (cityVal: string) => {
    if (!cityVal) {
      setPincodes([]);
      return;
    }
    const res = await api.get(`/customer-master/pincodes?cityCode=${encodeURIComponent(cityVal)}`);
    const data = res.data || [];
    setPincodes([
      { label: "[Select Pincode]", value: "" },
      ...data.map((p: any) => ({
        label: p.pinCode,
        value: p.pinCode,
      })),
    ]);
  };

  const handleCustomerChange = async (code: string,setFieldValue: (field: string, value: any) => void) => {
    setMessage("");
    setFieldValue("customerSelect", code);

    if (!code) {
      return;
    }

    if (code === "NEW") {
      setFieldValue("customerName", "");
      setFieldValue("customerPAN", "");
      setFieldValue("gstin", "");
      setFieldValue("customerType", "0");
      setFieldValue("regType", "R");
      setFieldValue("taxApplicable", "Y");
      setFieldValue("isActive", "Y");
      setFieldValue("fcmFlag", "N");
      setFieldValue("billPartyStatus", "Y");
      setFieldValue("billingBase", "BASIC");
      setFieldValue("billWithoutPod", "N");

      setFieldValue("address", "");
      setFieldValue("country", "");
      setFieldValue("state", "");
      setFieldValue("city", "");
      setFieldValue("pinCode", "");
      setFieldValue("website", "");

      setFieldValue("dealingPerson1", "");
      setFieldValue("email1", "");
      setFieldValue("landline1", "");
      setFieldValue("mobile1", "");

      setFieldValue("dealingPerson2", "");
      setFieldValue("email2", "");
      setFieldValue("landline2", "");
      setFieldValue("mobile2", "");

      setFieldValue("cft", "");
      setFieldValue("creditDays", "");
      setFieldValue("vendorCode", "");

      setStates([]);
      setCities([]);
      setPincodes([]);

      setLastUpdatedBy(null);
      setLastUpdatedOn(null);
      return;
    }

    setLoading(true);
    try {
      let detail: Partial<FormValues> | null = null;

      const res = await api.get(`/customers/${code}`);
      detail = res.data || null;

      if (!detail) {
        setMessage("No details found for selected customer!");
        return;
      }

      // pre-load cascades
      if (detail.country) await loadStates(detail.country);
      if (detail.state) await loadCities(detail.state, detail.country ?? '');
      if (detail.city) await loadPincodes(detail.city);

      Object.entries(detail).forEach(([k, v]) => {
        setFieldValue(k, v);
      });

      // mock audit info
      setLastUpdatedBy(userDetail?.userCode);
      setLastUpdatedOn("12-Nov-2025 10:30");
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to load customer details!");
    } finally {
      setLoading(false);
    }
  };

  // ---------- Submit (Save) ----------
  const handleSubmit = async (values: FormValues, resetForm: () => void) => {
    setLoading(true);
    setMessage("");

    try {
      const isNew = values.customerSelect === "NEW";

      const payload = {
        // these names mirror your SQL fields loosely
        customerCode: isNew ? null : values.customerSelect,
        customerName: values.customerName.toUpperCase().trim(),
        type: values.customerType,
        panNumber: values.customerPAN.toUpperCase().trim(),
        gstin: values.gstin.toUpperCase().trim(),
        taxApplicable: values.taxApplicable,
        address: values.address.trim(),
        city: values.city,
        state: values.state,
        pinCode: values.pinCode,
        country: values.country,
        website: values.website.toLowerCase().trim(),
        dealingPerson1: values.dealingPerson1.trim(),
        email1: values.email1.toLowerCase().trim(),
        landlineNo1: values.landline1 || null,
        mobileNo1: values.mobile1 || null,
        dealingPerson2: values.dealingPerson2.trim(),
        email2: values.email2.toLowerCase().trim(),
        landlineNo2: values.landline2 || null,
        mobileNo2: values.mobile2 || null,
        isActive: values.isActive,
        billPartyStatus: values.billPartyStatus,
        regStatus: values.regType,
        fcmFlag: values.fcmFlag,
        cft: values.cft,
        creditDays: values.creditDays ? Number(values.creditDays) : null,
        vendorCodeNew: values.vendorCode.trim(),
        billingBase: values.billingBase,
        billWithoutPod: values.billWithoutPod,
      };

      if (isNew) {
        await api.post("/customers", payload);
        setMessage("New Customer Created successfully!");
      } else {
        await api.put(`/customers/${values.customerSelect}`, payload);
        setMessage("Customer updated successfully!");
      }

      setLastUpdatedBy("CURRENT_USER");
      setLastUpdatedOn(new Date().toLocaleString());
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to save Customer!");
    } finally {
      setLoading(false);
    }
  };

  // ---------- Delete ----------
  const handleDelete = async (values: FormValues, resetForm: () => void) => {
    if (!values.customerSelect || values.customerSelect === "NEW") return;

    const confirmed = window.confirm(
      `Are you sure you want to delete Customer ${values.customerSelect}?`
    );
    if (!confirmed) return;

    setLoading(true);
    setMessage("");

    try {
      await api.delete(
        `/customer/delete?customerId=${encodeURIComponent(values.customerSelect)}`
      );
      setMessage("Customer deleted successfully!");

      resetForm();
      setLastUpdatedBy(null);
      setLastUpdatedOn(null);
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to delete customer!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Master (Add_4001)</h2>

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={(vals, { resetForm }) => handleSubmit(vals, resetForm)}
        >
          {({ values, setFieldValue, resetForm, isSubmitting }) => (
            <Form>
              {/* Row 0: Customer selection */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    name="customerSelect"
                    value={values.customerSelect}
                    onChange={(e) =>
                      handleCustomerChange(e.target.value, setFieldValue)
                    }
                    className={styles.dropdown}
                  >
                    {customerOptions.map((c) => (
                      <option key={c.customerCode} value={c.customerCode}>
                        {c.display}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Row 1: Basic details */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer Name</FieldLabel>
                  <CustomInput name="customerName" placeholder="Customer Name" />
                </div>
                <div>
                  <FieldLabel>Customer PAN</FieldLabel>
                  <CustomInput name="customerPAN" placeholder="ABCDE1234F" />
                </div>
                <div>
                  <FieldLabel>Customer GSTIN</FieldLabel>
                  <CustomInput name="gstin" placeholder="27ABCDE1234F1Z5" />
                </div>
              </div>

              {/* Row 2: Type / Reg / Tax */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Customer Type</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="customerType"
                        value="0"
                        checked={values.customerType === "0"}
                        onChange={(e) =>
                          setFieldValue("customerType", e.target.value)
                        }
                      />
                      Regular
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="customerType"
                        value="1"
                        checked={values.customerType === "1"}
                        onChange={(e) =>
                          setFieldValue("customerType", e.target.value)
                        }
                      />
                      Customer
                    </label>
                  </div>
                </div>

                <div>
                  <FieldLabel>Reg Type</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="regType"
                        value="R"
                        checked={values.regType === "R"}
                        onChange={(e) =>
                          setFieldValue("regType", e.target.value)
                        }
                      />
                      Registered
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="regType"
                        value="U"
                        checked={values.regType === "U"}
                        onChange={(e) =>
                          setFieldValue("regType", e.target.value)
                        }
                      />
                      Unregistered
                    </label>
                  </div>
                </div>

                <div>
                  <FieldLabel>Tax Applicable</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="taxApplicable"
                        value="Y"
                        checked={values.taxApplicable === "Y"}
                        onChange={(e) =>
                          setFieldValue("taxApplicable", e.target.value)
                        }
                      />
                      Yes
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="taxApplicable"
                        value="N"
                        checked={values.taxApplicable === "N"}
                        onChange={(e) =>
                          setFieldValue("taxApplicable", e.target.value)
                        }
                      />
                      No
                    </label>
                  </div>
                </div>
              </div>

              {/* Row 3: Address + Website */}
              <div className={styles.formRow}>
                <div style={{ flex: 2 }}>
                  <FieldLabel>Address</FieldLabel>
                  <textarea
                    name="address"
                    value={values.address}
                    onChange={(e) => setFieldValue("address", e.target.value)}
                    className={styles.textarea}
                    placeholder="Address"
                  />
                </div>
                <div>
                  <FieldLabel>Website</FieldLabel>
                  <CustomInput name="website" placeholder="www.example.com" />
                </div>
              </div>

              {/* Row 4: Country / State / City / Pin */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Country</FieldLabel>
                  <select
                    name="country"
                    value={values.country}
                    onChange={async (e) => {
                      const val = e.target.value;
                      setFieldValue("country", val);
                      setFieldValue("state", "");
                      setFieldValue("city", "");
                      setFieldValue("pinCode", "");
                      setCities([]);
                      setPincodes([]);
                      await loadStates(val);
                    }}
                    className={styles.dropdown}
                  >
                    {countries.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>State</FieldLabel>
                  <select
                    name="state"
                    value={values.state}
                    onChange={async (e) => {
                      const val = e.target.value;
                      setFieldValue("state", val);
                      setFieldValue("city", "");
                      setFieldValue("pinCode", "");
                      setPincodes([]);
                      await loadCities(val, values.country);
                    }}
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
                    onChange={async (e) => {
                      const val = e.target.value;
                      setFieldValue("city", val);
                      setFieldValue("pinCode", "");
                      await loadPincodes(val);
                    }}
                    className={styles.dropdown}
                  >
                    {cities.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Pincode</FieldLabel>
                  <select
                    name="pinCode"
                    value={values.pinCode}
                    onChange={(e) => setFieldValue("pinCode", e.target.value)}
                    className={styles.dropdown}
                  >
                    {pincodes.map((p) => (
                      <option key={p.value} value={p.value}>
                        {p.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Row 5: Contact Person 1 */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Dealing Person 1</FieldLabel>
                  <CustomInput name="dealingPerson1" placeholder="Name" />
                </div>
                <div>
                  <FieldLabel>Email 1</FieldLabel>
                  <CustomInput name="email1" placeholder="email1@domain.com" />
                </div>
                <div>
                  <FieldLabel>Landline 1</FieldLabel>
                  <CustomInput name="landline1" placeholder="022XXXXXXX" />
                </div>
                <div>
                  <FieldLabel>Mobile 1</FieldLabel>
                  <CustomInput name="mobile1" placeholder="9XXXXXXXXX" />
                </div>
              </div>

              {/* Row 6: Contact Person 2 */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Dealing Person 2</FieldLabel>
                  <CustomInput name="dealingPerson2" placeholder="Name" />
                </div>
                <div>
                  <FieldLabel>Email 2</FieldLabel>
                  <CustomInput name="email2" placeholder="email2@domain.com" />
                </div>
                <div>
                  <FieldLabel>Landline 2</FieldLabel>
                  <CustomInput name="landline2" placeholder="022XXXXXXX" />
                </div>
                <div>
                  <FieldLabel>Mobile 2</FieldLabel>
                  <CustomInput name="mobile2" placeholder="9XXXXXXXXX" />
                </div>
              </div>

              {/* Row 7: CFT + Credit Days + Vendor + FCM */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>CFT</FieldLabel>
                  <select
                    name="cft"
                    value={values.cft}
                    onChange={(e) => setFieldValue("cft", e.target.value)}
                    className={styles.dropdown}
                  >
                    {cftOptions.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <FieldLabel>Credit Days</FieldLabel>
                  <CustomInput
                    name="creditDays"
                    placeholder="0"
                    type="number"
                  />
                </div>
                <div>
                  <FieldLabel>Vendor Code</FieldLabel>
                  <CustomInput
                    name="vendorCode"
                    placeholder="Vendor Code"
                  />
                </div>
                <div>
                  <FieldLabel>FCM Flag</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="fcmFlag"
                        value="Y"
                        checked={values.fcmFlag === "Y"}
                        onChange={(e) =>
                          setFieldValue("fcmFlag", e.target.value)
                        }
                      />
                      Yes
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="fcmFlag"
                        value="N"
                        checked={values.fcmFlag === "N"}
                        onChange={(e) =>
                          setFieldValue("fcmFlag", e.target.value)
                        }
                      />
                      No
                    </label>
                  </div>
                </div>
              </div>

              {/* Row 8: Status + Billing */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Is Active</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="isActive"
                        value="Y"
                        checked={values.isActive === "Y"}
                        onChange={(e) =>
                          setFieldValue("isActive", e.target.value)
                        }
                      />
                      Yes
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="isActive"
                        value="N"
                        checked={values.isActive === "N"}
                        onChange={(e) =>
                          setFieldValue("isActive", e.target.value)
                        }
                      />
                      No
                    </label>
                  </div>
                </div>

                <div>
                  <FieldLabel>Bill Party Status</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="billPartyStatus"
                        value="Y"
                        checked={values.billPartyStatus === "Y"}
                        onChange={(e) =>
                          setFieldValue("billPartyStatus", e.target.value)
                        }
                      />
                      Yes
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="billPartyStatus"
                        value="N"
                        checked={values.billPartyStatus === "N"}
                        onChange={(e) =>
                          setFieldValue("billPartyStatus", e.target.value)
                        }
                      />
                      No
                    </label>
                  </div>
                </div>

                <div>
                  <FieldLabel>Billing Base</FieldLabel>
                  <select
                    name="billingBase"
                    value={values.billingBase}
                    onChange={(e) =>
                      setFieldValue("billingBase", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="BASIC">Basic</option>
                    <option value="COMMERCIAL">Commercial</option>
                    <option value="TRANSPORT">Transport</option>
                  </select>
                </div>

                <div>
                  <FieldLabel>Bill Without POD</FieldLabel>
                  <div className={styles.radioGroup}>
                    <label>
                      <input
                        type="radio"
                        name="billWithoutPod"
                        value="Y"
                        checked={values.billWithoutPod === "Y"}
                        onChange={(e) =>
                          setFieldValue("billWithoutPod", e.target.value)
                        }
                      />
                      Yes
                    </label>
                    <label>
                      <input
                        type="radio"
                        name="billWithoutPod"
                        value="N"
                        checked={values.billWithoutPod === "N"}
                        onChange={(e) =>
                          setFieldValue("billWithoutPod", e.target.value)
                        }
                      />
                      No
                    </label>
                  </div>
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
                    setLastUpdatedBy(null);
                    setLastUpdatedOn(null);
                  }}
                >
                  Reset
                </CustomButton>
                {values.customerSelect &&
                  values.customerSelect !== "NEW" && (
                    <CustomButton
                      type="button"
                      onClick={() => handleDelete(values, resetForm)}
                    >
                      Delete
                    </CustomButton>
                  )}
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}

        {message && <div className={styles.message}>{message}</div>}

        {/* Audit Section */}
        {(lastUpdatedBy || lastUpdatedOn) && (
          <div className={styles.auditBox}>
            Last Update By{" "}
            <b>{lastUpdatedBy ?? "N/A"}</b>{" "}
            {lastUpdatedOn ? (
              <>
                at <b>{lastUpdatedOn}</b>
              </>
            ) : null}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
};

export default FrmAdd4001Customer;
