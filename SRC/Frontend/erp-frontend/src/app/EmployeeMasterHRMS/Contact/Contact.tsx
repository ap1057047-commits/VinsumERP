"use client";

import React, { useState, useEffect } from 'react';
import {
    Box, Grid, TextField, Typography, Button, Table, TableBody, TableCell,
    TableContainer, TableHead, TableRow, Paper, IconButton, Select, MenuItem,
    FormControl, InputLabel
} from '@mui/material';
import { Plus, Trash2, Edit3, Save, ChevronDown, ChevronUp } from "lucide-react";
import axios from 'axios';
import Swal from 'sweetalert2';

interface ContactProps {
    emplId: string;
    divCode: string;
    initialData?: any;
}

const Contact: React.FC<ContactProps> = ({ emplId, divCode, initialData }) => {
    const [contactInfo, setContactInfo] = useState({
        cAddress: '',
        cState: '',
        cCity: '',
        cPincode: '',
        pAddress: '',
        pState: '',
        pCity: '',
        pPincode: ''
    });

    const [familyDetails, setFamilyDetails] = useState<any[]>([]);
    const [referenceInfo, setReferenceInfo] = useState({
        relation: '',
        employeeId: '',
        referredBy: '',
        mobile: '',
        email: '',
        address: ''
    });

    useEffect(() => {
        if (emplId) {
            fetchOtherData();
        }
    }, [emplId]);

    // Helper to get value from object regardless of key casing or underscores
    const getVal = (obj: any, key: string) => {
        if (!obj) return '';
        const lowerKey = key.toLowerCase().replace(/_/g, '');
        const foundKey = Object.keys(obj).find(k => k.toLowerCase().replace(/_/g, '') === lowerKey);
        return foundKey ? obj[foundKey] : '';
    };

    const fetchOtherData = async () => {
        try {
            console.log("Fetching ALL contact data for EmplId:", emplId, "Div:", divCode);
            const [addressRes, familyRes, refRes] = await Promise.all([
                axios.get(`http://localhost:5258/api/HRMS/employee/details?emplId=${emplId}&divCode=${divCode}`),
                axios.get(`http://localhost:5258/api/HRMS/family?emplId=${emplId}&divCode=${divCode}`),
                axios.get(`http://localhost:5258/api/HRMS/employee-references?emplId=${emplId}&divCode=${divCode}`)
            ]);

            console.log("Address API Response:", addressRes.data);
            console.log("Family API Response:", familyRes.data);
            console.log("Reference API Response:", refRes.data);

            if (addressRes.data && addressRes.data.length > 0) {
                const raw = addressRes.data[0];
                setContactInfo({
                    cAddress: getVal(raw, 'cAddress') || getVal(raw, 'c_ADDRESS'),
                    cState: getVal(raw, 'cState') || getVal(raw, 'c_STATE'),
                    cCity: getVal(raw, 'cCity') || getVal(raw, 'c_CITY'),
                    cPincode: getVal(raw, 'cPincode') || getVal(raw, 'c_PINCODE'),
                    pAddress: getVal(raw, 'pAddress') || getVal(raw, 'p_ADDRESS'),
                    pState: getVal(raw, 'pState') || getVal(raw, 'p_STATE'),
                    pCity: getVal(raw, 'pCity') || getVal(raw, 'p_CITY'),
                    pPincode: getVal(raw, 'pPincode') || getVal(raw, 'p_PINCODE'),
                });
            }

            if (familyRes.data && Array.isArray(familyRes.data)) {
                const mappedFamily = familyRes.data.map((f: any) => ({
                    id: getVal(f, 'id'),
                    memberName: getVal(f, 'memberName') || getVal(f, 'member_NAME'),
                    relation: getVal(f, 'relation'),
                    aadhar: getVal(f, 'aadharNo') || getVal(f, 'aadhar_NO') || getVal(f, 'aadhar'),
                    pan: getVal(f, 'panNumber') || getVal(f, 'pan_NUMBER') || getVal(f, 'pan'),
                    mobile: getVal(f, 'mobNo') || getVal(f, 'mob_NO') || getVal(f, 'mobile'),
                    dob: getVal(f, 'dob') ? getVal(f, 'dob').split('T')[0] : '',
                    nominee: getVal(f, 'nominee'),
                    email: getVal(f, 'email')
                }));
                console.log("Normalized Family Details:", mappedFamily);
                setFamilyDetails(mappedFamily);
            }

            if (refRes.data && refRes.data.length > 0) {
                const r = refRes.data[0];
                const mappedRef = {
                    relation: getVal(r, 'relation'),
                    employeeId: getVal(r, 'referenceId') || getVal(r, 'reference_ID'),
                    referredBy: getVal(r, 'referedName') || getVal(r, 'refered_NAME') || getVal(r, 'referredBy'),
                    mobile: getVal(r, 'mobNo') || getVal(r, 'mob_NO') || getVal(r, 'mobile'),
                    email: getVal(r, 'emailId') || getVal(r, 'email_ID') || getVal(r, 'email'),
                    address: getVal(r, 'address')
                };
                console.log("Normalized Reference Info:", mappedRef);
                setReferenceInfo(mappedRef);
            }
        } catch (error) {
            console.error("Error fetching other contact data", error);
        }
    };

    const handleAddFamilyRow = () => {
        setFamilyDetails([...familyDetails, {
            memberName: '',
            relation: '',
            aadhar: '',
            pan: '',
            mobile: '',
            dob: '',
            nominee: '',
            email: ''
        }]);
    };

    const handleRemoveFamilyRow = (index: number) => {
        const updated = [...familyDetails];
        updated.splice(index, 1);
        setFamilyDetails(updated);
    };

    const handleFamilyChange = (index: number, field: string, value: any) => {
        const updated = [...familyDetails];
        updated[index][field] = value;
        setFamilyDetails(updated);
    };

    const handleSaveAll = async () => {
        if (!emplId) {
            Swal.fire('Warning', 'Please search/select an employee first.', 'warning');
            return;
        }

        // Validation Logic
        if (!contactInfo.cAddress || !contactInfo.cCity || !contactInfo.cPincode) {
            Swal.fire('Validation Error', 'Current Address, City and Pincode are required.', 'warning');
            return;
        }
        if (!/^\d{6}$/.test(contactInfo.cPincode)) {
            Swal.fire('Validation Error', 'Current Pincode must be 6 digits.', 'warning');
            return;
        }
        // Validate permanent address if copied or separately filled - simpler check for now just mandatory fields
        if (!contactInfo.pAddress || !contactInfo.pCity || !contactInfo.pPincode) {
            Swal.fire('Validation Error', 'Permanent Address, City and Pincode are required.', 'warning');
            return;
        }
        if (!/^\d{6}$/.test(contactInfo.pPincode)) {
            Swal.fire('Validation Error', 'Permanent Pincode must be 6 digits.', 'warning');
            return;
        }

        try {
            const addressPayload = {
                emplId,
                divCode: parseInt(divCode),
                updatedBy: 'Admin',
                ...contactInfo,
                cPincode: contactInfo.cPincode ? parseFloat(contactInfo.cPincode) : null,
                pPincode: contactInfo.pPincode ? parseFloat(contactInfo.pPincode) : null
            };

            const familyPayload = {
                emplId,
                divCode: parseInt(divCode),
                updatedBy: 'Admin',
                familyDetails: familyDetails.map(f => ({
                    id: f.id ? parseInt(f.id.toString()) : 0,
                    relation: f.relation || '',
                    memberName: f.memberName || '',
                    aadhar: (f.aadhar || '').toString(),
                    pan: (f.pan || '').toString(),
                    mobile: (f.mobile || '').toString(),
                    dob: f.dob && f.dob.trim() !== '' ? f.dob : null,
                    nominee: f.nominee || 'N',
                    email: f.email || ''
                }))
            };

            const referencePayload = {
                emplId,
                divCode: parseInt(divCode),
                updatedBy: 'Admin',
                reference: {
                    relation: referenceInfo.relation || '',
                    employeeId: (referenceInfo.employeeId || '').toString(),
                    referredBy: referenceInfo.referredBy || '',
                    mobile: (referenceInfo.mobile || '').toString(),
                    email: referenceInfo.email || '',
                    address: referenceInfo.address || ''
                }
            };

            await Promise.all([
                axios.post('http://localhost:5258/api/HRMS/contact-address-update', addressPayload),
                axios.post('http://localhost:5258/api/HRMS/contact-family-update', familyPayload),
                axios.post('http://localhost:5258/api/HRMS/contact-reference-update', referencePayload)
            ]);

            Swal.fire({
                icon: 'success',
                title: 'Success',
                text: 'Contact Information Updated Successfully!',
                timer: 2000,
                showConfirmButton: false
            });

            fetchOtherData();
        } catch (error) {
            console.error("Error saving contact data", error);
            const errorMsg = typeof error.response?.data === 'object'
                ? JSON.stringify(error.response?.data, null, 2)
                : (error.response?.data || error.message || 'Failed to update contact information');

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: errorMsg
            });
        }
    };

    return (
        <Box sx={{ p: 0 }}>
            {/* Address Information */}
            <Paper className="form-card" style={{ padding: '0px' }}>
                <div className="primary-header">
                    Contact Information
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                    </div>
                </div>
                <div style={{ padding: '20px' }}>
                    <Grid container spacing={2}>
                        <Grid item xs={12} md={6}>
                            <Typography variant="subtitle2" gutterBottom style={{ fontSize: '11px', fontWeight: 'bold', textTransform: 'uppercase', color: '#64748b' }}>Current Address</Typography>
                            <TextField
                                fullWidth
                                multiline
                                rows={2}
                                value={contactInfo.cAddress}
                                onChange={(e) => setContactInfo({ ...contactInfo, cAddress: e.target.value })}
                                size="small"
                            />
                            <Grid container spacing={1} sx={{ mt: 1 }}>
                                <Grid item xs={4}><TextField fullWidth label="State" size="small" value={contactInfo.cState} onChange={(e) => setContactInfo({ ...contactInfo, cState: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                                <Grid item xs={4}><TextField fullWidth label="City" size="small" value={contactInfo.cCity} onChange={(e) => setContactInfo({ ...contactInfo, cCity: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                                <Grid item xs={4}><TextField fullWidth label="Pincode" size="small" value={contactInfo.cPincode} onChange={(e) => setContactInfo({ ...contactInfo, cPincode: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                            </Grid>
                        </Grid>
                        <Grid item xs={12} md={6}>
                            <Typography variant="subtitle2" gutterBottom style={{ fontSize: '11px', fontWeight: 'bold', textTransform: 'uppercase', color: '#64748b' }}>Permanent Address</Typography>
                            <TextField
                                fullWidth
                                multiline
                                rows={2}
                                value={contactInfo.pAddress}
                                onChange={(e) => setContactInfo({ ...contactInfo, pAddress: e.target.value })}
                                size="small"
                            />
                            <Grid container spacing={1} sx={{ mt: 1 }}>
                                <Grid item xs={4}><TextField fullWidth label="State" size="small" value={contactInfo.pState} onChange={(e) => setContactInfo({ ...contactInfo, pState: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                                <Grid item xs={4}><TextField fullWidth label="City" size="small" value={contactInfo.pCity} onChange={(e) => setContactInfo({ ...contactInfo, pCity: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                                <Grid item xs={4}><TextField fullWidth label="Pincode" size="small" value={contactInfo.pPincode} onChange={(e) => setContactInfo({ ...contactInfo, pPincode: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                            </Grid>
                        </Grid>
                    </Grid>
                </div>
            </Paper>

            {/* Family Information */}
            <Paper className="form-card" style={{ padding: '0px', marginTop: '20px' }}>
                <div className="primary-header">
                    Family Information
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                    </div>
                </div>
                <div style={{ padding: '20px' }}>
                    <TableContainer>
                        <table className="custom-table" style={{ width: '100%', borderCollapse: 'collapse' }}>
                            <thead>
                                <tr>
                                    <th>Sr No</th>
                                    <th>Relation</th>
                                    <th>Member Name</th>
                                    <th>Aadhar No</th>
                                    <th>Pan No</th>
                                    <th>Mobile No</th>
                                    <th>DOB</th>
                                    <th>Nominee</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                {familyDetails.map((f, index) => (
                                    <tr key={index}>
                                        <td>{index + 1}</td>
                                        <td>
                                            <Select
                                                value={f.relation || ''}
                                                size="small"
                                                fullWidth
                                                onChange={(e) => handleFamilyChange(index, 'relation', e.target.value)}
                                            >
                                                <MenuItem value="Father">Father</MenuItem>
                                                <MenuItem value="Mother">Mother</MenuItem>
                                                <MenuItem value="Spouse">Spouse</MenuItem>
                                                <MenuItem value="Son">Son</MenuItem>
                                                <MenuItem value="Daughter">Daughter</MenuItem>
                                            </Select>
                                        </td>
                                        <td><TextField size="small" fullWidth value={f.memberName || ''} onChange={(e) => handleFamilyChange(index, 'memberName', e.target.value)} /></td>
                                        <td><TextField size="small" fullWidth value={f.aadhar || ''} onChange={(e) => handleFamilyChange(index, 'aadhar', e.target.value)} /></td>
                                        <td><TextField size="small" fullWidth value={f.pan || ''} onChange={(e) => handleFamilyChange(index, 'pan', e.target.value)} /></td>
                                        <td><TextField size="small" fullWidth value={f.mobile || ''} onChange={(e) => handleFamilyChange(index, 'mobile', e.target.value)} /></td>
                                        <td><TextField type="date" size="small" fullWidth value={f.dob || ''} onChange={(e) => handleFamilyChange(index, 'dob', e.target.value)} InputLabelProps={{ shrink: true }} /></td>
                                        <td>
                                            <Select value={f.nominee || ''} size="small" fullWidth onChange={(e) => handleFamilyChange(index, 'nominee', e.target.value)}>
                                                <MenuItem value="Y">Yes</MenuItem>
                                                <MenuItem value="N">No</MenuItem>
                                            </Select>
                                        </td>
                                        <td>
                                            <IconButton onClick={() => handleRemoveFamilyRow(index)} color="error">
                                                <Trash2 size={16} />
                                            </IconButton>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </TableContainer>
                    <div style={{ marginTop: '10px' }}>
                        <button className="manual-btn" onClick={handleAddFamilyRow}>
                            <Plus size={14} style={{ marginRight: '5px' }} /> Add Row
                        </button>
                    </div>
                </div>
            </Paper>

            {/* Reference Information */}
            <Paper className="form-card" style={{ padding: '0px', marginTop: '20px' }}>
                <div className="primary-header">
                    Reference Information
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                    </div>
                </div>
                <div style={{ padding: '20px' }}>
                    <Grid container spacing={2}>
                        <Grid item xs={12} md={4}>
                            <FormControl fullWidth size="small">
                                <InputLabel shrink>Relationship</InputLabel>
                                <Select label="Relationship" value={referenceInfo.relation} onChange={(e) => setReferenceInfo({ ...referenceInfo, relation: e.target.value })}>
                                    <MenuItem value="Friend">Friend</MenuItem>
                                    <MenuItem value="Colleague">Colleague</MenuItem>
                                    <MenuItem value="Family">Family</MenuItem>
                                </Select>
                            </FormControl>
                        </Grid>
                        <Grid item xs={12} md={4}><TextField fullWidth label="Employee Id" size="small" value={referenceInfo.employeeId} onChange={(e) => setReferenceInfo({ ...referenceInfo, employeeId: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                        <Grid item xs={12} md={4}><TextField fullWidth label="Referred By" size="small" value={referenceInfo.referredBy} onChange={(e) => setReferenceInfo({ ...referenceInfo, referredBy: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                        <Grid item xs={12} md={4}><TextField fullWidth label="Mobile No" size="small" value={referenceInfo.mobile} onChange={(e) => setReferenceInfo({ ...referenceInfo, mobile: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                        <Grid item xs={12} md={4}><TextField fullWidth label="Email Id" size="small" value={referenceInfo.email} onChange={(e) => setReferenceInfo({ ...referenceInfo, email: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                        <Grid item xs={12}><TextField fullWidth multiline rows={2} label="Reference Address" value={referenceInfo.address} onChange={(e) => setReferenceInfo({ ...referenceInfo, address: e.target.value })} InputLabelProps={{ shrink: true }} /></Grid>
                    </Grid>
                </div>
            </Paper>

            <div className="action-bar">
                <button className="update-btn" onClick={handleSaveAll}>
                    <Edit3 size={16} /> Save Contact Info
                </button>
            </div>
        </Box>
    );
};

export default Contact;
