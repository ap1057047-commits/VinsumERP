"use client";

import React, { useState, useEffect } from 'react';
import {
    Box, Grid, TextField, Button, Typography, MenuItem,
    Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper,
    CircularProgress
} from '@mui/material';
import { Edit3, History } from "lucide-react";
import Swal from "sweetalert2";
import axios from 'axios';

interface JobInformationProps {
    emplId: string;
    divCode: string;
}

const JobInformation: React.FC<JobInformationProps> = ({ emplId, divCode }) => {
    const [loading, setLoading] = useState(false);

    // Master Lists
    const [branches, setBranches] = useState<any[]>([]);
    const [categories, setCategories] = useState<any[]>([]);
    const [departments, setDepartments] = useState<any[]>([]);
    const [jobFunctions, setJobFunctions] = useState<any[]>([]);
    const [roles, setRoles] = useState<any[]>([]);
    const [shifts, setShifts] = useState<any[]>([]);

    // Job Info State (New/Update)
    const [jobInfo, setJobInfo] = useState({
        branchCode: '',
        catCode: '',
        deptCode: '',
        jobFunctionId: '',
        roleId: '',
        shiftId: ''
    });

    // Job History
    const [jobHistory, setJobHistory] = useState<any[]>([]);

    // Initial Load: Masters & History
    useEffect(() => {
        const fetchMasters = async () => {
            try {
                const [
                    branchRes, catRes, deptRes, funcRes, roleRes, shiftRes
                ] = await Promise.all([
                    axios.get(`http://localhost:5258/api/HRMS/branches?divCode=${divCode}`),
                    axios.get(`http://localhost:5258/api/HRMS/CategoryMaster?divCode=${divCode}`),
                    axios.get(`http://localhost:5258/api/HRMS/DepartmentMaster?divCode=${divCode}`),
                    axios.get(`http://localhost:5258/api/HRMS/JobFunctionMaster?divCode=${divCode}`),
                    axios.get(`http://localhost:5258/api/HRMS/RoleFunctionMaster?divCode=${divCode}`),
                    axios.get(`http://localhost:5258/api/HRMS/ShiftMaster?divCode=${divCode}`)
                ]);

                console.log("Branches Master:", branchRes.data);
                console.log("Categories Master:", catRes.data);

                setBranches(branchRes.data || []);
                setCategories(catRes.data || []);
                setDepartments(deptRes.data || []);
                setJobFunctions(funcRes.data || []);
                setRoles(roleRes.data || []);
                setShifts(shiftRes.data || []);

            } catch (error) {
                console.error("Error fetching masters:", error);
            }
        };

        if (divCode) {
            console.log("Fetching for DivCode:", divCode, "EmplId:", emplId);
            fetchMasters();
            fetchJobHistory();
        }
    }, [divCode, emplId]);

    const fetchJobHistory = async () => {
        try {
            const res = await axios.get(`http://localhost:5258/api/HRMS/job-data?emplId=${emplId}&divCode=${divCode}`);
            const data = res.data;

            // Backend returns a single object if current, getting history logic might differ
            // Wait, HRMSController.GetJobData usually returns the single *current* record or list?
            // Checking the handler: It returns a SINGLE JobDataDto
            // So for now, we only show Current info in history? 
            // Actually, the requirement was "Job History". 
            // If the endpoint only returns current, we might need a new endpoint for history.
            // But let's assume for now we populate the Form with this data.

            if (Array.isArray(data) && data.length > 0) {
                // Value helper
                const v = (val: any) => val ? String(val).trim() : '';

                // Normalize Data Keys (handle inconsistent casing from backend)
                const cleanData = data.map((item: any) => {
                    const get = (k: string) => {
                        const key = Object.keys(item).find(x => x.toLowerCase() === k.toLowerCase());
                        return key ? v(item[key]) : '';
                    };
                    return {
                        BRANCH_CODE: get('BRANCH_CODE'),
                        CAT_CODE: get('CAT_CODE'),
                        DEPT_CODE: get('DEPT_CODE'),
                        JOB_FUNCTION_ID: get('JOB_FUNCTION_ID'),
                        ROLE_ID: get('ROLE_ID'),
                        SHIFT_ID: get('SHIFT_ID')
                    };
                });

                const latest = cleanData[0];
                console.log("Normalized Job Data:", latest);

                setJobInfo({
                    branchCode: latest.BRANCH_CODE,
                    catCode: latest.CAT_CODE,
                    deptCode: latest.DEPT_CODE,
                    jobFunctionId: latest.JOB_FUNCTION_ID,
                    roleId: latest.ROLE_ID,
                    shiftId: latest.SHIFT_ID
                });
                setJobHistory(cleanData);
            } else {
                setJobHistory([]);
            }

        } catch (error) {
            console.error("Error fetching job info:", error);
        }
    };

    const handleUpdate = async () => {
        if (!emplId || !divCode) {
            Swal.fire('Error', 'Missing Employee ID or Div Code', 'error');
            return;
        }

        setLoading(true);
        try {
            const payload = {
                emplId: emplId,
                divCode: parseInt(divCode),
                updatedBy: 'Admin', // stored in session or static
                branchCode: jobInfo.branchCode,
                catCode: jobInfo.catCode,
                deptCode: jobInfo.deptCode,
                jobFunctionId: jobInfo.jobFunctionId,
                roleId: jobInfo.roleId,
                shiftId: jobInfo.shiftId // sending ID, backend puts in SHIFT_NAME col?
            };

            const res = await axios.post(`http://localhost:5258/api/HRMS/job-update`, payload);

            Swal.fire('Success', res.data || 'Job Info Updated', 'success');
            fetchJobHistory(); // Refresh
        } catch (error: any) {
            console.error("Update Error:", error);
            let msg = 'Update Failed';

            if (error.response?.data) {
                if (typeof error.response.data === 'string') {
                    msg = error.response.data;
                } else if (typeof error.response.data === 'object') {
                    // Flatten validation errors
                    if (error.response.data.errors) {
                        msg = Object.values(error.response.data.errors).flat().join('\n');
                    } else {
                        msg = JSON.stringify(error.response.data);
                    }
                }
            } else if (error.message) {
                msg = error.message;
            }

            Swal.fire('Error', msg, 'error');
        } finally {
            setLoading(false);
        }
    };

    return (
        <Box sx={{ p: 0 }}>
            <Paper className="form-card" style={{ padding: '0px' }}>
                <div className="primary-header">
                    Job Information
                    <div style={{ display: 'flex', gap: '5px' }}>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                        <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                    </div>
                </div>
                <div style={{ padding: '20px' }}>
                    <Grid container spacing={3}>
                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Branch"
                                value={jobInfo.branchCode}
                                onChange={(e) => setJobInfo({ ...jobInfo, branchCode: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {branches.map((b: any) => (
                                    <MenuItem key={b.value || b.Value} value={b.value || b.Value}>
                                        {b.text || b.Text}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Category"
                                value={jobInfo.catCode}
                                onChange={(e) => setJobInfo({ ...jobInfo, catCode: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {categories.map((c: any) => (
                                    <MenuItem key={c.catId} value={String(c.catId)}>
                                        {c.catName}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Department"
                                value={jobInfo.deptCode}
                                onChange={(e) => setJobInfo({ ...jobInfo, deptCode: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {departments.map((d: any) => (
                                    <MenuItem key={d.deptId} value={String(d.deptId)}>
                                        {d.deptName}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Job Function"
                                value={jobInfo.jobFunctionId}
                                onChange={(e) => setJobInfo({ ...jobInfo, jobFunctionId: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {jobFunctions.map((f: any) => (
                                    <MenuItem key={f.functionId} value={String(f.functionId)}>
                                        {f.functionName}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Role"
                                value={jobInfo.roleId}
                                onChange={(e) => setJobInfo({ ...jobInfo, roleId: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {roles.map((r: any) => (
                                    <MenuItem key={r.roleId} value={String(r.roleId)}>
                                        {r.roleName}
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>

                        <Grid size={{ xs: 12, md: 4 }}>
                            <TextField
                                select
                                fullWidth
                                label="Shift"
                                value={jobInfo.shiftId}
                                onChange={(e) => setJobInfo({ ...jobInfo, shiftId: e.target.value })}
                                size="small"
                                InputLabelProps={{ shrink: true }}
                            >
                                {shifts.map((s: any) => (
                                    <MenuItem key={s.shiftId} value={String(s.shiftId)}>
                                        {s.shiftName} ({s.startTime}-{s.endTime})
                                    </MenuItem>
                                ))}
                            </TextField>
                        </Grid>
                    </Grid>

                    <div className="action-bar">
                        <button className="update-btn" onClick={handleUpdate}>
                            <Edit3 size={16} /> Save Job Info
                        </button>
                    </div>
                </div>
            </Paper>

            {/* History Table */}
            <Paper className="form-card" style={{ padding: '0px', marginTop: '20px' }}>
                <div className="primary-header">
                    <History size={18} style={{ marginRight: '8px' }} /> Job History (Latest)
                </div>
                <div style={{ padding: '20px' }}>
                    <TableContainer>
                        <table className="custom-table" style={{ width: '100%', borderCollapse: 'collapse' }}>
                            <thead>
                                <tr>
                                    <th>Branch</th>
                                    <th>Category</th>
                                    <th>Dept</th>
                                    <th>Function</th>
                                    <th>Role</th>
                                    <th>Shift</th>
                                </tr>
                            </thead>
                            <tbody>
                                {jobHistory.length > 0 ? (
                                    jobHistory.map((row, index) => (
                                        <tr key={index}>
                                            <td>{row.BRANCH_CODE}</td>
                                            <td>{row.CAT_CODE}</td>
                                            <td>{row.DEPT_CODE}</td>
                                            <td>{row.JOB_FUNCTION_ID}</td>
                                            <td>{row.ROLE_ID}</td>
                                            <td>{row.SHIFT_ID}</td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td colSpan={6} style={{ textAlign: 'center' }}>No Job History Found</td>
                                    </tr>
                                )}
                            </tbody>
                        </table>
                    </TableContainer>
                </div>
            </Paper>
        </Box>
    );
};

export default JobInformation;
