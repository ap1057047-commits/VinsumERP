"use client";

import React, { useEffect, useState, useCallback } from "react";
import { Formik, Form, FieldArray } from "formik";
import Grid from "@mui/material/Grid";
import DashboardLayout from "@/components/DashboardLayout";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomAutoComplete from "@/components/Uiparts/CustomAutoComplete";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import styles from "@/components/Layout/style.module.css";
import SearchIcon from "@mui/icons-material/Search";
import SaveIcon from "@mui/icons-material/Save";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import Loader from "@/components/Uiparts/Loader";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import { API_BASE_URL } from "@/config/api";
import './style.css'

type DocketRow = {
    dwbNo: string;
    origin?: string;
    destination?: string;
    consignor?: string;
    consignee?: string;
    totalPieces?: number;
    actualWeight?: number;
    checked?: boolean;
};

type FormValues = {
    date: string;
    vehicleType: string;
    vehicleNo: string;
    fleetNo: string;
    docketSearch: string;
    location: string;
    openingKm: string;
    kilometer: string;
    remark: string;
    file?: File | null;
    rows: DocketRow[];
};

const API_BASE = process.env.NEXT_PUBLIC_BASE_URL ?? "";

export default function DRSChallanPage(): React.JSX.Element {

    const [columns, setColumns] = useState<string[]>([]);
    const [rows, setRows] = useState<any[]>([]);

    const [dates, setDates] = useState<string[]>([]);
    const [fleetOptions, setFleetOptions] = useState<{ label: string; value: string }[]>([]);
    const [vehicleAutocompleteOptions, setVehicleAutocompleteOptions] = useState<string[]>([]);
    const [apiStatus, setApiStatus] = useState<{ message: string; msgType: "info" | "success" | "error" } | null>(null);
    const [loading, setLoading] = useState(false);

    // Load dates (populates the Date dropdown)
    const fetchDates = useCallback(async () => {
        try {
            const res = await fetch(`${API_BASE}api/drs/dates`);
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            setDates(Array.isArray(data) ? data : []);
        } catch (err: any) {
            setDates([]);
            setApiStatus({ message: `Failed to load dates: ${err?.message || err}`, msgType: "error" });
        }
    }, []);

    useEffect(() => {
        fetchDates();
    }, [fetchDates]);

    // Autocomplete: search vehicle numbers (backend must support q & optional context)
    const searchVehicleNo = async (prefix: string, contextKey = "") => {
        try {
            const url = new URL(`${API_BASE_URL}Vehicle/search`, window.location.origin);
            url.searchParams.set("prefixText", prefix);
            url.searchParams.set("contextKey", contextKey);
            url.searchParams.set("count", "10");
            const res = await fetch(url.toString());
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            setVehicleAutocompleteOptions(Array.isArray(data) ? data : []);
            return Array.isArray(data) ? data : [];
        } catch (err) {
            setVehicleAutocompleteOptions([]);
            return [];
        }
    };

    // Fetch fleet nos for vehicle
    const fetchFleetNos = async (vehicleNo: string) => {
        try {
            const res = await fetch(`${API_BASE_URL}Vehicle/process-change?vehicleNo=${encodeURIComponent(vehicleNo)}&currentBranch=MNS`, {
                method: "POST"
            });
            if (!res.ok) throw new Error(res.statusText);
            const data = await res.json();
            // map backend shape to {label, value}
            return Array.isArray(data.dropdownItems) ? data.dropdownItems.map((d: any) => ({ label: d.text, value: d.value })) : [];
        } catch (err) {
            return [];
        }
    };

    // Fetch opening km for vehicle
    const fetchOpeningKm = async (vehicleNo: string) => {
        try {
            const res = await fetch(`${API_BASE_URL}drs/opening-km?vehicle=${encodeURIComponent(vehicleNo)}`);
            if (!res.ok) return "";
            const data = await res.json();
            return data?.openingKm ? String(data.openingKm) : "";
        } catch {
            return "";
        }
    };

    // Search docket(s)
    const searchDocket = async (values: any) => {
        const payload = {
            docketSearchText: values.docketSearch,
            dateSelected: values.date,
            vehicleNo: values.vehicleNo,
            fleetNoSelected: values.fleetNo,
            vehicleTypeSelected: values.vehicleType
        };
        const res = await fetch(`${API_BASE_URL}DeliveryChallan/search-docket?currentBranch=MNS`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload),
        });
        if (!res.ok) {
            const txt = await res.text();
            throw new Error(txt || res.statusText);
        }
        const data = await res.json();
        return Array.isArray(data.dockets) ? data.dockets : [];
    };

    // Save DRS by calling the backend JSON API at POST /api/DrsChallan/create
    const saveDRS = async (values: FormValues) => {
        // Build docket items from form rows
        const docketItems = Array.isArray(values.rows)
            ? values.rows.filter(row => row.checked).map((r) => ({
                dwbNo: String(r.dwbNo || r.dwbNo || ""),
                origin: r.origin || "",
                destination: r.destination || "",
                pcs: Number(r.totalPieces || 0),
                weight: Number(r.actualWeight || 0),
            }))
            : [];

        const totalPcs = docketItems.reduce((s, it) => s + (Number(it.pcs) || 0), 0);
        const totalWeight = docketItems.reduce((s, it) => s + (Number(it.weight) || 0), 0);

        const payload = {
            userBranch: "", // fill from session/context if available
            userCode: "",
            manifestDateString: values.date || "",
            vehicleNo: values.vehicleNo || "",
            vehicleType: values.vehicleType || "",
            fleetNo: values.fleetNo || "",
            location: values.location || "",
            openingKm: values.openingKm || "",
            kilometer: values.kilometer || "",
            remarks: values.remark || "",
            totalPcs: totalPcs,
            totalWeight: totalWeight,
            docketItems: docketItems,
            firstDocketPService: docketItems.length > 0 ? "" : "",
        } as any;

        const res = await fetch(`${API_BASE_URL}DrsChallan/create`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload),
        });

        if (!res.ok) {
            const txt = await res.text();
            throw new Error(JSON.parse(txt).error || res.statusText);
        }

        return await res.json();
    };

    const initialValues: FormValues = {
        date: dates[0] || "",
        vehicleType: "",
        vehicleNo: "",
        fleetNo: "",
        docketSearch: "",
        location: "",
        openingKm: "",
        kilometer: "",
        remark: "",
        file: null,
        rows: [],
    };

    return (
        <DashboardLayout>
            {apiStatus?.message && <Banner message={apiStatus.message} type={apiStatus.msgType} />}

            <Formik
                enableReinitialize
                initialValues={initialValues}
                onSubmit={async (values, { setSubmitting, resetForm }) => {
                    try {
                        setLoading(true);
                        await saveDRS(values);
                        setApiStatus({ message: "Challan saved successfully.", msgType: "success" });
                        resetForm();
                    } catch (err: any) {
                        setApiStatus({ message: `Save failed: ${err?.message || err}`, msgType: "error" });
                    } finally {
                        setLoading(false);
                        setSubmitting(false);
                    }
                }}
            >
                {({ values, setFieldValue, isSubmitting }) => (
                    <Form className={styles.main_form}>
                        <div className="p-6">
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Date</FieldLabel>
                                    <CustomDatePicker
                                        name="date"
                                    />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Vehicle Type</FieldLabel>
                                    <CustomSelect
                                        name="vehicleType"
                                        value={values.vehicleType}
                                        options={[
                                            { label: "Market", value: "MKT" },
                                            { label: "Vendor Trip Base", value: "VTB" },
                                            { label: "Vendor Monthly", value: "VM" },
                                            { label: "Vendor Per KG", value: "VPKG" },
                                            { label: "Vendor Per KM", value: "VPKM" },
                                            { label: "Own", value: "OWN" },
                                            { label: "Data Transfer/Self", value: "DATATRANSFER" },
                                        ]}
                                        onChange={(v) => setFieldValue("vehicleType", v)}
                                    />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Vehicle No</FieldLabel>
                                    <CustomAutoComplete
                                        name="vehicleNo"
                                        value={values.vehicleNo}
                                        options={vehicleAutocompleteOptions}
                                        onInputChange={async (val: string) => {
                                            if (val && val.length >= 3) await searchVehicleNo(val, values.vehicleType);
                                        }}
                                        onChange={async (val: string) => {
                                            setFieldValue("vehicleNo", val);
                                            setLoading(true);
                                            const fleets = await fetchFleetNos(val);
                                            setFleetOptions(fleets);
                                            const opkm = await fetchOpeningKm(val);
                                            setFieldValue("openingKm", opkm);
                                            setLoading(false);
                                        }}
                                    />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Fleet / TCS No</FieldLabel>
                                    <CustomSelect name="fleetNo" value={values.fleetNo} options={fleetOptions} onChange={(v) => setFieldValue("fleetNo", v)} />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Docket No</FieldLabel>
                                    <div style={{ display: "flex", gap: 8 }}>
                                        <CustomInput name="docketSearch" value={values.docketSearch} onChange={(e: React.ChangeEvent<HTMLInputElement>) => setFieldValue("docketSearch", e.target.value)} />
                                        <CustomButton
                                            size="small"
                                            className={styles.container_btn_file}
                                            type="button"
                                            icon={<SearchIcon />}
                                            onClick={async () => {
                                                if (!values.date) {
                                                    setApiStatus({ message: "Please select Date first.", msgType: "error" });
                                                    return;
                                                }
                                                if (!values.docketSearch) {
                                                    setApiStatus({ message: "Enter docket number to search.", msgType: "error" });
                                                    return;
                                                }
                                                setLoading(true);
                                                try {
                                                    const rows = await searchDocket(values);
                                                    const mapped = rows.map((r: any) => ({
                                                        dwbNo: r.dwbNo,
                                                        origin: r.origin,
                                                        destination: r.destination,
                                                        consignor: r.consignor,
                                                        consignee: r.consignee,
                                                        totalPieces: Number(r.totalPieces ?? r.totalPieces ?? 0),
                                                        actualWeight: Number(r.actualWeight ?? r.actualWeight ?? 0),
                                                        checked: true,
                                                    }));
                                                    setFieldValue("rows", mapped);
                                                    setApiStatus({ message: "Docket(s) loaded.", msgType: "success" });
                                                } catch (err: any) {
                                                    setApiStatus({ message: `Search failed: ${err?.message || err}`, msgType: "error" });
                                                    setFieldValue("rows", []);
                                                } finally {
                                                    setLoading(false);
                                                }
                                            }}
                                        >
                                            Search Docket No
                                        </CustomButton>
                                    </div>
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Location / Touching</FieldLabel>
                                    <CustomInput name="location" value={values.location} onChange={(e: React.ChangeEvent<HTMLInputElement> | (Event & { target: { value: string[]; name: string } })) => setFieldValue("location", e.target.value)} />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Opening Km</FieldLabel>
                                    <CustomInput name="openingKm" value={values.openingKm} onChange={(e: React.ChangeEvent<HTMLInputElement> | (Event & { target: { value: string[]; name: string } })) => setFieldValue("openingKm", e.target.value)} />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Kilometer</FieldLabel>
                                    <CustomInput name="kilometer" value={values.kilometer} onChange={(e: React.ChangeEvent<HTMLInputElement> | (Event & { target: { value: string[]; name: string } })) => setFieldValue("kilometer", e.target.value)} />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>Remark</FieldLabel>
                                    <CustomInput name="remark" value={values.remark} onChange={(e: React.ChangeEvent<HTMLInputElement> | (Event & { target: { value: string[]; name: string } })) => setFieldValue("remark", e.target.value)} />
                                </Grid>

                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <FieldLabel>DRS Tally Sheet</FieldLabel>
                                    <input type="file" accept="*/*" onChange={(e) => setFieldValue("file", e.target.files?.[0] ?? null)} />
                                </Grid>

                                <Grid size={12}>
                                    <div className={styles.btndiv}>
                                        <CustomButton size="large" type="submit" icon={<SaveIcon />} isLoading={isSubmitting}>
                                            Submit
                                        </CustomButton>

                                        <CustomButton
                                            size="large"
                                            type="button"
                                            variant="secondary"
                                            icon={<RestartAltIcon />}
                                            onClick={() => {
                                                setApiStatus(null);
                                            }}
                                        >
                                            Reload
                                        </CustomButton>
                                    </div>
                                </Grid>

                                <Grid size={12}>
                                    <div id="TBLMain" style={{ marginTop: 16 }}>
                                        {values.rows.length === 0 ? (
                                            <div style={{ padding: 12 }}>No results</div>
                                        ) : (
                                            <table className="fleet-table">
                                                <thead>
                                                    <tr>
                                                        <th>S/No</th>
                                                        <th>Docket No</th>
                                                        <th>Origin</th>
                                                        <th>Destination</th>
                                                        <th>Consignor</th>
                                                        <th>Consignee</th>
                                                        <th>PCS</th>
                                                        <th>Actual Weight</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <FieldArray
                                                        name="rows"
                                                        render={() => (
                                                            <>
                                                                {values.rows.map((r, idx) => (
                                                                    <tr key={idx}>
                                                                        <td>{idx + 1}</td>
                                                                        <td>
                                                                            <input type="checkbox" checked={!!r.checked} onChange={(e) => setFieldValue(`rows.${idx}.checked`, e.target.checked)} />
                                                                            <span style={{ marginLeft: 8 }}>{r.dwbNo}</span>
                                                                        </td>
                                                                        <td>{r.origin}</td>
                                                                        <td>{r.destination}</td>
                                                                        <td>{r.consignor}</td>
                                                                        <td>{r.consignee}</td>
                                                                        <td>{r.totalPieces}</td>
                                                                        <td>{r.actualWeight}</td>
                                                                    </tr>
                                                                ))}
                                                            </>
                                                        )}
                                                    />
                                                </tbody>
                                                <tfoot>
                                                    <tr>
                                                        <td colSpan={6}>
                                                            <b>Total</b>
                                                        </td>
                                                        <td>
                                                            <b>{values.rows.reduce((s, r) => s + (r.checked ? Number(r.totalPieces || 0) : 0), 0)}</b>
                                                        </td>
                                                        <td>
                                                            <b>{values.rows.reduce((s, r) => s + (r.checked ? Number(r.actualWeight || 0) : 0), 0)}</b>
                                                        </td>
                                                    </tr>
                                                </tfoot>
                                            </table>
                                        )}
                                    </div>
                                </Grid>
                            </Grid>
                        </div>
                        {loading && <Loader />}
                    </Form>
                )}
            </Formik>
        </DashboardLayout>
    );
}