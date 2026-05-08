"use client";

import React, { useState, useEffect } from "react";
import axios from "axios";
import {
    Paper,
    Button,
    MenuItem,
    TextField,
    CircularProgress,
    Typography,
    Table,
    TableBody,
    TableCell,
    TableContainer,
    TableHead,
    TableRow,
    TablePagination
} from "@mui/material";
import { Search, FileText, Download, RotateCcw } from "lucide-react";
import Swal from "sweetalert2";
import DashboardLayout from "@/components/DashboardLayout";
import "./style.css";

// --- Types ---
interface AttendanceRecord {
    [key: string]: any;
}

// --- API Config ---
const API_BASE = "http://localhost:5258/api/HRMS";
const REPORT_API = `${API_BASE}/salary-proc-attendance`;

const MONTH_PAIRS = [
    { label: "Oct-Nov", fromMonth: 9, toMonth: 10 },
    { label: "Nov-Dec", fromMonth: 10, toMonth: 11 },
    { label: "Dec-Jan", fromMonth: 11, toMonth: 0 },
    { label: "Jan-Feb", fromMonth: 0, toMonth: 1 },
    { label: "Feb-Mar", fromMonth: 1, toMonth: 2 },
    { label: "Mar-Apr", fromMonth: 2, toMonth: 3 },
    { label: "Apr-May", fromMonth: 3, toMonth: 4 },
    { label: "May-Jun", fromMonth: 4, toMonth: 5 },
    { label: "Jun-Jul", fromMonth: 5, toMonth: 6 },
    { label: "Jul-Aug", fromMonth: 6, toMonth: 7 },
    { label: "Aug-Sep", fromMonth: 7, toMonth: 8 },
    { label: "Sep-Oct", fromMonth: 8, toMonth: 9 },
];

const formatDisplayDate = (dateStr: string) => {
    if (!dateStr) return "";
    const date = new Date(dateStr);
    const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    return `${date.getDate().toString().padStart(2, '0')}-${months[date.getMonth()]}-${date.getFullYear()}`;
};

