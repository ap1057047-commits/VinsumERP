"use client";
import React, { useState, useEffect } from "react";
import {
    Download, Info, Save, RotateCcw, Check, Mail, Lock
} from "lucide-react";
import { Paper, TextField, MenuItem, Button } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from "sweetalert2";
import DashboardLayout from "@/components/DashboardLayout";

// --- API Config ---
const API_URL = "http://localhost:5258/api/HRMS/Resignation";

// --- Types ---
interface ResignationInfo {
    employeeName: string;
    designation: string; // Position
    department: string;
    managerName: string;
    joinDate: string;
    businessUnit: string;
    personalEmail: string;
    // Status flags
    hodApprove: boolean;
    hodReject: boolean;
    hrApprove: boolean;
    hrReject: boolean;
}

export default function ResignationPage() {
    const [loading, setLoading] = useState(false);

    // Employee Info (Read Only)
    const [info, setInfo] = useState<ResignationInfo>({
        employeeName: "",
        designation: "",
        department: "",
        managerName: "",
        joinDate: "",
        businessUnit: "",
        personalEmail: "",
        hodApprove: false,
        hodReject: false,
        hrApprove: false,
        hrReject: false
    });

    // Form Data
    const [formData, setFormData] = useState({
        noticePeriod: 30,
        resignType: "Resignation", // Default
        resignDate: new Date().toISOString().split('T')[0],
        lastWorkingDate: "", // To be calculated or manual
        reason: "",
        suggestion: "",
        otp: ""
    });

    // State for OTP
    const [otpSent, setOtpSent] = useState(false);
    const [verifying, setVerifying] = useState(false);

    useEffect(() => {
        fetchInfo();
    }, []);

    // Auto-Calculate Last Working Date when Resign Date or Notice Period changes
    useEffect(() => {
        if (formData.resignDate && formData.noticePeriod) {
            const date = new Date(formData.resignDate);
            date.setDate(date.getDate() + Number(formData.noticePeriod));
            setFormData(prev => ({ ...prev, lastWorkingDate: date.toISOString().split('T')[0] }));
        }
    }, [formData.resignDate, formData.noticePeriod]);

    const fetchInfo = async () => {
        try {
            setLoading(true);
            const res = await axios.get(`${API_URL}/info`);
            if (res.data) {
                setInfo({
                    employeeName: res.data.employeeName || "",
                    designation: res.data.position || "",
                    department: res.data.department || "",
                    managerName: res.data.managerName || "",
                    joinDate: res.data.joinDate || "",
                    businessUnit: res.data.businessUnit || "",
                    personalEmail: res.data.personalEmail || "",
                    hodApprove: res.data.hodApprove,
                    hodReject: res.data.hodReject,
                    hrApprove: res.data.hrApprove,
                    hrReject: res.data.hrReject
                });
            }
        } catch (error) {
            console.error("Fetch Info Error:", error);
            Swal.fire("Error", "Failed to load employee details", "error");
        } finally {
            setLoading(false);
        }
    };

    const handleSendOtp = async () => {
        if (!info.personalEmail) {
            Swal.fire("Error", "Personal Email not found in records.", "error");
            return;
        }

        try {
            setVerifying(true);
            const res = await axios.post(`${API_URL}/verify-email`, { emailId: info.personalEmail });
            // API returns string message or success
            Swal.fire("OTP Sent", typeof res.data === 'string' ? res.data : "OTP sent to your email.", "success");
            setOtpSent(true);
        } catch (error: any) {
            console.error("OTP Error:", error);
            Swal.fire("Error", error.response?.data || "Failed to send OTP", "error");
        } finally {
            setVerifying(false);
        }
    };

    const handleSubmit = async () => {
        if (!formData.reason || !formData.otp) {
            Swal.fire("Warning", "Please provide reason and verify OTP.", "warning");
            return;
        }

        try {
            setLoading(true);
            const payload = {
                NoticePeriod: formData.noticePeriod,
                ResignType: formData.resignType,
                ResignDate: formData.resignDate,
                LastWorkingDate: formData.lastWorkingDate,
                Reason: formData.reason,
                Suggestion: formData.suggestion,
                Otp: formData.otp,
                EmailId: info.personalEmail
            };

            const res = await axios.post(`${API_URL}/submit`, payload);
            Swal.fire("Success", typeof res.data === 'string' ? res.data : "Resignation Submitted Successfully", "success");

            // Optionally disable form or redirect

        } catch (error: any) {
            console.error("Submit Error:", error);
            Swal.fire("Error", error.response?.data || "Submission Failed", "error");
        } finally {
            setLoading(false);
        }
    };

    const handleClear = () => {
        setFormData({
            noticePeriod: 30,
            resignType: "Resignation",
            resignDate: new Date().toISOString().split('T')[0],
            lastWorkingDate: "",
            reason: "",
            suggestion: "",
            otp: ""
        });
        setOtpSent(false);
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Resignation (2.2.1)</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> Download User Manual
                    </button>
                </header>

                <Paper className="form-card no-padding">
                    <div className="primary-header grey-header">
                        Primary Information
                        <div className="header-actions">
                            <span className="minimize-btn">_</span>
                        </div>
                    </div>

                    <div className="form-section-content padded">
                        <div style={{ textAlign: 'center', fontWeight: 'bold', fontSize: '18px', marginBottom: '20px', color: '#444' }}>
                            Resignation Form
                        </div>

                        <div className="form-row three-col">
                            <Field label="Business Unit" value={info.businessUnit} disabled />
                            <Field label="Department" value={info.department} disabled />
                            <Field label="Manager Name" value={info.managerName} disabled />
                        </div>

                        <div className="form-row six-col" style={{ marginTop: '10px' }}>
                            <Field label="Notice Period" select value={formData.noticePeriod} onChange={(e: any) => setFormData({ ...formData, noticePeriod: Number(e.target.value) })}>
                                <MenuItem value={30}>30 Day</MenuItem>
                                <MenuItem value={60}>60 Day</MenuItem>
                                <MenuItem value={90}>90 Day</MenuItem>
                            </Field>
                            <Field label="Resign Type" select value={formData.resignType} onChange={(e: any) => setFormData({ ...formData, resignType: e.target.value })}>
                                <MenuItem value="Resignation">Normal Resign</MenuItem>
                                <MenuItem value="Termination">Termination</MenuItem>
                                <MenuItem value="Absconding">Absconding</MenuItem>
                            </Field>
                            <Field label="Join Date" value={info.joinDate} disabled />
                            <Field label="Resign Date" type="date" value={formData.resignDate} onChange={(e: any) => setFormData({ ...formData, resignDate: e.target.value })} />
                            <Field label="Last Date" type="date" value={formData.lastWorkingDate} disabled />
                            <Field label="Enter Otp" value={formData.otp} onChange={(e: any) => setFormData({ ...formData, otp: e.target.value })} placeholder="Enter your OTP" />
                        </div>

                        {/* Resignation Letter Section */}
                        <div className="letter-box">
                            <div className="letter-header">Resignation Letter</div>
                            <div className="letter-content">
                                <p>Dear {info.managerName.split(' (')[0] || "Manager"},</p>
                                <p>
                                    I am writing to formally resign from my position as <strong>{info.designation || "[Position]"}</strong> at <strong>{info.businessUnit || "[Business Unit]"}</strong>, effective <strong>{formData.resignDate || "[Resignation Date]"}</strong>.
                                    I want to thank you for the opportunity to work with the team and contribute to the success of the company.
                                    During my time here, I have gained valuable experience, and I appreciate the support and guidance I have received.
                                    Please let me know how I can help in transitioning my responsibilities.
                                    I hope to make this transition as smooth as possible. Thank you again for the opportunity.
                                </p>
                                <div className="form-row two-col" style={{ marginTop: '20px' }}>
                                    <div className="field-box">
                                        <label>Reason</label>
                                        <textarea
                                            value={formData.reason}
                                            onChange={(e) => setFormData({ ...formData, reason: e.target.value })}
                                            placeholder="Enter reason..."
                                            style={{ width: '100%', height: '80px', padding: '8px', border: '1px solid #ccc', borderRadius: '4px' }}
                                        />
                                    </div>
                                    <div className="field-box">
                                        <label>Any Suggestions</label>
                                        <textarea
                                            value={formData.suggestion}
                                            onChange={(e) => setFormData({ ...formData, suggestion: e.target.value })}
                                            placeholder="Enter suggestions..."
                                            style={{ width: '100%', height: '80px', padding: '8px', border: '1px solid #ccc', borderRadius: '4px' }}
                                        />
                                    </div>
                                </div>
                                <p style={{ marginTop: '20px' }}>
                                    Thanks,<br />
                                    <strong>{info.employeeName}</strong>
                                </p>
                            </div>
                        </div>

                        {/* Email Verification Row */}
                        <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', marginTop: '30px', border: '1px solid #eee', padding: '20px', borderRadius: '8px' }}>
                            <label style={{ fontSize: '13px', fontWeight: 'bold', marginBottom: '10px' }}>Enter Email ID</label>
                            <div style={{ display: 'flex', gap: '10px', width: '100%', maxWidth: '600px' }}>
                                <input
                                    type="text"
                                    value={info.personalEmail}
                                    readOnly
                                    style={{ flex: 1, padding: '8px', border: '1px solid #ccc', borderRadius: '4px', backgroundColor: '#f9f9f9' }}
                                />
                                <button className="submit-btn" style={{ backgroundColor: '#dc3545', minWidth: '100px' }} onClick={handleSendOtp}>
                                    <Check size={14} /> {otpSent ? "Resend" : "Submit"}
                                </button>
                                <button className="clear-btn" style={{ backgroundColor: '#0d6efd', minWidth: '100px' }} onClick={handleClear}>
                                    <RotateCcw size={14} /> Clear
                                </button>
                            </div>
                        </div>

                        <div className="action-bar" style={{ justifyContent: 'center', marginTop: '20px' }}>
                            <button className="submit-btn" style={{ backgroundColor: '#dc3545' }} onClick={handleSubmit}>
                                <Check size={16} /> Submit
                            </button>
                            <button className="clear-btn" style={{ backgroundColor: '#0d6efd' }} onClick={handleClear}>
                                <RotateCcw size={16} /> Clear
                            </button>
                        </div>
                    </div>
                </Paper>

                {/* Status Section */}
                <Paper className="form-card no-padding" style={{ marginTop: '20px' }}>
                    <div className="primary-header grey-header">
                        Status
                        <div className="header-actions">
                            <span className="minimize-btn">_</span>
                        </div>
                    </div>
                    <div className="padded" style={{ display: 'flex', gap: '30px', padding: '20px' }}>
                        <StatusCheck label="Hod Approve" checked={info.hodApprove} />
                        <StatusCheck label="Hod Reject" checked={info.hodReject} />
                        <StatusCheck label="Hr Approve" checked={info.hrApprove} />
                        <StatusCheck label="Hr Reject" checked={info.hrReject} />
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
                InputLabelProps={{ shrink: true }}
                sx={{
                    "& .MuiInputBase-input.Mui-disabled": {
                        WebkitTextFillColor: "#444",
                        backgroundColor: "#f0f0f0"
                    }
                }}
            >
                {select ? children : null}
            </TextField>
        </div>
    );
}

function StatusCheck({ label, checked }: { label: string, checked: boolean }) {
    return (
        <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
            <span style={{ fontSize: '13px', fontWeight: 'bold' }}>{label}</span>
            <input type="checkbox" checked={checked} readOnly style={{ width: '16px', height: '16px' }} />
        </div>
    );
}
