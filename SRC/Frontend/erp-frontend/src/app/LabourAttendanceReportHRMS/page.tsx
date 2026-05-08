"use client";

import React, { useState, useEffect } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import "./style.css";

// Check local environment or prod
const API_BASE_URL = "http://localhost:5258/api/HRMS";

export default function LabourAttendanceReport() {
    const [loading, setLoading] = useState(false);
    const [rows, setRows] = useState<any[]>([]);

    // Dropdown Data
    const [businessUnits, setBusinessUnits] = useState<any[]>([]);
    const [zones, setZones] = useState<any[]>([]);
    const [branches, setBranches] = useState<any[]>([]);
    const [employees, setEmployees] = useState<any[]>([]); // Labour Codes

    // Filter State
    const [filters, setFilters] = useState({
        businessUnit: "",
        zonalOffice: "",
        branchCode: "",
        labourCode: "",
        month: ""
    });

    // 1. Fetch Initial Data (Business Units, Zones)
    useEffect(() => {
        const fetchInit = async () => {
            try {
                const res = await fetch(`${API_BASE_URL}/init`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ divCode: "1" }) // Default DivCode 1
                });
                if (res.ok) {
                    const data = await res.json();
                    if (data.businessUnits) setBusinessUnits(data.businessUnits);
                    if (data.zones) setZones(data.zones);
                }
            } catch (err) {
                console.error("Error fetching init data:", err);
            }
        };
        fetchInit();
    }, []);

    // 2. Fetch Branches when Zone Changes
    useEffect(() => {
        if (filters.zonalOffice) {
            const fetchBranches = async () => {
                try {
                    const res = await fetch(`${API_BASE_URL}/branches-by-zone`, {
                        method: "POST", // Confirmed POST
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify({
                            divCode: "1",
                            zoneCode: filters.zonalOffice
                        })
                    });
                    if (res.ok) {
                        const data = await res.json();
                        setBranches(data);
                    }
                } catch (err) {
                    console.error("Error fetching branches:", err);
                }
            };
            fetchBranches();
        } else {
            setBranches([]);
        }
    }, [filters.zonalOffice]);

    // 3. Fetch Labour Codes (from LabourController)
    useEffect(() => {
        const fetchLabours = async () => {
            try {
                // Assuming fetch all for DivCode then filter locally by Branch if needed
                const res = await fetch(`http://localhost:5258/api/HRMS/Labour/list?divCode=${filters.businessUnit || 1}`);
                if (res.ok) {
                    const data = await res.json();
                    setEmployees(data);
                }
            } catch (err) {
                console.error("Error fetching labour list:", err);
            }
        };
        fetchLabours();
    }, [filters.businessUnit]); // Re-fetch if BU changes

    const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
        const { name, value } = e.target;
        setFilters(prev => ({ ...prev, [name]: value }));
    };

    const handleProcess = async () => {
        if (!filters.month) {
            alert("Please select attendance month");
            return;
        }

        // Convert YYYY-MM (2024-01) to MMM-YYYY (JAN-2024)
        const dateObj = new Date(filters.month + "-01");
        if (isNaN(dateObj.getTime())) {
            alert("Invalid Date");
            return;
        }
        const mmm = dateObj.toLocaleString('default', { month: 'short' }).toUpperCase();
        const yyyy = dateObj.getFullYear();
        const formattedMonth = `${mmm}-${yyyy}`;

        // Helper for "All" or empty
        const divCode = filters.businessUnit || "1";
        const branch = filters.branchCode || "ALL";

        setLoading(true);
        // API Call (ENDPOINT TO BE CONFIRMED or RESTORED)
        try {
            const queryParams = new URLSearchParams({
                month: formattedMonth,
                divCode: divCode,
                branchCode: branch
            });

            const res = await fetch(`${API_BASE_URL}/Attendance/report?${queryParams}`);
            if (res.ok) {
                const data = await res.json();
                setRows(data);
            } else {
                // Mock data or Alert
                console.warn("Report API might be missing, check backend.");
                alert("Failed to fetch records. Backend API might be missing.");
            }
        } catch (error) {
            console.error(error);
            alert("Error connecting to server");
        } finally {
            setLoading(false);
        }
    };

    const handleClear = () => {
        setFilters({
            businessUnit: "",
            zonalOffice: "",
            branchCode: "",
            labourCode: "",
            month: ""
        });
        setRows([]);
    };

    return (
        <DashboardLayout>
            <div className="attendance-page">

                {/* HEADER */}
                <header className="attendance-header">
                    <div>
                        <h1>Labour Attendance Report (2.2.1)</h1>
                    </div>
                    <div className="header-actions">
                        <button className="btn-outline">Download User Manual</button>
                    </div>
                </header>

                {/* PRIMARY INFORMATION (FILTERS) */}
                <section className="filter-card">
                    <h3>Primary Information</h3>

                    <div className="filter-grid five-col">
                        <div className="field">
                            <label>Business Unit</label>
                            <select name="businessUnit" value={filters.businessUnit} onChange={handleChange}>
                                <option value="">Nothing selected</option>
                                {businessUnits.map((item: any) => (
                                    <option key={item.value} value={item.value}>{item.text}</option>
                                ))}
                            </select>
                        </div>

                        <div className="field">
                            <label>Zonal Office</label>
                            <select name="zonalOffice" value={filters.zonalOffice} onChange={handleChange}>
                                <option value="">Nothing selected</option>
                                {zones.map((item: any) => (
                                    <option key={item.value} value={item.value}>{item.text}</option>
                                ))}
                            </select>
                        </div>

                        <div className="field">
                            <label>Branch Code</label>
                            <select name="branchCode" value={filters.branchCode} onChange={handleChange}>
                                <option value="">Nothing selected</option>
                                {branches.map((item: any) => (
                                    <option key={item.value} value={item.value}>{item.text}</option>
                                ))}
                            </select>
                        </div>

                        <div className="field">
                            <label>Labour Code</label>
                            <select name="labourCode" value={filters.labourCode} onChange={handleChange}>
                                <option value="">Nothing selected</option>
                                {employees
                                    .filter(emp => !filters.branchCode || filters.branchCode === "ALL" || emp.branchCode === filters.branchCode)
                                    .map((emp: any) => (
                                        <option key={emp.lCode} value={emp.lCode}>
                                            {emp.lName} ({emp.lCode})
                                        </option>
                                    ))}
                            </select>
                        </div>

                        <div className="field">
                            <label>Attendance Month</label>
                            <input
                                type="month"
                                name="month"
                                value={filters.month}
                                onChange={handleChange}
                            />
                        </div>
                    </div>

                    <div className="filter-actions">
                        <button className="btn-primary" onClick={handleProcess}>
                            {loading ? "Processing..." : "Process"}
                        </button>
                        <button className="btn-secondary" onClick={handleClear}>
                            Clear
                        </button>
                    </div>
                </section>

                {/* DATA TABLE */}
                <section className="table-section">
                    <div className="table-container">
                        <table className="data-table">
                            <thead>
                                <tr>
                                    <th>Zone Name</th>
                                    <th>Branch Name</th>
                                    <th>Labour Code</th>
                                    <th>Labour Name</th>
                                    <th>Status</th>
                                    {/* PIVOT COLUMNS: 26th to 31st (Col1-6), 1st to 25th (Col7-31) */}
                                    <th>01st</th><th>02nd</th><th>03rd</th><th>04th</th><th>05th</th>
                                    <th>06th</th><th>07th</th><th>08th</th><th>09th</th><th>10th</th>
                                    <th>11th</th><th>12th</th><th>13th</th><th>14th</th><th>15th</th>
                                    <th>16th</th><th>17th</th><th>18th</th><th>19th</th><th>20th</th>
                                    <th>21st</th><th>22nd</th><th>23rd</th><th>24th</th><th>25th</th>
                                    <th>26th</th><th>27th</th><th>28th</th><th>29th</th><th>30th</th><th>31st</th>
                                </tr>
                            </thead>
                            <tbody>
                                {rows.length === 0 ? (
                                    <tr>
                                        <td colSpan={36} className="no-data">No records found</td>
                                    </tr>
                                ) : (
                                    rows.map((row, index) => (
                                        <tr key={index}>
                                            <td>{row.zoneCode}</td>
                                            <td>{row.branchCode}</td>
                                            <td>{row.lCode}</td>
                                            <td>{row.lName}</td>
                                            <td>-</td>

                                            {/* 01st to 25th (Col7 - Col31) */}
                                            <td>{row.col7}</td><td>{row.col8}</td><td>{row.col9}</td><td>{row.col10}</td><td>{row.col11}</td>
                                            <td>{row.col12}</td><td>{row.col13}</td><td>{row.col14}</td><td>{row.col15}</td><td>{row.col16}</td>
                                            <td>{row.col17}</td><td>{row.col18}</td><td>{row.col19}</td><td>{row.col20}</td><td>{row.col21}</td>
                                            <td>{row.col22}</td><td>{row.col23}</td><td>{row.col24}</td><td>{row.col25}</td><td>{row.col26}</td>
                                            <td>{row.col27}</td><td>{row.col28}</td><td>{row.col29}</td><td>{row.col30}</td><td>{row.col31}</td>

                                            {/* 26th to 31st (Col1 - Col6) */}
                                            <td>{row.col1}</td><td>{row.col2}</td><td>{row.col3}</td><td>{row.col4}</td><td>{row.col5}</td><td>{row.col6}</td>
                                        </tr>
                                    ))
                                )}
                            </tbody>
                        </table>
                    </div>
                </section>

            </div>
        </DashboardLayout>
    );
}
