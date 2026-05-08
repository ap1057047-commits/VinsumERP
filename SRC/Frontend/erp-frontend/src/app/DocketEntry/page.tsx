"use client";

import React, { useEffect, useMemo, useState, useCallback } from "react";
import Grid from "@mui/material/Grid";
import Box from "@mui/material/Box";
import Modal from "@mui/material/Modal";
import Paper from "@mui/material/Paper";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import { Formik, Form } from "formik";
import styles from "@/components/Layout/style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import { API_BASE_URL } from "@/config/api";
import './style.css'
import CustomAutoComplete from "@/components/Uiparts/CustomAutoComplete";

type Option = { text: string; value: string };

type CftRow = {
    SNo?: number;
    txtLength?: number;
    txtBreath?: number;
    txtHeight?: number;
    txtCFTamt?: number;
    txtPkgs?: number;
    txtCFTWeight?: number;
};

type InvoiceRow = {
    txtInvoiceNo?: string;
    txtewaybill?: string;
    txtewaybillDate?: string;
    txtDate?: string;
    txtValue?: number;
    txtConsignorPartNo?: string;
    txtConsigneePartNo?: string;
    txtQty?: number;
    txtItemSkuId?: string;
    txtPalletId?: string;
    txtPalletQty?: string;
    txtASNNumber?: string;
};

type KitRow = {
    FLOW_ID?: string;
    QTY?: number;
    KITID?: string;
    KIT_QUANTITY?: number;
    SHORT?: string;
    EXTRA?: string;
    REMARKS?: string;
    PRODUCTTYPE?: string;
};

type FormValues = {
    rboGrnCat: "Online" | "Offline";
    txtDwbNo: string;
    hdntxtDwbNo?: string;
    txtBookingDate: string;
    ddlServiceMode: string;
    ddlservicetype: string;
    ddlPaymentBasis: string;
    ddlPaymentBy: string;
    ddlCustomerLocation: string;
    ddlServicePackingingTransportation: string;
    ddlServiceTypePackaging: string;
    ddlReturnCustomer: string;
    txtActualBookingDate: string;
    msgdiv1?: string;
    ddlDeliveryBranch: string;
    ddlPinCode: string;
    txtDeliveryArea: string;
    txtOdaLocation: string;
    ddlDeliveryType: string;
    ddlConsignor: string;
    txtCnorName: string;
    txtCnorAddress: string;
    txtCnorPhone: string;
    txtCnorMobile: string;
    txtCnorEmail: string;
    ddlConsignee: string;
    txtCneeName: string;
    txtCneeAdd: string;
    txtCneePhone: string;
    txtCneeMobile: string;
    txtCneeEmail: string;
    ddlBillParty: string;
    txtBillPartyName: string;
    txtBillPartyAddress: string;
    txtBillPartyPhone: string;
    txtBillPartyMobile: string;
    txtBillPartyEmail: string;
    msgdiv2?: string;
    gridcftcal: CftRow[];
    txttotalpkg?: string;
    txtActWeight?: string;
    txttotalcftwt?: string;
    txtCHGWeight?: string;
    ddlPacking?: string;
    ddlMaterial?: string;
    txtServiceType?: string;
    txtContent?: string;
    ddlIndent?: string;
    txtpickupdate?: string;
    txtPickupTime?: string;
    txtPermitNo?: string;
    txtCod?: string;
    txtRemarks?: string;
    gvInvoice: InvoiceRow[];
    gridKit: KitRow[];
    gridPackaging: KitRow[]; // reuse KitRow shape for packaging rows
    txtOtherTransporterDetail?: string;
    txtOtherLRNumber?: string;
    txtSpecialInstruction?: string;
};

const DEFAULT_VALUES: FormValues = {
    rboGrnCat: "Offline",
    txtDwbNo: "",
    txtBookingDate: "",
    ddlServiceMode: "",
    ddlservicetype: "",
    ddlPaymentBasis: "",
    ddlPaymentBy: "",
    ddlCustomerLocation: "",
    ddlServicePackingingTransportation: "",
    ddlServiceTypePackaging: "",
    ddlReturnCustomer: "",
    txtActualBookingDate: "",
    ddlDeliveryBranch: "",
    ddlPinCode: "",
    txtDeliveryArea: "",
    txtOdaLocation: "",
    ddlDeliveryType: "",
    ddlConsignor: "",
    txtCnorName: "",
    txtCnorAddress: "",
    txtCnorPhone: "",
    txtCnorMobile: "",
    txtCnorEmail: "",
    ddlConsignee: "",
    txtCneeName: "",
    txtCneeAdd: "",
    txtCneePhone: "",
    txtCneeMobile: "",
    txtCneeEmail: "",
    ddlBillParty: "",
    txtBillPartyName: "",
    txtBillPartyAddress: "",
    txtBillPartyPhone: "",
    txtBillPartyMobile: "",
    txtBillPartyEmail: "",
    gridcftcal: [],
    txttotalpkg: "",
    txtActWeight: "",
    txttotalcftwt: "",
    txtCHGWeight: "",
    ddlPacking: "",
    ddlMaterial: "",
    txtServiceType: "NO",
    txtContent: "",
    ddlIndent: "",
    txtpickupdate: "",
    txtPickupTime: "",
    txtPermitNo: "",
    txtCod: "",
    txtRemarks: "",
    gvInvoice: [],
    gridKit: [],
    gridPackaging: [],
    txtOtherTransporterDetail: "",
    txtOtherLRNumber: "",
    txtSpecialInstruction: "",
};

const modalStyle = {
    position: "absolute" as const,
    top: "50%",
    left: "50%",
    transform: "translate(-50%, -50%)",
    width: "90%",
    maxHeight: "90vh",
    bgcolor: "background.paper",
    boxShadow: 24,
    p: 2,
    overflow: "auto",
};

async function fetchServiceTypes(bookingMode: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/service-types/${bookingMode}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch service types: ${res.statusText}`);
    return await res.json();
}

async function fetchPaymentBy(paymentBasis: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/billing/party/${paymentBasis}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch payment by: ${res.statusText}`);
    return await res.json();
}

async function fetchPincodes(deliveryBranchCode: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/pincodes?deliveryBranchCode=${deliveryBranchCode}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch pincodes: ${res.statusText}`);
    return await res.json();
}

async function fetchConsignees(paymentBasis: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/consignees?deliveryBranchCode=MNS&paymentBasisCode=${paymentBasis}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch consignees: ${res.statusText}`);
    return await res.json();
}

