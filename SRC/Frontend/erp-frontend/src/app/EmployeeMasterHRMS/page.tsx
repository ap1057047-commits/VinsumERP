"use client";

import React, { useState, useEffect } from "react";
import {
    Download, Search, Edit3, ChevronLeft, ChevronRight,
    RotateCcw, Save, Trash2, FileText, Upload, Settings
} from "lucide-react";
import { Box, Paper, Button, TextField, MenuItem, Typography } from "@mui/material";
import SearchIcon from "@mui/icons-material/Search";
import DashboardLayout from "@/components/DashboardLayout";
import "./style.css";
import Personal from "./Personal/Personal";
import Educational from "./Educational/Educational";
import Contact from "./Contact/Contact";
import Bank from './Bank/Bank';
import JobInformation from "./JobInformation/JobInformation";
import Document from "./Document/Document";
import HRApproval from "./HRApproval/HRApproval";
import axios from "axios";
import Swal from "sweetalert2";

// Placeholder components for other tabs
const Placeholder = ({ name }: { name: string }) => (
    <Paper className="form-card" style={{ padding: '20px' }}>
        <h3>{name} Information</h3>
        <p>This section is under development.</p>
    </Paper>
);

export default function EmployeeMaster() {
    const [activeTab, setActiveTab] = useState("Personal");

    // Search & Data State
    const [searchQuery, setSearchQuery] = useState("");
    const [employeeData, setEmployeeData] = useState<any>(null);
    const [loading, setLoading] = useState(false);

    const [suggestions, setSuggestions] = useState<any[]>([]);
    const [showSuggestions, setShowSuggestions] = useState(false);




    // Refactored: Fetch Details by ID
    const fetchEmployeeDetails = async (id: string) => {
        try {
            const detailRes = await axios.get(`http://localhost:5258/api/HRMS/employee/details?emplId=${id}&divCode=1`);

            if (detailRes.data && detailRes.data.length > 0) {
                const raw = detailRes.data[0];

                // Helper to format DD-Mon-YYYY to YYYY-MM-DD
                const formatDate = (dateStr: string) => {
                    if (!dateStr) return "";
                    const parts = dateStr.split('-');
                    if (parts.length === 3) {
                        const monthMap: any = {
                            "Jan": "01", "Feb": "02", "Mar": "03", "Apr": "04", "May": "05", "Jun": "06",
                            "Jul": "07", "Aug": "08", "Sep": "09", "Oct": "10", "Nov": "11", "Dec": "12"
                        };
                        const [day, month, year] = parts;
                        // Case-insensitive lookup
                        const key = Object.keys(monthMap).find(k => k.toLowerCase() === month.toLowerCase());
                        const mm = key ? monthMap[key] : null;
                        if (mm) return `${year}-${mm}-${day}`;
                    }
                    return dateStr;
                };

                console.log("RAW API RESPONSE:", raw); // Debug log

                const getVal = (obj: any, target: string) => {
                    if (!obj) return null;
                    const key = Object.keys(obj).find(k => k.toLowerCase().replace(/_/g, '') === target.toLowerCase().replace(/_/g, ''));
                    return key ? obj[key] : null;
                };

                const mappedData = {
                    DivCode: getVal(raw, 'DIV_CODE'),
                    // ... (keep existing mapping)
                    BusinessUnit: getVal(raw, 'BUSINESS_UNIT'),
                    EmployeeType: getVal(raw, 'EMPLOYEE_TYPE'),
                    FirstName: getVal(raw, 'FIRST_NAME'),
                    MiddleName: getVal(raw, 'MIDDLE_NAME'),
                    LastName: getVal(raw, 'LAST_NAME'),
                    Dob: formatDate(getVal(raw, 'DATE_OF_BIRTH')),
                    Doj: formatDate(getVal(raw, 'DATE_OF_JOINING')),
                    Gender: getVal(raw, 'GENDER'),
                    ActiveStatus: getVal(raw, 'HR_STATUS'),
                    MaritalStatus: getVal(raw, 'MARITAL_STATUS'),
                    Anniversary: formatDate(getVal(raw, 'ANNIVERSARY')),
                    PersonalEmail: getVal(raw, 'PERSONAL_EMAIL'),
                    OfficeEmail: getVal(raw, 'OFFICE_EMAIL'),
                    PersonalMobile: getVal(raw, 'PERSONAL_MOBILE'),
                    OfficialMobile: getVal(raw, 'OFFICIAL_MOBILE'),
                    BloodGroup: getVal(raw, 'BLOOD_GROUP'),
                    Religion: getVal(raw, 'RELIGION'),
                    PanNo: getVal(raw, 'PAN_NO'),
                    AadharNo: getVal(raw, 'ADHAR_NO'),
                    PassportNo: getVal(raw, 'PASSPORT'),
                    SupervisorId: getVal(raw, 'SUPERVISOR_ID'),
                    ManagerId: getVal(raw, 'MANAGER_ID'),
                    HrStatus: getVal(raw, 'HR_STATUS'),
                    PayrollStatus: getVal(raw, 'PAYROLL_STATUS'),
                    PfApplicable: getVal(raw, 'PF_APPLICABLE'),
                    UanNo: getVal(raw, 'UAN_NO'),
                    EsiApplicable: getVal(raw, 'ESI_APPLICABLE'),
                    EsiNo: getVal(raw, 'ESI_NO'),
                    InsuranceNo: getVal(raw, 'MED_INS_NO'),
                    MobilePunch: getVal(raw, 'ROAMING_PUNCH'),
                    FacePunch: getVal(raw, 'FACE_RECOGNITION_STATUS'),
                    ResignDate: formatDate(getVal(raw, 'RESIGN_DATE')),
                    ConfirmationDate: formatDate(getVal(raw, 'CONFIRMATION_DATE')),
                    EmplId: getVal(raw, 'EMPLID'),
                    C_ADDRESS: getVal(raw, 'C_ADDRESS'),
                    C_STATE: getVal(raw, 'C_STATE'),
                    C_CITY: getVal(raw, 'C_CITY'),
                    C_PINCODE: getVal(raw, 'C_PINCODE'),
                    P_ADDRESS: getVal(raw, 'P_ADDRESS'),
                    P_STATE: getVal(raw, 'P_STATE'),
                    P_CITY: getVal(raw, 'P_CITY'),
                    P_PINCODE: getVal(raw, 'P_PINCODE'),
                    BANK_NAME: getVal(raw, 'BANK_NAME'),
                    BANK_BRANCH: getVal(raw, 'BANK_BRANCH'),
                    IFSC_CODE: getVal(raw, 'IFSC_CODE'),
                    ACCOUNT_NO: getVal(raw, 'ACCOUNT_NO'),
                    HrReason: getVal(raw, 'HR_REASON'),
                    Experience: getVal(raw, 'EXPERIENCE'),
                    ImgPath: getVal(raw, 'IMG_PATH')
                };

                console.log("MAPPED DATA:", mappedData); // Debug log

                setEmployeeData(mappedData);
                setActiveTab("Personal");
            } else {
                alert("No employee found with that Employee ID.");
            }
        } catch (error) {
            console.error("Detail Fetch Error:", error);
            alert("Failed to fetch details.");
        }
    };

    // Live Search for Suggestions
    const handleInputChange = async (e: any) => {
        const val = e.target.value;
        setSearchQuery(val);

        if (val.length > 2) {
            try {
                // Return keys: EmplId, FirstName, LastName, etc.
                const res = await axios.get(`http://localhost:5258/api/HRMS/search?searchInp=${val}&divCode=1`);
                if (res.data) {
                    setSuggestions(res.data);
                    setShowSuggestions(true);
                }
            } catch (err) {
                console.error("Suggestion Error", err);
            }
        } else {
            setSuggestions([]);
            setShowSuggestions(false);
        }
    };

    const handleSelectSuggestion = (emp: any) => {
        // Emp object from search API
        const id = emp.EmplId || emp.emplId;
        setSearchQuery(id); // Set ID in box
        setShowSuggestions(false);
        fetchEmployeeDetails(id); // Trigger details fetch
    };

    const handleEnter = () => {
        if (!searchQuery.trim()) return;
        fetchEmployeeDetails(searchQuery);
        setShowSuggestions(false);
    };

    return (
        <DashboardLayout>
            <Box className="erp-container">

                {/* ================= TOP HEADER ================= */}
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Employee Master (2.2.1)</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> Download User Manual
                    </button>
                </header>

                {/* ================= SEARCH BAR & SUMMARY ================= */}
                <div style={{ display: 'flex', gap: '20px', marginBottom: '20px', flexWrap: 'wrap' }}>
                    <Paper className="search-bar" style={{ flex: 1, marginBottom: 0 }}>
                        <div className="search-box">
                            <div className="search-icon" onClick={handleEnter} style={{ cursor: 'pointer' }}>
                                <SearchIcon />
                            </div>
                            <input
                                placeholder="Search User"
                                value={searchQuery}
                                onChange={handleInputChange}
                                onKeyDown={(e) => e.key === 'Enter' && handleEnter()}
                            />
                            {/* Suggestions Dropdown */}
                            {showSuggestions && suggestions.length > 0 && (
                                <Paper className="suggestions-dropdown" style={{
                                    position: 'absolute',
                                    top: '100%',
                                    left: 0,
                                    right: 0,
                                    zIndex: 10,
                                    maxHeight: '200px',
                                    overflowY: 'auto'
                                }}>
                                    {suggestions.map((s: any, idx) => (
                                        <div
                                            key={idx}
                                            className="suggestion-item"
                                            onClick={() => handleSelectSuggestion(s)}
                                            style={{ padding: '8px 12px', cursor: 'pointer', borderBottom: '1px solid #eee' }}
                                        >
                                            {/* Format: NAME - ID (Handle both Pascal and Camel case) */}
                                            {s.FirstName || s.firstName} {s.LastName || s.lastName} - {s.EmplId || s.emplId}
                                        </div>
                                    ))}
                                </Paper>
                            )}
                        </div>
                    </Paper>

                    {employeeData && (
                        <Paper style={{
                            padding: '12px 20px',
                            background: '#fff9c4',
                            border: '1px solid #ffd600',
                            borderRadius: '8px',
                            display: 'flex',
                            alignItems: 'center',
                            gap: '15px',
                            minWidth: '350px',
                            boxShadow: '0 2px 4px rgba(0,0,0,0.05)'
                        }}>
                            <div style={{ background: '#fbc02d', padding: '10px', borderRadius: '8px', color: 'white' }}>
                                <Settings size={28} />
                            </div>
                            <div>
                                <Typography variant="caption" sx={{ fontWeight: 700, color: '#856404', textTransform: 'uppercase', display: 'block', mb: 0.5 }}>
                                    Experience in this Company
                                </Typography>
                                <Typography variant="body2" sx={{ fontWeight: 600, color: '#1e293b' }}>
                                    {(() => {
                                        const exp = employeeData.Experience;
                                        // Check if exp has actual info (digits), else default
                                        const isValid = exp && /\d/.test(exp);
                                        return isValid ? exp : '0 Years 0 Months';
                                    })()} | Active - {employeeData.HrStatus === 'Y' ? 'Y' : 'N'} | HR - {employeeData.HrStatus === 'Y' ? 'Y' : 'N'}
                                </Typography>
                            </div>
                        </Paper>
                    )}
                </div>

                {/* ================= TABS ================= */}
                {/* ================= TABS ================= */}
                <div className="tab-bar">
                    {[
                        "Personal",
                        "Educational",
                        "Contact",
                        "Bank",
                        "Job Information",
                        "Compensation",
                        "Document",
                        "HR Approval",
                    ].map((tab) => {
                        const isDisabled = tab !== "Personal" && (!employeeData || !employeeData.EmplId);

                        return (
                            <button
                                key={tab}
                                disabled={isDisabled}
                                className={`tab-btn ${activeTab === tab ? "active" : ""} ${tab === "HR Approval" ? "hr" : ""}`}
                                onClick={() => !isDisabled && setActiveTab(tab)}
                                style={{
                                    opacity: isDisabled ? 0.5 : 1,
                                    cursor: isDisabled ? "not-allowed" : "pointer"
                                }}
                            >
                                {tab}
                            </button>
                        );
                    })}
                </div>

                {/* ================= TAB CONTENT ================= */}
                {activeTab === "Personal" && <Personal initialData={employeeData} onSuccess={(id) => fetchEmployeeDetails(id)} />}
                {activeTab === "Educational" && <Educational key={employeeData?.EmplId} initialData={employeeData} />}
                {activeTab === "Contact" && <Contact emplId={employeeData?.EmplId} divCode={employeeData?.DivCode || "1"} />}
                {activeTab === "Bank" && <Bank emplId={employeeData?.EmplId} divCode={employeeData?.DivCode || "1"} initialData={employeeData} />}
                {activeTab === "Job Information" && <JobInformation emplId={employeeData?.EmplId} divCode={employeeData?.DivCode || "1"} />}
                {activeTab === "Compensation" && <Placeholder name="Compensation" />}
                {activeTab === "Document" && <Document emplId={employeeData?.EmplId} divCode={String(employeeData?.DivCode || "1")} />}
                {activeTab === "HR Approval" && (
                    <HRApproval
                        emplId={employeeData?.EmplId}
                        divCode={employeeData?.DivCode || "1"}
                        initialData={employeeData}
                    />
                )}


            </Box>
        </DashboardLayout>
    );
}
