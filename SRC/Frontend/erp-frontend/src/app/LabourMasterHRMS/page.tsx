
"use client";
import React, { useState, useEffect, useRef } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    Check, RotateCcw, Save, Trash2, FileText, Upload
} from "lucide-react";
import { Paper, TextField, MenuItem, Button } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from "sweetalert2";
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";

// --- DTO Interface (CamelCase) ---
// Keeps all fields so GRID can populate them
interface HrmLabourMastDto {
    labourId?: number;
    divCode?: number;
    branchCode?: string;
    vendorCode?: string;
    lCode?: string;
    firstName?: string;
    lastName?: string;
    doj?: string; // DateTime ISO string
    labourType?: string;
    address?: string;
    panNo?: string;
    adhaarNo?: string;
    mobileNo?: string;
    activeStatus?: string;
    selfPunchFlag?: string;
    supervisorId?: string;
    lAmount?: number;
    bankBranch?: string;
    bankName?: string;
    ifscCode?: string;
    accountNo?: string;
    biomaxCode?: string;
    aadhaarImg?: string;

    // New Fields (Kept for Grid)
    lPassword?: string;
    uom?: string;
    longitude?: string;
    latitude?: string;
    locVerified?: string;
    picVerified?: string;
    shiftFrom?: string;
    shiftTo?: string;
    imgPath?: string;
    audUser?: string;
    audDate?: string;
    lastUpdUser?: string;
    lastUpdDate?: string;
    userFcmToken?: string;
    dol?: string;
    zoneSupervisor?: string;
    cosine?: string;
    requestedImg?: string;
    emplId?: string;
}

// --- Dropdown Types ---
type DropdownItem = {
    value: string;
    text: string;
};

// --- API Config ---
const API_BASE = "http://localhost:5258/api";
const LABOUR_API = `${API_BASE}/HRMS/Labour`;

