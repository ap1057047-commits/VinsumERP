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

type BranchOption = { code: string; label: string };
type CustomerOption = { code: string; label: string };
type ContractOption = { number: string; label: string };

type RateRow = {
  fromBranch: string;
  toBranch: string;
  mode: string;
  chargeType: string;
  tatHrs: string;
  vehicleType: string;
  minWeight: string;
  rate: string;
  freight: string;
  fuel: string;
  dkt: string;
  wb: string;
  pickup: string;
  delivery: string;
  odaPickup: string;
  odaDelivery: string;
  rovFovPer: string;
  toPay: string;
  cod: string;
  dacc: string;
  minimun: string;
  cft: string;
  loading: string;
  unloading: string;
  mathadi: string;
  hamali: string;
  emptyReversal: string;
  emptyLocalReversal: string;
  wh: string;
  misc: string;
};

type ContractHeader = {
  validFrom: string;
  validTo: string;
  applicable: string;
  dieselRate: string;
  remarks: string;
  creditDays: string;
  demurrageFreeDays: string;
  loadingUnloadingScope: string;
  salesPerson: string;
  warehouseService: string; // "Y"/"N"
  dieselHikeClause: string;
  pickupCharge: string;
  deliveryCharge: string;
  fov: string; // "Y"/"N"
  fuelCharge: string; // "Y"/"N"
  unionCharge: string; // "Y"/"N"
  cftKg: string;
  docketCharge: string; // "Y"/"N"
  airwayBill: string; // "Y"/"N"
  greenTax: string; // "Y"/"N"
  minimumWeight: string; // "Y"/"N"
};

const initialHeaderValues: ContractHeader = {
  validFrom: "",
  validTo: "",
  applicable: "",
  dieselRate: "",
  remarks: "",
  creditDays: "",
  demurrageFreeDays: "",
  loadingUnloadingScope: "",
  salesPerson: "",
  warehouseService: "N",
  dieselHikeClause: "",
  pickupCharge: "",
  deliveryCharge: "",
  fov: "N",
  fuelCharge: "N",
  unionCharge: "N",
  cftKg: "",
  docketCharge: "N",
  airwayBill: "N",
  greenTax: "N",
  minimumWeight: "N",
};

const emptyRow: RateRow = {
  fromBranch: "",
  toBranch: "",
  mode: "",
  chargeType: "",
  tatHrs: "",
  vehicleType: "",
  minWeight: "",
  rate: "",
  freight: "",
  fuel: "",
  dkt: "",
  wb: "",
  pickup: "",
  delivery: "",
  odaPickup: "",
  odaDelivery: "",
  rovFovPer: "",
  toPay: "",
  cod: "",
  dacc: "",
  minimun: "",
  cft: "",
  loading: "",
  unloading: "",
  mathadi: "",
  hamali: "",
  emptyReversal: "",
  emptyLocalReversal: "",
  wh: "",
  misc: "",
};

const validationSchema = Yup.object({
  branch: Yup.string().required("Branch is required!"),
  customer: Yup.string().required("Customer is required!"),
  contract: Yup.string().required("Contract is required!"),
  validFrom: Yup.string().required("Valid From is required!"),
  validTo: Yup.string().required("Valid To is required!"),
  applicable: Yup.string().required("Applicable is required!"),
  dieselRate: Yup.number()
    .typeError("Diesel Rate must be a number")
    .required("Diesel Rate is required!"),
});

