"use client";
import React, { useState, useEffect } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    Database, Info, RotateCcw, Check, FileSpreadsheet, Copy, FileText
} from "lucide-react";
import { Paper, TextField, MenuItem } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from 'sweetalert2';
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";
import { useAppSelector } from "@/store/hooks";

const API_URL = "http://localhost:5258/api/HRMS/AbsenceMaster";
const BUSINESS_API_URL = "http://localhost:5258/api/HRMS/BusinessMaster";
const DIV_CODE = 1;

function Field({ label, select = false, type = "text", value, onChange, children, placeholder = "", disabled = false }: any) {
    return (
        <div className="field-box">
            <label>{label}</label>
            <TextField
                select={select}
                fullWidth
                size="small"
                type={type}
                value={value}
                onChange={onChange}
                placeholder={placeholder}
                disabled={disabled}
                slotProps={{
                    input: { style: { fontSize: '13px', fontWeight: 500 } },
                    inputLabel: { shrink: true }
                }}
            >
                {children}
            </TextField>
        </div>
    );
}

export default function AbsenceMasterPage() {
    const { user } = useAppSelector((state: any) => state.auth);
    const [formData, setFormData] = useState({
        leaveId: 0,
        unitId: "",
        leaveCode: "",
        leaveName: "",
        leaveMode: "",
        leaveCalc: "",
        leaveDays: "",
        valid: "VL"
    });

    const [gridData, setGridData] = useState<any[]>([]);
    const [businessUnits, setBusinessUnits] = useState<any[]>([]);
    const [loading, setLoading] = useState(false);
    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const rowsPerPage = 10;

    useEffect(() => {
        fetchInitialData();
    }, []);

    const fetchInitialData = async () => {
        setLoading(true);
        try {
            const timestamp = new Date().getTime();
            const [buRes, gridRes] = await Promise.all([
                axios.get(`${BUSINESS_API_URL}?divCode=${DIV_CODE}&_=${timestamp}`),
                axios.get(`${API_URL}?divCode=${DIV_CODE}&_=${timestamp}`)
            ]);

            const units = buRes.data.map((b: any) => ({
                value: (b.unitId ?? b.UnitId ?? "").toString(),
                text: b.unitName ?? b.UnitName ?? ""
            })).filter((u: any) => u.text && !u.text.toUpperCase().match(/^(TEST|BUSINES)/));

            setBusinessUnits(units);
            setGridData(Array.isArray(gridRes.data) ? gridRes.data : []);
        } catch (error) {
            console.error("Scale load error:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleInputChange = (field: string) => (e: any) => {
        const val = e.target.value;
        setFormData(prev => ({
            ...prev,
            [field]: (field === 'leaveCode' || field === 'leaveName') ? val.toUpperCase() : val
        }));
    };

    const handleClear = () => {
        setFormData({
            leaveId: 0,
            unitId: "",
            leaveCode: "",
            leaveName: "",
            leaveMode: "",
            leaveCalc: "",
            leaveDays: "",
            valid: "VL"
        });
    };

    const handleEdit = (row: any) => {
        setFormData({
            leaveId: row.leaveId ?? row.LeaveId ?? 0,
            unitId: (row.unitId ?? row.UnitId ?? "").toString(),
            leaveCode: row.leaveCode ?? row.LeaveCode ?? "",
            leaveName: row.leaveName ?? row.LeaveName ?? "",
            leaveMode: row.leaveMode ?? row.LeaveMode ?? "",
            leaveCalc: row.leaveCalc ?? row.LeaveCalc ?? "",
            leaveDays: (row.leaveDays ?? row.LeaveDays ?? 0).toString(),
            valid: row.valid ?? row.Valid ?? "VL"
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleSave = async () => {
        if (!formData.unitId || !formData.leaveName) {
            Swal.fire("Warning", "Unit and Name are required!", "warning");
            return;
        }

        const payload = {
            LeaveId: formData.leaveId,
            UnitId: parseInt(formData.unitId),
            DivCode: DIV_CODE,
            LeaveCode: formData.leaveCode,
            LeaveName: formData.leaveName,
            LeaveMode: formData.leaveMode,
            LeaveCalc: formData.leaveCalc,
            LeaveDays: parseFloat(formData.leaveDays) || 0,
            Valid: formData.valid,
            UserName: user?.id || "SYSTEM"
        };

        try {
            const res = await axios.post(API_URL, payload);
            if (res.data.success || res.data.Success) {
                Swal.fire("Success", res.data.message || res.data.Message, "success");
                handleClear();
                fetchInitialData();
            } else {
                Swal.fire("Error", res.data.message || res.data.Message || "Operation Failed", "error");
            }
        } catch (error: any) {
            Swal.fire("Error", error.response?.data?.Message || error.message, "error");
        }
    };

    const handleExport = (type: string) => {
        const exportData = gridData.map(row => ({
            "Unit": row.unitName || row.UnitName || row.unitId || row.UnitId,
            "Id": row.leaveId || row.LeaveId,
            "Code": row.leaveCode || row.LeaveCode,
            "Name": row.leaveName || row.LeaveName,
            "Mode": (row.leaveMode || row.LeaveMode) === 'A' ? 'All' : ((row.leaveMode || row.LeaveMode) === 'M' ? 'Male' : 'Female'),
            "Calculation": (row.leaveCalc || row.LeaveCalc) === 'Y' ? 'Yearly' : 'Monthly',
            "Days": row.leaveDays || row.LeaveDays,
            "Status": (row.valid || row.Valid) === 'VL' ? 'Active' : 'Inactive'
        }));

        if (type === 'copy') {
            const txt = exportData.map(r => Object.values(r).join("\t")).join("\n");
            navigator.clipboard.writeText(txt);
            Swal.fire({ toast: true, position: 'top-end', icon: 'success', title: 'Copied!', showConfirmButton: false, timer: 1000 });
            return;
        }

        const ws = XLSX.utils.json_to_sheet(exportData);
        const wb = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, "AbsenceMaster");
        XLSX.writeFile(wb, "AbsenceMaster.xlsx");
    };

    const filtered = gridData.filter(r =>
        (r.leaveName || r.LeaveName || "").toUpperCase().includes(search.toUpperCase()) ||
        (r.leaveCode || r.LeaveCode || "").toUpperCase().includes(search.toUpperCase())
    );

    const totalPages = Math.ceil(filtered.length / rowsPerPage);
    const paginated = filtered.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Absence Master</div>
                    </div>
                    <button className="manual-btn"><Download size={14} /> User Manual</button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        Primary Configuration
                        <Info size={16} />
                    </div>

                    <div className="form-row five-col">
                        <Field label="Business Unit" select value={formData.unitId} onChange={handleInputChange('unitId')}>
                            {businessUnits.map(u => <MenuItem key={u.value} value={u.value}>{u.text}</MenuItem>)}
                        </Field>
                        <Field label="Leave Code" value={formData.leaveCode} onChange={handleInputChange('leaveCode')} placeholder="e.g. CL" />
                        <Field label="Leave Name" value={formData.leaveName} onChange={handleInputChange('leaveName')} placeholder="e.g. CASUAL LEAVE" />
                        <Field label="Leave For" select value={formData.leaveMode} onChange={handleInputChange('leaveMode')}>
                            <MenuItem value="A">All</MenuItem>
                            <MenuItem value="M">Male</MenuItem>
                            <MenuItem value="F">Female</MenuItem>
                        </Field>
                        <Field label="Calculation" select value={formData.leaveCalc} onChange={handleInputChange('leaveCalc')}>
                            <MenuItem value="Y">Yearly</MenuItem>
                            <MenuItem value="M">Monthly</MenuItem>
                        </Field>
                    </div>

                    <div className="form-row three-col">
                        <Field label="Days" type="number" value={formData.leaveDays} onChange={handleInputChange('leaveDays')} />
                        <Field label="Status" select value={formData.valid} onChange={handleInputChange('valid')}>
                            <MenuItem value="VL">Valid</MenuItem>
                            <MenuItem value="IV">Close</MenuItem>
                        </Field>
                        <div />
                    </div>

                    <div className="action-bar">
                        <button className="btn-clear" onClick={handleClear}><RotateCcw size={16} /> Clear</button>
                        <button className="btn-submit" onClick={handleSave}><Check size={16} /> {formData.leaveId === 0 ? "Submit" : "Update"}</button>
                    </div>
                </Paper>

                <div className="record-section">
                    <div className="table-header-row" style={{ padding: '15px 24px', fontWeight: 700, fontSize: '15px', color: '#1e293b' }}>
                        Existing Details
                    </div>
                    <div className="table-controls">
                        <div className="export-btns">
                            <button className="btn-export" onClick={() => handleExport('copy')}><Copy size={13} /> Copy</button>
                            <button className="btn-export" onClick={() => handleExport('excel')}><FileSpreadsheet size={13} /> Excel</button>
                        </div>
                        <div className="search-box">
                            <Search className="search-icon" size={16} />
                            <input type="text" placeholder="Search by name or code..." value={search} onChange={(e) => { setSearch(e.target.value); setPage(1); }} />
                        </div>
                    </div>

                    <div className="custom-table-container">
                        <table className="custom-table">
                            <thead>
                                <tr>
                                    
                                    <th>Business Unit</th>
                                    <th>Id</th>
                                    <th>Leave Code</th>
                                    <th>Leave Name</th>
                                    <th>Leave Mode</th>
                                    <th>Calculation</th>
                                    <th>Days</th>
                                    <th>Status</th>
                                    <th>Generated By</th>
                                    <th>Generated Date</th>
                                    <th>Last Updated By</th>
                                    <th>Last Updated Date</th>
                                    <th style={{ textAlign: 'center' }}>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {loading ? <tr><td colSpan={13} style={{ textAlign: 'center', padding: '20px' }}>Loading...</td></tr> :
                                    paginated.length === 0 ? <tr><td colSpan={13} style={{ textAlign: 'center', padding: '20px' }}>No records found</td></tr> :
                                        paginated.map((row) => (
                                            <tr key={row.leaveId || row.LeaveId}>
                                                <td>{row.unitId || row.UnitId}</td>
                                                <td style={{ fontWeight: 700, color: '#dc3545' }}>{row.leaveId || row.LeaveId}</td>
                                                
                                                <td>{row.leaveCode || row.LeaveCode}</td>
                                                <td style={{ fontWeight: 500 }}>{row.leaveName || row.LeaveName}</td>
                                                <td>{(row.leaveMode || row.LeaveMode) === 'A' ? 'All' : ((row.leaveMode || row.LeaveMode) === 'M' ? 'Male' : 'Female')}</td>
                                                <td>{(row.leaveCalc || row.LeaveCalc) === 'Y' ? 'Yearly' : 'Monthly'}</td>
                                                <td>{row.leaveDays || row.LeaveDays}</td>
                                                <td>
                                                    <span className={`status-badge ${(row.valid || row.Valid) === 'VL' ? 'active' : 'inactive'}`}>
                                                        {(row.valid || row.Valid) === 'VL' ? 'Active' : 'Inactive'}
                                                    </span>
                                                </td>
                                                <td>{row.userName ?? row.UserName}</td>
                                                <td style={{ fontStyle: 'italic', color: '#666' }}>{row.audDate ?? row.AudDate}</td>
                                                <td>{row.lastUserName ?? row.LastUserName}</td>
                                                <td style={{ fontStyle: 'italic', color: '#666' }}>{row.lastAudDate ?? row.LastAudDate}</td>
                                                <td style={{ textAlign: 'center' }}>
                                                    <button className="edit-btn" onClick={() => handleEdit(row)}><Edit3 size={16} /></button>
                                                </td>
                                            </tr>
                                        ))
                                }
                            </tbody>
                        </table>
                    </div>

                    <div className="table-footer">
                        <div>Showing {paginated.length > 0 ? (page - 1) * rowsPerPage + 1 : 0} to {Math.min(page * rowsPerPage, filtered.length)} of {filtered.length} entries</div>
                        <div className="pagination-controls">
                            <button className="page-btn" onClick={() => setPage(p => Math.max(1, p - 1))} disabled={page === 1}><ChevronLeft size={16} /></button>
                            <span style={{ fontWeight: 600 }}>Page {page} of {totalPages || 1}</span>
                            <button className="page-btn" onClick={() => setPage(p => Math.min(totalPages || 1, p + 1))} disabled={page === totalPages || totalPages === 0}><ChevronRight size={16} /></button>
                        </div>
                    </div>
                </div>
            </div>
        </DashboardLayout>
    );
}