async function fetchParties(paymentBy: string, consignor: string, consignee: string, customerLocation: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/billing-party?paymentBy=${paymentBy}&consignor=${consignor}&consignee=${consignee}&customerLocation=${customerLocation}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch parties: ${res.statusText}`);
    return await res.json();
}

async function fetchFlows(deliveryBranch: string, consignor: string, consignee: string, returnCustomer: string, serviceTypePackaging: string): Promise<{ text: string; value: string }[]> {
    const res = await fetch(`${API_BASE_URL}DocketEntry/flows?currentBranch=FBD&consignor=${consignor}&consignee=${consignor}&deliveryBranch=${deliveryBranch}&returnCustomer=${returnCustomer}&serviceTypePackaging=${serviceTypePackaging}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" }
    });
    if (!res.ok) throw new Error(`Failed to fetch parties: ${res.statusText}`);
    return await res.json();
}

export default function DocketEntryPage(): React.JSX.Element {
    const [loading, setLoading] = useState(false);
    const [banner, setBanner] = useState<{ message: string; type: "success" | "error" | "info" } | null>(null);
    const [bookingModes, setBookingModes] = useState<Option[]>([]);
    const [serviceModes, setServiceModes] = useState<Option[]>([]);
    const [paymentBasis, setPaymentBasis] = useState<Option[]>([]);
    const [paymentBy, setPaymentBy] = useState<Option[]>([]);
    const [customerLocations, setCustomerLocations] = useState<Option[]>([]);
    const [serviceTypes, setServiceTypes] = useState<Option[]>([]);
    const [returnCustomers, setReturnCustomers] = useState<Option[]>([]);
    const [productAutocompleteOptions, setProductAutocompleteOptions] = useState<string[]>([]);
    const [consignors, setConsignors] = useState<Option[]>([]);
    const [consignees, setConsignees] = useState<Option[]>([]);
    const [parties, setParties] = useState<Option[]>([]);
    const [deliveryBranches, setDeliveryBranches] = useState<Option[]>([]);
    const [packingOptions, setPackingOptions] = useState<Option[]>([]);
    const [flows, setFlows] = useState<Option[]>([]);
    const [materialOptions, setMaterialOptions] = useState<Option[]>([]);
    const [pincodes, setPincodes] = useState<Option[]>([]);
    const [showEwayModal, setShowEwayModal] = useState(false);
    const [ewayRows, setEwayRows] = useState<{ EWBNO?: string }[]>([]);
    const [gridRows, setGridRows] = useState<CftRow[]>([
        { txtHeight: 0, txtLength: 0, txtBreath: 0, txtCFTamt: 0, txtPkgs: 0, txtCFTWeight: 0 },
    ]);
    const [totals, setTotals] = useState({ totalPkgs: 0, totalCftWeight: 0 });
    const [msg, setMsg] = useState("");
    const [apiStatus, setApiStatus] = useState<{ message: string; msgType: "info" | "success" | "error" } | null>(null);

    const fetchInitDetails = useCallback(async () => {
        try {
            const res = await fetch(`${API_BASE_URL}DocketEntry/init?branchCode=MNT`);
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            setBookingModes(Array.isArray(data.serviceModes) ? data.serviceModes : [])
            setPaymentBasis(Array.isArray(data.paymentBases) ? data.paymentBases : [])
            setServiceTypes(Array.isArray(data.packingTypes) ? data.packingTypes : [])
            setCustomerLocations(Array.isArray(data.deliveryBranches) ? data.deliveryBranches : [])
            setDeliveryBranches(Array.isArray(data.deliveryBranches) ? data.deliveryBranches : [])
            setReturnCustomers(Array.isArray(data.returnCustomers) ? data.returnCustomers : [])
            setPackingOptions(Array.isArray(data.packingTypes) ? data.packingTypes : [])
            setMaterialOptions(Array.isArray(data.materialTypes) ? data.materialTypes : [])
        } catch (err: any) {
            setBookingModes([]);
            setPaymentBasis([]);
            setServiceTypes([]);
            setCustomerLocations([]);
            setDeliveryBranches([]);
            setReturnCustomers([]);
            setPackingOptions([]);
            setMaterialOptions([]);
            setApiStatus({ message: `Failed to load dates: ${err?.message || err}`, msgType: "error" });
        }
    }, []);

    const searchProducts = async (prefix: string, isLooseKitAllowed: boolean = false) => {
        try {
            const url = new URL(`${API_BASE_URL}DocketEntry/products`, window.location.origin);
            url.searchParams.set("prefixText", prefix);
            url.searchParams.set("isLooseKitAllowed", String(isLooseKitAllowed));
            url.searchParams.set("count", "10");
            const res = await fetch(url.toString());
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            setProductAutocompleteOptions(Array.isArray(data) ? data : []);
            return Array.isArray(data) ? data : [];
        } catch (err) {
            setProductAutocompleteOptions([]);
            return [];
        }
    };

    const fetchConsignors = useCallback(async () => {
        try {
            const res = await fetch(`${API_BASE_URL}DocketEntry/consignors?branchCode=HSP`);
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            setConsignors(Array.isArray(data) ? data : [])
        } catch (err: any) {
            setBookingModes([]);
            setPaymentBasis([]);
            setServiceTypes([]);
            setReturnCustomers([]);
            setApiStatus({ message: `Failed to load dates: ${err?.message || err}`, msgType: "error" });
        }
    }, []);

    useEffect(() => {
        (async () => {
            try {
                // setLoading(true);
                await fetchInitDetails();
                await fetchConsignors();
            } finally {
                // setLoading(false);
            }
        })();
    }, []);

    /* ---------- helpers ---------- */

    const handlePackagingInputChange = (index: number, field: keyof CftRow, value: string): CftRow[] => {
        // create a copy of current local rows state
        const updated = [...gridRows];

        // ensure row exists
        if (!updated[index]) {
            updated[index] = {
                txtHeight: 0,
                txtLength: 0,
                txtBreath: 0,
                txtCFTamt: 0,
                txtPkgs: 0,
                txtCFTWeight: 0,
            };
        }

        // update field
        updated[index][field] = value === "" ? 0 : Number(value);

        // update local state
        setGridRows(updated);

        // run calculation - this will also update totals and local gridRows
        cftwtCalc(index, updated, setGridRows, setTotals, setMsg);

        // return the updated rows so caller (Formik) can sync its value too
        return updated;
    };

    const cftwtCalc = (
        index: number,
        gridRows: CftRow[],
        setGridRows: React.Dispatch<React.SetStateAction<CftRow[]>>,
        setTotals: React.Dispatch<React.SetStateAction<{ totalPkgs: number; totalCftWeight: number }>>,
        setMsg: React.Dispatch<React.SetStateAction<string>>
    ) => {
        setMsg("");

        const rows = [...gridRows];
        const current = rows[index];

        const h = Number(current.txtHeight) || 0;
        const l = Number(current.txtLength) || 0;
        const b = Number(current.txtBreath) || 0;
        const cft = Number(current.txtCFTamt) || 0;
        const pkgs = Number(current.txtPkgs) || 0;
        const cftWeight = Number(current.txtCFTWeight) || 0;

        // Validation
        if (h <= 0) {
            rows[index].txtCFTWeight = 0;
            setGridRows(rows);
            setMsg("Validation: Invalid Height!");
            return;
        }
        if (l <= 0) {
            rows[index].txtCFTWeight = 0;
            setGridRows(rows);
            setMsg("Validation: Invalid Length!");
            return;
        }
        if (b <= 0) {
            rows[index].txtCFTWeight = 0;
            setGridRows(rows);
            setMsg("Validation: Invalid Breath!");
            return;
        }
        if (pkgs <= 0) {
            rows[index].txtCFTWeight = 0;
            setGridRows(rows);
            setMsg("Validation: Invalid Pkgs!");
            return;
        }

        // ✅ Calculate CFT Weight
        const result = Math.round((h * l * b * cft * pkgs) / 1728);
        rows[index].txtCFTWeight = result;
        setGridRows(rows);

        // ✅ Recalculate Totals
        let totalPkgs = 0;
        let totalCftWeight = 0;

        rows.forEach((r) => {
            const h1 = Number(r.txtHeight) || 0;
            const l1 = Number(r.txtLength) || 0;
            const b1 = Number(r.txtBreath) || 0;
            const c1 = Number(r.txtCFTamt) || 0;
            const p1 = Number(r.txtPkgs) || 0;
            const w1 = Number(r.txtCFTWeight) || 0;

            // Same logic as original
            if (p1 > 0 && h1 > 0 && l1 > 0 && b1 > 0 && c1 !== 0) {
                totalPkgs += p1;
            }
            if (w1 > 0 && h1 > 0 && l1 > 0 && b1 > 0 && c1 !== 0) {
                totalCftWeight += w1;
            }
        });

        setTotals({
            totalPkgs: totalPkgs,
            totalCftWeight: Math.round(totalCftWeight),
        });
    }

    const parseNumber = (v: any) => {
        if (v == null || v === "") return 0;
        const s = String(v).replace(/,/g, "");
        const n = Number(s);
        return Number.isFinite(n) ? n : 0;
    };

    function InvoiceTable({ rows, onChange }: { rows: InvoiceRow[]; onChange: (rows: InvoiceRow[]) => void }) {
        const totalValue = useMemo(() => rows.reduce((s, r) => s + parseNumber(r.txtValue), 0), [rows]);

        return (
            <Paper variant="outlined" sx={{ p: 1, mt: 2 }}>
                <Typography variant="subtitle2" sx={{ mb: 1 }}>
                    Invoices
                </Typography>
                <div style={{ overflowX: "auto" }}>
                    <table className="w-full table-auto text-sm" style={{ borderCollapse: "collapse" }}>
                        <thead>
                            <tr className="bg-gray-100">
                                <th className="border px-2 py-1">Invoice No</th>
                                <th className="border px-2 py-1">E-Way Bill</th>
                                <th className="border px-2 py-1">EWB Date</th>
                                <th className="border px-2 py-1">Date</th>
                                <th className="border px-2 py-1">Value</th>
                                <th className="border px-2 py-1">Part No (Cnor)</th>
                                <th className="border px-2 py-1">Part No (Cnee)</th>
                                <th className="border px-2 py-1">Qty</th>
                                <th className="border px-2 py-1">ASN No</th>
                                <th className="border px-2 py-1">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.length === 0 && (
                                <tr>
                                    <td colSpan={10} className="border px-2 py-2 text-center text-gray-500">
                                        No invoices
                                    </td>
                                </tr>
                            )}
                            {rows.map((r, idx) => (
                                <tr key={idx}>
                                    <td className="border px-2 py-1">
                                        <CustomInput name={idx + "txtInvoiceNo"} value={r.txtInvoiceNo || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtInvoiceNo = e.target.value; onChange(copy); }} />
                                    </td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + "txtewaybill"} value={r.txtewaybill || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtewaybill = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomDatePicker name={idx + "txtewaybillDate"} /></td>
                                    <td className="border px-2 py-1"><CustomDatePicker name={idx + "txtDate"} /></td>
                                    <td className="border px-2 py-1 text-right"><CustomInput type="number" name={idx + "txtValue"} value={String(r.txtValue) || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtValue = Number(e.target.value); onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + "txtConsignorPartNo"} value={r.txtConsignorPartNo || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtConsignorPartNo = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + "txtConsigneePartNo"} value={r.txtConsigneePartNo || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtConsigneePartNo = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1 text-right"><CustomInput type="number" name={idx + "txtQty"} value={String(r.txtQty) || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtQty = Number(e.target.value); onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + "txtASNNumber"} value={r.txtASNNumber || ""} onChange={(e) => { const copy = [...rows]; copy[idx].txtASNNumber = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1">
                                        <CustomButton size="small" className={styles.container_btn_file} onClick={() => { const copy = [...rows]; copy.splice(idx, 1); onChange(copy); }}>Remove</CustomButton>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colSpan={4} className="border px-2 py-1 font-bold">Total</td>
                                <td className="border px-2 py-1 text-right font-bold">{totalValue.toFixed(2)}</td>
                                <td colSpan={5} className="border px-2 py-1 text-right">
                                    <CustomButton size="small" className={styles.container_btn_file} onClick={() => onChange([...rows, {}])}>Add</CustomButton>
                                </td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </Paper>
        );
    }

    function CftTable({ rows, onChange }: { rows: CftRow[]; onChange: (rows: CftRow[]) => void }) {
        return (
            <Paper variant="outlined" sx={{ p: 1, mt: 2 }}>
                <Typography variant="subtitle2" sx={{ mb: 1 }}>Dimensions (CFT calculation)</Typography>
                <div style={{ overflowX: "auto" }}>
                    <table className="w-full table-auto text-sm" style={{ borderCollapse: "collapse" }}>
                        <thead>
                            <tr className="bg-gray-100">
                                <th className="border px-2 py-1">S.No</th>
                                <th className="border px-2 py-1">Length (In)</th>
                                <th className="border px-2 py-1">Breath (In)</th>
                                <th className="border px-2 py-1">Height (In)</th>
                                <th className="border px-2 py-1">CFT</th>
                                <th className="border px-2 py-1">Pkgs</th>
                                <th className="border px-2 py-1">CFT Wt.(Kg)</th>
                                <th className="border px-2 py-1">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.length === 0 && (
                                <tr>
                                    <td colSpan={8} className="border px-2 py-2 text-center">No rows</td>
                                </tr>
                            )}
                            {rows.map((r, idx) => (
                                <tr key={idx}>
                                    <td className="border px-2 py-1 text-center">{idx + 1}</td>
                                    <td className="border px-2 py-1">
                                        <CustomInput
                                            type="number"
                                            name={idx + "txtLength"}
                                            value={String(r.txtLength || 0)}
                                            onChange={(e) => {
                                                // update Formik rows and local rows in sync
                                                const copy = [...rows];
                                                copy[idx].txtLength = e.target.value === "" ? 0 : Number(e.target.value);
                                                const updated = handlePackagingInputChange(idx, 'txtLength', e.target.value);
                                                onChange(updated);
                                            }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">
                                        <CustomInput
                                            type="number"
                                            name={idx + "txtBreath"}
                                            value={String(r.txtBreath || 0)}
                                            onChange={(e) => {
                                                const copy = [...rows];
                                                copy[idx].txtBreath = e.target.value === "" ? 0 : Number(e.target.value);
                                                const updated = handlePackagingInputChange(idx, 'txtBreath', e.target.value);
                                                onChange(updated);
                                            }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">
                                        <CustomInput
                                            type="number"
                                            name={idx + "txtHeight"}
                                            value={String(r.txtHeight || 0)}
                                            onChange={(e) => {
                                                const copy = [...rows];
                                                copy[idx].txtHeight = e.target.value === "" ? 0 : Number(e.target.value);
                                                const updated = handlePackagingInputChange(idx, 'txtHeight', e.target.value);
                                                onChange(updated);
                                            }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">
                                        <CustomInput
                                            type="number"
                                            name={idx + "txtCFTamt"}
                                            value={String(r.txtCFTamt || 0)}
                                            onChange={(e) => {
                                                const copy = [...rows];
                                                copy[idx].txtCFTamt = e.target.value === "" ? 0 : Number(e.target.value);
                                                const updated = handlePackagingInputChange(idx, 'txtCFTamt', e.target.value);
                                                onChange(updated);
                                            }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">
                                        <CustomInput
                                            type="number"
                                            name={idx + "txtPkgs"}
                                            value={String(r.txtPkgs || 0)}
                                            onChange={(e) => {
                                                const copy = [...rows];
                                                copy[idx].txtPkgs = e.target.value === "" ? 0 : Number(e.target.value);
                                                const updated = handlePackagingInputChange(idx, 'txtPkgs', e.target.value);
                                                onChange(updated);
                                            }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">{r.txtCFTWeight}</td>
                                    <td className="border px-2 py-1">
                                        <CustomButton size="small" className={styles.container_btn_file} onClick={() => { const copy = [...rows]; copy.splice(idx, 1); onChange(copy); }}>Remove</CustomButton>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colSpan={5} className="border px-2 py-1 text-right font-bold">Total CFT Wt</td>
                                <td className="border px-2 py-1 text-right font-bold">{totals.totalPkgs}</td>
                                <td className="border px-2 py-1 text-right font-bold">{totals.totalCftWeight}</td>
                                <td className="border px-2 py-1 text-right">
                                    <CustomButton size="small" className={styles.container_btn_file} onClick={() => onChange([...rows, { txtLength: 0, txtBreath: 0, txtHeight: 0, txtCFTamt: 0, txtPkgs: 0, txtCFTWeight: 0 }])} >
                                        Add
                                    </CustomButton>
                                </td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </Paper>
        );
    }

    function KitTable({ rows, onChange }: { rows: KitRow[]; onChange: (rows: KitRow[]) => void }) {
        const totalKitQty = useMemo(() => rows.reduce((s, r) => s + parseNumber(r.QTY), [rows] as any), [rows]);
        return (
            <Paper variant="outlined" sx={{ p: 1, mt: 2 }}>
                <Typography variant="subtitle2">Kits / RPE</Typography>
                <div style={{ overflowX: "auto" }}>
                    <table className="w-full table-auto text-sm" style={{ borderCollapse: "collapse" }}>
                        <thead>
                            <tr className="bg-gray-100">
                                <th className="border px-2 py-1">Sr no</th>
                                <th className="border px-2 py-1">Flow ID</th>
                                <th className="border px-2 py-1">Quantity</th>
                                <th className="border px-2 py-1">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.length === 0 && (
                                <tr><td colSpan={4} className="border px-2 py-2 text-center">No kits</td></tr>
                            )}
                            {rows.map((r, idx) => (
                                <tr key={idx}>
                                    <td className="border px-2 py-1 text-center">{idx + 1}</td>
                                    <td className="border px-2 py-1">
                                        <CustomSelect name={idx + (r.FLOW_ID || "")} value={r.FLOW_ID || ""} options={flows.map((b) => ({ label: b.text, value: String(b.value) }))}
                                            onChange={async (val: string) => {
                                                const copy = [...rows];
                                                copy[idx].FLOW_ID = val
                                                onChange(copy);
                                            }} />
                                    </td>
                                    <td className="border px-2 py-1 text-right"><CustomInput name={idx + "QTY"} value={String(r.QTY) || ""} onChange={(e) => { const copy = [...rows]; copy[idx].QTY = Number(e.target.value); onChange(copy); }} /></td>
                                    <td className="border px-2 py-1">
                                        <CustomButton size="small" className={styles.container_btn_file} onClick={() => { const copy = [...rows]; copy.splice(idx, 1); onChange(copy); }}>Remove</CustomButton>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colSpan={2} className="border px-2 py-1 text-right font-bold">Total Kit Quantity</td>
                                <td className="border px-2 py-1 text-right font-bold">{totalKitQty}</td>
                                <td className="border px-2 py-1 text-right"><CustomButton size="small" className={styles.container_btn_file} onClick={() => onChange([...rows, { FLOW_ID: "", QTY: 0 }])}>Add Row</CustomButton></td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </Paper>
        );
    }

    function PackagingTable({ rows, onChange }: { rows: KitRow[]; onChange: (rows: KitRow[]) => void }) {
        var totalQty = 0;
        return (
            <Paper variant="outlined" sx={{ p: 1, mt: 2 }}>
                <Typography variant="subtitle2">Packaging</Typography>
                <div style={{ overflowX: "auto" }}>
                    <table className="w-full table-auto text-sm" style={{ borderCollapse: "collapse" }}>
                        <thead>
                            <tr className="bg-gray-100">
                                <th className="border px-2 py-1" style={{ width: "20%" }}>Kit/RPE ID</th>
                                <th className="border px-2 py-1" style={{ width: "15%" }}>Product Type</th>
                                <th className="border px-2 py-1" style={{ width: "10%" }}>Qty</th>
                                <th className="border px-2 py-1" style={{ width: "15%" }}>Short</th>
                                <th className="border px-2 py-1">Extra</th>
                                <th className="border px-2 py-1">Remarks</th>
                                <th className="border px-2 py-1">Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.length === 0 && <tr><td colSpan={7} className="border px-2 py-2 text-center">No packaging rows</td></tr>}
                            {rows.map((r, idx) => (
                                <tr key={idx}>
                                    <td className="border px-2 py-1">
                                        <CustomAutoComplete
                                            name={idx + 'KITID'}
                                            value={rows[idx].KITID || rows[idx].FLOW_ID || ""}
                                            options={productAutocompleteOptions.map((b) => b.split('-')[0])}
                                            onInputChange={async (val: string) => {
                                                if (val && val.length >= 3) await searchProducts(val, true);
                                            }}
                                            onChange={(e) => { const copy = [...rows]; copy[idx].KITID = e; onChange(copy); }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1">
                                        <CustomInput name={idx + "PRODUCTTYPE"} value={r.PRODUCTTYPE || ""} onChange={(e) => { const copy = [...rows]; copy[idx].PRODUCTTYPE = e.target.value; onChange(copy); }} />
                                    </td>
                                    <td className="border px-2 py-1 text-right">
                                        <CustomInput type="number" name={idx + 'QTY'} value={String(r.QTY) || ""} onChange={(e) => {
                                            const copy = [...rows];
                                            copy[idx].QTY = Number(e.target.value);
                                            onChange(copy);
                                            totalQty += Number(e.target.value);
                                        }}
                                        />
                                    </td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + 'SHORT'} value={r.SHORT || ""} onChange={(e) => { const copy = [...rows]; copy[idx].SHORT = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + 'EXTRA'} value={r.EXTRA || ""} onChange={(e) => { const copy = [...rows]; copy[idx].EXTRA = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1"><CustomInput name={idx + 'REMARKS'} value={r.REMARKS || ""} onChange={(e) => { const copy = [...rows]; copy[idx].REMARKS = e.target.value; onChange(copy); }} /></td>
                                    <td className="border px-2 py-1">
                                        <CustomButton size="small" className={styles.container_btn_file} onClick={() => { const copy = [...rows]; copy.splice(idx, 1); onChange(copy); }}>Remove</CustomButton>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colSpan={2} className="border px-2 py-1 text-right font-bold">Total Qty</td>
                                <td className="border px-2 py-1 text-right font-bold">{rows.reduce((sum, r) => sum + (Number(r.QTY) || 0), 0)}</td>
                                <td colSpan={4} className="border px-2 py-1 text-right">
                                    <CustomButton size="small" className={styles.container_btn_file} onClick={() => onChange([...rows, { KITID: "", QTY: 0 }])}>Add Loose RPE</CustomButton>
                                </td>
                            </tr>
                        </tfoot>
                    </table>
                </div>
            </Paper>
        );
    }

    /* ---------- Main Formik form ---------- */
    return (
        <DashboardLayout>
            <div className="p-6">
                <div className="tbl xGrid mb-3">
                    <div className="tblheader text-center">DOCKET ENTRY BRANCH (<span id="txtBookingBranch">Branch</span>)</div>
                </div>

                {banner && <Banner message={banner.message} type={banner.type} />}

                <Formik
                    initialValues={DEFAULT_VALUES}
                    onSubmit={async (values, { setSubmitting }) => {
                        try {
                            setLoading(true);
                            setBanner(null);
                            console.log(values);
                            const res = await fetch(`${API_BASE_URL}DocketEntry/save`, {
                                method: "POST",
                                headers: { "Content-Type": "application/json" },
                                body: JSON.stringify(values)
                            });
                            if (!res.ok) throw new Error(`Failed to save the data: ${res.statusText}`);
                            setBanner({ message: "Saved successfully (simulation).", type: "success" });
                        } catch (err: any) {
                            setBanner({ message: `Save failed: ${err?.message || err}`, type: "error" });
                        } finally {
                            setLoading(false);
                            setSubmitting(false);
                        }
                    }}
                >
                    {({ values, setFieldValue }) => (
                        <Form>
                            {/* Row 1 controls (radio,docket,date,mode,service) */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>LR Type</FieldLabel>
                                    <div style={{ display: "flex", gap: 8 }}>
                                        <label><input type="radio" name="rboGrnCat" value="Online" checked={values.rboGrnCat === "Online"} onChange={(e) => setFieldValue("rboGrnCat", e.target.value)} /> <span style={{ color: "red" }}>Online LR</span></label>
                                        <label style={{ marginLeft: 8 }}><input type="radio" name="rboGrnCat" value="Offline" checked={values.rboGrnCat === "Offline"} onChange={(e) => setFieldValue("rboGrnCat", e.target.value)} /> <span style={{ color: "darkgreen" }}>Offline LR</span></label>
                                    </div>
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Docket No</FieldLabel>
                                    <CustomInput name="txtDwbNo" value={values.txtDwbNo} onChange={(e) => setFieldValue("txtDwbNo", e.target.value)} placeholder="Enter Docket No" />
                                    <input type="hidden" name="hdntxtDwbNo" value={values.hdntxtDwbNo} />
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Booking Date</FieldLabel>
                                    <CustomDatePicker name="txtBookingDate" />
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Booking Mode</FieldLabel>
                                    <CustomSelect name="ddlServiceMode" value={values.ddlServiceMode} options={bookingModes.map((b) => ({ label: b.text, value: String(b.value) }))}
                                        onChange={async (val: string) => {
                                            setFieldValue("ddlServiceMode", val)
                                            // setLoading(true);
                                            const fleets = await fetchServiceTypes(val);
                                            setServiceModes(fleets);
                                            // setLoading(false);
                                        }} />
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Service Mode</FieldLabel>
                                    <CustomSelect name="ddlservicetype" value={values.ddlservicetype} options={serviceModes.map((b) => ({ label: b.text, value: b.value }))} onChange={(v) => setFieldValue("ddlservicetype", v)} />
                                </Grid>
                            </Grid>

                            {/* Row 2: booking basis, payment by and customer location */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Booking Basis</FieldLabel>
                                    <CustomSelect name="ddlPaymentBasis" value={values.ddlPaymentBasis} options={paymentBasis.map((b) => ({ label: b.text, value: b.value }))} onChange={async (val: string) => {
                                        setFieldValue("ddlPaymentBasis", val)
                                        // setLoading(true);
                                        const paymentBy = await fetchPaymentBy(val);
                                        setPaymentBy(paymentBy);
                                        const consignees = await fetchConsignees(val);
                                        setConsignees(consignees);
                                        // setLoading(false);
                                    }} />
                                </Grid>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Payment By</FieldLabel>
                                    <CustomSelect name="ddlPaymentBy" value={values.ddlPaymentBy} options={paymentBy.map((b) => ({ label: b.text, value: b.value }))} onChange={async (val: string) => {
                                        setFieldValue("ddlPaymentBy", val)
                                        // setLoading(true);
                                        const paymentBy = await fetchParties(values.ddlPaymentBy, values.ddlConsignor, values.ddlConsignee, values.ddlCustomerLocation);
                                        setParties(paymentBy);
                                        // setLoading(false);
                                    }} />
                                </Grid>

                                {
                                    values.ddlPaymentBy == "OTHER PARTY" && (
                                        <Grid size={{ xs: 12, md: 6 }}>
                                            <FieldLabel>Customer Location</FieldLabel>
                                            <CustomSelect name="ddlCustomerLocation" value={values.ddlCustomerLocation} options={customerLocations.map((b) => ({ label: b.text, value: b.value }))} onChange={async (val: string) => {
                                                setFieldValue("ddlCustomerLocation", val)
                                                // setLoading(true);
                                                const paymentBy = await fetchParties(values.ddlPaymentBy, values.ddlConsignor, values.ddlConsignee, values.ddlCustomerLocation);
                                                setParties(paymentBy);
                                                // setLoading(false);
                                            }} />
                                        </Grid>
                                    )
                                }
                            </Grid>

                            {/* Row 3: service selection and actual bilty */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Service</FieldLabel>
                                    <CustomSelect name="ddlServicePackingingTransportation" value={values.ddlServicePackingingTransportation} options={[{ label: "Select", value: "" }, { label: "Packaging", value: "Packaging" }, { label: "Transportation", value: "Transportation" }, { label: "Both", value: "Both" }]} onChange={(v) => setFieldValue("ddlServicePackingingTransportation", v)} />
                                </Grid>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Service Type</FieldLabel>
                                    <CustomSelect name="ddlServiceTypePackaging" value={values.ddlServiceTypePackaging} options={serviceTypes.map((b) => ({ label: b.text, value: b.value }))} onChange={async (val: string) => {
                                        setFieldValue("ddlServiceTypePackaging", val)
                                        const flows = await fetchFlows(values.ddlDeliveryBranch, values.ddlConsignor.split('>')[0].trim(), values.ddlConsignee.split('>')[0].trim(), values.ddlReturnCustomer, values.ddlServiceTypePackaging);
                                        setFlows(flows);
                                    }} />
                                </Grid>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Return Customer</FieldLabel>
                                    <CustomSelect name="ddlReturnCustomer" value={values.ddlReturnCustomer} options={returnCustomers.map((b) => ({ label: b.text, value: b.value }))} onChange={async (val: string) => {
                                        setFieldValue("ddlReturnCustomer", val)
                                        const flows = await fetchFlows(values.ddlDeliveryBranch, values.ddlConsignor.split('>')[0].trim(), values.ddlConsignee.split('>')[0].trim(), values.ddlReturnCustomer, values.ddlServiceTypePackaging);
                                        setFlows(flows);
                                    }} />
                                </Grid>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <FieldLabel>Actual Bilty Date</FieldLabel>
                                    <CustomDatePicker name="txtActualBookingDate" />
                                </Grid>
                            </Grid>

                            {/* message bar */}
                            <Grid size={{ xs: 12 }}>
                                <div style={{ backgroundColor: "yellow", padding: 6 }}>{values.msgdiv1}</div>
                            </Grid>

                            {/* Delivery / Consignor / Consignee / Billing panels - use nested grids */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}>
                                    <Paper variant="outlined" sx={{ p: 1 }}>
                                        <Typography variant="subtitle2" align="center">Delivery Details</Typography>
                                        <FieldLabel>Delivery Branch</FieldLabel>
                                        <CustomSelect name="ddlDeliveryBranch" value={values.ddlDeliveryBranch} options={deliveryBranches.map((b) => ({ label: b.text.split('>')[1], value: b.value }))} onChange={async (val: string) => {
                                            setFieldValue("ddlDeliveryBranch", val)
                                            // setLoading(true);
                                            const pincodes = await fetchPincodes(val);
                                            setPincodes(pincodes);
                                            const flows = await fetchFlows(values.ddlDeliveryBranch, values.ddlConsignor.split('>')[0].trim(), values.ddlConsignee.split('>')[0].trim(), values.ddlReturnCustomer, values.ddlServiceTypePackaging);
                                            setFlows(flows);
                                            // setLoading(false);
                                        }} />
                                        <FieldLabel>Pin Code</FieldLabel>
                                        <CustomSelect name="ddlPinCode" value={values.ddlPinCode} options={pincodes.map((b) => ({ label: b.text.split('>')[0], value: b.value }))} onChange={async (val: string) => {
                                            setFieldValue("ddlPinCode", val)
                                            setFieldValue("txtDeliveryArea", val.split('>')[0])
                                            setFieldValue("txtOdaLocation", val.split('>')[1])
                                        }} />
                                        <FieldLabel>Delivery Area</FieldLabel>
                                        <CustomInput name="txtDeliveryArea" value={values.txtDeliveryArea} onChange={(e) => setFieldValue("txtDeliveryArea", e.target.value)} />
                                        <FieldLabel>ODA Location</FieldLabel>
                                        <CustomInput name="txtOdaLocation" value={values.txtOdaLocation} onChange={(e) => setFieldValue("txtOdaLocation", e.target.value)} />
                                        <FieldLabel>Delivery Type</FieldLabel>
                                        <CustomSelect name="ddlDeliveryType" value={values.ddlDeliveryType} options={[{ label: "Select", value: "" }, { label: "DOOR DELIVERY", value: "DOOR" }, { label: "GODOWN DELIVERY", value: "GDN" }]} onChange={(v) => setFieldValue("ddlDeliveryType", v)} />
                                    </Paper>
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <Paper variant="outlined" sx={{ p: 1 }}>
                                        <Typography variant="subtitle2" align="center">Consignor</Typography>
                                        <FieldLabel>Consignor</FieldLabel>
                                        <CustomSelect name="ddlConsignor" value={values.ddlConsignor} options={consignors.map((b) => ({ label: b.text.split(':')[0].trim(), value: b.value }))} onChange={async (val: string) => {
                                            setFieldValue("ddlConsignor", val)
                                            setFieldValue("txtCnorName", val.split('>')[8])
                                            setFieldValue("txtCnorAddress", val.split('>')[1])
                                            setFieldValue("txtCnorPhone", val.split('>')[2])
                                            setFieldValue("txtCnorMobile", val.split('>')[3])
                                            setFieldValue("txtCnorEmail", val.split('>')[4])
                                            const paymentBy = await fetchParties(values.ddlPaymentBy, values.ddlConsignor, values.ddlConsignee, values.ddlCustomerLocation);
                                            setParties(paymentBy);
                                            const flows = await fetchFlows(values.ddlDeliveryBranch, values.ddlConsignor.split('>')[0].trim(), values.ddlConsignee.split('>')[0].trim(), values.ddlReturnCustomer, values.ddlServiceTypePackaging);
                                            setFlows(flows);
                                        }} />
                                        <FieldLabel>Name</FieldLabel><CustomInput name="txtCnorName" value={values.txtCnorName} onChange={(e) => setFieldValue("txtCnorName", e.target.value)} />
                                        <FieldLabel>Address</FieldLabel><CustomInput name="txtCnorAddress" value={values.txtCnorAddress} onChange={(e) => setFieldValue("txtCnorAddress", e.target.value)} />
                                        <FieldLabel>Phone</FieldLabel><CustomInput name="txtCnorPhone" value={values.txtCnorPhone} onChange={(e) => setFieldValue("txtCnorPhone", e.target.value)} />
                                        <FieldLabel>Mobile</FieldLabel><CustomInput name="txtCnorMobile" value={values.txtCnorMobile} onChange={(e) => setFieldValue("txtCnorMobile", e.target.value)} />
                                        <FieldLabel>Email</FieldLabel><CustomInput name="txtCnorEmail" value={values.txtCnorEmail} onChange={(e) => setFieldValue("txtCnorEmail", e.target.value)} />
                                    </Paper>
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <Paper variant="outlined" sx={{ p: 1 }}>
                                        <Typography variant="subtitle2" align="center">Consignee</Typography>
                                        <FieldLabel>Consignee</FieldLabel>
                                        <CustomSelect name="ddlConsignee" value={values.ddlConsignee} options={consignees.map((b) => ({ label: b.text.split(':')[0].trim(), value: b.value }))} onChange={async (val: string) => {
                                            setFieldValue("ddlConsignee", val)
                                            setFieldValue("txtCneeName", val.split('>')[8])
                                            setFieldValue("txtCneeAdd", val.split('>')[1])
                                            setFieldValue("txtCneePhone", val.split('>')[2])
                                            setFieldValue("txtCneeMobile", val.split('>')[3])
                                            setFieldValue("txtCneeEmail", val.split('>')[4])
                                            const paymentBy = await fetchParties(values.ddlPaymentBy, values.ddlConsignor, values.ddlConsignee, values.ddlCustomerLocation);
                                            setParties(paymentBy);
                                            const flows = await fetchFlows(values.ddlDeliveryBranch, values.ddlConsignor.split('>')[0].trim(), values.ddlConsignee.split('>')[0].trim(), values.ddlReturnCustomer, values.ddlServiceTypePackaging);
                                            setFlows(flows);
                                        }} />
                                        <FieldLabel>Name</FieldLabel><CustomInput name="txtCneeName" value={values.txtCneeName} onChange={(e) => setFieldValue("txtCneeName", e.target.value)} />
                                        <FieldLabel>Address</FieldLabel><CustomInput name="txtCneeAdd" value={values.txtCneeAdd} onChange={(e) => setFieldValue("txtCneeAdd", e.target.value)} />
                                        <FieldLabel>Phone</FieldLabel><CustomInput name="txtCneePhone" value={values.txtCneePhone} onChange={(e) => setFieldValue("txtCneePhone", e.target.value)} />
                                        <FieldLabel>Mobile</FieldLabel><CustomInput name="txtCneeMobile" value={values.txtCneeMobile} onChange={(e) => setFieldValue("txtCneeMobile", e.target.value)} />
                                        <FieldLabel>Email</FieldLabel><CustomInput name="txtCneeEmail" value={values.txtCneeEmail} onChange={(e) => setFieldValue("txtCneeEmail", e.target.value)} />
                                    </Paper>
                                </Grid>

                                <Grid size={{ xs: 12, md: 3 }}>
                                    <Paper variant="outlined" sx={{ p: 1 }}>
                                        <Typography variant="subtitle2" align="center">Billing Party</Typography>
                                        <FieldLabel>Party</FieldLabel>
                                        <CustomSelect name="ddlBillParty" value={values.ddlBillParty} options={parties.map((b) => ({ label: b.text.split(':')[0].trim(), value: b.value }))} onChange={async (val: string) => {
                                            setFieldValue("ddlBillParty", val)
                                            setFieldValue("txtBillPartyName", val.split('>')[8])
                                            setFieldValue("txtBillPartyAddress", val.split('>')[1])
                                            setFieldValue("txtBillPartyPhone", val.split('>')[2])
                                            setFieldValue("txtBillPartyMobile", val.split('>')[3])
                                            setFieldValue("txtBillPartyEmail", val.split('>')[4])
                                        }} />
                                        <FieldLabel>Name</FieldLabel><CustomInput name="txtBillPartyName" value={values.txtBillPartyName} onChange={(e) => setFieldValue("txtBillPartyName", e.target.value)} />
                                        <FieldLabel>Address</FieldLabel><CustomInput name="txtBillPartyAddress" value={values.txtBillPartyAddress} onChange={(e) => setFieldValue("txtBillPartyAddress", e.target.value)} />
                                        <FieldLabel>Phone</FieldLabel><CustomInput name="txtBillPartyPhone" value={values.txtBillPartyPhone} onChange={(e) => setFieldValue("txtBillPartyPhone", e.target.value)} />
                                        <FieldLabel>Mobile</FieldLabel><CustomInput name="txtBillPartyMobile" value={values.txtBillPartyMobile} onChange={(e) => setFieldValue("txtBillPartyMobile", e.target.value)} />
                                        <FieldLabel>Email</FieldLabel><CustomInput name="txtBillPartyEmail" value={values.txtBillPartyEmail} onChange={(e) => setFieldValue("txtBillPartyEmail", e.target.value)} />
                                    </Paper>
                                </Grid>
                            </Grid>

                            <Grid size={{ xs: 12 }}>
                                <div style={{ backgroundColor: "yellow", padding: 6 }}>{values.msgdiv2}</div>
                            </Grid>

                            {/* CFT table */}
                            <Grid size={{ xs: 12 }}>
                                <CftTable rows={values.gridcftcal} onChange={(r) => setFieldValue("gridcftcal", r)} />
                            </Grid>

                            {/* Totals row */}
                            <Grid size={{ xs: 12 }} container spacing={2}>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Total Pkgs</FieldLabel><CustomInput type="number" name="txttotalpkg" value={String(totals.totalPkgs)} onChange={(e) => setFieldValue("txttotalpkg", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Act. Wt.(Kg)</FieldLabel><CustomInput type="number" name="txtActWeight" value={values.txtActWeight} onChange={(e) => setFieldValue("txtActWeight", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>CFT. Wt.(Kg)</FieldLabel><CustomInput type="number" name="txttotalcftwt" value={String(totals.totalCftWeight)} onChange={(e) => setFieldValue("txttotalcftwt", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>CHG. Wt.(Kg)</FieldLabel><CustomInput type="number" name="txtCHGWeight" value={Number(values.txtActWeight) > totals.totalCftWeight ? String(values.txtActWeight) : String(totals.totalCftWeight)} onChange={(e) => setFieldValue("txtCHGWeight", e.target.value)} disabled /></Grid>
                            </Grid>

                            {/* Packing/material/service/content */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Packing</FieldLabel><CustomSelect name="ddlPacking" value={values.ddlPacking} options={packingOptions.map((b) => ({ label: b.text, value: b.value }))} onChange={(v) => setFieldValue("ddlPacking", v)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Material</FieldLabel><CustomSelect name="ddlMaterial" value={values.ddlMaterial} options={materialOptions.map((b) => ({ label: b.text, value: b.value }))} onChange={(v) => setFieldValue("ddlMaterial", v)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Value Added Service</FieldLabel><CustomSelect name="txtServiceType" value={values.txtServiceType} options={[{ label: "NO", value: "NO" }, { label: "COD", value: "COD" }, { label: "DACC", value: "DACC" }]} onChange={(v) => setFieldValue("txtServiceType", v)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Content</FieldLabel><CustomInput name="txtContent" value={values.txtContent} onChange={(e) => setFieldValue("txtContent", e.target.value)} /></Grid>
                            </Grid>

                            {/* Indent / pickup / permit / cod */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 2 }}><FieldLabel>Indent No.</FieldLabel><CustomSelect name="ddlIndent" value={values.ddlIndent} options={[{ label: "Select", value: "" }]} onChange={(v) => setFieldValue("ddlIndent", v)} /></Grid>
                                <Grid size={{ xs: 12, md: 2 }}><FieldLabel>Pick-Up Date</FieldLabel><CustomDatePicker name="txtpickupdate" /></Grid>
                                <Grid size={{ xs: 12, md: 2 }}><FieldLabel>Pick-Up Time</FieldLabel><CustomInput type="time" name="txtPickupTime" value={values.txtPickupTime} onChange={(e) => setFieldValue("txtPickupTime", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 2 }}><FieldLabel>Permit No</FieldLabel><CustomInput name="txtPermitNo" value={values.txtPermitNo} onChange={(e) => setFieldValue("txtPermitNo", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 2 }}><FieldLabel>COD Amt</FieldLabel><CustomInput name="txtCod" value={values.txtCod} onChange={(e) => setFieldValue("txtCod", e.target.value)} /></Grid>
                            </Grid>

                            {/* Remarks */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12 }}>
                                    <FieldLabel>Remarks</FieldLabel>
                                    <CustomInput name="txtRemarks" value={values.txtRemarks} onChange={(e) => setFieldValue("txtRemarks", e.target.value)} />
                                </Grid>

                                {/* Invoice grid */}
                                <Grid size={{ xs: 12 }}>
                                    <InvoiceTable rows={values.gvInvoice} onChange={(r) => setFieldValue("gvInvoice", r)} />
                                </Grid>

                                {/* Kit & Packaging grids */}
                                <Grid size={{ xs: 12 }}>
                                    <KitTable rows={values.gridKit} onChange={(r) => setFieldValue("gridKit", r)} />
                                </Grid>
                                <Grid size={{ xs: 12 }}>
                                    <PackagingTable rows={values.gridPackaging} onChange={(r) => setFieldValue("gridPackaging", r)} />
                                </Grid>
                            </Grid>

                            {/* Other transporter / LR / special instruction */}
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>Other Transporter</FieldLabel><CustomInput name="txtOtherTransporterDetail" value={values.txtOtherTransporterDetail} onChange={(e) => setFieldValue("txtOtherTransporterDetail", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 3 }}><FieldLabel>LR No</FieldLabel><CustomInput name="txtOtherLRNumber" value={values.txtOtherLRNumber} onChange={(e) => setFieldValue("txtOtherLRNumber", e.target.value)} /></Grid>
                                <Grid size={{ xs: 12, md: 6 }}><FieldLabel>Special Instruction</FieldLabel><CustomInput name="txtSpecialInstruction" value={values.txtSpecialInstruction} onChange={(e) => setFieldValue("txtSpecialInstruction", e.target.value)} /></Grid>
                            </Grid>

                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }} sx={{ textAlign: "center", mt: 2 }}>
                                <CustomButton size="large" type="submit">Submit</CustomButton>
                            </Grid>
                        </Form>
                    )}
                </Formik>

                {loading && <Loader />}

                {/* Eway Bill modal */}
                <Modal open={showEwayModal} onClose={() => setShowEwayModal(false)} aria-labelledby="eway-modal-title">
                    <Box sx={modalStyle}>
                        <Typography id="eway-modal-title" variant="h6" sx={{ mb: 1 }}>Eway Bill</Typography>
                        <div style={{ fontWeight: "bold", color: "red" }}>नोट- डॉकेट बनाने और इंट्री से पहले, एक बार इनवॉइस में Consignee, Consignor और Destination का नाम अवश्य चेक कर लें.</div>
                        <div style={{ maxHeight: "55vh", overflowY: "auto", marginTop: 8 }}>
                            <div style={{ overflowX: "auto" }}>
                                <table className="w-full table-auto text-sm" style={{ borderCollapse: "collapse" }}>
                                    <thead>
                                        <tr className="bg-gray-100">
                                            <th className="border px-2 py-1">Sr. No.</th>
                                            <th className="border px-2 py-1">Eway Bill No</th>
                                            <th className="border px-2 py-1">Actions</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {ewayRows.length === 0 ? (
                                            <tr><td colSpan={3} className="border px-2 py-2 text-center">No Eway bills</td></tr>
                                        ) : ewayRows.map((r, i) => (
                                            <tr key={i}>
                                                <td className="border px-2 py-1">{i + 1}</td>
                                                <td className="border px-2 py-1"><input className="form-control" value={r.EWBNO || ""} onChange={(e) => { const c = [...ewayRows]; c[i].EWBNO = e.target.value; setEwayRows(c); }} /></td>
                                                <td className="border px-2 py-1"><button className="btn btn-danger" onClick={() => setEwayRows(prev => { const c = [...prev]; c.splice(i, 1); return c; })}>Remove</button></td>
                                            </tr>
                                        ))}
                                    </tbody>
                                    <tfoot>
                                        <tr>
                                            <td colSpan={2} className="border px-2 py-2 text-right"><button className="btn btn-success" onClick={() => setEwayRows(prev => ([...prev, { EWBNO: "" }]))}>Add Row</button></td>
                                            <td className="border px-2 py-2 text-right"><button className="btn btn-success" onClick={() => { /* apply eway logic */ setShowEwayModal(false); }}>Apply Eway Bills</button></td>
                                        </tr>
                                    </tfoot>
                                </table>
                            </div>
                        </div>
                        <Box sx={{ display: "flex", justifyContent: "flex-end", mt: 2 }}>
                            <Button variant="contained" color="secondary" onClick={() => setShowEwayModal(false)}>Close</Button>
                        </Box>
                    </Box>
                </Modal>
            </div>
        </DashboardLayout>
    );
}