const CustomerRateMasterV1 = () => {
  const [branchList, setBranchList] = useState<BranchOption[]>([]);
  const [customerList, setCustomerList] = useState<CustomerOption[]>([]);
  const [contractList, setContractList] = useState<ContractOption[]>([]);

  const [rows, setRows] = useState<RateRow[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  // simple static options (you can later make APIs if needed)
  const modeOptions = [
    { value: "", label: "Select" },
    { value: "R", label: "Road" },
    { value: "A", label: "Air" },
    { value: "T", label: "Train" },
  ];

  const chargeTypeOptions = [
    { value: "", label: "Select" },
    { value: "FTL", label: "FTL" },
    { value: "LTL", label: "LTL" },
    { value: "ODA", label: "ODA" },
  ];

  const vehicleTypeOptions = [
    { value: "", label: "Select" },
    { value: "LCV", label: "LCV" },
    { value: "TRUCK", label: "Truck" },
    { value: "CONTAINER", label: "Container" },
  ];

  const applicableOptions = [
    { value: "", label: "Select" },
    { value: "ALL", label: "All" },
    { value: "PAID", label: "Paid" },
    { value: "TOPAY", label: "To Pay" },
    { value: "TBB", label: "To be Billed" },
  ];

  const yesNoOptions = [
    { value: "Y", label: "Yes" },
    { value: "N", label: "No" },
  ];

  // ---------- Load branches on mount ----------
  useEffect(() => {
    const fetchBranches = async () => {
      try {
        const res = await api.get("/customer-rate/branches");
        const data = res.data || [];
        setBranchList(
          data.map((b: any) => ({
            code: b.branchCode,
            label: `${b.branchCode} - ${b.branchName}`,
          }))
        );
      } catch (err) {
        console.error("Failed to load branches", err);
      }
    };

    fetchBranches();
  }, []);

  // ---------- Load customers when branch changes ----------
  const loadCustomers = async (branchCode: string) => {
    try {
      const res = await api.get(
        `/customer-rate/customers?branchCode=${encodeURIComponent(branchCode)}`
      );
      const data = res.data || [];
      setCustomerList(
        data.map((c: any) => ({
          code: c.customerCode,
          label: `${c.customerCode} - ${c.customerName}`,
        }))
      );
    } catch (err) {
      console.error("Failed to load customers", err);
      setCustomerList([]);
    }
  };

  // ---------- Load contracts when customer changes ----------
  const loadContracts = async (customerCode: string) => {
    try {
      const res = await api.get(
        `/customer-rate/contracts?customerCode=${encodeURIComponent(
          customerCode
        )}`
      );
      const data = res.data || [];
      setContractList(
        data.map((c: any) => ({
          number: c.contractNo,
          label: `${c.contractNo} - ${c.validFrom} to ${c.validTo}`,
        }))
      );
    } catch (err) {
      console.error("Failed to load contracts", err);
      setContractList([]);
    }
  };

  // ---------- Load contract header + grid when "Show" is clicked ----------
  const handleShow = async (
    values: any,
    setFieldValue: (field: string, value: any) => void
  ) => {
    setMessage("");
    setLoading(true);
    try {
      if (!values.branch) {
        setMessage("Please select Branch!");
        setLoading(false);
        return;
      }
      if (!values.customer) {
        setMessage("Please select Customer!");
        setLoading(false);
        return;
      }
      if (!values.contract) {
        setMessage("Please select Contract!");
        setLoading(false);
        return;
      }

      const q = new URLSearchParams({
        branch: values.branch,
        customerCode: values.customer,
        contractNo: values.contract,
      });

      // HEADER
      const headerRes = await api.get(
        `/customer-rate/header?${q.toString()}`
      );
      const header: Partial<ContractHeader> & { agreementFile?: string } =
        headerRes.data || {};

      // fill header fields (fallback to default values if API doesn't send)
      Object.entries(initialHeaderValues).forEach(([key, defaultVal]) => {
        // @ts-ignore
        setFieldValue(key, header[key as keyof ContractHeader] ?? defaultVal);
      });

      // if backend returns current agreement file name
      if (header.agreementFile) {
        setFieldValue("agreementFile", header.agreementFile);
      } else {
        setFieldValue("agreementFile", "");
      }

      // GRID
      const gridRes = await api.get(`/customer-rate/lines?${q.toString()}`);
      const gridData: any[] = gridRes.data || [];

      if (gridData.length > 0) {
        const mapped: RateRow[] = gridData.map((r) => ({
          fromBranch: r.fromBranch ?? "",
          toBranch: r.toBranch ?? "",
          mode: r.mode ?? "",
          chargeType: r.chargeType ?? "",
          tatHrs: r.tatHrs?.toString() ?? "",
          vehicleType: r.vehicleType ?? "",
          minWeight: r.minimumWeight?.toString() ?? "",
          rate: r.rate?.toString() ?? "",
          freight: r.freight?.toString() ?? "",
          fuel: r.fuel?.toString() ?? "",
          dkt: r.dkt?.toString() ?? "",
          wb: r.wb?.toString() ?? "",
          pickup: r.pickup?.toString() ?? "",
          delivery: r.delivery?.toString() ?? "",
          odaPickup: r.odaPickup?.toString() ?? "",
          odaDelivery: r.odaDelivery?.toString() ?? "",
          rovFovPer: r.rovFovPer?.toString() ?? "",
          toPay: r.toPay?.toString() ?? "",
          cod: r.cod?.toString() ?? "",
          dacc: r.dacc?.toString() ?? "",
          minimun: r.minimun?.toString() ?? "",
          cft: r.cft?.toString() ?? "",
          loading: r.loading?.toString() ?? "",
          unloading: r.unloading?.toString() ?? "",
          mathadi: r.mathadi?.toString() ?? "",
          hamali: r.hamali?.toString() ?? "",
          emptyReversal: r.emptyReversal?.toString() ?? "",
          emptyLocalReversal: r.emptyLocalReversal?.toString() ?? "",
          wh: r.wh?.toString() ?? "",
          misc: r.misc?.toString() ?? "",
        }));
        setRows(mapped);
      } else {
        // no rates yet → start with few empty rows
        setRows([emptyRow, emptyRow, emptyRow]);
        setMessage("No existing rates found. You can create new rows.");
      }
    } catch (err: any) {
      console.error("Failed to load contract rates", err);
      setMessage(
        err?.response?.data?.message || "Failed to fetch contract data!"
      );
    } finally {
      setLoading(false);
    }
  };

  // ---------- Handle grid cell change ----------
  const updateRow = (index: number, field: keyof RateRow, value: string) => {
    setRows((prev) => {
      const copy = [...prev];
      copy[index] = { ...copy[index], [field]: value };
      return copy;
    });
  };

  // ---------- Add new blank row at bottom ----------
  const addRow = () => {
    setRows((prev) => [...prev, { ...emptyRow }]);
  };

  // ---------- Delete row ----------
  const deleteRow = (index: number) => {
    setRows((prev) => prev.filter((_, i) => i !== index));
  };

  // ---------- Submit / Save ----------
  const handleSave = async (values: any) => {
    setMessage("");
    setLoading(true);
    try {
      // filter rows where we have essential keys
      const validLines = rows.filter(
        (r) =>
          r.fromBranch &&
          r.toBranch &&
          r.mode &&
          r.chargeType &&
          (r.rate || r.freight || r.fuel)
      );

      if (validLines.length === 0) {
        setMessage("Please enter at least one valid rate row before saving!");
        setLoading(false);
        return;
      }

      const payload = {
        header: {
          branch: values.branch,
          customerCode: values.customer,
          contractNo: values.contract,
          validFrom: values.validFrom,
          validTo: values.validTo,
          applicable: values.applicable,
          dieselRate: values.dieselRate,
          remarks: values.remarks,
          creditDays: values.creditDays,
          demurrageFreeDays: values.demurrageFreeDays,
          loadingUnloadingScope: values.loadingUnloadingScope,
          salesPerson: values.salesPerson,
          warehouseService: values.warehouseService,
          dieselHikeClause: values.dieselHikeClause,
          pickupCharge: values.pickupCharge,
          deliveryCharge: values.deliveryCharge,
          fov: values.fov,
          fuelCharge: values.fuelCharge,
          unionCharge: values.unionCharge,
          cftKg: values.cftKg,
          docketCharge: values.docketCharge,
          airwayBill: values.airwayBill,
          greenTax: values.greenTax,
          minimumWeight: values.minimumWeight,
          agreementFile: values.agreementFile || "",
        },
        lines: validLines,
      };

      await api.post("/customer-rate/save", payload);
      setMessage("Customer Rate Master saved successfully!");
    } catch (err: any) {
      console.error("Save error", err);
      setMessage(
        err?.response?.data?.message || "Failed to save customer rates!"
      );
    } finally {
      setLoading(false);
    }
  };

  // ---------- Export to Excel ----------
  const handleExport = async (values: any) => {
    setMessage("");
    try {
      if (!values.customer) {
        setMessage("Please select Customer to export!");
        return;
      }
      const q = new URLSearchParams({
        customerCode: values.customer,
      });
      const res = await api.get(`/customer-rate/export?${q.toString()}`, {
        responseType: "blob",
      });

      const blob = new Blob([res.data], {
        type: res.headers["content-type"] || "application/vnd.ms-excel",
      });
      const link = document.createElement("a");
      link.href = window.URL.createObjectURL(blob);
      link.download = `CustomerRateMaster_${values.customer}.xls`;
      link.click();
      setMessage("Excel exported successfully!");
    } catch (err: any) {
      console.error("Export error", err);
      setMessage(err?.response?.data?.message || "Failed to export Excel!");
    }
  };

  // ---------- Reset ----------
  const handleReset = (resetForm: () => void) => {
    resetForm();
    setRows([]);
    setMessage("");
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer Rate Master (V1)</h2>

        <Formik
          initialValues={{
            branch: "",
            customer: "",
            contract: "",
            agreementFile: "",
            ...initialHeaderValues,
          }}
          validationSchema={validationSchema}
          onSubmit={handleSave}
        >
          {({ values, setFieldValue, isSubmitting, resetForm }) => (
            <Form>
              {/* --- TOP FILTER ROW: Branch / Customer / Contract + Show & Export --- */}
              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    name="branch"
                    value={values.branch}
                    onChange={async (e) => {
                      const val = e.target.value;
                      setFieldValue("branch", val);
                      setFieldValue("customer", "");
                      setFieldValue("contract", "");
                      setFieldValue("agreementFile", "");
                      setCustomerList([]);
                      setContractList([]);
                      setRows([]);
                      if (val) await loadCustomers(val);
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

                <div className={styles.formField}>
                  <FieldLabel>Customer</FieldLabel>
                  <select
                    name="customer"
                    value={values.customer}
                    onChange={async (e) => {
                      const val = e.target.value;
                      setFieldValue("customer", val);
                      setFieldValue("contract", "");
                      setFieldValue("agreementFile", "");
                      setContractList([]);
                      setRows([]);
                      if (val) await loadContracts(val);
                    }}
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

                <div className={styles.formField}>
                  <FieldLabel>Contract</FieldLabel>
                  <select
                    name="contract"
                    value={values.contract}
                    onChange={(e) => {
                      setFieldValue("contract", e.target.value);
                      setFieldValue("agreementFile", "");
                      setRows([]);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {contractList.map((c) => (
                      <option key={c.number} value={c.number}>
                        {c.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div className={styles.buttonGroupInline}>
                  <CustomButton
                    type="button"
                    onClick={() => handleShow(values, setFieldValue)}
                  >
                    Show
                  </CustomButton>
                  <CustomButton
                    type="button"
                    onClick={() => handleExport(values)}
                  >
                    Export Excel
                  </CustomButton>
                  <CustomButton
                    type="button"
                    onClick={() => handleReset(resetForm)}
                  >
                    Reset
                  </CustomButton>
                </div>
              </div>

              {/* --- HEADER: Valid dates / Applicable / Diesel / Remarks --- */}
              <div className={styles.sectionHeader}>Contract Header</div>
              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Valid From</FieldLabel>
                  <CustomInput name="validFrom" type="date" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Valid To</FieldLabel>
                  <CustomInput name="validTo" type="date" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Applicable</FieldLabel>
                  <select
                    name="applicable"
                    value={values.applicable}
                    onChange={(e) =>
                      setFieldValue("applicable", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {applicableOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Diesel Rate</FieldLabel>
                  <CustomInput name="dieselRate" type="number" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.formFieldWide}>
                  <FieldLabel>Remarks</FieldLabel>
                  <CustomInput name="remarks" />
                </div>
              </div>

              {/* --- HEADER: Other contract fields --- */}
              <div className={styles.sectionHeader}>Commercial Terms</div>
              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Credit Days</FieldLabel>
                  <CustomInput name="creditDays" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Demurrage Free Days</FieldLabel>
                  <CustomInput name="demurrageFreeDays" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Loading / Unloading Scope</FieldLabel>
                  <select
                    name="loadingUnloadingScope"
                    value={values.loadingUnloadingScope}
                    onChange={(e) =>
                      setFieldValue("loadingUnloadingScope", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    <option value="ORIGIN">Origin</option>
                    <option value="DESTINATION">Destination</option>
                    <option value="BOTH">Both</option>
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Sales Person</FieldLabel>
                  <CustomInput name="salesPerson" />
                  {/* you can replace with dropdown bound to EmployeeMaster */}
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Warehouse Service</FieldLabel>
                  <select
                    name="warehouseService"
                    value={values.warehouseService}
                    onChange={(e) =>
                      setFieldValue("warehouseService", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Diesel Hike Clause</FieldLabel>
                  <CustomInput name="dieselHikeClause" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Pickup Charge</FieldLabel>
                  <CustomInput name="pickupCharge" />
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Delivery Charge</FieldLabel>
                  <CustomInput name="deliveryCharge" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>FOV</FieldLabel>
                  <select
                    name="fov"
                    value={values.fov}
                    onChange={(e) => setFieldValue("fov", e.target.value)}
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Fuel Charge</FieldLabel>
                  <select
                    name="fuelCharge"
                    value={values.fuelCharge}
                    onChange={(e) =>
                      setFieldValue("fuelCharge", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Union Charge</FieldLabel>
                  <select
                    name="unionCharge"
                    value={values.unionCharge}
                    onChange={(e) =>
                      setFieldValue("unionCharge", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>CFT (Kg)</FieldLabel>
                  <CustomInput name="cftKg" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Docket Charge</FieldLabel>
                  <select
                    name="docketCharge"
                    value={values.docketCharge}
                    onChange={(e) =>
                      setFieldValue("docketCharge", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Airway Bill</FieldLabel>
                  <select
                    name="airwayBill"
                    value={values.airwayBill}
                    onChange={(e) =>
                      setFieldValue("airwayBill", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Green Tax</FieldLabel>
                  <select
                    name="greenTax"
                    value={values.greenTax}
                    onChange={(e) =>
                      setFieldValue("greenTax", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
                <div className={styles.formField}>
                  <FieldLabel>Minimum Weight</FieldLabel>
                  <select
                    name="minimumWeight"
                    value={values.minimumWeight}
                    onChange={(e) =>
                      setFieldValue("minimumWeight", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {yesNoOptions.map((o) => (
                      <option key={o.value} value={o.value}>
                        {o.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* ----------- AGREEMENT UPLOAD SECTION ----------- */}
              <div className={styles.sectionHeader}>Agreement Document</div>
              <div className={styles.formRow}>
                <div className={styles.formFieldWide}>
                  <FieldLabel>Upload Agreement File</FieldLabel>

                  <input
                    type="file"
                    accept="*/*"
                    onChange={async (e) => {
                      if (!values.branch || !values.customer || !values.contract) {
                        setMessage(
                          "Please select Branch, Customer and Contract before uploading a file!"
                        );
                        e.target.value = "";
                        return;
                      }

                      const file = e.target.files?.[0];
                      if (!file) return;

                      setMessage("");
                      setLoading(true);

                      try {
                        const formData = new FormData();
                        formData.append("file", file);
                        formData.append("branch", values.branch);
                        formData.append("customerCode", values.customer);
                        formData.append("contractNo", values.contract);

                        const res = await api.post(
                          "/customer-rate/agreement/upload",
                          formData,
                          {
                            headers: {
                              "Content-Type": "multipart/form-data",
                            },
                          }
                        );

                        // expecting: { fileName: string }
                        setFieldValue("agreementFile", res.data.fileName);
                        setMessage("Agreement uploaded successfully!");
                      } catch (err: any) {
                        console.error(err);
                        setMessage(
                          err?.response?.data?.message ||
                            "Agreement upload failed!"
                        );
                      } finally {
                        setLoading(false);
                      }
                    }}
                    className={styles.fileInput}
                  />

                  {values.agreementFile && (
                    <div className={styles.agreementActions}>
                      <span className={styles.fileName}>
                        {values.agreementFile}
                      </span>

                      <button
                        type="button"
                        className={styles.linkBtn}
                        onClick={async () => {
                          try {
                            const q = new URLSearchParams({
                              branch: values.branch,
                              customerCode: values.customer,
                              contractNo: values.contract,
                            });

                            const res = await api.get(
                              `/customer-rate/agreement/download?${q.toString()}`,
                              { responseType: "blob" }
                            );

                            const blob = new Blob([res.data]);
                            const url = window.URL.createObjectURL(blob);

                            const a = document.createElement("a");
                            a.href = url;
                            a.download =
                              values.agreementFile || "AgreementFile";
                            a.click();
                          } catch (err) {
                            console.error(err);
                            setMessage("Failed to download agreement!");
                          }
                        }}
                      >
                        Download
                      </button>

                      <button
                        type="button"
                        className={styles.deleteBtn}
                        onClick={async () => {
                          if (
                            !confirm(
                              "Are you sure you want to delete this agreement file?"
                            )
                          )
                            return;

                          try {
                            const q = new URLSearchParams({
                              branch: values.branch,
                              customerCode: values.customer,
                              contractNo: values.contract,
                            });

                            await api.delete(
                              `/customer-rate/agreement/delete?${q.toString()}`
                            );

                            setFieldValue("agreementFile", "");
                            setMessage("Agreement deleted successfully!");
                          } catch (err) {
                            console.error(err);
                            setMessage("Failed to delete agreement!");
                          }
                        }}
                      >
                        Delete
                      </button>
                    </div>
                  )}
                </div>
              </div>

              {/* --------- RATE GRID --------- */}
              <div className={styles.sectionHeader}>
                Customer Rate Details
              </div>
              <div className={styles.tableWrapper}>
                <table className={styles.table}>
                  <thead>
                    <tr>
                      <th>From Branch</th>
                      <th>To Branch</th>
                      <th>Mode</th>
                      <th>Charge Type</th>
                      <th>TAT (Hrs)</th>
                      <th>Vehicle Type</th>
                      <th>Min Wt</th>
                      <th>Rate</th>
                      <th>Freight</th>
                      <th>Fuel</th>
                      <th>DKT</th>
                      <th>WB</th>
                      <th>Pickup</th>
                      <th>Delivery</th>
                      <th>ODA Pickup</th>
                      <th>ODA Delivery</th>
                      <th>ROV / FOV %</th>
                      <th>To Pay</th>
                      <th>COD</th>
                      <th>DACC</th>
                      <th>Minimum</th>
                      <th>CFT</th>
                      <th>Loading</th>
                      <th>Unloading</th>
                      <th>Mathadi</th>
                      <th>Hamali</th>
                      <th>Empty Reversal</th>
                      <th>Empty Local Reversal</th>
                      <th>WH</th>
                      <th>Misc</th>
                      <th>Action</th>
                    </tr>
                  </thead>
                  <tbody>
                    {rows.map((row, index) => (
                      <tr key={index}>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.fromBranch}
                            onChange={(e) =>
                              updateRow(index, "fromBranch", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.toBranch}
                            onChange={(e) =>
                              updateRow(index, "toBranch", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <select
                            className={styles.cellSelect}
                            value={row.mode}
                            onChange={(e) =>
                              updateRow(index, "mode", e.target.value)
                            }
                          >
                            {modeOptions.map((m) => (
                              <option key={m.value} value={m.value}>
                                {m.label}
                              </option>
                            ))}
                          </select>
                        </td>
                        <td>
                          <select
                            className={styles.cellSelect}
                            value={row.chargeType}
                            onChange={(e) =>
                              updateRow(index, "chargeType", e.target.value)
                            }
                          >
                            {chargeTypeOptions.map((c) => (
                              <option key={c.value} value={c.value}>
                                {c.label}
                              </option>
                            ))}
                          </select>
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.tatHrs}
                            onChange={(e) =>
                              updateRow(index, "tatHrs", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <select
                            className={styles.cellSelect}
                            value={row.vehicleType}
                            onChange={(e) =>
                              updateRow(index, "vehicleType", e.target.value)
                            }
                          >
                            {vehicleTypeOptions.map((v) => (
                              <option key={v.value} value={v.value}>
                                {v.label}
                              </option>
                            ))}
                          </select>
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.minWeight}
                            onChange={(e) =>
                              updateRow(index, "minWeight", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.rate}
                            onChange={(e) =>
                              updateRow(index, "rate", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.freight}
                            onChange={(e) =>
                              updateRow(index, "freight", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.fuel}
                            onChange={(e) =>
                              updateRow(index, "fuel", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.dkt}
                            onChange={(e) =>
                              updateRow(index, "dkt", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.wb}
                            onChange={(e) =>
                              updateRow(index, "wb", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.pickup}
                            onChange={(e) =>
                              updateRow(index, "pickup", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.delivery}
                            onChange={(e) =>
                              updateRow(index, "delivery", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.odaPickup}
                            onChange={(e) =>
                              updateRow(index, "odaPickup", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.odaDelivery}
                            onChange={(e) =>
                              updateRow(index, "odaDelivery", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.rovFovPer}
                            onChange={(e) =>
                              updateRow(index, "rovFovPer", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.toPay}
                            onChange={(e) =>
                              updateRow(index, "toPay", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.cod}
                            onChange={(e) =>
                              updateRow(index, "cod", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.dacc}
                            onChange={(e) =>
                              updateRow(index, "dacc", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.minimun}
                            onChange={(e) =>
                              updateRow(index, "minimun", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.cft}
                            onChange={(e) =>
                              updateRow(index, "cft", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.loading}
                            onChange={(e) =>
                              updateRow(index, "loading", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.unloading}
                            onChange={(e) =>
                              updateRow(index, "unloading", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.mathadi}
                            onChange={(e) =>
                              updateRow(index, "mathadi", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.hamali}
                            onChange={(e) =>
                              updateRow(index, "hamali", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.emptyReversal}
                            onChange={(e) =>
                              updateRow(index, "emptyReversal", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.emptyLocalReversal}
                            onChange={(e) =>
                              updateRow(
                                index,
                                "emptyLocalReversal",
                                e.target.value
                              )
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.wh}
                            onChange={(e) =>
                              updateRow(index, "wh", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <input
                            className={styles.cellInput}
                            value={row.misc}
                            onChange={(e) =>
                              updateRow(index, "misc", e.target.value)
                            }
                          />
                        </td>
                        <td>
                          <button
                            type="button"
                            className={styles.deleteRowBtn}
                            onClick={() => deleteRow(index)}
                          >
                            Delete
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              <div className={styles.addRowWrapper}>
                <CustomButton type="button" onClick={addRow}>
                  + Add Row
                </CustomButton>
              </div>

              {/* ---- SAVE BUTTON ---- */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Save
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

export default CustomerRateMasterV1;
