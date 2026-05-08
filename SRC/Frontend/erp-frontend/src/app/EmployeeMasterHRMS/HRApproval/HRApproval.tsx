"use client";

import React, { useState, useEffect } from 'react';
import {
    Box,
    Typography,
    Paper,
    Grid,
    TextField,
    MenuItem,
    Button,
    CircularProgress
} from '@mui/material';
import { Save, RotateCcw } from "lucide-react";
import axios from 'axios';
import Swal from 'sweetalert2';

interface HRApprovalProps {
    emplId: string;
    divCode: string;
    initialData?: any;
}

// Helper Component for consistency with Personal.tsx
function Field({ label, select = false, type = "text", name, value, onChange, children, disabled = false, multiline = false, rows = 1 }: any) {
    return (
        <div className="field-box">
            <label>{label}</label>
            <TextField
                size="small"
                fullWidth
                select={select}
                type={type}
                name={name}
                value={value}
                onChange={onChange}
                disabled={disabled}
                multiline={multiline}
                rows={rows}
                InputLabelProps={{ shrink: true }}
            >
                {select ? (children ? children : <MenuItem value="">Select</MenuItem>) : null}
            </TextField>
        </div>
    );
}

const HRApproval: React.FC<HRApprovalProps> = ({ emplId, divCode, initialData }) => {
    const [loading, setLoading] = useState(false);
    const [formData, setFormData] = useState({
        HrStatus: 'Active',
        PayrollStatus: 'Y',
        HrReason: ''
    });

    useEffect(() => {
        if (initialData) {
            setFormData({
                HrStatus: initialData.HrStatus || 'Active',
                PayrollStatus: initialData.PayrollStatus || 'Y',
                HrReason: initialData.HrReason || ''
            });
        }
    }, [initialData]);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleSubmit = async () => {
        if (!emplId || !divCode) {
            Swal.fire('Warning', 'No employee selected', 'warning');
            return;
        }

        if (!formData.HrStatus) {
            Swal.fire('Validation Error', 'HR Status is required.', 'warning');
            return;
        }
        if (!formData.PayrollStatus) {
            Swal.fire('Validation Error', 'Payroll Status is required.', 'warning');
            return;
        }

        setLoading(true);
        try {
            const data = new FormData();
            data.append("EmplId", emplId);
            data.append("DivCode", String(divCode));
            data.append("HrStatus", formData.HrStatus);
            data.append("PayrollStatus", formData.PayrollStatus);
            data.append("HrReason", formData.HrReason);

            const res = await axios.post(`http://localhost:5258/api/HRMS/update-personal`, data, {
                headers: { "Content-Type": "multipart/form-data" },
            });

            if (res.status === 200) {
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: 'HR Approval Status Updated Successfully!',
                    timer: 2000,
                    showConfirmButton: false
                });
            } else {
                Swal.fire('Error', 'Update Failed', 'error');
            }
        } catch (error: any) {
            console.error("Approval Update Error:", error);
            Swal.fire('Error', error.response?.data || error.message, 'error');
        } finally {
            setLoading(false);
        }
    };

    const handleClear = () => {
        setFormData({
            HrStatus: initialData?.HrStatus || 'Active',
            PayrollStatus: initialData?.PayrollStatus || 'Y',
            HrReason: initialData?.HrReason || ''
        });
    };

    return (
        <Box sx={{ p: 0 }}>
            <Paper className="form-card" sx={{ borderRadius: '0 8px 8px 8px', overflow: 'hidden' }}>
                <div className="primary-header">
                    Approvals
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>-</button>
                    </div>
                </div>

                <Box sx={{ p: 3 }}>
                    <Grid container spacing={3}>
                        <Grid size={{ xs: 12, md: 4 }}>
                            <Field
                                label="HR Status"
                                select
                                name="HrStatus"
                                value={formData.HrStatus}
                                onChange={handleChange}
                            >
                                <MenuItem value="Y">Active</MenuItem>
                                <MenuItem value="R">Resigned</MenuItem>
                                <MenuItem value="L">Long Absentee</MenuItem>
                                <MenuItem value="T">Terminate</MenuItem>
                            </Field>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <Field
                                label="Payroll Status"
                                select
                                name="PayrollStatus"
                                value={formData.PayrollStatus}
                                onChange={handleChange}
                            >
                                <MenuItem value="Y">Active</MenuItem>
                                <MenuItem value="N">On Hold</MenuItem>
                            </Field>
                        </Grid>

                        {/* <Grid size={{ xs: 12 }}>
                            <Field
                                label="Approval Remarks / Reason"
                                multiline
                                rows={3}
                                name="HrReason"
                                value={formData.HrReason}
                                onChange={handleChange}
                            />
                        </Grid> */}
                    </Grid>

                    <div className="action-bar" style={{ marginTop: '30px' }}>
                        <button className="update-btn" onClick={handleSubmit} disabled={loading}>
                            {loading ? <CircularProgress size={16} color="inherit" /> : <Save size={16} />} Save
                        </button>
                        <button className="clear-btn" onClick={handleClear}>
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Box>
            </Paper>
        </Box>
    );
};

export default HRApproval;
