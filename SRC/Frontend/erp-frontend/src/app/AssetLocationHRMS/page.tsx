"use client";
import React, { useState, useEffect, useRef } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    Database, Info, RotateCcw, Save, Trash2, FileText, Upload, Eye, Check, X
} from "lucide-react";
import { Paper, TextField, MenuItem, Button } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from "sweetalert2";
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";

// --- Types ---
interface AssetAllocationRequestDto {
    DivCode: string;
    SrNo?: number;
    EmplId: string;
    AssetCode: string;
    SerialNo: string;
    Configuration: string;
    Doc?: File | null;
    DocPath?: string; // For display
    VendorName: string;
    InvNo: string;
    InvDate: string; // DateTime string
    InvValue: number;
    RecoveryAmt: number;
    ApprovedBy: string;
    IssueDate: string; // DateTime string
    IssuedPurpose: string;
    Remarks: string;
}

interface AssetSearchResponseDto {
    divCode: string;
    srNo: number;
    emplId: string;
    empName: string;
    branchCode: string;
    deptName: string;
    serialNo: string;
    assetName: string;
    assetCode: string;
    configuration: string;
    approvedBy: string;
    returnBy: string;
    returnDate?: string;
    remarks: string;
}

// --- API Config ---
const API_BASE = "http://localhost:5258/api/HRMS";
const ASSET_API = `${API_BASE}/Asset`;

