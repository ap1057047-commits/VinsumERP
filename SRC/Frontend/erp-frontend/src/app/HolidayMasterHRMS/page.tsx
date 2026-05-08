"use client";
import React, { useState, useEffect, useMemo } from "react";
import {
    Download, Search, Plus, ChevronLeft, ChevronRight,
    Calendar, Info, RotateCcw, Check, FileSpreadsheet, Copy, CheckCircle2, Edit3, Trash2
} from "lucide-react";
import { Paper, TextField, MenuItem } from "@mui/material";
import "./style.css";
import axios from "axios";
import Swal from 'sweetalert2';
import * as XLSX from "xlsx";
import DashboardLayout from "@/components/DashboardLayout";
import { useAppSelector } from "@/store/hooks";

const API_URL = "http://localhost:5258/api/HRMS/HolidayMaster";
const DIV_CODE = 1;

const COLORS = [
    { name: "Blue", value: "#3b82f6" },
    { name: "Holi Pink", value: "#d81b60" },
    { name: "Gandhi Gray", value: "#6c757d" },
    { name: "Puja Dark", value: "#4b5563" },
    { name: "Election Red", value: "#dc2626" },
    { name: "Independence Orange", value: "#f59e0b" },
    { name: "Cyan", value: "#06b6d4" },
    { name: "Green", value: "#10b981" }
];

