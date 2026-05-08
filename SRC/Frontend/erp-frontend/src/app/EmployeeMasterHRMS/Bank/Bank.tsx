"use client";

import React, { useState, useEffect } from 'react';
import {
    Box,
    Grid,
    TextField,
    Typography,
    Button,
    Paper,
    IconButton,
    InputAdornment,
    CircularProgress
} from '@mui/material';
import { Search, Save, Edit3 } from "lucide-react";
import axios from 'axios';
import Swal from 'sweetalert2';

interface BankProps {
    emplId: string;
    divCode: string;
    initialData?: any;
}

const Bank: React.FC<BankProps> = ({ emplId, divCode, initialData }) => {
    const [bankInfo, setBankInfo] = useState({
        bankName: '',
        bankBranch: '',
        ifscCode: '',
        accountNumber: ''
    });
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        if (initialData) {
            setBankInfo({
                bankName: initialData.BANK_NAME || initialData.bankName || '',
                bankBranch: initialData.BANK_BRANCH || initialData.bankBranch || '',
                ifscCode: initialData.IFSC_CODE || initialData.ifscCode || '',
                accountNumber: initialData.ACCOUNT_NO || initialData.accountNumber || ''
            });
        }
    }, [initialData]);

    const handleIfscLookup = async () => {
        if (!bankInfo.ifscCode) {
            Swal.fire('Error', 'Please enter an IFSC code', 'error');
            return;
        }

        setLoading(true);
        try {
            // Try backend proxy first
            const res = await axios.get(`http://localhost:5258/api/HRMS/ifsc-lookup/${bankInfo.ifscCode}`);
            if (res.data) {
                setBankInfo({
                    ...bankInfo,
                    bankName: res.data.BANK || '',
                    bankBranch: res.data.BRANCH || ''
                });
            }
        } catch (error: any) {
            console.warn("Backend IFSC Lookup failed, trying direct lookup...", error);
            try {
                // Fallback: Call Razorpay directly from frontend
                const directRes = await axios.get(`https://ifsc.razorpay.com/${bankInfo.ifscCode}`);
                if (directRes.data) {
                    setBankInfo({
                        ...bankInfo,
                        bankName: directRes.data.BANK || '',
                        bankBranch: directRes.data.BRANCH || ''
                    });
                }
            } catch (directError: any) {
                console.error("Direct IFSC Lookup Error:", directError);
                const errorMsg = directError.response?.data || directError.message || 'Invalid IFSC Code or Service Unavailable';
                Swal.fire('Error', errorMsg, 'error');
            }
        } finally {
            setLoading(false);
        }
    };

    const handleSave = async () => {
        try {
            const payload = {
                emplId,
                divCode: parseInt(divCode),
                updatedBy: 'Admin',
                ...bankInfo
            };

            await axios.post('http://localhost:5258/api/HRMS/bank-update', payload);

            Swal.fire({
                icon: 'success',
                title: 'Success',
                text: 'Bank Information Updated Successfully!',
                timer: 2000,
                showConfirmButton: false
            });

            // Clear the form after successful update
            setBankInfo({
                bankName: '',
                bankBranch: '',
                ifscCode: '',
                accountNumber: ''
            });
        } catch (error: any) {
            console.error("Error saving bank data", error);
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: error.response?.data || 'Failed to update bank information'
            });
        }
    };

    return (
        <Box sx={{ p: 0 }}>
            <Paper className="form-card" style={{ padding: '0px' }}>
                <div className="primary-header">
                    Bank Information Details
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                    </div>
                </div>
                <div style={{ padding: '20px' }}>
                    <Grid container spacing={3}>
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TextField
                                fullWidth
                                label="IFSC Code"
                                variant="outlined"
                                value={bankInfo.ifscCode}
                                size="small"
                                onChange={(e) => setBankInfo({ ...bankInfo, ifscCode: e.target.value.toUpperCase() })}
                                InputLabelProps={{ shrink: true }}
                                InputProps={{
                                    endAdornment: (
                                        <InputAdornment position="end">
                                            <IconButton onClick={handleIfscLookup} disabled={loading} color="primary" size="small">
                                                {loading ? <CircularProgress size={20} /> : <Search size={18} />}
                                            </IconButton>
                                        </InputAdornment>
                                    )
                                }}
                            />
                        </Grid>
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TextField
                                fullWidth
                                label="Bank Name"
                                variant="outlined"
                                size="small"
                                value={bankInfo.bankName}
                                InputProps={{ readOnly: true }}
                                InputLabelProps={{ shrink: true }}
                                sx={{ backgroundColor: '#f9f9f9' }}
                            />
                        </Grid>
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TextField
                                fullWidth
                                label="Bank Branch"
                                variant="outlined"
                                size="small"
                                value={bankInfo.bankBranch}
                                InputProps={{ readOnly: true }}
                                InputLabelProps={{ shrink: true }}
                                sx={{ backgroundColor: '#f9f9f9' }}
                            />
                        </Grid>
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TextField
                                fullWidth
                                label="Account Number"
                                variant="outlined"
                                size="small"
                                value={bankInfo.accountNumber}
                                onChange={(e) => setBankInfo({ ...bankInfo, accountNumber: e.target.value })}
                                InputLabelProps={{ shrink: true }}
                            />
                        </Grid>
                    </Grid>

                    <div className="action-bar">
                        <button className="update-btn" onClick={handleSave}>
                            <Edit3 size={16} /> Save Bank Info
                        </button>
                    </div>
                </div>
            </Paper>
        </Box>
    );
};

export default Bank;
