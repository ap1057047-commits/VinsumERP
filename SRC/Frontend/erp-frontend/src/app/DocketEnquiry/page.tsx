"use client";

import React, { useCallback, useEffect, useState } from "react";
import Grid from "@mui/material/Grid";
import { Formik, Form } from "formik";
import DashboardLayout from "@/components/DashboardLayout";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import styles from "@/components/Layout/style.module.css";
import SearchIcon from "@mui/icons-material/Search";
import Loader from "@/components/Uiparts/Loader";
import './style.css'
import { API_BASE_URL } from "@/config/api";

type InvoiceRow = Record<string, any>;
type DwbDataRow = Record<string, any>;
type GenericRow = Record<string, any>;

function toHeader(str: string) {
    return str
        .replace(/([A-Z])/g, " $1")
        .replace(/^./, (s) => s.toUpperCase())
        .trim();
}

export default function DocketEnquiryPage(): React.JSX.Element {
    const [searchType, setSearchType] = useState<"DKT" | "INV" | "GRN">("DKT");
    const [query, setQuery] = useState<string>("");
    const [invoiceData, setInvoiceData] = useState<InvoiceRow[]>([]);
    const [dwbDetailsVisible, setDwbDetailsVisible] = useState(false);

    // detail sections
    const [customerData, setCustomerData] = useState<GenericRow[]>([]);
    const [dwbData, setDwbData] = useState<DwbDataRow[]>([]);
    const [challanData, setChallanData] = useState<GenericRow[]>([]);
    const [invoiceRows, setInvoiceRows] = useState<GenericRow[]>([]);
    const [kitDetail, setKitDetail] = useState<GenericRow[]>([]);
    const [freightDetail, setFreightDetail] = useState<GenericRow[]>([]);
    const [billData, setBillData] = useState<GenericRow[]>([]);
    const [podData, setPodData] = useState<GenericRow[]>([]);
    const [deliveryData, setDeliveryData] = useState<GenericRow[]>([]);
    const [vehicleTracking, setVehicleTracking] = useState<GenericRow[]>([]);
    const [rpeDetail, setRpeDetail] = useState<GenericRow[]>([]);
    const [pudUploadLabel, setPudUploadLabel] = useState<string>("");

    const [loading, setLoading] = useState(false);
    const [banner, setBanner] = useState<{ message: string; type: "info" | "success" | "error" } | null>(null);

    // ---- API wrappers ----
    // Search endpoint: POST /api/docket-enquiry/search { type: 'DKT'|'INV'|'GRN', query }
    // Details endpoint: GET /api/docket-enquiry/details?dwbno=VS12345 (prefix 'VS' is used in original code)
    // Pod file download: GET /api/docket-enquiry/pod?dwbno=...
    // Update these endpoint paths to match your backend.

    const searchApi = async (type: string, q: string) => {
        if (type == 'DKT') {
            const res = await fetch(`${API_BASE_URL}enquiry/docket/${q}`);
            if (!res.ok) throw new Error(await res.text());
            return res.json();
        }
    };

    const detailsApi = async (dwbno: string) => {
        const res = await fetch(`${API_BASE_URL}enquiry/docket/${dwbno}`);
        if (!res.ok) throw new Error(await res.text());
        return res.json();
    };

    const podDownloadApi = async (dwbno: string) => {
        // returns file blob
        const res = await fetch(`${API_BASE_URL}api/docket-enquiry/pod?dwbno=${encodeURIComponent(dwbno)}`);
        if (!res.ok) throw new Error(await res.text());
        return res.blob();
    };

    // ---- Handlers ----

    const handleSearch = useCallback(
        async (values?: { type?: string; query?: string }) => {
            const t = values?.type ?? searchType;
            const q = (values?.query ?? query).trim();
            if (!q) {
                setBanner({ message: "Please enter search text.", type: "error" });
                return;
            }

            setLoading(true);
            setBanner(null);
            setInvoiceData([]);
            try {
                // Call search API
                const resp = await searchApi(t, q);
                // Expect resp to be an array of rows (for invoice/docket list)
                // For DKT search it might return the detailed result or list; adapt backend accordingly
                setInvoiceData(Array.isArray(resp) ? resp : []);
            } catch (err: any) {
                setBanner({ message: `Search failed: ${err?.message || err}`, type: "error" });
            } finally {
                setLoading(false);
            }
        },
        [searchType, query]
    );

    // Called when user clicks a docket link from invoiceData list
    const handleDocketClick = useCallback(
        async (dwbnoRaw: string) => {
            // original code uses 'VS'+cast(DWBNO)  — backends sometimes prefix; pass what your backend expects
            const dwbno = String(dwbnoRaw).replace(/^VS/, "");
            setLoading(true);
            setBanner(null);
            try {
                const resp = await detailsApi(dwbno);
                // Expected response shape (suggested):
                // { customer: [...], dwb: [...], challan: [...], delivery: [...], invoices: [...],
                //   freight: [...], bill: [...], pod: [...], vehicleTracking: [...], kit: [...], rpe: [...], podUploadLabel: "..." }
                setCustomerData(Array.isArray(resp.customerInfo) ? resp.customerInfo : []);
                setDwbData(Array.isArray(resp.docketDetails) ? resp.docketDetails : []);
                setChallanData(Array.isArray(resp.challanHistory) ? resp.challanHistory : []);
                setDeliveryData(Array.isArray(resp.deliveryChallan) ? resp.deliveryChallan : []);
                setInvoiceRows(Array.isArray(resp.itemDetails) ? resp.itemDetails : []);
                setFreightDetail(Array.isArray(resp.freightDetail) ? resp.freightDetail : []);
                setBillData(Array.isArray(resp.billDetail) ? resp.billDetail : []);
                setPodData(Array.isArray(resp.podCodDispatches) ? resp.podCodDispatches : []);
                setVehicleTracking(Array.isArray(resp.vehicleTracking) ? resp.vehicleTracking : []);
                setKitDetail(Array.isArray(resp.kit) ? resp.kit : []);
                setRpeDetail(Array.isArray(resp.rpe) ? resp.rpe : []);
                setPudUploadLabel(resp.podUploadLabel ?? "");
                setDwbDetailsVisible(true);
                setBanner({ message: "Docket details loaded.", type: "success" });
            } catch (err: any) {
                setBanner({ message: `Failed to load details: ${err?.message || err}`, type: "error" });
                setDwbDetailsVisible(false);
            } finally {
                setLoading(false);
            }
        },
        []
    );

    const handlePodDownload = useCallback(async (dwbno: string) => {
        setLoading(true);
        try {
            const blob = await podDownloadApi(dwbno);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = `${dwbno}-pod`;
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (err: any) {
            setBanner({ message: `POD download failed: ${err?.message || err}`, type: "error" });
        } finally {
            setLoading(false);
        }
    }, []);

    // Called when a row in dwbData has an "img" button (equivalent to lnkDWB_Click)
    const handleDwbImageClick = useCallback((row: DwbDataRow) => {
        // original server code transmitted file; here we open in new tab or trigger download route
        if (!row || !row.DWBNO) {
            setBanner({ message: "No DWB selected.", type: "error" });
            return;
        }
        // If backend provides a URL in row.PodFilePath or similar, open it
        if (row.PodFilePath) {
            window.open(row.PodFilePath, "_blank");
            return;
        }
        // otherwise call generic POD API
        void handlePodDownload(row.DWBNO);
    }, [handlePodDownload]);

    // Utility to render table generically (simple)
    const renderGenericTable = (rows: GenericRow[], columns?: string[]) => {
        if (!rows || rows.length === 0) return <div style={{ padding: 12 }}>No records</div>;
        const cols = columns && columns.length > 0 ? columns : Object.keys(rows[0] ?? {});
        return (
            <table className="fleet-table">
                <thead>
                    <tr>
                        {cols.map((c) => (
                            <th key={c}>{toHeader(c)}</th>
                        ))}
                    </tr>
                </thead>
                <tbody>
                    {rows.map((r, idx) => (
                        <tr key={idx}>
                            {cols.map((c) => (
                                <td key={c}>{String(r[c] ?? "")}</td>
                            ))}
                        </tr>
                    ))}
                </tbody>
            </table>
        );
    };

    // client-side validation helper for DKT type to trim to 10 chars
    const enforceDktLength = (val: string) => {
        if (searchType === "DKT") return val.substring(0, 10);
        return val;
    };

    return (
        <DashboardLayout>
            {banner && <Banner message={banner.message} type={banner.type === "error" ? "error" : banner.type} />}

            <div className="p-6">
                <table className="tbl xGrid" style={{ marginBottom: 16 }}>
                    <tbody>
                        <tr className="tblheader">
                            <td style={{ textAlign: "center" }}>Docket / Invoice Enquiry</td>
                        </tr>
                    </tbody>
                </table>

                <Formik
                    initialValues={{ searchType, query }}
                    enableReinitialize
                    onSubmit={async (values) => {
                        setSearchType(values.searchType);
                        setQuery(values.query);
                        await handleSearch({ type: values.searchType, query: enforceDktLength(values.query) });
                    }}
                >
                    {({ values, setFieldValue, handleSubmit }) => (
                        <Form onSubmit={handleSubmit} className={styles.main_form}>
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, sm: 12, md: 4 }}>
                                    <FieldLabel>Search Type</FieldLabel>
                                    <div style={{ display: "flex", gap: 8, alignItems: "center" }}>
                                        <label>
                                            <input
                                                type="radio"
                                                name="searchType"
                                                value="DKT"
                                                checked={values.searchType === "DKT"}
                                                onChange={(e) => setFieldValue("searchType", e.target.value)}
                                            />{" "}
                                            Docket
                                        </label>
                                        <label>
                                            <input
                                                type="radio"
                                                name="searchType"
                                                value="INV"
                                                checked={values.searchType === "INV"}
                                                onChange={(e) => setFieldValue("searchType", e.target.value)}
                                            />{" "}
                                            Invoice
                                        </label>
                                        <label>
                                            <input
                                                type="radio"
                                                name="searchType"
                                                value="GRN"
                                                checked={values.searchType === "GRN"}
                                                onChange={(e) => setFieldValue("searchType", e.target.value)}
                                            />{" "}
                                            GRN
                                        </label>
                                    </div>
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 4 }}>
                                    <FieldLabel>Docket/Invoice/GRN No</FieldLabel>
                                    <CustomInput
                                        name="query"
                                        value={values.query}
                                        onChange={(e: React.ChangeEvent<HTMLInputElement>) => {
                                            const v = enforceDktLength(e.target.value);
                                            setFieldValue("query", v);
                                        }}
                                        placeholder="Enter Docket / Invoice / GRN"
                                    />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 4 }}>
                                    <div style={{ display: "flex", gap: 8, marginTop: 24 }}>
                                        <CustomButton
                                            size="small"
                                            type="button"
                                            icon={<SearchIcon />}
                                            onClick={async () => {
                                                await handleDocketClick(String(values.query))
                                                // await handleSearch({ type: values.searchType, query: enforceDktLength(values.query) });
                                            }}
                                        >
                                            Search Docket
                                        </CustomButton>

                                        <CustomButton
                                            type="button"
                                            onClick={() => {
                                                // Redirect to ASCMDOCKETENQUIRY in original app: here route to the expected page
                                                window.location.href = "/ASCMDOCKETENQUIRY";
                                            }}
                                        >
                                            Search AXPSCM Docket
                                        </CustomButton>
                                    </div>
                                </Grid>
                            </Grid>
                        </Form>
                    )}
                </Formik>

                {/* DWB / docket details section */}
                {dwbDetailsVisible && (
                    <div style={{ marginTop: 24 }}>
                        <div className="tbl xGrid">
                            <div className="tblheader" style={{ padding: 8 }}>
                                <center>DWB Details</center>
                            </div>
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Customer Details</FieldLabel>
                            {renderGenericTable(customerData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>DWB Data</FieldLabel>
                            {renderGenericTable(dwbData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Invoice Data</FieldLabel>
                            {renderGenericTable(invoiceRows)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Challan / TCS Details</FieldLabel>
                            {renderGenericTable(challanData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Delivery Information</FieldLabel>
                            {renderGenericTable(deliveryData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>POD Information</FieldLabel>
                            {renderGenericTable(podData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Updated Freight Details</FieldLabel>
                            {renderGenericTable(freightDetail)}
                            <div style={{ marginTop: 8, backgroundColor: "yellow" }}>{/* Placeholder banner area for freight messages */}</div>
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Bill Information</FieldLabel>
                            {renderGenericTable(billData)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Vehicle Tracking Details</FieldLabel>
                            {renderGenericTable(vehicleTracking)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>Kit Information</FieldLabel>
                            {renderGenericTable(kitDetail)}
                        </div>

                        <div style={{ marginTop: 12 }}>
                            <FieldLabel>RPE / Product Detail</FieldLabel>
                            {renderGenericTable(rpeDetail)}
                        </div>

                        {pudUploadLabel && (
                            <div style={{ marginTop: 12 }}>
                                <strong>{pudUploadLabel}</strong>
                            </div>
                        )}

                        <div style={{ marginTop: 12 }}>{/* map placeholder */}
                            {/* Original asp had lblmap with link to map. If backend returns map URL in details, render link: */}
                            {/* Example: <a href={mapUrl} target="_blank">Go To Map</a> */}
                        </div>
                    </div>
                )}

                {loading && <Loader />}
            </div>
        </DashboardLayout >
    );
}