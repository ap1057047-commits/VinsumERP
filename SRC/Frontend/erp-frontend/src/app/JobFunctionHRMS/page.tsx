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
interface JobFunctionDto {
    divCode: number;
    unitId: number;
    functionId: number;
    deptId: number;
    deptName: string;
    functionName: string;
    valid: string;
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
const API_URL = "http://localhost:5258/api/HRMS/JobFunctionMaster";
const BUSINESS_UNIT_API = "http://localhost:5258/api/HRMS/DepartmentMaster/dropdowns"; // Re-using existing dropdowns
// Actually, DepartmentMaster/dropdowns returns BusinessUnits and Supervisors.
// I need a way to get Departments.
// Checking DepartmentMasterController, it returns BusinessUnits and Supervisors from dropdowns endpoint.
// But I need Departments for the JobFunction.
// Let's check if there is a Department Dropdown endpoint or I can use the Department Master Grid itself.
// DepartmentMasterController GET /api/HRMS/DepartmentMaster returns the list of departments.
// I can filter that list to create a dropdown.

export default function JobFunctionMasterPage() {
    const { user } = useAppSelector((state: any) => state.auth);
    const [loading, setLoading] = useState(false);

    // Data States
    const [data, setData] = useState<JobFunctionDto[]>([]);
    const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
    const [departments, setDepartments] = useState<DropdownItem[]>([]);

    // Form State
    const [formData, setFormData] = useState({
        functionId: 0,
        unitId: "",
        deptId: "",
        functionName: "",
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

            // 1. Fetch Dropdowns (using the NEW endpoint)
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
        if (!formData.unitId || !formData.deptId || !formData.functionName) {
            Swal.fire("Warning", "Please fill all required fields.", "warning");
            return;
        }

        try {
            const payload = {
                functionId: formData.functionId, // 0 for new
                divCode: DIV_CODE,
                unitId: parseInt(formData.unitId),
                deptId: parseInt(formData.deptId),
                functionName: formData.functionName,
                valid: formData.valid === "Active" ? "VL" : "IV",
                userName: user?.id || "SYSTEM"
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

    const handleEdit = (row: JobFunctionDto) => {
        setFormData({
            functionId: row.functionId,
            unitId: row.unitId.toString(),
            deptId: row.deptId.toString(),
            functionName: row.functionName,
            valid: row.valid === "VL" ? "Active" : "Inactive"
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleClear = () => {
        setFormData({
            functionId: 0,
            unitId: "",
            deptId: "",
            functionName: "",
            valid: "Active"
        });
    };

    // Table Logic
    const filteredData = data.filter(item =>
        (item.functionName || "").toLowerCase().includes(search.toLowerCase()) ||
        (item.deptName || "").toLowerCase().includes(search.toLowerCase())
    );
    const totalPages = Math.ceil(filteredData.length / rowsPerPage);
    const paginatedData = filteredData.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    const handleExport = (type: "excel" | "copy") => {
        const exportData = filteredData.map(row => ({
            "Business Unit": row.unitId, // Could map to name if I had the list easily accessible or stored in row
            "Function Id": row.functionId,
            "Department": row.deptName,
            "Function Name": row.functionName,
            "Valid": row.valid === "VL" ? "Valid" : "Close",
            "Generated By": row.userName,
            "Generated Date": row.audDate,
            "Last Updated By": row.lastUserName,
            "Last Updated Date": row.lastAudDate
        }));
        const worksheet = XLSX.utils.json_to_sheet(exportData);
        if (type === "excel") XLSX.writeFile(XLSX.utils.book_new(), "JobFunctions.xlsx");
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
                        <div className="header-title">Job Function Master</div>
                        <div style={{ fontSize: '11px', opacity: 0.8 }}>Management Portal</div>
                    </div>
                    <button className="manual-btn"><Download size={14} style={{ marginRight: '5px' }} /> User Manual</button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        {formData.functionId === 0 ? "Create Job Function" : "Edit Job Function"}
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

                        <Field label="Department" select value={formData.deptId} onChange={(e: any) => setFormData({ ...formData, deptId: e.target.value })}>
                            <MenuItem value="">Nothing selected</MenuItem>
                            {departments.map((d: any) => (
                                <MenuItem key={d.value} value={d.value}>
                                    {d.text}
                                </MenuItem>
                            ))}
                        </Field>

                        <Field label="Function Name" value={formData.functionName} onChange={(e: any) => setFormData({ ...formData, functionName: e.target.value.toUpperCase() })} placeholder="Enter Name" />

                        <Field label="Valid" select value={formData.valid} onChange={(e: any) => setFormData({ ...formData, valid: e.target.value })}>
                            <MenuItem value="Active">Valid</MenuItem>
                            <MenuItem value="Inactive">Close</MenuItem>
                        </Field>
                    </div>

                    <div className="action-bar" style={{ marginTop: '20px' }}>
                        <button className="submit-btn" onClick={handleSave}>
                            <Save size={16} /> {formData.functionId === 0 ? "Submit" : "Update"}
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
                            <h2>Existing Job Functions</h2>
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
                                    <th>Department</th>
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
                                {loading ? <tr><td colSpan={9} className="text-center">Loading...</td></tr> :
                                    paginatedData.length === 0 ? <tr><td colSpan={9} className="text-center">No Records Found</td></tr> :
                                        paginatedData.map((row) => (
                                            <tr key={row.functionId}>
                                                <td>{row.unitId}</td>
                                                <td className="text-primary font-bold">{row.functionId}</td>
                                                <td>{row.deptName}</td>
                                                <td className="font-semibold text-primary">{row.functionName}</td>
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