export default function SalaryProcAttendanceReportPage() {
    const [loading, setLoading] = useState(false);
    const [employees, setEmployees] = useState<any[]>([]);
    const [selectedEmployee, setSelectedEmployee] = useState("ALL");
    const [selectedMonth, setSelectedMonth] = useState("");
    const [fromDate, setFromDate] = useState("");
    const [toDate, setToDate] = useState("");
    const [reportData, setReportData] = useState<AttendanceRecord[]>([]);

    // Pagination
    const [page, setPage] = useState(0);
    const [rowsPerPage, setRowsPerPage] = useState(10);

    useEffect(() => {
        fetchEmployees();
    }, []);

    const fetchEmployees = async () => {
        try {
            const res = await axios.get(`${API_BASE}/employees/active?divCode=1`);
            const data = (res.data || []).map((item: any) => ({
                value: item.Value || item.value || item.VALUE || "",
                text: item.Text || item.text || item.TEXT || ""
            }));
            setEmployees(data);
        } catch (error) {
            console.error("Fetch Employees Error:", error);
        }
    };

    const handleMonthChange = (val: string) => {
        setSelectedMonth(val);
        const pair = MONTH_PAIRS.find(p => p.label === val);
        if (!pair) return;

        const currentYear = 2026;
        let fYear = currentYear;
        let tYear = currentYear;

        // Special rule for Dec-Jan
        if (pair.label === "Dec-Jan") {
            fYear = 2025;
            tYear = 2026;
        }

        // Standard 26th to 25th logic
        const fStr = `${fYear}-${String(pair.fromMonth + 1).padStart(2, '0')}-26`;
        const tStr = `${tYear}-${String(pair.toMonth + 1).padStart(2, '0')}-25`;

        setFromDate(fStr);
        setToDate(tStr);
    };

    const handleSearch = async () => {
        if (!fromDate || !toDate) {
            Swal.fire("Warning", "Please select a Salary Month first.", "warning");
            return;
        }

        try {
            setLoading(true);
            const res = await axios.get(`${REPORT_API}/data`, {
                params: {
                    targetEmployeeId: selectedEmployee,
                    salaryMonth: selectedMonth,
                    fromDate: fromDate,
                    toDate: toDate
                }
            });
            setReportData(res.data || []);
            setPage(0);
        } catch (error: any) {
            console.error("Search Error:", error);
            Swal.fire("Error", "Failed to fetch attendance data.", "error");
        } finally {
            setLoading(false);
        }
    };

    const handleClear = () => {
        setSelectedEmployee("ALL");
        setSelectedMonth("");
        setFromDate("");
        setToDate("");
        setReportData([]);
    };

    const handleExport = () => {
        if (!fromDate || !toDate) {
            Swal.fire("Warning", "Please select a Salary Month first.", "warning");
            return;
        }

        const url = `${REPORT_API}/export?targetEmployeeId=${selectedEmployee}&salaryMonth=${selectedMonth}&fromDate=${fromDate}&toDate=${toDate}`;
        window.open(url, "_blank");
    };

    // Columns for Grid (Dynamic based on data)
    const columns = reportData.length > 0 ? Object.keys(reportData[0]) : [];

    return (
        <DashboardLayout>
            <div className="erp-container">
                {/* Header */}
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Attendance Report(Salary Proc) (2.2.1)</div>
                    </div>
                    <button className="manual-btn">
                        <Download size={14} style={{ marginRight: '5px' }} /> User Manual
                    </button>
                </header>

                {/* Filters */}
                <Paper className="form-card">
                    <div className="primary-header">
                        Report Criteria
                    </div>
                    <div className="form-row four-col">
                        <div className="field-box">
                            <label>Employee Name</label>
                            <TextField
                                select
                                fullWidth
                                size="small"
                                value={selectedEmployee}
                                onChange={(e) => setSelectedEmployee(e.target.value)}
                            >
                                <MenuItem value="ALL">Select Here (All)</MenuItem>
                                {employees.map((emp) => (
                                    <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                ))}
                            </TextField>
                        </div>

                        <div className="field-box">
                            <label>Salary Month</label>
                            <TextField
                                select
                                fullWidth
                                size="small"
                                value={selectedMonth}
                                onChange={(e) => handleMonthChange(e.target.value)}
                            >
                                <MenuItem value="">Select Here</MenuItem>
                                {MONTH_PAIRS.map((m) => (
                                    <MenuItem key={m.label} value={m.label}>{m.label}</MenuItem>
                                ))}
                            </TextField>
                        </div>

                        <div className="field-box">
                            <label>From Date</label>
                            <TextField
                                fullWidth
                                size="small"
                                value={formatDisplayDate(fromDate)}
                                disabled
                                className="disabled-input"
                            />
                        </div>

                        <div className="field-box">
                            <label>To Date</label>
                            <TextField
                                fullWidth
                                size="small"
                                value={formatDisplayDate(toDate)}
                                disabled
                                className="disabled-input"
                            />
                        </div>
                    </div>

                    <div className="action-bar" style={{ justifyContent: 'center' }}>
                        <button
                            className="submit-btn"
                            onClick={handleSearch}
                            disabled={loading}
                        >
                            {loading ? <CircularProgress size={16} color="inherit" /> : <Search size={16} />} Search
                        </button>
                        <button
                            className="clear-btn"
                            style={{ backgroundColor: '#2196f3' }}
                            onClick={handleClear}
                        >
                            <RotateCcw size={16} /> Clear
                        </button>
                    </div>
                </Paper>

                {/* Results Table */}
                <Paper className="form-card" style={{ marginTop: '20px' }}>
                    <div className="primary-header">
                        Employee Attendance Salary Report
                    </div>

                    <div className="action-bar" style={{ borderBottom: '1px solid #f1f5f9', borderTop: 'none', marginBottom: '10px', paddingTop: 0 }}>
                        <button
                            className="submit-btn"
                            style={{ backgroundColor: '#2ecc71', fontSize: '13px' }}
                            onClick={handleExport}
                            disabled={reportData.length === 0}
                        >
                            <Download size={16} /> Excel Export
                        </button>
                    </div>

                    <TableContainer className="table-container">
                        <Table stickyHeader size="small" className="custom-table">
                            <TableHead>
                                <TableRow>
                                    {columns.map((col) => (
                                        <TableCell key={col} style={{ backgroundColor: '#f8fafc', fontWeight: 600 }}>
                                            {col.replace(/_/g, ' ')}
                                        </TableCell>
                                    ))}
                                </TableRow>
                            </TableHead>
                            <TableBody>
                                {reportData.length > 0 ? (
                                    reportData.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage).map((row, idx) => (
                                        <TableRow key={idx} hover>
                                            {columns.map((col) => (
                                                <TableCell key={col}>
                                                    {row[col]?.toString() || ""}
                                                </TableCell>
                                            ))}
                                        </TableRow>
                                    ))
                                ) : (
                                    <TableRow>
                                        <TableCell colSpan={columns.length || 1} align="left" style={{ padding: '20px', border: 'none' }}>
                                            {loading ? <CircularProgress size={24} /> : <span className="no-records">No records found.</span>}
                                        </TableCell>
                                    </TableRow>
                                )}
                            </TableBody>
                        </Table>
                    </TableContainer>

                    {reportData.length > 0 && (
                        <TablePagination
                            rowsPerPageOptions={[5, 10, 25, 50]}
                            component="div"
                            count={reportData.length}
                            rowsPerPage={rowsPerPage}
                            page={page}
                            onPageChange={(e, p) => setPage(p)}
                            onRowsPerPageChange={(e) => setRowsPerPage(parseInt(e.target.value, 10))}
                        />
                    )}
                </Paper>
            </div>
        </DashboardLayout>
    );
}
