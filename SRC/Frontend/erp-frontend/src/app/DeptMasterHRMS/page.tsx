"use client";
import React, { useState, useEffect } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    Database, Info, RotateCcw, Check, Save, Copy, FileSpreadsheet, Trash2
} from "lucide-react";
import { Paper, TextField, MenuItem } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from 'sweetalert2';
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";
import { useAppSelector } from "@/store/hooks";

// --- Types ---
interface DepartmentDto {
    deptId: number;
    deptName: string;
    deptCode: string;
    divCode: number;
    valid: string;
    businessUnit: number | null;
    unitName: string;
    supervisorId: string;
    supervisorName: string;
    userName: string;
    audDate: string;
    lastUserName: string;
    lastAudDate: string;
}

interface DropdownItem {
    value: string;
    text: string;
}

const DIV_CODE = 1;
const API_URL = "http://localhost:5258/api/HRMS/DepartmentMaster";

export default function DepartmentMasterPage() {
    const [loading, setLoading] = useState(false);
    const { user } = useAppSelector((state) => state.auth);

    // Data States
    const [data, setData] = useState<DepartmentDto[]>([]);
    const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
    const [supervisors, setSupervisors] = useState<DropdownItem[]>([]);

    // Form State
    const [formData, setFormData] = useState({
        deptId: 0,
        deptName: "",
        deptCode: "",
        businessUnit: "",
        supervisorId: "",
        valid: "Active",
        companyCode: "1"
    });

    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const rowsPerPage = 10;

    // --- Fetch Initial Data ---
    const fetchInitialData = async () => {
        try {
            setLoading(true);
            const timestamp = new Date().getTime();

            // Fetch Dropdowns
            try {
                const ddRes = await axios.get(`${API_URL}/dropdowns?divCode=${DIV_CODE}&_=${timestamp}`);
                if (ddRes.data) {
                    setBusinessUnits(ddRes.data.businessUnits || []);
                    setSupervisors(ddRes.data.supervisors || []);
                }
            } catch (e) {
                console.error("Failed to fetch dropdowns", e);
            }

            // Fetch Grid Data
            const res = await axios.get(`${API_URL}?divCode=${DIV_CODE}&_=${timestamp}`);
            if (res.data && Array.isArray(res.data)) {
                setData(res.data);
            } else {
                setData([]);
            }
        } catch (error: any) {
            console.error("Error fetching data:", error);
            Swal.fire("Error", "Failed to load data.", "error");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchInitialData();
    }, []);

    // --- Handlers ---
    const handleSave = async () => {
        if (!formData.deptName) {
            Swal.fire("Warning", "Please enter Department Name.", "warning");
            return;
        }

        try {
            const payload = {
                deptId: formData.deptId, // Always send the ID (0 for new)
                deptName: formData.deptName,
                deptCode: formData.deptCode,
                businessUnit: formData.businessUnit ? parseInt(formData.businessUnit) : null,
                supervisorId: formData.supervisorId || null,
                divCode: DIV_CODE,
                valid: formData.valid === "Active" ? "VL" : "IV",
                userName: user?.id
            };

            const response = await axios.post(API_URL, payload);

            if (response.data.success) {
                Swal.fire("Success", response.data.message, "success");
                handleClear();
                fetchInitialData();
            } else {
                Swal.fire("Error", response.data.message || "Operation failed", "error");
            }
        } catch (error: any) {
            console.error("Save Error:", error);
            const serverMsg = error.response?.data?.message || error.message;
            Swal.fire("Error", `Failed to save: ${serverMsg}`, "error");
        }
    };

    const handleEdit = (row: DepartmentDto) => {
        setFormData({
            deptId: row.deptId,
            deptName: row.deptName,
            deptCode: row.deptCode,
            businessUnit: row.businessUnit ? row.businessUnit.toString() : "",
            supervisorId: row.supervisorId || "",
            valid: row.valid === "VL" ? "Active" : "Inactive",
            companyCode: "1"
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleClear = () => {
        setFormData({
            deptId: 0,
            deptName: "",
            deptCode: "",
            businessUnit: "",
            supervisorId: "",
            valid: "Active",
            companyCode: "1"
        });
    };

    // Table Logic
    const filteredData = data.filter(item =>
        (item.deptName || "").toLowerCase().includes(search.toLowerCase()) ||
        (item.deptCode || "").toLowerCase().includes(search.toLowerCase())
    );
    const totalPages = Math.ceil(filteredData.length / rowsPerPage);
    const paginatedData = filteredData.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    const handleExport = (type: "excel" | "copy") => {
        const exportData = filteredData.map(row => ({
            "Business Unit": row.unitName,
            "Department Id": row.deptId,
            "Department Code": row.deptCode,
            "Department Name": row.deptName,
            "Supervisor": row.supervisorName,
            "Valid": row.valid === "VL" ? "Valid" : "Close",
            "Generated By": row.userName,
            "Generated Date": row.audDate,
            "Last Updated By": row.lastUserName,
            "Last Updated Date": row.lastAudDate
        }));
        const worksheet = XLSX.utils.json_to_sheet(exportData);
        if (type === "excel") XLSX.writeFile(XLSX.utils.book_new(), "Departments.xlsx");
        else if (type === "copy") {
            navigator.clipboard.writeText(XLSX.utils.sheet_to_csv(worksheet, { FS: "\t" }));
            Swal.fire({ toast: true, position: 'top-end', icon: 'success', title: 'Copied', showConfirmButton: false, timer: 1500 });
        }
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Department Master</div>
                        <div style={{ fontSize: '11px', opacity: 0.8 }}>Management Portal</div>
                    </div>
                    <button className="manual-btn"><Download size={14} style={{ marginRight: '5px' }} /> User Manual</button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        {formData.deptId === 0 ? "Create Department" : "Edit Department"}
                        <Info size={18} />
                    </div>

                    <div className="form-row five-col">
                        <Field label="Business Unit" select value={formData.businessUnit} onChange={(e: any) => setFormData({ ...formData, businessUnit: e.target.value })}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {businessUnits.map((bu: any) => (
                                <MenuItem key={bu.value} value={bu.value}>
                                    {bu.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Department Code" value={formData.deptCode} onChange={(e: any) => setFormData({ ...formData, deptCode: e.target.value.toUpperCase() })} placeholder="Auto / Enter Code" disabled={formData.deptId > 0} />

                        <Field label="Department Name" value={formData.deptName} onChange={(e: any) => setFormData({ ...formData, deptName: e.target.value })} placeholder="Enter Name" />

                        <Field label="Supervisor" select value={formData.supervisorId} onChange={(e: any) => setFormData({ ...formData, supervisorId: e.target.value })}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {supervisors.map((s: any) => (
                                <MenuItem key={s.value} value={s.value}>
                                    {s.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Valid" select value={formData.valid} onChange={(e: any) => setFormData({ ...formData, valid: e.target.value })}>
                            <MenuItem value="Active">Valid</MenuItem>
                            <MenuItem value="Inactive">Close</MenuItem>
                        </Field>
                    </div>

                    <div className="action-bar" style={{ marginTop: '20px' }}>
                        <button className="submit-btn" onClick={handleSave}>
                            <Save size={16} /> {formData.deptId === 0 ? "Submit" : "Update"}
                        </button>
                        <button className="clear-btn" onClick={handleClear}>
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Paper>

                <section className="record-section">
                    <div className="record-header">
                        <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                            <Database size={18} style={{ color: '#dc3545' }} />
                            <h2>Existing Departments</h2>
                        </div>
                        <div style={{ display: 'flex', gap: '10px' }}>
                            <button className="visibility-btn" onClick={() => handleExport('copy')}><Copy size={12} style={{ marginRight: '5px' }} /> Copy</button>
                            <button className="visibility-btn" onClick={() => handleExport('excel')}><FileSpreadsheet size={12} style={{ marginRight: '5px' }} /> Excel</button>
                            <div style={{ display: 'flex', alignItems: 'center', backgroundColor: 'white', border: '1px solid #e2e8f0', borderRadius: '6px', padding: '4px 10px', width: '200px' }}>
                                <Search size={14} style={{ color: '#94a3b8', marginRight: '8px' }} />
                                <input type="text" placeholder="Search..." value={search} onChange={(e) => { setSearch(e.target.value); setPage(1); }} style={{ border: 'none', outline: 'none', fontSize: '12px', width: '100%' }} />
                            </div>
                        </div>
                    </div>

                    <div className="table-container">
                        <table className="custom-table">
                            <thead>
                                <tr>
                                    <th>Business Unit</th>
                                    <th>Dept Id</th>
                                    <th>Dept Code</th>
                                    <th>Dept Name</th>
                                    <th>Supervisor</th>
                                    <th>Valid</th>
                                    <th>Generated By</th>
                                    <th>Generated Date</th>
                                    <th>Last Updated By</th>
                                    <th>Last Updated Date</th>
                                    <th className="text-center">Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {loading ? <tr><td colSpan={9} className="text-center">Loading...</td></tr> :
                                    paginatedData.length === 0 ? <tr><td colSpan={9} className="text-center">No Records Found</td></tr> :
                                        paginatedData.map((row) => (
                                            <tr key={row.deptId}>
                                                <td>{row.unitName}</td>
                                                <td className="text-primary font-bold">{row.deptId}</td>
                                                <td>{row.deptCode}</td>
                                                <td className="font-semibold text-primary">{row.deptName}</td>
                                                <td>{row.supervisorName}</td>
                                                <td><span className={`status-badge ${row.valid === 'VL' ? 'active' : 'inactive'}`}>{row.valid === 'VL' ? 'Valid' : 'Close'}</span></td>
                                                <td>{row.userName}</td>
                                                <td className="cell-sub">{row.audDate}</td>
                                                <td>{row.lastUserName}</td>
                                                <td className="cell-sub">{row.lastAudDate}</td>
                                                <td className="text-center">
                                                    <button onClick={() => handleEdit(row)} style={{ color: '#dc3545', border: '1px solid #e2e8f0', padding: '5px', borderRadius: '6px', backgroundColor: 'white', cursor: 'pointer' }}>
                                                        <Edit3 size={14} />
                                                    </button>
                                                </td>
                                            </tr>
                                        ))}
                            </tbody>
                        </table>
                    </div>
                    <div className="pagination-box">
                        <div style={{ fontSize: '12px', color: '#64748b', fontWeight: 'bold' }}>Showing {Math.min((page - 1) * rowsPerPage + 1, filteredData.length)}-{Math.min(page * rowsPerPage, filteredData.length)} of {filteredData.length}</div>
                        <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                            <button disabled={page === 1} onClick={() => setPage(page - 1)} className="nav-btn"><ChevronLeft size={16} /></button>
                            <div style={{ backgroundColor: 'white', padding: '5px 12px', borderRadius: '6px', border: '1px solid #e2e8f0', fontSize: '12px', fontWeight: 'bold' }}>{page} / {totalPages || 1}</div>
                            <button disabled={page === totalPages || totalPages === 0} onClick={() => setPage(page + 1)} className="nav-btn"><ChevronRight size={16} /></button>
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
            <TextField size="small" fullWidth select={select} type={type} value={value} onChange={onChange} placeholder={placeholder} disabled={disabled}>
                {select ? children : null}
            </TextField>
        </div>
    );
}