export default function LabourMasterPage() {
    const [loading, setLoading] = useState(false);
    const [labourList, setLabourList] = useState<HrmLabourMastDto[]>([]);

    // Dropdowns
    const [branches, setBranches] = useState<DropdownItem[]>([]);
    const [vendors, setVendors] = useState<DropdownItem[]>([]);
    const [supervisors, setSupervisors] = useState<DropdownItem[]>([]);
    const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
    const [labourTypes, setLabourTypes] = useState<string[]>([]); // New State

    // Form State (CamelCase) - Reverted to basic fields
    const [formData, setFormData] = useState<HrmLabourMastDto>({
        labourId: 0,
        divCode: 1,
        firstName: "",
        lastName: "",
        vendorCode: "",
        branchCode: "",
        mobileNo: "",
        adhaarNo: "",
        panNo: "",
        address: "",
        doj: "",
        labourType: "",
        activeStatus: "Y",
        selfPunchFlag: "N",
        supervisorId: "",
        biomaxCode: "",
        ifscCode: "",
        bankName: "",
        bankBranch: "",
        accountNo: "",
        lAmount: 0,
        aadhaarImg: ""
    });

    const fileInputRef = useRef<HTMLInputElement>(null);

    // --- Search & Pagination ---
    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const rowsPerPage = 10;

    useEffect(() => {
        fetchInitialData();
    }, []);

    const fetchInitialData = async () => {
        try {
            setLoading(true);
            await fetchGridData();

            // 1. Fetch Branches - DTO: DropdownQueryModel { Text, Value }
            try {
                const branchRes = await axios.get(`${API_BASE}/HRMS/branches?divCode=1`);
                const list = branchRes.data || []; // Direct list return
                setBranches(list.map((b: any) => ({
                    value: b.Value || b.value || "",
                    text: b.Text || b.text || ""
                })).filter((i: any) => i.value));
            } catch (e) { console.error("Branch Fetch Error", e); }

            // 2. Fetch Business Units - DTO: DropdownQueryModel { Text, Value }
            try {
                const buRes = await axios.get(`${API_BASE}/HRMS/business-units?divCode=1`);
                const list = buRes.data || [];
                setBusinessUnits(list.map((b: any) => ({
                    value: b.Value || b.value || "",
                    text: b.Text || b.text || ""
                })).filter((i: any) => i.value));
            } catch (e) { console.error("Business Unit Fetch Error", e); }


            // 3. Hardcoded Vendors (Matched with Legacy Screenshot)
            setVendors([
                { value: "JASHAN KUMAR", text: "JASHAN KUMAR" },
                { value: "BABA FACILITY MGMT", text: "BABA FACILITY MANAGEMENT SERVICES" },
                { value: "JSR ENTERPRISES", text: "JSR ENTERPRISES" },
                { value: "MALKEET CONTRACTOR", text: "MALKEET CONTRACTOR" },
                { value: "NEELAM LABOUR CONT", text: "NEELAM LABOUR CONTRACTOR" },
                { value: "SUNRISE TASK SEC", text: "SUNRISE TASK SECURITY FORCE" },
                { value: "DEBUJI SERVICES", text: "DEBUJI SERVICES" },
                { value: "RK SECURITY SERVICES", text: "RK SECURITY SERVICES" },
                { value: "VINSUM AXPRESS", text: "VINSUM AXPRESS INDIA PVT LTD" },
                { value: "JAI CHANDI MAA", text: "JAI CHANDI MAA" },
                { value: "DEEPAK CONTRACTOR", text: "DEEPAK CONTRACTOR" },
                { value: "CAPTAIN DETECTIVE", text: "CAPTAIN DETECTIVE & SERVICES" },
                { value: "SPIDER SECURITY", text: "SPIDER SECURITY SERVICES" },
                { value: "SHRI SAI ENTERPRISES", text: "SHRI SAI ENTERPRISES" },
                { value: "AWDESH CONTRACTOR", text: "AWDESH CONTRACTOR" },
                { value: "CHOTU CONTRACTOR", text: "CHOTU CONTRACTOR" },
                { value: "RAVI CONTRACTOR", text: "RAVI CONTRACTOR" }
            ]);

            // 4. Fetch Supervisors - DTO: DropdownQueryModel { Value, Text } (via HRMS/employees/active)
            try {
                const empRes = await axios.get(`${API_BASE}/HRMS/employees/active?divCode=1`);
                const eList = empRes.data || []; // Direct list return
                setSupervisors(eList.map((e: any) => ({
                    value: e.Value || e.value || "",
                    text: e.Text || e.text || ""
                })).filter((i: any) => i.value));
            } catch (e) { console.error("Supervisor Fetch Error", e); }

            // 5. Fetch Labour Types (New Logic)
            try {
                const typeRes = await axios.get(`${LABOUR_API}/types`);
                // Expecting { data: string[] } or just string[]
                const tList = typeRes.data?.data || (Array.isArray(typeRes.data) ? typeRes.data : []);
                setLabourTypes(Array.isArray(tList) ? tList : []);
            } catch (e) { console.error("Labour Type Fetch Error", e); }

        } catch (error) {
            console.error("Init Error:", error);
        } finally {
            setLoading(false);
        }
    };

    const fetchGridData = async () => {
        try {
            const res = await axios.get(`${LABOUR_API}/list?divCode=1&_t=${new Date().getTime()}`);
            const rawData = res.data.data || (Array.isArray(res.data) ? res.data : []);

            // Normalize Data to camelCase
            const normalizedData = rawData.map((item: any) => ({
                labourId: item.LabourId || item.labourId,
                divCode: item.DivCode || item.divCode,
                branchCode: item.BranchCode || item.branchCode,
                vendorCode: item.VendorCode || item.vendorCode,
                lCode: item.LCode || item.lCode,
                firstName: item.FirstName || item.firstName,
                lastName: item.LastName || item.lastName,
                doj: item.Doj || item.doj,
                labourType: item.LabourType || item.labourType,
                address: item.Address || item.address,
                panNo: item.PanNo || item.panNo,
                adhaarNo: item.AdhaarNo || item.adhaarNo,
                mobileNo: item.MobileNo || item.mobileNo,
                activeStatus: item.ActiveStatus || item.activeStatus,
                selfPunchFlag: item.SelfPunchFlag || item.selfPunchFlag,
                supervisorId: item.SupervisorId || item.supervisorId,
                lAmount: item.LAmount || item.lAmount,
                bankBranch: item.BankBranch || item.bankBranch,
                bankName: item.BankName || item.bankName,
                ifscCode: item.IfscCode || item.ifscCode,
                accountNo: item.AccountNo || item.accountNo,
                biomaxCode: item.BiomaxCode || item.biomaxCode,
                aadhaarImg: item.AadhaarImg || item.aadhaarImg,

                // Extra fields
                lPassword: item.LPassword || item.lPassword,
                uom: item.Uom || item.UOM || item.uom,
                longitude: item.Longitude || item.longitude,
                latitude: item.Latitude || item.latitude,
                locVerified: item.LocVerified || item.locVerified,
                picVerified: item.PicVerified || item.picVerified,
                shiftFrom: item.ShiftFrom || item.shiftFrom,
                shiftTo: item.ShiftTo || item.shiftTo,
                imgPath: item.ImgPath || item.imgPath,
                userFcmToken: item.UserFcmToken || item.userFcmToken,
                dol: item.Dol || item.dol,
                zoneSupervisor: item.ZoneSupervisor || item.zoneSupervisor,
                cosine: item.Cosine || item.cosine,
                requestedImg: item.RequestedImg || item.requestedImg,
                emplId: item.EmplId || item.emplId
            }));

            setLabourList(normalizedData);
        } catch (error) {
            console.error("Fetch Grid Error:", error);
        }
    };

    const handleSave = async (isUpdate: boolean) => {
        // --- Validations ---
        const requiredFields = [
            { key: 'firstName', label: 'First Name' },
            { key: 'vendorCode', label: 'Vendor' },
            { key: 'branchCode', label: 'Branch' },
            { key: 'doj', label: 'DOJ' },
            { key: 'labourType', label: 'Labour Type' },
            { key: 'mobileNo', label: 'Mobile Number' },
            { key: 'adhaarNo', label: 'Aadhaar Number' },
            { key: 'panNo', label: 'PAN Number' }
        ];

        for (const field of requiredFields) {
            if (!(formData as any)[field.key]) {
                Swal.fire("Warning", `${field.label} is required`, "warning");
                return;
            }
        }

        // Format: Mobile (10 digits)
        if (!/^\d{10}$/.test(formData.mobileNo!)) {
            Swal.fire("Warning", "Mobile number must be exactly 10 digits", "warning");
            return;
        }

        // Format: Aadhaar (12 digits)
        if (!/^\d{12}$/.test(formData.adhaarNo!)) {
            Swal.fire("Warning", "Aadhaar number must be exactly 12 digits", "warning");
            return;
        }

        // Format: PAN (ABCDE1234F)
        if (!/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/.test(formData.panNo!.toUpperCase())) {
            Swal.fire("Warning", "Invalid PAN Format (e.g., ABCDE1234F)", "warning");
            return;
        }

        // Format: IFSC (Optional but must be valid if provided)
        if (formData.ifscCode && !/^[A-Z]{4}0[A-Z0-9]{6}$/.test(formData.ifscCode.toUpperCase())) {
            Swal.fire("Warning", "Invalid IFSC Format", "warning");
            return;
        }

        const endpoint = isUpdate ? `${LABOUR_API}/update` : `${LABOUR_API}/create`;

        try {
            // Map to PascalCase for Backend
            const payload = {
                LabourId: isUpdate ? formData.labourId : (formData.labourId === 0 ? null : formData.labourId),
                DivCode: formData.divCode,
                BranchCode: formData.branchCode,
                VendorCode: formData.vendorCode,
                LCode: formData.lCode,
                FirstName: formData.firstName,
                LastName: formData.lastName,
                Doj: formData.doj ? new Date(formData.doj).toISOString() : null,
                LabourType: formData.labourType,
                Address: formData.address,
                PanNo: formData.panNo,
                AdhaarNo: formData.adhaarNo,
                MobileNo: formData.mobileNo,
                ActiveStatus: formData.activeStatus,
                SelfPunchFlag: formData.selfPunchFlag,
                SupervisorId: formData.supervisorId,
                LAmount: formData.lAmount,
                BankBranch: formData.bankBranch,
                BankName: formData.bankName,
                IfscCode: formData.ifscCode,
                AccountNo: formData.accountNo,
                BiomaxCode: formData.biomaxCode,
                AadhaarImg: formData.aadhaarImg,
                // Extra fields if model supports
                LPassword: formData.lPassword,
                Uom: formData.uom,
                Longitude: formData.longitude,
                Latitude: formData.latitude,
                LocVerified: formData.locVerified,
                PicVerified: formData.picVerified,
                ShiftFrom: formData.shiftFrom,
                ShiftTo: formData.shiftTo,
                ImgPath: formData.imgPath,
                UserFcmToken: formData.userFcmToken,
                Dol: formData.dol,
                ZoneSupervisor: formData.zoneSupervisor,
                Cosine: formData.cosine,
                RequestedImg: formData.requestedImg,
                EmplId: formData.emplId
            };

            const res = await axios.post(endpoint, payload);
            if (res.data.success) {
                Swal.fire("Success", res.data.message, "success");
                fetchGridData();
                handleClear();
            } else {
                Swal.fire("Error", res.data.message, "error");
            }
        } catch (error: any) {
            console.error("Save Error:", error);
            Swal.fire("Error", error.response?.data?.message || "Failed to save record", "error");
        }
    };

    const handleEdit = (row: HrmLabourMastDto) => {
        // Map Grid Row to Form State
        // Only map fields that exist in the form
        setFormData({
            ...row,
            branchCode: row.branchCode || "",
            vendorCode: row.vendorCode || "",
            labourType: row.labourType || "",
            supervisorId: row.supervisorId || "",
            activeStatus: row.activeStatus || "Y",
            selfPunchFlag: row.selfPunchFlag || "N",
            doj: row.doj ? row.doj.split('T')[0] : "",
            lAmount: row.lAmount || 0,
            aadhaarImg: row.aadhaarImg || ""
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleClear = () => {
        setFormData({
            labourId: 0,
            divCode: 1,
            firstName: "",
            lastName: "",
            vendorCode: "",
            branchCode: "",
            mobileNo: "",
            adhaarNo: "",
            panNo: "",
            address: "",
            doj: "",
            labourType: "",
            activeStatus: "Y",
            selfPunchFlag: "N",
            supervisorId: "",
            biomaxCode: "",
            ifscCode: "",
            bankName: "",
            bankBranch: "",
            accountNo: "",
            lAmount: 0,
            aadhaarImg: ""
        });
        if (fileInputRef.current) fileInputRef.current.value = "";
    };

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files[0]) {
            const file = e.target.files[0];
            const reader = new FileReader();
            reader.onloadend = () => {
                setFormData({ ...formData, aadhaarImg: reader.result as string });
            };
            reader.readAsDataURL(file);
        }
    };

    // --- Pagination & Filter ---
    const filteredData = labourList.filter(item =>
        ((item.firstName || "") + " " + (item.lastName || "")).toLowerCase().includes(search.toLowerCase()) ||
        (item.mobileNo || "").includes(search)
    );
    const totalPages = Math.ceil(filteredData.length / rowsPerPage);
    const paginatedData = filteredData.slice((page - 1) * rowsPerPage, page * rowsPerPage);

    const handleExport = (type: "excel" | "copy") => {
        const exportData = filteredData.map(row => ({
            "ID": row.labourId,
            "Name": `${row.firstName} ${row.lastName}`,
            "Mobile": row.mobileNo,
            "Branch": row.branchCode,
            "Vendor": row.vendorCode,
            "Status": row.activeStatus
        }));
        const worksheet = XLSX.utils.json_to_sheet(exportData);
        if (type === "excel") XLSX.writeFile(XLSX.utils.book_new(), "LabourMaster.xlsx");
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
                        <div className="header-title">Labour Master (2.2.1)</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> User Manual
                    </button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        Primary Information
                        <div style={{ display: 'flex', gap: '5px' }}>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                        </div>
                    </div>

                    <div className="form-section-content">
                        {/* Row 1 */}
                        <div className="form-row five-col">
                            <Field label={<>Business Unit <span style={{ color: 'red' }}>*</span></>} select value={formData.divCode} onChange={(e: any) => setFormData({ ...formData, divCode: e.target.value })}>
                                <MenuItem value="">--Select--</MenuItem>
                                {businessUnits.map(b => <MenuItem key={b.value} value={b.value}>{b.text}</MenuItem>)}
                            </Field>
                            <Field label={<>Branch Code <span style={{ color: 'red' }}>*</span></>} select value={formData.branchCode} onChange={(e: any) => setFormData({ ...formData, branchCode: e.target.value })}>
                                <MenuItem value="">--Select--</MenuItem>
                                {branches.map(b => <MenuItem key={b.value} value={b.value}>{b.text}</MenuItem>)}
                            </Field>
                            <Field label={<>Vendor Code <span style={{ color: 'red' }}>*</span></>} select value={formData.vendorCode} onChange={(e: any) => setFormData({ ...formData, vendorCode: e.target.value })}>
                                <MenuItem value="">--Select Vendor--</MenuItem>
                                {vendors.map(v => <MenuItem key={v.value} value={v.value}>{v.text}</MenuItem>)}
                            </Field>
                            <Field label={<>First Name <span style={{ color: 'red' }}>*</span></>} value={formData.firstName} onChange={(e: any) => setFormData({ ...formData, firstName: e.target.value })} />
                            <Field label="Last Name" value={formData.lastName} onChange={(e: any) => setFormData({ ...formData, lastName: e.target.value })} />
                        </div>

                        {/* Row 2 */}
                        <div className="form-row five-col">
                            <Field label={<>DOJ <span style={{ color: 'red' }}>*</span></>} type="date" value={formData.doj} onChange={(e: any) => setFormData({ ...formData, doj: e.target.value })} />
                            <Field label={<>Labour Type <span style={{ color: 'red' }}>*</span></>} select value={formData.labourType} onChange={(e: any) => setFormData({ ...formData, labourType: e.target.value })}>
                                <MenuItem value="">--Select Labour Type--</MenuItem>
                                {labourTypes.map((type: string) => (
                                    <MenuItem key={type} value={type}>{type}</MenuItem>
                                ))}
                            </Field>
                            <Field label={<>PAN Number <span style={{ color: 'red' }}>*</span></>} value={formData.panNo} onChange={(e: any) => setFormData({ ...formData, panNo: e.target.value.toUpperCase() })} />
                            <Field label={<>Aadhaar Number <span style={{ color: 'red' }}>*</span></>} value={formData.adhaarNo} onChange={(e: any) => setFormData({ ...formData, adhaarNo: e.target.value.replace(/\D/g, '').slice(0, 12) })} />

                            <div className="field-box">
                                <label>Aadhar Document</label>
                                <div style={{ display: 'flex', gap: '5px' }}>
                                    <input
                                        type="file"
                                        ref={fileInputRef}
                                        onChange={handleFileChange}
                                        style={{ fontSize: '12px', padding: '5px', border: '1px solid #ccc', borderRadius: '4px', width: '100%' }}
                                    />
                                </div>
                            </div>
                        </div>

                        {/* Row 3 */}
                        <div className="form-row three-col">
                            <Field label={<>Personal Mobile <span style={{ color: 'red' }}>*</span></>} value={formData.mobileNo} onChange={(e: any) => setFormData({ ...formData, mobileNo: e.target.value.replace(/\D/g, '').slice(0, 10) })} />
                            <Field label="Address" value={formData.address} onChange={(e: any) => setFormData({ ...formData, address: e.target.value })} />
                            <Field label="Biomax Code" value={formData.biomaxCode} onChange={(e: any) => setFormData({ ...formData, biomaxCode: e.target.value })} />
                        </div>

                        {/* Row 4 */}
                        <div className="form-row three-col">
                            <Field label="Active Status" select value={formData.activeStatus} onChange={(e: any) => setFormData({ ...formData, activeStatus: e.target.value })}>
                                <MenuItem value="Y">Active</MenuItem>
                                <MenuItem value="N">Inactive</MenuItem>
                            </Field>
                            <Field label="Self Punch Flag" select value={formData.selfPunchFlag} onChange={(e: any) => setFormData({ ...formData, selfPunchFlag: e.target.value })}>
                                <MenuItem value="N">No</MenuItem>
                                <MenuItem value="Y">Yes</MenuItem>
                            </Field>
                            <Field label="Supervisor" select value={formData.supervisorId} onChange={(e: any) => setFormData({ ...formData, supervisorId: e.target.value })}>
                                <MenuItem value="">--Select--</MenuItem>
                                {supervisors.map(s => <MenuItem key={s.value} value={s.value}>{s.text}</MenuItem>)}
                            </Field>
                        </div>

                        {/* Row 5 - Bank Info (Reverted to original position) */}
                        <div className="form-row five-col" style={{ marginTop: '10px', borderTop: '1px solid #eee', paddingTop: '10px' }}>
                            <div className="field-box" style={{ flex: 1 }}>
                                <label>IFSC Code</label>
                                <div style={{ display: 'flex' }}>
                                    <input type="text" value={formData.ifscCode} onChange={(e) => setFormData({ ...formData, ifscCode: e.target.value.toUpperCase() })} style={{ width: '100%', padding: '6px', border: '1px solid #ccc', borderRight: 'none', borderRadius: '4px 0 0 4px', fontSize: '13px' }} maxLength={11} />
                                    <button style={{ background: '#6c757d', color: 'white', border: 'none', padding: '0 8px', borderRadius: '0 4px 4px 0' }}><Search size={14} /></button>
                                </div>
                            </div>
                            <Field label="Bank Name" value={formData.bankName} onChange={(e: any) => setFormData({ ...formData, bankName: e.target.value })} />
                            <Field label="Bank Branch" value={formData.bankBranch} onChange={(e: any) => setFormData({ ...formData, bankBranch: e.target.value })} />
                            <Field label="Account Number" value={formData.accountNo} onChange={(e: any) => setFormData({ ...formData, accountNo: e.target.value })} />
                            <Field label="Amount" value={formData.lAmount} onChange={(e: any) => setFormData({ ...formData, lAmount: Number(e.target.value) })} type="number" />
                        </div>
                    </div>

                    <hr style={{ margin: '15px 0', border: 'none', borderTop: '1px solid #ddd' }} />

                    <div className="action-bar" style={{ justifyContent: 'center', gap: '10px' }}>
                        <button className="submit-btn" style={{ backgroundColor: '#dc3545' }} onClick={() => handleSave(false)}>
                            <Check size={16} /> Submit
                        </button>
                        <button className="update-btn" style={{ backgroundColor: '#ffc107', color: 'black' }} onClick={() => handleSave(true)}>
                            <Edit3 size={16} /> Update
                        </button>
                        <button className="clear-btn" style={{ backgroundColor: '#0d6efd', color: 'white' }} onClick={handleClear}>
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Paper>

                <Paper className="form-card" style={{ marginTop: '20px' }}>
                    <div className="primary-header">
                        Existing Details
                    </div>

                    <div className="record-section" style={{ padding: '15px' }}>
                        <div className="table-controls" style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '10px' }}>
                            <div className="flex gap-2">
                                <button className="btn-outline-secondary" onClick={() => handleExport("copy")}>Copy</button>
                                <button className="btn-outline-secondary" onClick={() => handleExport("excel")}>Excel</button>
                            </div>
                            <div style={{ display: 'flex', alignItems: 'center' }}>
                                <label style={{ fontSize: '13px', marginRight: '5px' }}>Search:</label>
                                <input type="text" value={search} onChange={(e) => setSearch(e.target.value)} style={{ border: '1px solid #ccc', padding: '4px', borderRadius: '4px' }} />
                            </div>
                        </div>

                        {/* Expanded Table from previous request */}
                        <div className="table-container" style={{ overflowX: 'auto', maxWidth: '100%' }}>
                            <table className="custom-table" style={{ fontSize: '12px', minWidth: '2500px' }}>
                                <thead>
                                    <tr>
                                        <th style={{ position: 'sticky', left: 0, zIndex: 1 }}>Action</th>
                                        <th>Div Code</th>
                                        <th>Branch Code</th>
                                        <th>Vendor Code</th>
                                        <th>L Code</th>
                                        <th>First Name</th>
                                        <th>Last Name</th>
                                        <th>DOJ</th>
                                        <th>Labour Type</th>
                                        <th>L Password</th>
                                        <th>UOM</th>
                                        <th>Longitude</th>
                                        <th>Latitude</th>
                                        <th>Address</th>
                                        <th>PAN No</th>
                                        <th>Adhaar No</th>
                                        <th>Mobile No</th>
                                        <th>Active Status</th>
                                        <th>Loc Verified</th>
                                        <th>Pic Verified</th>
                                        <th>Self Punch Flag</th>
                                        <th>Supervisor ID</th>
                                        <th>Shift From</th>
                                        <th>Shift To</th>
                                        <th>L Amount</th>
                                        <th>Bank Branch</th>
                                        <th>Bank Name</th>
                                        <th>IFSC Code</th>
                                        <th>Account No</th>
                                        <th>Biomax Code</th>
                                        <th>Img Path</th>
                                        <th>Aud User</th>
                                        <th>Aud Date</th>
                                        <th>Last Upd User</th>
                                        <th>Last Upd Date</th>
                                        <th>User FCM Token</th>
                                        <th>DOL</th>
                                        <th>Zone Supervisor</th>
                                        <th>Cosine</th>
                                        <th>Requested Img</th>
                                        <th>Empl ID</th>
                                        <th>Aadhaar Img</th>
                                        <th>Labour ID</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {loading ? (
                                        <tr><td colSpan={43} style={{ textAlign: 'center', padding: '20px' }}>Loading...</td></tr>
                                    ) : paginatedData.length === 0 ? (
                                        <tr><td colSpan={43} style={{ textAlign: 'center', padding: '20px' }}>No records found</td></tr>
                                    ) : (
                                        paginatedData.map((row) => (
                                            <tr key={row.labourId}>
                                                <td style={{ textAlign: 'center', position: 'sticky', left: 0, background: 'white', zIndex: 1 }}>
                                                    <button onClick={() => handleEdit(row)} style={{ color: '#dc3545', border: '1px solid #e2e8f0', padding: '4px', borderRadius: '4px', backgroundColor: 'white' }}>
                                                        <Edit3 size={12} />
                                                    </button>
                                                </td>
                                                <td>{row.divCode}</td>
                                                <td>{row.branchCode}</td>
                                                <td>{row.vendorCode}</td>
                                                <td>{row.lCode}</td>
                                                <td>{row.firstName}</td>
                                                <td>{row.lastName}</td>
                                                <td>{row.doj ? new Date(row.doj).toLocaleDateString() : ""}</td>
                                                <td>{row.labourType}</td>
                                                <td>{/* Password Hidden */} **** </td>
                                                <td>{/* UOM */} - </td>
                                                <td>{/* Long */} - </td>
                                                <td>{/* Lat */} - </td>
                                                <td>{row.address}</td>
                                                <td>{row.panNo}</td>
                                                <td>{row.adhaarNo}</td>
                                                <td>{row.mobileNo}</td>
                                                <td>
                                                    <span className={`status-badge ${row.activeStatus === 'Y' ? 'active' : 'inactive'}`}>
                                                        {row.activeStatus === 'Y' ? 'Active' : 'Inactive'}
                                                    </span>
                                                </td>
                                                <td>{/* Loc Verified */} - </td>
                                                <td>{/* Pic Verified */} - </td>
                                                <td>{row.selfPunchFlag}</td>
                                                <td>{row.supervisorId}</td>
                                                <td>{/* Shift From */} - </td>
                                                <td>{/* Shift To */} - </td>
                                                <td>{row.lAmount}</td>
                                                <td>{row.bankBranch}</td>
                                                <td>{row.bankName}</td>
                                                <td>{row.ifscCode}</td>
                                                <td>{row.accountNo}</td>
                                                <td>{row.biomaxCode}</td>
                                                <td>{/* Img Path */} - </td>
                                                <td>{/* Aud User */} - </td>
                                                <td>{/* Aud Date */} - </td>
                                                <td>{/* Last Upd User */} - </td>
                                                <td>{/* Last Upd Date */} - </td>
                                                <td>{/* FCM Token */} - </td>
                                                <td>{/* DOL */} - </td>
                                                <td>{/* Zone Sup */} - </td>
                                                <td>{/* Cosine */} - </td>
                                                <td>{/* Req Img */} - </td>
                                                <td>{/* Empl ID */} - </td>
                                                <td>{/* Aadhaar Img */} - </td>
                                                <td style={{ fontWeight: 'bold', color: '#dc3545' }}>{row.labourId}</td>
                                            </tr>
                                        ))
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
                                <button disabled={page === totalPages} onClick={() => setPage(p => p + 1)} className="nav-btn"><ChevronRight size={16} /></button>
                            </div>
                        </div>
                    </div>
                </Paper>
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
