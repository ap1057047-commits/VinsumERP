"use client";
import React, { useState } from "react";
import { Download, Search, Calendar, Database } from "lucide-react";
import "./style.css";
import DashboardLayout from "@/components/DashboardLayout";

export default function AttendanceReportTimePage() {
    const [fromDate, setFromDate] = useState("");
    const [toDate, setToDate] = useState("");

    return (
        <div className="dashboard-container">
            <header className="page-header">
                <div className="header-content">
                    <div className="title-wrapper">
                        <div className="icon-box"><Calendar size={18} /></div>
                        <div>
                            <h1>Attendance Report (Time)</h1>
                            <p className="subtitle">Time & Attendance Management</p>
                        </div>
                    </div>
                    <button className="btn-manual"><Download size={14} /> User Manual</button>
                </div>
            </header>

            <main className="content-area">
                <section className="glass-card compact-form">
                    <h2 className="font-bold text-gray-700 mb-4 border-b pb-2">Filter Criteria</h2>
                    <div className="form-grid-horizontal">
                        <div className="input-group">
                            <label>From Date</label>
                            <input type="date" value={fromDate} onChange={(e) => setFromDate(e.target.value)} />
                        </div>
                        <div className="input-group">
                            <label>To Date</label>
                            <input type="date" value={toDate} onChange={(e) => setToDate(e.target.value)} />
                        </div>
                        <div className="input-group">
                            <label>Search Employee</label>
                            <div className="search-wrapper w-full">
                                <Search size={14} className="search-icon" />
                                <input type="text" placeholder="Search by Name or ID..." />
                            </div>
                        </div>
                    </div>
                    <div className="form-actions justify-end mt-4">
                        <button className="btn btn-submit">Generate Report</button>
                    </div>
                </section>

                <section className="glass-card mt-4">
                    <div className="text-center p-8 text-gray-500">
                        <Database size={48} className="mx-auto mb-2 opacity-50" />
                        <p>No records found for the selected period.</p>
                    </div>
                </section>
            </main>
        </div>
    );
}
