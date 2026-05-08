"use client";
import React, { useState, useEffect } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    Database, Info, RotateCcw, Save, Check
} from "lucide-react";
import { Paper, TextField, MenuItem } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from "sweetalert2";
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";
import { useAppSelector } from "@/store/hooks";

// --- Types ---
type LoanMasterDto = {
    loanId: number;
    LoanId?: number;
    unitId: number;
    UnitId?: number;
    unitName?: string;
    UnitName?: string;
    loanShortName: string;
    LoanShortName?: string;
    loanName: string;
    LoanName?: string;
    maxAmount: number;
    MaxAmount?: number;
    valid: string;
    Valid?: string;
    userName?: string;
    UserName?: string;
    audDate?: string;
    AudDate?: string;
    lastUserName?: string;
    LastUserName?: string;
    lastAudDate?: string;
    LastAudDate?: string;
    divCode: number;
    DivCode?: number;
};

type DropdownItem = {
    value: string;
    text: string;
};

const DIV_CODE = 1;
const API_URL = "http://localhost:5258/api/HRMS/LoanMaster";
const BUSINESS_API_URL = "http://localhost:5258/api/HRMS/BusinessMaster";

export default function LoanMasterPage() {
    const { user } = useAppSelector((state: any) => state.auth);
    const [loading, setLoading] = useState(false);

    // Data States
    const [gridData, setGridData] = useState<LoanMasterDto[]>([]);
    const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);

    // Form State
    const [formData, setFormData] = useState({
        loanId: 0,
        unitId: "",
        loanShortName: "",
        loanName: "",
        maxAmount: "",
        valid: "VL"
    });

    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const rowsPerPage = 10;

    // --- Fetch Data ---
    const fetchData = async () => {
        try {
            setLoading(true);
            const timestamp = new Date().getTime();

            // Fetch Business Units
            try {
                const buRes = await axios.get(`${BUSINESS_API_URL}?divCode=${DIV_CODE}&_=${timestamp}`);
                if (buRes.data && Array.isArray(buRes.data)) {
                    const units = buRes.data.map((b: any) => ({
                        value: (b.unitId ?? b.UnitId ?? "").toString(),
                        text: b.unitName ?? b.UnitName ?? ""
                    })).filter((u: any) => u.text);
                    setBusinessUnits(units);
                }
            } catch (e) {
                console.error("Failed to fetch Business Units", e);
            }

            // Fetch Grid Data
            const gridRes = await axios.get(`${API_URL}?divCode=${DIV_CODE}&_=${timestamp}`);
            if (gridRes.data && Array.isArray(gridRes.data)) {
                setGridData(gridRes.data);
            } else {
                setGridData([]);
            }

        } catch (error: any) {
            console.error("Error fetching data:", error);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, []);

    // --- Handlers ---
    const handleSave = async () => {
        if (!formData.unitId || !formData.loanName || !formData.maxAmount || !formData.valid) {
            Swal.fire("Warning", "Please fill all required fields (Business Unit, Name, Amount).", "warning");
            return;
        }

        try {
            const payload = {
                LoanId: formData.loanId,
                UnitId: Number(formData.unitId),
                LoanShortName: formData.loanShortName,
                LoanName: formData.loanName,
                MaxAmount: Number(formData.maxAmount),
                DivCode: DIV_CODE,
                Valid: formData.valid,
                UserName: user?.id || "SYSTEM"
            };

            const response = await axios.post(API_URL, payload);

            if (response.data.success) {
                Swal.fire("Success", response.data.message, "success");
                handleClear();
                fetchData();
            } else {
                Swal.fire("Error", response.data.message || "Operation failed", "error");
            }
        } catch (error: any) {
            console.error("Save Error:", error);
            const serverMsg = error.response?.data?.message || error.response?.data?.error || error.message;
            Swal.fire("Error", `Failed to save: ${serverMsg}`, "error");
        }
    };

    const handleEdit = (row: any) => {
        setFormData({
            loanId: row.loanId ?? row.LoanId ?? 0,
            unitId: (row.unitId ?? row.UnitId ?? "").toString(),
            loanShortName: row.loanShortName ?? row.LoanShortName ?? "",
            loanName: row.loanName ?? row.LoanName ?? "",
            maxAmount: (row.maxAmount ?? row.MaxAmount ?? 0).toString(),
            valid: row.valid ?? row.Valid ?? "VL"
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleClear = () => {
        setFormData({
            loanId: 0,
            unitId: "",
            loanShortName: "",
            loanName: "",
            maxAmount: "",
            valid: "VL"
        });
    };

    // Pagination Logic
    const filteredData = gridData.filter(item =>
        (item.loanName ?? item.LoanName ?? "").toLowerCase().includes(search.toLowerCase()) ||
        (item.loanShortName ?? item.LoanShortName ?? "").toLowerCase().includes(search.toLowerCase())
    );
    const totalPages = Math.ceil(filteredData.length / rowsPerPage);
    const paginatedData = filteredData.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    const handleExport = (type: "excel" | "copy") => {
        const exportData = filteredData.map(row => ({
            "Id": row.loanId ?? row.LoanId,
            "Short Name": row.loanShortName ?? row.LoanShortName,
            "Details Name": row.loanName ?? row.LoanName,
            "Maximum Amount": row.maxAmount ?? row.MaxAmount,
            "Valid": (row.valid ?? row.Valid) === "VL" ? "Valid" : "Invalid",
            "Generated By": row.userName ?? row.UserName,
            "Generated Date": row.audDate ?? row.AudDate,
            "Last Updated By": row.lastUserName ?? row.LastUserName,
            "Last Updated Date": row.lastAudDate ?? row.LastAudDate
        }));

        const worksheet = XLSX.utils.json_to_sheet(exportData);
        if (type === "excel") {
            const workbook = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(workbook, worksheet, "LoanMaster");
            XLSX.writeFile(workbook, "LoanMaster.xlsx");
        } else if (type === "copy") {
            const csv = XLSX.utils.sheet_to_csv(worksheet, { FS: "\t" });
            navigator.clipboard.writeText(csv);
            Swal.fire({ toast: true, position: 'top-end', icon: 'success', title: 'Copied', showConfirmButton: false, timer: 1500 });
        }
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Loan Master HRMS</div>
                        <div style={{ fontSize: '11px', opacity: 0.8 }}>Management Portal</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> User Manual
                    </button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        {formData.loanId === 0 ? "Create Loan Master" : "Edit Loan Master"}
                        <Info size={16} />
                    </div>

                    <div className="form-section-content">
                        <div className="form-row five-col">
                            <Field
                                label={<>Business Unit <span style={{ color: 'red' }}>*</span></>}
                                select
                                value={formData.unitId}
                                onChange={(e: any) => setFormData({ ...formData, unitId: e.target.value })}
                            >
                                <MenuItem value="">--Select--</MenuItem>
                                {businessUnits.map(b => <MenuItem key={b.value} value={b.value}>{b.text}</MenuItem>)}
                            </Field>

                            <Field
                                label="Loan Short Desc"
                                value={formData.loanShortName}
                                onChange={(e: any) => setFormData({ ...formData, loanShortName: e.target.value.toUpperCase() })}
                                placeholder="Enter Short Name"
                            />

                            <Field
                                label={<>Loan/Advance Name <span style={{ color: 'red' }}>*</span></>}
                                value={formData.loanName}
                                onChange={(e: any) => setFormData({ ...formData, loanName: e.target.value.toUpperCase() })}
                                placeholder="Enter Full Name"
                            />

                            <Field
                                label={<>Maximum Amount <span style={{ color: 'red' }}>*</span></>}
                                type="number"
                                value={formData.maxAmount}
                                onChange={(e: any) => setFormData({ ...formData, maxAmount: e.target.value })}
                                placeholder="0.00"
                            />

                            <Field
                                label={<>Valid <span style={{ color: 'red' }}>*</span></>}
                                select
                                value={formData.valid}
                                onChange={(e: any) => setFormData({ ...formData, valid: e.target.value })}
                            >
                                <MenuItem value="VL">Valid</MenuItem>
                                <MenuItem value="IV">Close</MenuItem>
                            </Field>
                        </div>
                    </div>

                    <div className="action-bar" style={{ justifyContent: 'center', gap: '10px' }}>
                        <button className="submit-btn" style={{ backgroundColor: '#dc3545' }} onClick={handleSave}>
                            {formData.loanId === 0 ? <Check size={16} /> : <Save size={16} />}
                            {formData.loanId === 0 ? "Submit" : "Update"}
                        </button>
                        <button className="clear-btn" style={{ backgroundColor: '#0d6efd', color: 'white' }} onClick={handleClear}>
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Paper>

                <section className="record-section">
                    <div className="record-header">
                        <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                            <Database size={18} style={{ color: '#dc3545' }} />
                            <h2>Existing Details</h2>
                        </div>
                        <div style={{ display: 'flex', gap: '10px' }}>
                            <button className="visibility-btn" onClick={() => handleExport("copy")}>Copy</button>
                            <button className="visibility-btn" onClick={() => handleExport("excel")}>Excel</button>
                            <div style={{ display: 'flex', alignItems: 'center', backgroundColor: 'white', border: '1px solid #e2e8f0', borderRadius: '6px', padding: '2px 10px' }}>
                                <Search size={14} style={{ color: '#94a3b8', marginRight: '8px' }} />
                                <input
                                    type="text"
                                    placeholder="Search..."
                                    value={search}
                                    onChange={(e) => { setSearch(e.target.value); setPage(1); }}
                                    style={{ border: 'none', outline: 'none', fontSize: '13px' }}
                                />
                            </div>
                        </div>
                    </div>

                    <div className="table-container">
                        <table className="custom-table">
                            <thead>
                                <tr>
                                    
                                    <th>Business Unit</th>
                                       <th>Id</th>
                                    <th>Short Name</th>
                                    <th>Details Name</th>
                                    <th>Max Amount</th>
                                    <th>Valid</th>
                                    <th>Generated By</th>
                                    <th>Generated Date</th>
                                    <th>Last Updated By</th>
                                    <th>Last Updated Date</th>
                                    <th style={{ textAlign: 'center' }}>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {loading ? (
                                    <tr><td colSpan={11} style={{ textAlign: 'center', padding: '20px' }}>Loading...</td></tr>
                                ) : paginatedData.length === 0 ? (
                                    <tr><td colSpan={11} style={{ textAlign: 'center', padding: '20px' }}>No records found</td></tr>
                                ) : (
                                    paginatedData.map((row) => {
                                        const id = row.loanId ?? row.LoanId;
                                        const valid = row.valid ?? row.Valid;
                                        return (
                                            <tr key={id}>
                                                <td>{row.unitId ?? row.UnitId}</td>
                                                 <td style={{ fontWeight: 700, color: '#0d6efd' }}>{id}</td>
                                                
                                                <td>{row.loanShortName ?? row.LoanShortName}</td>
                                                <td style={{ fontWeight: 600 }}>{row.loanName ?? row.LoanName}</td>
                                                <td>{row.maxAmount ?? row.MaxAmount}</td>
                                                <td>
                                                    <span className={`status-badge ${valid === 'VL' ? 'active' : 'inactive'}`}>
                                                        {valid === 'VL' ? 'Valid' : 'Invalid'}
                                                    </span>
                                                </td>
                                                <td>{row.userName ?? row.UserName}</td>
                                                <td style={{ fontStyle: 'italic', color: '#666' }}>{row.audDate ?? row.AudDate}</td>
                                                <td>{row.lastUserName ?? row.LastUserName}</td>
                                                <td style={{ fontStyle: 'italic', color: '#666' }}>{row.lastAudDate ?? row.LastAudDate}</td>
                                                <td style={{ textAlign: 'center' }}>
                                                    <button
                                                        onClick={() => handleEdit(row)}
                                                        style={{ color: '#dc3545', border: '1px solid #e2e8f0', padding: '4px', borderRadius: '4px', backgroundColor: 'white', cursor: 'pointer' }}
                                                    >
                                                        <Edit3 size={14} />
                                                    </button>
                                                </td>
                                            </tr>
                                        );
                                    })
                                )}
                            </tbody>
                        </table>
                    </div>

                    <div className="pagination-box">
                        <div style={{ fontSize: '12px', color: '#64748b' }}>
                            Showing {Math.min((page - 1) * rowsPerPage + 1, filteredData.length)} to {Math.min(page * rowsPerPage, filteredData.length)} of {filteredData.length} entries
                        </div>
                        <div style={{ display: 'flex', gap: '5px' }}>
                            <button disabled={page === 1} onClick={() => setPage(p => p - 1)} className="nav-btn"><ChevronLeft size={16} /></button>
                            <button disabled={page === totalPages || totalPages === 0} onClick={() => setPage(p => p + 1)} className="nav-btn"><ChevronRight size={16} /></button>
                        </div>
                    </div>
                </section>
            </div>
        </DashboardLayout>
    );
}

function Field({ label, select = false, type = "text", value, onChange, children, placeholder = "", disabled = false }: any) {
    return (
        <div className="field-box">
            <label>{label}</label>
            <TextField
                size="small"
                fullWidth
                select={select}
                type={type}
                value={value || ""}
                onChange={onChange}
                placeholder={placeholder}
                disabled={disabled}
                slotProps={{ inputLabel: { shrink: true } }}
            >
                {select ? children : null}
            </TextField>
        </div>
    );
}