export default function HolidayMasterPage() {
    const { user } = useAppSelector((state: any) => state.auth);
    
    // UI State
    const [viewDate, setViewDate] = useState(new Date()); // For calendar navigation
    const [loading, setLoading] = useState(false);
    const [events, setEvents] = useState<any[]>([]);
    const [branches, setBranches] = useState<any[]>([]);
    
    // Form State
    const [formData, setFormData] = useState({
        holidayName: "",
        eventDate: "",
        branchCode: "ALL",
        color: COLORS[0].value
    });
    const [editOriginalData, setEditOriginalData] = useState<any>(null);

    useEffect(() => {
        fetchInitialData();
    }, []);

    const fetchInitialData = async () => {
        setLoading(true);
        try {
            const timestamp = new Date().getTime();
            const [evRes, brRes] = await Promise.all([
                axios.get(`${API_URL}/GetHolidays?divCode=${DIV_CODE}&_=${timestamp}`),
                axios.get(`${API_URL}/GetBranches?divCode=${DIV_CODE}&_=${timestamp}`)
            ]);

            setEvents(Array.isArray(evRes.data) ? evRes.data : []);
            setBranches(Array.isArray(brRes.data) ? brRes.data : []);
        } catch (error) {
            console.error("Scale load error:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleInputChange = (field: string) => (e: any) => {
        const val = e.target.value;
        setFormData(prev => ({
            ...prev,
            [field]: field === 'holidayName' ? val.toUpperCase() : val
        }));
    };

    const handleClear = () => {
        setFormData({
            holidayName: "",
            eventDate: "",
            branchCode: "ALL",
            color: COLORS[0].value
        });
        setEditOriginalData(null);
    };

    const handleEdit = (row: any) => {
        setFormData({
            holidayName: row.title,
            eventDate: row.start,
            branchCode: row.zoneCode || "ALL",
            color: row.backgroundColor
        });
        setEditOriginalData({
            holidayName: row.title,
            eventDate: row.start
        });
        // Scroll to month of event
        if (row.start) {
            setViewDate(new Date(row.start));
        }
    };

    const handleSave = async () => {
        if (!formData.holidayName || !formData.eventDate) {
            Swal.fire("Warning", "Event Name and Date are required!", "warning");
            return;
        }

        try {
            if (editOriginalData) {
                const payload = {
                    DivCode: DIV_CODE,
                    NewHolidayName: formData.holidayName,
                    NewEventDate: formData.eventDate,
                    NewColor: formData.color,
                    OldHolidayName: editOriginalData.holidayName,
                    OldEventDate: editOriginalData.eventDate,
                    User: user?.id || "SYSTEM"
                };
                const res = await axios.post(`${API_URL}/UpdateHoliday`, payload);
                if (res.data) {
                    Swal.fire("Success", "Holiday Updated Successfully !", "success");
                    handleClear();
                    fetchInitialData();
                }
            } else {
                const payload = {
                    DivCode: DIV_CODE,
                    HolidayName: formData.holidayName,
                    EventDate: formData.eventDate,
                    BranchCode: formData.branchCode,
                    Color: formData.color,
                    User: user?.id || "SYSTEM"
                };
                const res = await axios.post(`${API_URL}/SaveHoliday`, payload);
                if (res.data) {
                    Swal.fire("Success", "Holiday Added Successfully !", "success");
                    handleClear();
                    fetchInitialData();
                }
            }
        } catch (error: any) {
            Swal.fire("Error", error.response?.data?.Message || error.message, "error");
        }
    };

    // Calendar Navigation
    const navToday = () => setViewDate(new Date());
    const navPrev = () => setViewDate(new Date(viewDate.getFullYear(), viewDate.getMonth() - 1, 1));
    const navNext = () => setViewDate(new Date(viewDate.getFullYear(), viewDate.getMonth() + 1, 1));

    // Calendar Grid Logic
    const calendarData = useMemo(() => {
        const year = viewDate.getFullYear();
        const month = viewDate.getMonth();
        
        const firstDay = new Date(year, month, 1);
        const lastDay = new Date(year, month + 1, 0);
        
        const startingDay = firstDay.getDay(); // 0-6
        const totalDays = lastDay.getDate();
        
        // Previous month filler
        const prevMonthLastDay = new Date(year, month, 0).getDate();
        const prevDays = [];
        for (let i = startingDay - 1; i >= 0; i--) {
            prevDays.push({ day: prevMonthLastDay - i, current: false, dateStr: `${year}-${month}-${prevMonthLastDay - i}` });
        }
        
        // Current month days
        const currentDays = [];
        for (let i = 1; i <= totalDays; i++) {
            const dateStr = `${year}-${(month + 1).toString().padStart(2, '0')}-${i.toString().padStart(2, '0')}`;
            currentDays.push({ day: i, current: true, dateStr });
        }
        
        // Next month filler
        const nextDays = [];
        const totalCells = 42; // 6 rows
        const currentCount = prevDays.length + currentDays.length;
        for (let i = 1; i <= totalCells - currentCount; i++) {
             nextDays.push({ day: i, current: false, dateStr: `${year}-${month + 2}-${i}` });
        }
        
        return [...prevDays, ...currentDays, ...nextDays];
    }, [viewDate]);

    const monthName = viewDate.toLocaleString('default', { month: 'long' });
    const yearName = viewDate.getFullYear();

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-title">Holiday Master</div>
                    <button className="manual-btn"><Download size={14} /> User Manual</button>
                </header>

                <div className="holiday-main-layout">
                    {/* LEFT SIDEBAR */}
                    <aside className="sidebar-panel">
                        {/* EVENT LIST */}
                        <Paper className="side-card">
                            <div className="side-card-title">Event List</div>
                            <div className="event-list-scroll">
                                {events.length === 0 ? <div style={{fontSize: '11px', color: '#94a3b8', textAlign: 'center'}}>No Events</div> :
                                    events.sort((a,b) => a.start.localeCompare(b.start)).map((ev, idx) => (
                                        <button 
                                            key={idx} 
                                            className="event-item-btn" 
                                            style={{ backgroundColor: ev.backgroundColor || '#3b82f6' }}
                                            onClick={() => handleEdit(ev)}
                                        >
                                            {ev.title} - {ev.zoneCode || 'ALL'}
                                        </button>
                                    ))
                                }
                            </div>
                        </Paper>

                        {/* CREATE/EDIT FORM */}
                        <Paper className="side-card">
                            <div className="side-card-title">{editOriginalData ? "Update Event" : "Create Event"}</div>
                            
                            <div className="color-palette">
                                {COLORS.map(c => (
                                    <div 
                                        key={c.value} 
                                        className={`color-square ${formData.color === c.value ? 'selected' : ''}`}
                                        style={{ backgroundColor: c.value }}
                                        onClick={() => setFormData(p => ({...p, color: c.value}))}
                                        title={c.name}
                                    />
                                ))}
                            </div>

                            <div className="side-field-wrapper">
                                <label>Event Name</label>
                                <TextField 
                                    fullWidth size="small" 
                                    placeholder="EVENT NAME" 
                                    value={formData.holidayName}
                                    onChange={handleInputChange('holidayName')}
                                    slotProps={{ input: { style: { fontSize: '13px' }}}}
                                />
                            </div>

                            <div className="side-field-wrapper">
                                <label>Event Date</label>
                                <TextField 
                                    fullWidth size="small" type="date"
                                    value={formData.eventDate}
                                    onChange={handleInputChange('eventDate')}
                                    slotProps={{ input: { style: { fontSize: '13px' }}, inputLabel: { shrink: true }}}
                                />
                            </div>

                            <div className="side-field-wrapper">
                                <label>Branch</label>
                                <TextField 
                                    select fullWidth size="small"
                                    value={formData.branchCode}
                                    onChange={handleInputChange('branchCode')}
                                    slotProps={{ input: { style: { fontSize: '13px' }}}}
                                >
                                    <MenuItem value="ALL">ALL Branches</MenuItem>
                                    {branches.map(b => <MenuItem key={b.branchCode} value={b.branchCode}>{b.fullName}</MenuItem>)}
                                </TextField>
                            </div>

                            <div className="form-actions">
                                <button className="btn-add" onClick={handleSave}>
                                    <Plus size={16} /> {editOriginalData ? "Update" : "Add"}
                                </button>
                                <button className="btn-clear-side" onClick={handleClear}>
                                    <RotateCcw size={16} /> Clear
                                </button>
                            </div>
                        </Paper>
                    </aside>

                    {/* MAIN CALENDAR */}
                    <main className="calendar-panel">
                        <div className="calendar-header">
                            <div className="month-label">{monthName} {yearName}</div>
                            <div className="cal-nav">
                                <button className="nav-btn" onClick={navToday}>today</button>
                                <button className="nav-btn-arrow" onClick={navPrev}><ChevronLeft size={18} /></button>
                                <button className="nav-btn-arrow" onClick={navNext}><ChevronRight size={18} /></button>
                            </div>
                        </div>

                        <div className="calendar-grid-wrapper">
                            <div className="calendar-grid">
                                {["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"].map(d => (
                                    <div key={d} className="weekday-header">{d}</div>
                                ))}
                                {calendarData.map((cell, idx) => {
                                    const dayEvents = events.filter(e => e.start === cell.dateStr);
                                    const isToday = cell.dateStr === new Date().toISOString().split('T')[0];
                                    
                                    return (
                                        <div 
                                            key={idx} 
                                            className={`day-cell ${cell.current ? '' : 'other-month'} ${isToday ? 'today' : ''}`}
                                            onClick={() => {
                                                if(cell.current) setFormData(p => ({...p, eventDate: cell.dateStr}));
                                            }}
                                        >
                                            <div className="day-number">{cell.day}</div>
                                            <div className="day-events">
                                                {dayEvents.map((ev, eIdx) => (
                                                    <div 
                                                        key={eIdx} 
                                                        className="day-event-pill" 
                                                        style={{ backgroundColor: ev.backgroundColor }}
                                                        onClick={(e) => { e.stopPropagation(); handleEdit(ev); }}
                                                        title={`${ev.title} (${ev.zoneCode || 'ALL'})`}
                                                    >
                                                        {ev.title}
                                                    </div>
                                                ))}
                                            </div>
                                        </div>
                                    );
                                })}
                            </div>
                        </div>
                    </main>
                </div>
            </div>
        </DashboardLayout>
    );
}
