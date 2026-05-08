"use client";
import React, { useState, useEffect } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import "./style.css";
import axios from "axios";
import Swal from 'sweetalert2';
import * as XLSX from "xlsx";
import { Paper, TextField, MenuItem, TablePagination } from "@mui/material";
import { Search, RotateCcw, Download, Check, FileText } from "lucide-react";

// API Config
const API_URL = "http://localhost:5258/api/HRMS/attendance-report";
const DIV_CODE = 1;

export default function AttendanceReport() {
    // State
    const [dropdowns, setDropdowns] = useState({
        businessUnits: [] as any[],
        zones: [] as any[],
        branches: [] as any[]
    });

    const [filters, setFilters] = useState({
        divCode: "",
        zoneCode: "",
        branchCode: "",
        month: getCurrentMonth()
    });

    const [reportData, setReportData] = useState<any[]>([]);
    const [loading, setLoading] = useState(false);
    const [search, setSearch] = useState("");

    // Pagination State
    const [page, setPage] = useState(0);
    const [rowsPerPage, setRowsPerPage] = useState(10);

    // Initial Load
    useEffect(() => {
        fetchDropdowns();
    }, []);

    function getCurrentMonth() {
        const now = new Date();
        const y = now.getFullYear();
        const m = (now.getMonth() + 1).toString().padStart(2, '0');
        return `${y}-${m}`;
    }

    const fetchDropdowns = async () => {
        try {
            // Fetch Business Units & Zones
            const [buRes, zoneRes] = await Promise.all([
                axios.get(`${API_URL}/business-units?divCode=${DIV_CODE}`),
                axios.get(`${API_URL}/zones?divCode=${DIV_CODE}`)
            ]);

            setDropdowns(prev => ({
                ...prev,
                businessUnits: (buRes.data || []).map((b: any) => ({
                    value: b.unitId || b.UnitId,
                    text: b.unitName || b.UnitName
                })),
                zones: (zoneRes.data || []).map((z: any) => ({
                    value: z.branchCode || z.BranchCode,
                    text: z.branchName || z.BranchName
                }))
            }));
        } catch (error) {
            console.error("Init Error", error);
        }
    };

    const handleFilterChange = async (field: string, value: any) => {
        if (field === 'zoneCode') {
            setFilters(prev => ({ ...prev, zoneCode: value, branchCode: 'ALL' }));
            if (value !== 'ALL' && value !== "") {
                try {
                    const res = await axios.get(`${API_URL}/branches?divCode=${DIV_CODE}&zoneCode=${value}`);
                    setDropdowns(prev => ({
                        ...prev,
                        branches: (res.data || []).map((b: any) => ({
                            value: b.branchCode || b.BranchCode,
                            text: b.branchName || b.BranchName
                        }))
                    }));
                } catch (e) {
                    console.error("Branch Error", e);
                }
            } else {
                setDropdowns(prev => ({ ...prev, branches: [] }));
            }
        } else {
            setFilters(prev => ({ ...prev, [field]: value }));
        }
    };

    const handleProcess = async () => {
        setLoading(true);
        setPage(0); // Reset to first page
        try {
            let fromDate = "";
            let toDate = "";

            if (filters.month) {
                const [year, month] = filters.month.split('-');
                const startDate = new Date(parseInt(year), parseInt(month) - 1, 1);
                const endDate = new Date(parseInt(year), parseInt(month), 0);

                const fmt = (d: Date) => `${d.getDate().toString().padStart(2, '0')}/${(d.getMonth() + 1).toString().padStart(2, '0')}/${d.getFullYear()}`;
                fromDate = fmt(startDate);
                toDate = fmt(endDate);
            }

            const params = {
                divCode: filters.divCode || DIV_CODE,
                zoneCode: filters.zoneCode || "ALL",
                branchCode: filters.branchCode || "ALL",
                whCode: "ALL",
                fromDate: fromDate,
                toDate: toDate
            };

            const res = await axios.get(`${API_URL}/generate`, { params });
            setReportData(res.data || []);

            if ((res.data || []).length === 0) {
                Swal.fire("Info", "No records found", "info");
            }
        } catch (error: any) {
            console.error("Report Generation Error:", error);
            const msg = error.response?.data?.Message || error.message || "Failed to generate report";
            Swal.fire("Error", msg, "error");
        } finally {
            setLoading(false);
        }
    };

    // Live Search Logic
    const filteredData = reportData.filter(row =>
        Object.values(row).some(v => String(v).toLowerCase().includes(search.toLowerCase()))
    );

    // Paginated Slicing
    const paginatedData = filteredData.slice(
        page * rowsPerPage,
        page * rowsPerPage + rowsPerPage
    );

    const handlePageChange = (event: any, newPage: number) => {
        setPage(newPage);
    };

    const handleRowsPerPageChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        setRowsPerPage(parseInt(event.target.value, 10));
        setPage(0);
    };

    const handleExportExcel = () => {
        if (filteredData.length === 0) {
            Swal.fire("Warning", "No data to export", "warning");
            return;
        }

        const exportData = filteredData.map(row => {
            const newRow: any = {
                "Zone": row.ACT_CODE || row.ACTR_CODE || row.ZONE_CODE || row.ZONE || row.rackCode || "",
                "Branch": row.BRANCH_CODE || row.BRANCH || row.branch || row.BRANCH_NAME || row.rackCode || "",
                "Emp Code": row.indentNo || row.empCode || row.EMP_CODE || row.EMPLID || "",
                "Name": row.supName || row.empName || row.EMP_NAME || row.NAME || ""
            };

            [26, 27, 28, 29, 30, 31, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25].forEach(day => {
                const padNum = day.toString().padStart(2, '0');
                const inTime = row[`D${padNum}_IN`] || row[`D${day}_IN`] || "";
                newRow[`Day ${day}`] = inTime ? (/[0-9]/.test(inTime) ? "P" : inTime) : "A";
            });

            return newRow;
        });

        const ws = XLSX.utils.json_to_sheet(exportData);
        const wb = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, "Attendance");
        XLSX.writeFile(wb, "AttendanceReport.xlsx");
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                {/* HEADER */}
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">Attendance Report</div>
                    </div>
                </header>

                {/* FILTERS CARD */}
                <Paper className="form-card" style={{ padding: 0, overflow: 'hidden' }}>
                    <div className="primary-header" style={{
                        background: '#dc3545',
                        color: 'white',
                        padding: '10px 15px',
                        display: 'flex',
                        justifyContent: 'space-between',
                        alignItems: 'center',
                        borderBottom: 'none'
                    }}>
                        Filter Criteria
                        <div style={{ display: 'flex', gap: '8px' }}>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold' }}>_</button>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold' }}>X</button>
                        </div>
                    </div>

                    <div style={{ padding: '20px' }}>
                        <div className="form-section-content">
                            <div className="form-row five-col">
                                <Field label="Business Unit" select value={filters.divCode} onChange={(e: any) => handleFilterChange("divCode", e.target.value)}>
                                    <MenuItem value=""><em>Nothing selected</em></MenuItem>
                                    {dropdowns.businessUnits.length > 0 ? (
                                        dropdowns.businessUnits.map((bu) => (
                                            <MenuItem key={bu.value} value={bu.value}>{bu.text}</MenuItem>
                                        ))
                                    ) : (
                                        <MenuItem value={DIV_CODE}>VINSUM AXPRESS INDIA PVT. LTD</MenuItem>
                                    )}
                                </Field>

                                <Field label="Zone" select value={filters.zoneCode} onChange={(e: any) => handleFilterChange("zoneCode", e.target.value)}>
                                    <MenuItem value=""><em>Nothing selected</em></MenuItem>
                                    <MenuItem value="ALL">ALL</MenuItem>
                                    {dropdowns.zones.map((z) => (
                                        <MenuItem key={z.value} value={z.value}>{z.text}</MenuItem>
                                    ))}
                                </Field>

                                <Field label="Branch" select value={filters.branchCode} onChange={(e: any) => handleFilterChange("branchCode", e.target.value)}>
                                    <MenuItem value=""><em>Nothing selected</em></MenuItem>
                                    <MenuItem value="ALL">ALL</MenuItem>
                                    {dropdowns.branches.map((b) => (
                                        <MenuItem key={b.value} value={b.value}>{b.text}</MenuItem>
                                    ))}
                                </Field>

                                <Field label="Month" type="month" value={filters.month} onChange={(e: any) => handleFilterChange("month", e.target.value)} />
                            </div>

                            <div className="action-bar" style={{ justifyContent: 'center', gap: '15px', marginTop: '20px' }}>
                                <button className="submit-btn" disabled={loading} onClick={handleProcess} style={{ minWidth: '150px' }}>
                                    <Check size={16} /> {loading ? "Processing..." : "Process Report"}
                                </button>
                                <button className="clear-btn" onClick={() => window.location.reload()} style={{ minWidth: '150px' }}>
                                    <RotateCcw size={16} /> Clear
                                </button>
                            </div>
                        </div>
                    </div>
                </Paper>

                {/* DATA TABLE CARD */}
                <Paper className="form-card" style={{ marginTop: '20px', padding: 0, overflow: 'hidden' }}>
                    <div className="primary-header" style={{
                        background: '#dc3545',
                        color: 'white',
                        padding: '10px 15px',
                        display: 'flex',
                        justifyContent: 'space-between',
                        alignItems: 'center',
                        borderBottom: 'none'
                    }}>
                        Existing Details
                        <div style={{ display: 'flex', gap: '8px' }}>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold' }}>_</button>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold' }}>X</button>
                        </div>
                    </div>

                    <div className="record-section" style={{ padding: '0' }}>
                        <div className="record-header" style={{ padding: '12px 15px', display: 'flex', justifyContent: 'space-between' }}>
                            <div style={{ display: 'flex', gap: '8px' }}>
                                <button className="visibility-btn" onClick={handleExportExcel}>
                                    <Download size={14} /> Excel
                                </button>
                            </div>

                            <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                                <label style={{ fontSize: '13px', color: '#64748b', fontWeight: 600 }}>Live Search:</label>
                                <div style={{ position: 'relative', display: 'flex', alignItems: 'center' }}>
                                    <Search size={14} style={{ position: 'absolute', left: '10px', color: '#64748b' }} />
                                    <input
                                        type="text"
                                        value={search}
                                        placeholder="Type to filter..."
                                        onChange={e => { setSearch(e.target.value); setPage(0); }}
                                        style={{ border: '1px solid #ccc', padding: '6px 10px 6px 30px', borderRadius: '4px', fontSize: '13px', width: '250px' }}
                                    />
                                </div>
                            </div>
                        </div>

                        <div className="table-container">
                            <table className="custom-table" style={{ fontSize: '11px', minWidth: '1800px' }}>
                                <thead>
                                    <tr>
                                        <th style={{ minWidth: "80px", position: 'sticky', left: 0, background: '#f8fafc', zIndex: 10 }}>Zone</th>
                                        <th style={{ minWidth: "150px", position: 'sticky', left: '80px', background: '#f8fafc', zIndex: 10 }}>Branch</th>
                                        <th>Emp Code</th>
                                        <th style={{ minWidth: "180px", textAlign: "left" }}>Employee Name</th>

                                        {[26, 27, 28, 29, 30, 31, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25].map(d => (
                                            <th key={d}>{d}{d === 1 ? 'st' : d === 2 ? 'nd' : d === 3 ? 'rd' : 'th'}</th>
                                        ))}
                                    </tr>
                                </thead>

                                <tbody>
                                    {paginatedData.length === 0 ? (
                                        <tr><td colSpan={36} style={{ padding: '40px', textAlign: 'center' }}>{loading ? "Loading..." : "No attendance records found"}</td></tr>
                                    ) : (
                                        paginatedData.map((row, idx) => (
                                            <tr key={idx}>
                                                <td style={{ position: 'sticky', left: 0, background: 'white', fontWeight: 600 }}>{row.ACT_CODE || row.ACTR_CODE || row.ZONE_CODE || row.ZONE || row.zone || row.rackCode || ""}</td>
                                                <td style={{ position: 'sticky', left: '80px', background: 'white' }}>{row.BRANCH_CODE || row.BRANCH || row.branch || row.BRANCH_NAME || row.rackCode || ""}</td>
                                                <td style={{ fontWeight: 'bold', color: '#dc3545' }}>{row.indentNo || row.empCode || row.EMP_CODE || row.EMPLID || ""}</td>
                                                <td style={{ textAlign: "left", whiteSpace: 'nowrap' }}>{row.supName || row.empName || row.EMP_NAME || row.NAME || ""}</td>

                                                {[26, 27, 28, 29, 30, 31, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25].map((dayNum, i) => {
                                                    const padNum = dayNum.toString().padStart(2, '0');
                                                    const inTime = row[`D${padNum}_IN`] || row[`D${dayNum}_IN`] || "";
                                                    let displayVal = inTime;
                                                    if (inTime) {
                                                        if (/[0-9]/.test(inTime)) displayVal = "P";
                                                    } else {
                                                        displayVal = "A";
                                                    }

                                                    return <td key={i} style={{
                                                        color: displayVal === 'A' ? 'red' : displayVal === 'P' ? 'green' : 'black',
                                                        fontWeight: 'bold',
                                                        backgroundColor: displayVal === 'A' ? '#fef2f2' : displayVal === 'P' ? '#f0fdf4' : 'transparent',
                                                        textAlign: 'center'
                                                    }}>{displayVal}</td>;
                                                })}
                                            </tr>
                                        ))
                                    )}
                                </tbody>
                            </table>
                        </div>

                        {/* PAGINATION */}
                        <TablePagination
                            rowsPerPageOptions={[10, 25, 50, 100]}
                            component="div"
                            count={filteredData.length}
                            rowsPerPage={rowsPerPage}
                            page={page}
                            onPageChange={handlePageChange}
                            onRowsPerPageChange={handleRowsPerPageChange}
                            sx={{
                                borderTop: '1px solid #e2e8f0',
                                '.MuiTablePagination-toolbar': { fontSize: '13px' }
                            }}
                        />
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
                slotProps={{
                    inputLabel: { shrink: true }
                }}
                variant="outlined"
                sx={{
                    '& .MuiOutlinedInput-root': {
                        borderRadius: '6px',
                        fontSize: '13px',
                        backgroundColor: '#fff',
                    }
                }}
                // Custom select rendering to show "Nothing selected" when empty
                SelectProps={{
                    displayEmpty: true,
                    renderValue: (v: any) => v === "" ? <span style={{ color: '#94a3b8' }}>Nothing selected</span> : v
                }}
            >
                {select ? children : null}
            </TextField>
        </div>
    );
}