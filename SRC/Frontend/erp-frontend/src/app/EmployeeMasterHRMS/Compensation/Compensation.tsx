"use client";

import React, { useState, useEffect } from "react";
import { CheckCircle, RotateCcw } from "lucide-react";
import { Box, Paper, Grid, Table, TableBody, TableCell, TableContainer, TableHead, TableRow } from "@mui/material";
import axios from "axios";
import Swal from "sweetalert2";

interface CompensationProps {
    emplId: string;
    divCode: string;
}

interface CompComponent {
    PIN_NUM: string;
    PIN_DESC: string;
    PIN_AMNT: string | number;
    VARIABLE?: string;
    VALID: string;
}

const Compensation: React.FC<CompensationProps> = ({ emplId, divCode }) => {
    const [earnings, setEarnings] = useState<CompComponent[]>([]);
    const [deductions, setDeductions] = useState<CompComponent[]>([]);
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        if (emplId) {
            fetchCompensationData();
        }
    }, [emplId]);

    const fetchCompensationData = async () => {
        setLoading(true);
        try {
            const [earningRes, deductRes, mEarningRes, mDeductRes] = await Promise.all([
                axios.get(`http://localhost:5258/api/HRMS/comp-earning?emplId=${emplId}&divCode=${divCode}`),
                axios.get(`http://localhost:5258/api/HRMS/comp-deduction?emplId=${emplId}&divCode=${divCode}`),
                axios.get(`http://localhost:5258/api/HRMS/earnings?divCode=${divCode}`),
                axios.get(`http://localhost:5258/api/HRMS/deductions?divCode=${divCode}`)
            ]);

            const empEarnings = earningRes.data || [];
            const empDeductions = deductRes.data || [];
            const masterEarnings = mEarningRes.data || [];
            const masterDeductions = mDeductRes.data || [];

            // Merge Master list with Employee values
            const mergedEarnings = masterEarnings.map((m: any) => {
                const existing = empEarnings.find((e: any) => e.PIN_NUM === m.value);
                return {
                    PIN_NUM: m.value,
                    PIN_DESC: m.text,
                    PIN_AMNT: existing ? existing.PIN_AMNT : "0",
                    VARIABLE: existing ? (existing.VARIABLE || "") : "",
                    VALID: "VL"
                };
            });

            const mergedDeductions = masterDeductions.map((m: any) => {
                const existing = empDeductions.find((e: any) => e.PIN_NUM === m.value);
                return {
                    PIN_NUM: m.value,
                    PIN_DESC: m.text,
                    PIN_AMNT: existing ? existing.PIN_AMNT : "0",
                    VARIABLE: existing ? (existing.VARIABLE || "") : "",
                    VALID: "VL"
                };
            });

            setEarnings(mergedEarnings);
            setDeductions(mergedDeductions);
        } catch (error) {
            console.error("Fetch Comp Data Error:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleAmountChange = (type: 'E' | 'D', index: number, value: string) => {
        const updater = type === 'E' ? setEarnings : setDeductions;
        updater(prev => {
            const next = [...prev];
            next[index] = { ...next[index], PIN_AMNT: value };
            return next;
        });
    };

    const handleVariableChange = (type: 'E' | 'D', index: number, value: string) => {
        const updater = type === 'E' ? setEarnings : setDeductions;
        updater(prev => {
            const next = [...prev];
            next[index] = { ...next[index], VARIABLE: value };
            return next;
        });
    };

    const handleSaveGeneral = async () => {
        try {
            const payload = {
                EmplId: emplId,
                DivCode: divCode,
                Components: [
                    ...earnings.map(e => ({ PinNum: e.PIN_NUM, Amount: parseFloat(String(e.PIN_AMNT)) || 0, Valid: "VL", Variable: e.VARIABLE })),
                    ...deductions.map(d => ({ PinNum: d.PIN_NUM, Amount: parseFloat(String(d.PIN_AMNT)) || 0, Valid: "VL", Variable: d.VARIABLE }))
                ],
                UpdatedBy: "DEV_USER"
            };

            await axios.post('http://localhost:5258/api/HRMS/compensation/update', payload);
            Swal.fire({
                icon: 'success',
                title: 'Success',
                text: 'Compensation updated successfully',
                timer: 2000,
                showConfirmButton: false
            });
            fetchCompensationData();
        } catch (error) {
            console.error("Save Comp Error:", error);
            Swal.fire("Error", "Failed to update compensation", "error");
        }
    };

    if (loading) return <div style={{ padding: '20px' }}>Loading compensation details...</div>;

    return (
        <Box sx={{ mt: 2 }}>
            <Paper className="form-card" style={{ padding: '0px', boxShadow: '0 2px 4px rgba(0,0,0,0.1)', overflow: 'hidden' }}>
                {/* Main Header matching screenshot */}
                <div style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    background: '#6c869b', /* Updated shade */
                    color: 'white',
                    padding: '8px 15px',
                    borderRadius: '4px 4px 0 0'
                }}>
                    <span style={{ fontSize: '14px', fontWeight: 600 }}>Compensation Master</span>
                    <span style={{ fontSize: '18px', cursor: 'pointer', fontWeight: 'bold' }}>−</span>
                </div>

                <div style={{ padding: '20px', background: '#ffffff' }}>
                    <Grid container spacing={3}>
                        {/* Earning Section */}
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TableContainer className="comp-table-container">
                                <Table size="small" stickyHeader>
                                    <TableHead>
                                        <TableRow>
                                            <TableCell className="comp-header-cell">Compensation Type</TableCell>
                                            <TableCell className="comp-header-cell">Amount</TableCell>
                                            <TableCell className="comp-header-cell" style={{ borderRight: 'none' }}>Variable</TableCell>
                                        </TableRow>
                                    </TableHead>
                                    <TableBody>
                                        {earnings.map((e, idx) => (
                                            <TableRow key={idx}>
                                                <TableCell className="comp-label-cell">{e.PIN_DESC}</TableCell>
                                                <TableCell sx={{ p: '6px', borderRight: '1px solid #e2e8f0', width: '25%' }}>
                                                    <input
                                                        className="comp-input"
                                                        value={e.PIN_AMNT}
                                                        onChange={(ev) => handleAmountChange('E', idx, ev.target.value)}
                                                    />
                                                </TableCell>
                                                <TableCell sx={{ p: '6px', width: '35%' }}>
                                                    <select
                                                        className="comp-select"
                                                        value={e.VARIABLE || ""}
                                                        onChange={(ev) => handleVariableChange('E', idx, ev.target.value)}
                                                    >
                                                        <option value="">Nothing selected</option>
                                                        <option value="Yes">Yes</option>
                                                        <option value="No">No</option>
                                                    </select>
                                                </TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                            </TableContainer>
                            <div className="comp-action-box">
                                <button className="comp-action-btn" onClick={handleSaveGeneral}>
                                    <CheckCircle size={14} /> Save Earning Info
                                </button>
                            </div>
                        </Grid>

                        {/* Deduction Section */}
                        <Grid size={{ xs: 12, md: 6 }}>
                            <TableContainer className="comp-table-container">
                                <Table size="small" stickyHeader>
                                    <TableHead>
                                        <TableRow>
                                            <TableCell className="comp-header-cell">Compensation Type</TableCell>
                                            <TableCell className="comp-header-cell">Amount</TableCell>
                                            <TableCell className="comp-header-cell" style={{ borderRight: 'none' }}>Variable</TableCell>
                                        </TableRow>
                                    </TableHead>
                                    <TableBody>
                                        {deductions.map((d, idx) => (
                                            <TableRow key={idx}>
                                                <TableCell className="comp-label-cell">{d.PIN_DESC}</TableCell>
                                                <TableCell sx={{ p: '6px', borderRight: '1px solid #e2e8f0', width: '25%' }}>
                                                    <input
                                                        className="comp-input"
                                                        value={d.PIN_AMNT}
                                                        onChange={(ev) => handleAmountChange('D', idx, ev.target.value)}
                                                    />
                                                </TableCell>
                                                <TableCell sx={{ p: '6px', width: '35%' }}>
                                                    <select
                                                        className="comp-select"
                                                        value={d.VARIABLE || ""}
                                                        onChange={(ev) => handleVariableChange('D', idx, ev.target.value)}
                                                    >
                                                        <option value="">Nothing selected</option>
                                                        <option value="Yes">Yes</option>
                                                        <option value="No">No</option>
                                                    </select>
                                                </TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                            </TableContainer>
                            <div className="comp-action-box">
                                <button className="comp-action-btn" onClick={handleSaveGeneral}>
                                    <CheckCircle size={14} /> Save Debit Info
                                </button>
                            </div>
                        </Grid>
                    </Grid>
                </div>

                {/* Bottom Buttons - Integrated into Card Footer */}
                <div className="final-action-bar">
                    <button
                        className="submit-btn"
                        style={{ padding: '6px 15px', display: 'flex', alignItems: 'center', gap: '5px' }}
                        onClick={handleSaveGeneral}
                    >
                        <CheckCircle size={14} /> Submit
                    </button>
                    <button
                        className="clear-btn"
                        style={{ padding: '6px 15px', display: 'flex', alignItems: 'center', gap: '5px' }}
                        onClick={() => fetchCompensationData()}
                    >
                        <RotateCcw size={14} /> Clear
                    </button>
                </div>
            </Paper>
        </Box>
    );
};

export default Compensation;
