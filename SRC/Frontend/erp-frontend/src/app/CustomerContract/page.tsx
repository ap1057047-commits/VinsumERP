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

// ----------- TYPES -----------
type BranchOption = { code: string; label: string };
type CustomerOption = { code: string; label: string };
type CommonOption = { value: string; label: string };

type ContractLine = {
  fromBranch: string;
  toBranch: string;
  paymentBasis: string;
  serviceMode: string;
  uom: string;
  charges: string;
  amount: string;
};

type ExistingContract = {
  empCode: string;
  fromBranch: string;
  toBranch: string;
  fromDate: string;
  toDate: string;
  paymentBasis: string;
  serviceMode: string;
  uom: string;
  charges: string;
  amount: string;
};

// ------------ MAIN COMPONENT ------------
const CustomerContractPage = () => {
  // dropdowns
  const [branchList, setBranchList] = useState<BranchOption[]>([]);
  const [customerList, setCustomerList] = useState<CustomerOption[]>([]);
  const [fromBranchList, setFromBranchList] = useState<BranchOption[]>([]);
  const [toBranchList, setToBranchList] = useState<BranchOption[]>([]);
  const [paymentBasisList, setPaymentBasisList] = useState<CommonOption[]>([]);
  const [serviceModeList, setServiceModeList] = useState<CommonOption[]>([]);
  const [uomList, setUomList] = useState<CommonOption[]>([]);
  const [chargesList, setChargesList] = useState<CommonOption[]>([]);
  const [kamList, setKamList] = useState<CommonOption[]>([]);

  const [contractLines, setContractLines] = useState<ContractLine[]>([]);
  const [existingContracts, setExistingContracts] = useState<ExistingContract[]>(
    []
  );

  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  // ----------- VALIDATION -----------
  const validationSchema = Yup.object({
    branch: Yup.string().required("Branch is required!"),
    customer: Yup.string().required("Customer is required!"),
    fromDate: Yup.string().required("From Date is required!"),
    toDate: Yup.string().required("To Date is required!"),
    kam: Yup.string().required("KAM is required!"),
  });

  // ----------- FETCH DROPDOWNS (API) -----------
  useEffect(() => {
    loadDropdowns();
  }, []);

  async function loadDropdowns() {
    try {
      const [
        branchesRes,
        paymentRes,
        serviceRes,
        uomRes,
        chargesRes,
        kamRes
      ] = await Promise.all([
        api.get("/customer-contract/branches"),
        api.get("/customer-contract/payment-basis"),
        api.get("/customer-contract/service-modes"),
        api.get("/customer-contract/uom"),
        api.get("/customer-contract/charges"),
        api.get("/customer-contract/kam-list"),
      ]);

      setBranchList(branchesRes.data ?? []);
      setFromBranchList(branchesRes.data ?? []);
      setToBranchList(branchesRes.data ?? []);
      setPaymentBasisList(paymentRes.data ?? []);
      setServiceModeList(serviceRes.data ?? []);
      setUomList(uomRes.data ?? []);
      setChargesList(chargesRes.data ?? []);
      setKamList(kamRes.data ?? []);
    } catch (err) {
      console.error("Dropdown load failed:", err);
      setMessage("Failed to load dropdowns!");
    }
  }

  // ----------- FETCH CUSTOMERS BASED ON BRANCH -----------
  async function loadCustomers(branchCode: string) {
    try {
      const res = await api.get(`/customer-contract/customers?branch=${branchCode}`);
      setCustomerList(res.data ?? []);
    } catch (err) {
      console.error("Customer load failed:", err);
      setMessage("Failed to load customers!");
    }
  }

  // ----------- ADD LINE -----------
  const handleAddLine = (
    values: any,
    setFieldValue: (field: string, value: any) => void
  ) => {
    setMessage("");

    const {
      fromBranch,
      toBranch,
      paymentBasis,
      serviceMode,
      uom,
      charges,
      amount
    } = values;

    // ASPX exact validations
    if (!fromBranch) return setMessage("Please Enter Origin Branch !");
    if (!toBranch) return setMessage("Please Enter Destination Branch !");
    if (!paymentBasis) return setMessage("Please Enter Payment Basis !");
    if (!serviceMode) return setMessage("Please Enter Service Type !");
    if (!uom) return setMessage("Please Enter UOM !");
    if (!charges) return setMessage("Please Enter Charges !");
    if (!amount) return setMessage("Please Enter Amount !");

    const newLine: ContractLine = {
      fromBranch,
      toBranch,
      paymentBasis,
      serviceMode,
      uom,
      charges,
      amount
    };

    setContractLines((prev) => [...prev, newLine]);

    // Reset fields like ASPX
    setFieldValue("fromBranch", "");
    setFieldValue("toBranch", "");
    setFieldValue("paymentBasis", "");
    setFieldValue("serviceMode", "");
    setFieldValue("uom", "");
    setFieldValue("charges", "");
    setFieldValue("amount", "");
  };

  // ----------- DELETE ROW -----------
  const handleDeleteLine = async (index: number) => {
    setContractLines((prev) => prev.filter((_, i) => i !== index));
  };

  // ----------- SHOW EXISTING CONTRACTS (API) -----------
  const handleShowExisting = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      const res = await api.get(
        `/customer-contract/rates?fromDate=${values.fromDate}&toDate=${values.toDate}&branch=${values.branch}&customer=${values.customer}`
      );
      setExistingContracts(res.data ?? []);
    } catch (err: any) {
      console.error(err);
      setMessage("Failed to load existing contract rates!");
    } finally {
      setLoading(false);
    }
  };

  // ----------- SAVE / SUBMIT (API) -----------
  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      if (contractLines.length === 0) {
        setMessage("Please add at least one contract line before saving!");
        setLoading(false);
        return;
      }

      // Prepare FormData (file upload + JSON)
      const formData = new FormData();

      const headerJson = {
        branch: values.branch,
        customerCode: values.customer,
        fromDate: values.fromDate,
        toDate: values.toDate,
        kam: values.kam,
        purchaseHead: {
          name: values.purchName,
          mobile: values.purchMobile,
          email: values.purchEmail,
          designation: values.purchDesig,
        },
        billingPerson: {
          name: values.billName,
          mobile: values.billMobile,
          email: values.billEmail,
          designation: values.billDesig,
        },
        financePerson: {
          name: values.finName,
          mobile: values.finMobile,
          email: values.finEmail,
          designation: values.finDesig,
        },
        dispatchPerson: {
          name: values.dispatchName,
          mobile: values.dispatchMobile,
          email: values.dispatchEmail,
          designation: values.dispatchDesig,
        }
      };

      formData.append("header", JSON.stringify(headerJson));
      formData.append("lines", JSON.stringify(contractLines));

      if (values.file) {
        formData.append("file", values.file);
      }

      await api.post("/customer-contract/create", formData, {
        headers: { "Content-Type": "multipart/form-data" }
      });

      setMessage("Customer Contract saved successfully!");

      // Reset grid
      setContractLines([]);

    } catch (err: any) {
      console.error(err);
      setMessage("Failed to save contract!");
    } finally {
      setLoading(false);
    }
  };

  // ----------- RESET ----------- 
  const handleReset = (
    resetForm: () => void,
    setContractLinesLocal: React.Dispatch<React.SetStateAction<ContractLine[]>>
  ) => {
    resetForm();
    setContractLinesLocal([]);
    setMessage("");
  };

  // ----------- UI ----------- 
  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Contract</h2>

        <Formik
          initialValues={{
            branch: "",
            customer: "",
            // contacts
            purchName: "",
            purchMobile: "",
            purchEmail: "",
            purchDesig: "",
            billName: "",
            billMobile: "",
            billEmail: "",
            billDesig: "",
            finName: "",
            finMobile: "",
            finEmail: "",
            finDesig: "",
            dispatchName: "",
            dispatchMobile: "",
            dispatchEmail: "",
            dispatchDesig: "",
            // period
            fromDate: "",
            toDate: "",
            kam: "",
            // line fields
            fromBranch: "",
            toBranch: "",
            paymentBasis: "",
            serviceMode: "",
            uom: "",
            charges: "",
            amount: "",
            // file
            file: null as File | null,
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue, resetForm, isSubmitting }) => (
            <Form>
              {/* Branch + Customer */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    name="branch"
                    value={values.branch}
                    onChange={async (e) => {
                      const branch = e.target.value;
                      setFieldValue("branch", branch);
                      await loadCustomers(branch);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {branchList.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    name="customer"
                    value={values.customer}
                    onChange={(e) => setFieldValue("customer", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {customerList.map((c) => (
                      <option key={c.code} value={c.code}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* CONTACT PERSONS */}
              <div className={styles.sectionHeader}>Contact Details</div>
              <div className={styles.formRow}>
                {/* PURCHASE */}
                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>Purchase Head</div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="purchName" />
                  <FieldLabel>Mobile</FieldLabel>
                  <CustomInput name="purchMobile" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="purchEmail" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="purchDesig" />
                </div>

                {/* BILLING */}
                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>Billing Person</div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="billName" />
                  <FieldLabel>Mobile</FieldLabel>
                  <CustomInput name="billMobile" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="billEmail" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="billDesig" />
                </div>

                {/* FINANCE */}
                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>Finance Person</div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="finName" />
                  <FieldLabel>Mobile</FieldLabel>
                  <CustomInput name="finMobile" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="finEmail" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="finDesig" />
                </div>

                {/* DISPATCH */}
                <div className={styles.contactCard}>
                  <div className={styles.contactTitle}>Dispatch Person</div>
                  <FieldLabel>Name</FieldLabel>
                  <CustomInput name="dispatchName" />
                  <FieldLabel>Mobile</FieldLabel>
                  <CustomInput name="dispatchMobile" />
                  <FieldLabel>Email</FieldLabel>
                  <CustomInput name="dispatchEmail" />
                  <FieldLabel>Designation</FieldLabel>
                  <CustomInput name="dispatchDesig" />
                </div>
              </div>

              {/* PERIOD */}
              <div className={styles.sectionHeader}>Contract Period</div>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>
                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>
                <div>
                  <FieldLabel>KAM</FieldLabel>
                  <select
                    name="kam"
                    value={values.kam}
                    onChange={(e) => setFieldValue("kam", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {kamList.map((k) => (
                      <option key={k.value} value={k.value}>
                        {k.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* CONTRACT LINE ENTRY */}
              <div className={styles.sectionHeader}>Contract Rate Details</div>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Branch</FieldLabel>
                  <select
                    name="fromBranch"
                    value={values.fromBranch}
                    onChange={(e) => setFieldValue("fromBranch", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {fromBranchList.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>To Branch</FieldLabel>
                  <select
                    name="toBranch"
                    value={values.toBranch}
                    onChange={(e) => setFieldValue("toBranch", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {toBranchList.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Payment Basis</FieldLabel>
                  <select
                    name="paymentBasis"
                    value={values.paymentBasis}
                    onChange={(e) => setFieldValue("paymentBasis", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {paymentBasisList.map((p) => (
                      <option key={p.value} value={p.value}>
                        {p.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Service Mode</FieldLabel>
                  <select
                    name="serviceMode"
                    value={values.serviceMode}
                    onChange={(e) => setFieldValue("serviceMode", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {serviceModeList.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>UOM</FieldLabel>
                  <select
                    name="uom"
                    value={values.uom}
                    onChange={(e) => setFieldValue("uom", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {uomList.map((u) => (
                      <option key={u.value} value={u.value}>
                        {u.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Charges</FieldLabel>
                  <select
                    name="charges"
                    value={values.charges}
                    onChange={(e) => setFieldValue("charges", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {chargesList.map((c) => (
                      <option key={c.value} value={c.value}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Amount</FieldLabel>
                  <CustomInput name="amount" type="number" />
                </div>

                {/* ADD BTN */}
                <div className={styles.addButtonCol}>
                  <CustomButton
                    type="button"
                    onClick={() => handleAddLine(values, setFieldValue)}
                  >
                    Add
                  </CustomButton>
                </div>
              </div>

              {/* NEW CONTRACT LINES GRID */}
              {contractLines.length > 0 && (
                <div className={styles.tableContainer}>
                  <div className={styles.sectionHeader}>Contract Lines (New)</div>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>From Branch</th>
                        <th>To Branch</th>
                        <th>Payment Basis</th>
                        <th>Service Mode</th>
                        <th>UOM</th>
                        <th>Charges</th>
                        <th>Amount</th>
                        <th>Action</th>
                      </tr>
                    </thead>
                    <tbody>
                      {contractLines.map((line, idx) => (
                        <tr key={idx}>
                          <td>{line.fromBranch}</td>
                          <td>{line.toBranch}</td>
                          <td>{line.paymentBasis}</td>
                          <td>{line.serviceMode}</td>
                          <td>{line.uom}</td>
                          <td>{line.charges}</td>
                          <td>{line.amount}</td>
                          <td>
                            <button
                              type="button"
                              className={styles.deleteBtn}
                              onClick={() => handleDeleteLine(idx)}
                            >
                              Delete
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {/* EXISTING CONTRACT GRID */}
              {existingContracts.length > 0 && (
                <div className={styles.tableContainer}>
                  <div className={styles.sectionHeader}>
                    Existing Contract Rates
                  </div>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>Emp Code</th>
                        <th>From Branch</th>
                        <th>To Branch</th>
                        <th>From Date</th>
                        <th>To Date</th>
                        <th>Payment Basis</th>
                        <th>Service Mode</th>
                        <th>UOM</th>
                        <th>Charges</th>
                        <th>Amount</th>
                      </tr>
                    </thead>
                    <tbody>
                      {existingContracts.map((row, idx) => (
                        <tr key={idx}>
                          <td>{row.empCode}</td>
                          <td>{row.fromBranch}</td>
                          <td>{row.toBranch}</td>
                          <td>{row.fromDate}</td>
                          <td>{row.toDate}</td>
                          <td>{row.paymentBasis}</td>
                          <td>{row.serviceMode}</td>
                          <td>{row.uom}</td>
                          <td>{row.charges}</td>
                          <td>{row.amount}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {/* FILE UPLOAD */}
              <div className={styles.sectionHeader}>File Upload</div>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Select File</FieldLabel>
                  <input
                    type="file"
                    onChange={(e) =>
                      setFieldValue("file", e.target.files?.[0] || null)
                    }
                    className={styles.fileInput}
                  />
                </div>
              </div>

              {/* BUTTON ROW */}
              <div className={styles.buttonRow}>
                <CustomButton
                  type="button"
                  onClick={() => handleShowExisting(values)}
                >
                  Show Existing
                </CustomButton>

                <CustomButton type="submit" disabled={isSubmitting}>
                  Save
                </CustomButton>

                <CustomButton
                  type="button"
                  onClick={() => handleReset(resetForm, setContractLines)}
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

export default CustomerContractPage;