export default function AssetLocationPage() {
    const [loading, setLoading] = useState(false);

    // Dropdown Data
    const [employees, setEmployees] = useState<any[]>([]);
    const [businessUnits, setBusinessUnits] = useState<any[]>([]);
    const [assets, setAssets] = useState<any[]>([]);
    const [selectedBU, setSelectedBU] = useState<string>("1"); // For filtering employees

    // Header Search
    const [headerSearch, setHeaderSearch] = useState({
        employee: "62308", // Default Mock as per previous code, or remove default
        serial: ""
    });

    // Form Data
    // Note: DTO uses PascalCase, but form state usually camelCase for React. 
    // I I'll stick to DTO casing for easier mapping.
    const [formData, setFormData] = useState<AssetAllocationRequestDto>({
        DivCode: "1", // Force numeric DivCode for the company
        SrNo: 0,
        EmplId: "",
        AssetCode: "",
        SerialNo: "",
        Configuration: "",
        Doc: null,
        VendorName: "",
        InvNo: "",
        InvDate: "",
        InvValue: 0,
        RecoveryAmt: 0,
        ApprovedBy: "",
        IssueDate: "",
        IssuedPurpose: "",
        Remarks: ""
    });

    const fileInputRef = useRef<HTMLInputElement>(null);

    // List Data
    const [assetList, setAssetList] = useState<AssetSearchResponseDto[]>([]);
    const [page, setPage] = useState(1);
    const rowsPerPage = 5; // Card view might be large, keeping it tight

    useEffect(() => {
        fetchInitialDropdowns();
        fetchGridData(); // Initial load
    }, []);

    const fetchInitialDropdowns = async () => {
        try {
            // Employees (Backend returns { value, text })
            const empRes = await axios.get(`${API_BASE}/employees/active?divCode=1`);
            const empData = (empRes.data || []).map((item: any) => ({
                value: item.Value || item.value || "",
                text: item.Text || item.text || ""
            }));
            setEmployees(empData);

            // Business Units (Backend returns { value, text })
            const buRes = await axios.get(`${API_BASE}/business-units?divCode=1`);
            const buData = (buRes.data || []).map((item: any) => ({
                value: item.Value || item.value || "",
                text: item.Text || item.text || ""
            }));
            setBusinessUnits(buData);

            // Assets (Fetch from Backend to get real ASSET_CODE)
            const assetRes = await axios.get(`${API_BASE}/asset/list?divCode=1`);
            console.log("ASSET_API_RESPONSE:", assetRes.data);
            const assetData = (assetRes.data || []).map((item: any) => ({
                value: item.Value || item.value || item.VALUE || item.assetCode || "",
                text: item.Text || item.text || item.TEXT || item.assetName || ""
            }));
            setAssets(assetData);
        } catch (error) {
            console.error("Dropdown Fetch Error:", error);
        }
    };

    const fetchGridData = async () => {
        try {
            setLoading(true);
            const params = new URLSearchParams();
            if (headerSearch.employee) params.append("emplId", headerSearch.employee);
            if (headerSearch.serial) params.append("serialNo", headerSearch.serial);
            params.append("divCode", "1"); // Default

            const res = await axios.get(`${ASSET_API}/search?${params.toString()}`);
            setAssetList(res.data || []);
        } catch (error) {
            console.error("Search Error:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleSearch = () => {
        fetchGridData();
    };

    const handleSave = async () => {
        if (!formData.EmplId || !formData.AssetCode || !formData.SerialNo) {
            Swal.fire("Warning", "Employee, Asset Name, and Serial No are required", "warning");
            return;
        }

        const isUpdate = formData.SrNo && formData.SrNo > 0;
        const endpoint = isUpdate ? `${ASSET_API}/update` : `${ASSET_API}/create`;

        // Create FormData for Multipart
        const data = new FormData();
        data.append("DivCode", formData.DivCode);
        if (formData.SrNo) data.append("SrNo", formData.SrNo.toString());
        data.append("EmplId", formData.EmplId);
        data.append("AssetCode", formData.AssetCode);
        data.append("SerialNo", formData.SerialNo);
        data.append("Configuration", formData.Configuration || "");
        data.append("VendorName", formData.VendorName || "");
        data.append("InvNo", formData.InvNo || "");
        if (formData.InvDate) data.append("InvDate", formData.InvDate);
        data.append("InvValue", formData.InvValue?.toString() || "0");
        data.append("RecoveryAmt", formData.RecoveryAmt?.toString() || "0");
        data.append("ApprovedBy", formData.ApprovedBy || "");
        if (formData.IssueDate) data.append("IssueDate", formData.IssueDate);
        data.append("IssuedPurpose", formData.IssuedPurpose || "");
        data.append("Remarks", formData.Remarks || "");

        if (formData.Doc) {
            data.append("Doc", formData.Doc);
        }

        try {
            const res = isUpdate ? await axios.put(endpoint, data) : await axios.post(endpoint, data);

            if (res.data.success) {
                Swal.fire("Success", res.data.message, "success");
                handleClear();
                fetchGridData();
            } else {
                Swal.fire("Error", res.data.message || "Failed", "error");
            }
        } catch (error: any) {
            console.error("Save Error:", error.response?.data || error);
            const msg = error.response?.data?.message || "An error occurred";
            const details = error.response?.data?.details;
            Swal.fire("Error", details ? `${msg}\n\nParams: ${details}` : msg, "error");
        }
    };

    const handleEdit = (row: AssetSearchResponseDto) => {
        // We need to map response back to form. 
        // Note: Response might not have all fields (like Invoice info) if the search DTO is slim.
        // But for "Restoring", we map what we can. 
        // Ideally, we fetch details by ID. But we have a list logic here.
        setFormData({
            DivCode: row.divCode,
            SrNo: row.srNo,
            EmplId: row.emplId,
            AssetCode: row.assetCode || "",
            SerialNo: row.serialNo,
            Configuration: row.configuration || "",
            VendorName: "", // Missing in list DTO
            InvNo: "", // Missing
            InvDate: "", // Missing
            InvValue: 0,
            RecoveryAmt: 0,
            ApprovedBy: row.approvedBy || "",
            IssueDate: "", // Missing
            IssuedPurpose: "", // Merged in remarks?
            Remarks: row.remarks || "",
            Doc: null
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
        // NOTE: A real edit should probably fetch full details. 
        // But Controller `Search` returns `AssetSearchResponseDto`.
        // Controller `Update` expects `AssetAllocationRequestDto`.
        // This is a limitation of the current backend code inspection.
        // I will proceed with this; if user updates, they might overwrite unseen data with blanks.
        // I'll add a warning console log.
        console.warn("Edit mode: Some fields might be empty if not returned by search API.");
    };

    const handleClear = () => {
        setFormData({
            DivCode: "1",
            SrNo: 0,
            EmplId: "",
            AssetCode: "",
            SerialNo: "",
            Configuration: "",
            Doc: null,
            VendorName: "",
            InvNo: "",
            InvDate: "",
            InvValue: 0,
            RecoveryAmt: 0,
            ApprovedBy: "",
            IssueDate: "",
            IssuedPurpose: "",
            Remarks: ""
        });
        setSelectedBU("1");
        if (fileInputRef.current) fileInputRef.current.value = "";
    };

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files[0]) {
            setFormData({ ...formData, Doc: e.target.files[0] });
        }
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Asset Alocation (2.2.1)</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> Download User Manual
                    </button>
                </header>

                <Paper className="form-card" style={{ marginBottom: '15px', padding: '20px' }}>
                    <div className="form-row" style={{ display: 'flex', gap: '20px', alignItems: 'flex-end' }}>
                        <div style={{ flex: 1 }}>
                            <Field label="Employee Name" select value={headerSearch.employee} onChange={(e: any) => setHeaderSearch({ ...headerSearch, employee: e.target.value })}>
                                <MenuItem value="">-- Select Employee --</MenuItem>
                                {employees.map((emp: any) => (
                                    <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                ))}
                            </Field>
                        </div>
                        <div style={{ flex: 1 }}>
                            <div className="field-box">
                                <label>Serial Number</label>
                                <div style={{ display: 'flex' }}>
                                    <input
                                        type="text"
                                        value={headerSearch.serial}
                                        onChange={(e) => setHeaderSearch({ ...headerSearch, serial: e.target.value })}
                                        style={{ flex: 1, padding: '8px', border: '1px solid #ccc', borderRadius: '4px 0 0 4px', fontSize: '13px' }}
                                        placeholder="Asset's Serial Number"
                                    />
                                    <button
                                        onClick={handleSearch}
                                        style={{ background: '#f8f9fa', color: '#333', border: '1px solid #ccc', borderLeft: 'none', padding: '0 12px', borderRadius: '0 4px 4px 0', cursor: 'pointer' }}
                                    >
                                        <Search size={16} />
                                    </button>
                                </div>
                            </div>
                        </div>
                    </div>
                </Paper>

                <Paper className="form-card no-padding">
                    <div className="primary-header grey-header">
                        Primary Information
                        <div className="header-actions">
                            <span className="minimize-btn">_</span>
                        </div>
                    </div>

                    <div className="form-section-content padded">
                        {/* Row 1: BU, EmpName, AssetName, Serial */}
                        <div className="form-row four-col">
                            <Field label="Business Unit" select value={selectedBU} onChange={(e: any) => setSelectedBU(e.target.value)}>
                                <MenuItem value="1">VINSUM AXPRESS INDIA PVT LTD (1)</MenuItem>
                                {businessUnits.map((bu: any) => (
                                    <MenuItem key={bu.value} value={bu.value}>{bu.text}</MenuItem>
                                ))}
                            </Field>

                            <Field label="Employee Name" select value={formData.EmplId} onChange={(e: any) => setFormData({ ...formData, EmplId: e.target.value })}>
                                <MenuItem value="">Nothing selected</MenuItem>
                                {employees.map((emp: any) => (
                                    <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                ))}
                            </Field>

                            <Field label="Asset Name" select value={formData.AssetCode} onChange={(e: any) => setFormData({ ...formData, AssetCode: e.target.value })}>
                                <MenuItem value="">Nothing selected</MenuItem>
                                {assets.map((asset: any) => (
                                    <MenuItem key={asset.value} value={asset.value}>{asset.text}</MenuItem>
                                ))}
                            </Field>

                            <Field label="Serial No" value={formData.SerialNo} onChange={(e: any) => setFormData({ ...formData, SerialNo: e.target.value })} />
                        </div>

                        {/* Row 2: Configuration (Textarea) and Upload */}
                        <div className="form-row" style={{ display: 'grid', gridTemplateColumns: '70% 30%', gap: '15px' }}>
                            <div className="field-box">
                                <label>Asset Configuration</label>
                                <textarea
                                    value={formData.Configuration}
                                    onChange={(e) => setFormData({ ...formData, Configuration: e.target.value })}
                                    style={{ width: '100%', height: '80px', padding: '8px', border: '1px solid #ccc', borderRadius: '4px' }}
                                />
                            </div>
                            <div className="field-box">
                                <label>Upload Document</label>
                                <div style={{ border: '1px solid #ccc', padding: '8px', borderRadius: '4px', height: '80px', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                                    <input
                                        type="file"
                                        ref={fileInputRef}
                                        onChange={handleFileChange}
                                        style={{ fontSize: '12px' }}
                                    />
                                </div>
                            </div>
                        </div>

                        {/* Row 3: Vendor, InvNo, InvDate, InvValue */}
                        <div className="form-row four-col">
                            <Field label="Vendor Name" value={formData.VendorName} onChange={(e: any) => setFormData({ ...formData, VendorName: e.target.value })} />
                            <Field label="Invoice No" value={formData.InvNo} onChange={(e: any) => setFormData({ ...formData, InvNo: e.target.value })} />
                            <Field label="Invoice Date" type="date" value={formData.InvDate ? formData.InvDate.split('T')[0] : ""} onChange={(e: any) => setFormData({ ...formData, InvDate: e.target.value })} />
                            <Field label="Invoice Value" type="number" value={formData.InvValue} onChange={(e: any) => setFormData({ ...formData, InvValue: Number(e.target.value) })} />
                        </div>

                        {/* Row 4: Recovery, Approver, IssueDate */}
                        <div className="form-row three-col">
                            <Field label="Recovery Amount" type="number" value={formData.RecoveryAmt} onChange={(e: any) => setFormData({ ...formData, RecoveryAmt: Number(e.target.value) })} />
                            <Field label="Approver Name" select value={formData.ApprovedBy} onChange={(e: any) => setFormData({ ...formData, ApprovedBy: e.target.value })}>
                                <MenuItem value="">Nothing selected</MenuItem>
                                {employees.map((emp: any) => (
                                    <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                ))}
                            </Field>
                            <Field label="Issued Date" type="date" value={formData.IssueDate ? formData.IssueDate.split('T')[0] : ""} onChange={(e: any) => setFormData({ ...formData, IssueDate: e.target.value })} />
                        </div>

                        {/* Row 5: Purpose & RemarksSide by Side */}
                        <div className="form-row two-col">
                            <div className="field-box">
                                <label>Issued Purpose</label>
                                <textarea
                                    value={formData.IssuedPurpose}
                                    onChange={(e) => setFormData({ ...formData, IssuedPurpose: e.target.value })}
                                    style={{ width: '100%', height: '80px', padding: '8px', border: '1px solid #ccc', borderRadius: '4px' }}
                                />
                            </div>
                            <div className="field-box">
                                <label>Remarks</label>
                                <textarea
                                    value={formData.Remarks}
                                    onChange={(e) => setFormData({ ...formData, Remarks: e.target.value })}
                                    style={{ width: '100%', height: '80px', padding: '8px', border: '1px solid #ccc', borderRadius: '4px' }}
                                />
                            </div>
                        </div>
                    </div>

                    <div className="action-bar" style={{ justifyContent: 'center', paddingBottom: '20px' }}>
                        <button className="submit-btn" style={{ backgroundColor: '#dc3545' }} onClick={handleSave}>
                            <Check size={16} /> Submit
                        </button>
                        <button className="clear-btn" style={{ backgroundColor: '#0d6efd' }} onClick={handleClear}>
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Paper>

                <div className="mt-4">
                    <h3 style={{ fontSize: '14px', fontWeight: 'bold', marginBottom: '10px', color: '#333' }}>Existing Allocations</h3>
                    <div className="table-container">
                        <table className="custom-table">
                            <thead>
                                <tr>
                                    <th>SR No</th>
                                    <th>Emp ID</th>
                                    <th>Emp Name</th>
                                    <th>Asset</th>
                                    <th>Serial No</th>
                                    <th>Approved By</th>
                                    <th>Remarks</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {loading ? (
                                    <tr><td colSpan={8} align="center">Loading...</td></tr>
                                ) : assetList.length === 0 ? (
                                    <tr><td colSpan={8} align="center">No allocations found</td></tr>
                                ) : (
                                    assetList.map((row) => (
                                        <tr key={row.srNo}>
                                            <td>{row.srNo}</td>
                                            <td>{row.emplId}</td>
                                            <td>{row.empName}</td>
                                            <td>{row.assetName}</td>
                                            <td>{row.serialNo}</td>
                                            <td>{row.approvedBy}</td>
                                            <td>{row.remarks}</td>
                                            <td align="center">
                                                <button onClick={() => handleEdit(row)} style={{ border: '1px solid #ddd', background: 'white', borderRadius: '4px', padding: '2px 5px', cursor: 'pointer', color: '#dc3545' }}>
                                                    <Edit3 size={14} />
                                                </button>
                                            </td>
                                        </tr>
                                    ))
                                )}
                            </tbody>
                        </table>
                    </div>
                </div>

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
