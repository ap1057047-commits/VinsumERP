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
interface RoleFunctionDto {
    unitId: number;
    roleId: number;
    deptId: number;
    functionId: number;
    roleName: string; // The "Function Name" in grid
    valid: string;
    deptName: string;
    functionName: string; // Job Function Name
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
const API_URL = "http://localhost:5258/api/HRMS/RoleFunctionMaster";

export default function RoleFunctionMasterPage() {
    const { user } = useAppSelector((state: any) => state.auth);
    const [loading, setLoading] = useState(false);

    // Data States
    const [data, setData] = useState<RoleFunctionDto[]>([]);
    const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
    const [departments, setDepartments] = useState<DropdownItem[]>([]);
    const [jobFunctions, setJobFunctions] = useState<DropdownItem[]>([]);

    // Form State
    const [formData, setFormData] = useState({
        roleId: 0,
        unitId: "",
        deptId: "",
        functionId: "",
        roleName: "",
        valid: "Active"
    });

    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const rowsPerPage = 10;

    // --- Fetch Initial Data ---
    const fetchInitialData = async () => {
        try {
            setLoading(true);
            const timestamp = new Date().getTime();

            // 1. Fetch Dropdowns from dedicated endpoint
            try {
                const ddRes = await axios.get(`${API_URL}/dropdowns?divCode=${DIV_CODE}&_=${timestamp}`);
                if (ddRes.data) {
                    if (ddRes.data.businessUnits) setBusinessUnits(ddRes.data.businessUnits);
                    if (ddRes.data.departments) setDepartments(ddRes.data.departments);
                }
            } catch (e) {
                console.error("Failed to fetch Dropdowns", e);
            }

            // 3. Fetch Grid Data
            await fetchGridData();

        } catch (error: any) {
            console.error("Error fetching data:", error);
            Swal.fire("Error", "Failed to load data.", "error");
        } finally {
            setLoading(false);
        }
    };

    const fetchGridData = async () => {
        try {
            const timestamp = new Date().getTime();
            const res = await axios.get(`${API_URL}?divCode=${DIV_CODE}&_=${timestamp}`);
            if (res.data && Array.isArray(res.data)) {
                setData(res.data);
            } else {
                setData([]);
            }
        } catch (e) {
            console.error("Error fetching grid", e);
        }
    }

    // --- Effect: Fetch Job Functions on Department Change ---
    useEffect(() => {
        const fetchJobFunctions = async () => {
            if (!formData.deptId) {
                setJobFunctions([]);
                return;
            }
            try {
                // Using JobFunctionMaster API to filter by DeptId
                const res = await axios.get(`http://localhost:5258/api/HRMS/JobFunctionMaster?divCode=${DIV_CODE}&deptId=${formData.deptId}`);
                if (res.data && Array.isArray(res.data)) {
                    const activeFuncs = res.data
                        .filter((f: any) => f.valid === 'VL' || f.valid === 'Valid')
                        .map((f: any) => ({
                            value: f.functionId.toString(),
                            text: f.functionName
                        }));
                    setJobFunctions(activeFuncs);
                }
            } catch (error) {
                console.error("Error fetching job functions:", error);
            }
        };
        fetchJobFunctions();
    }, [formData.deptId]);

    useEffect(() => {
        fetchInitialData();
    }, []);

    // --- Handlers ---
    const handleSave = async () => {
        if (!formData.unitId || !formData.deptId || !formData.functionId || !formData.roleName) {
            Swal.fire("Warning", "Please fill all required fields.", "warning");
            return;
        }

        try {
            const payload = {
                roleId: formData.roleId, // 0 for new
                divCode: DIV_CODE,
                unitId: parseInt(formData.unitId),
                deptId: parseInt(formData.deptId),
                functionId: parseInt(formData.functionId),
                roleName: formData.roleName,
                valid: formData.valid === "Active" ? "VL" : "IV",
                userName: user?.id || "SYSTEM"
            };

            const response = await axios.post(API_URL, payload);

            if (response.data.success) {
                Swal.fire("Success", response.data.message, "success");
                handleClear();
                fetchGridData();
            } else {
                Swal.fire("Error", response.data.message || "Operation failed", "error");
            }
        } catch (error: any) {
            console.error("Save Error:", error);
            const serverMsg = error.response?.data?.message || error.message;
            Swal.fire("Error", `Failed to save: ${serverMsg}`, "error");
        }
    };

    const handleEdit = (row: RoleFunctionDto) => {
        setFormData({
            roleId: row.roleId,
            unitId: row.unitId.toString(),
            deptId: row.deptId.toString(),
            functionId: row.functionId.toString(),
            roleName: row.roleName,
            valid: row.valid === "VL" ? "Active" : "Inactive"
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleClear = () => {
        setFormData({
            roleId: 0,
            unitId: "",
            deptId: "",
            functionId: "",
            roleName: "",
            valid: "Active"
        });
    };

    // Table Logic
    const filteredData = data.filter(item =>
        (item.roleName || "").toLowerCase().includes(search.toLowerCase())
    );
    const totalPages = Math.ceil(filteredData.length / rowsPerPage);
    const paginatedData = filteredData.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    const handleExport = (type: "excel" | "copy") => {
        const exportData = filteredData.map(row => ({
            "Business Unit": row.unitId,
            "Function Id": row.roleId,
            "Department Id": row.deptId,
            "Department Name": row.deptName,
            "Function Name": row.roleName,
            "Valid": row.valid === "VL" ? "Valid" : "Close",
            "Generated By": row.userName,
            "Generated Date": row.audDate,
            "Last Updated By": row.lastUserName,
            "Last Updated Date": row.lastAudDate
        }));
        const worksheet = XLSX.utils.json_to_sheet(exportData);
        if (type === "excel") XLSX.writeFile(XLSX.utils.book_new(), "RoleFunctions.xlsx");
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
                        <div className="header-title">Role Function Master</div>
                        <div style={{ fontSize: '11px', opacity: 0.8 }}>Management Portal</div>
                    </div>
                    <button className="manual-btn"><Download size={14} style={{ marginRight: '5px' }} /> User Manual</button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        {formData.roleId === 0 ? "Create Role Function" : "Edit Role Function"}
                        <Info size={18} />
                    </div>

                    <div className="form-row five-col">
                        <Field label="Business Unit" select value={formData.unitId} onChange={(e: any) => setFormData({ ...formData, unitId: e.target.value })}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {businessUnits.map((bu: any) => (
                                <MenuItem key={bu.value} value={bu.value}>
                                    {bu.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Department Code" select value={formData.deptId} onChange={(e: any) => { setFormData({ ...formData, deptId: e.target.value, functionId: "" }); }}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {departments.map((d: any) => (
                                <MenuItem key={d.value} value={d.value}>
                                    {d.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Job Function" select value={formData.functionId} onChange={(e: any) => setFormData({ ...formData, functionId: e.target.value })} disabled={!formData.deptId}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {jobFunctions.map((f: any) => (
                                <MenuItem key={f.value} value={f.value}>
                                    {f.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Role Function Name" value={formData.roleName} onChange={(e: any) => setFormData({ ...formData, roleName: e.target.value.toUpperCase() })} placeholder="Enter Name" />

                        <Field label="Valid" select value={formData.valid} onChange={(e: any) => setFormData({ ...formData, valid: e.target.value })}>
                            <MenuItem value="Active">Valid</MenuItem>
                            <MenuItem value="Inactive">Close</MenuItem>
                        </Field>
                    </div>

                    <div className="action-bar" style={{ marginTop: '20px' }}>
                        <button className="submit-btn" onClick={handleSave}>
                            <Save size={16} /> {formData.roleId === 0 ? "Submit" : "Update"}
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
                            <h2>Existing Roles</h2>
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
                                    <th>Function Id</th>
                                    <th>Department Id</th>
                                    <th>Department Name</th>
                                    <th>Function Name</th>
                                    <th>Valid</th>
                                    <th>Generated By</th>
                                    <th>Generated Date</th>
                                    <th>Last Updated By</th>
                                    <th>Last Updated Date</th>
                                    <th className="text-center">Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {loading ? <tr><td colSpan={11} className="text-center">Loading...</td></tr> :
                                    paginatedData.length === 0 ? <tr><td colSpan={11} className="text-center">No Records Found</td></tr> :
                                        paginatedData.map((row) => (
                                            <tr key={row.roleId}>
                                                <td>{row.unitId}</td>
                                                <td className="text-primary font-bold">{row.roleId}</td>
                                                <td>{row.deptId}</td>
                                                <td>{row.deptName}</td>
                                                <td className="font-semibold text-primary">{row.roleName}</td>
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
