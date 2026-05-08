"use client";

import React, { useEffect, useState } from 'react';
import * as XLSX from 'xlsx';
import { Download, Check, RotateCcw, FileText, Printer, Copy, Search } from "lucide-react";
import { Paper, TextField, MenuItem, Autocomplete } from "@mui/material";
import DashboardLayout from "@/components/DashboardLayout";
import "../LabourMasterHRMS/style.css"; // Reuse the style

interface DropdownItem {
  value: string;
  text: string;
}

const AttendanceReportForm = () => {
  const API_BASE = 'http://localhost:5258/api/HRMS';

  const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
  const [managers, setManagers] = useState<any[]>([]);
  const [employees, setEmployees] = useState<any[]>([]);

  const [selectedBU, setSelectedBU] = useState<string>('');
  const [selectedManager, setSelectedManager] = useState<any>({ value: 'ALL', label: 'ALL' });
  const [selectedEmployee, setSelectedEmployee] = useState<any>({ value: 'ALL', label: 'ALL' });
  const [selectedMonth, setSelectedMonth] = useState('');

  const [attendanceData, setAttendanceData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState('');

  const part1 = Array.from({ length: 6 }, (_, i) => i + 26); // 26-31
  const part2 = Array.from({ length: 25 }, (_, i) => i + 1); // 1-25
  const attendanceDays = [...part1, ...part2];

  useEffect(() => {
    loadBusinessUnits();
    loadManagers();
  }, []);

  useEffect(() => {
    if (selectedManager && selectedManager.value !== 'ALL') {
      loadEmployees(selectedManager.value);
    } else {
      loadEmployees('ALL');
    }
    setSelectedEmployee({ value: 'ALL', label: 'ALL' });
  }, [selectedManager]);

  const loadBusinessUnits = async () => {
    try {
      const res = await fetch(`${API_BASE}/business-units?divCode=1`);
      const data = await res.json();
      setBusinessUnits(data.map((x: any) => ({
        value: x.value ?? x.divCode,
        text: x.text ?? x.unitName
      })));
    } catch (e) {
      console.error("Error loading BU", e);
    }
  };

  const loadManagers = async () => {
    try {
      const res = await fetch(`${API_BASE}/managers?divCode=1`);
      const data = await res.json();
      const list = data.map((x: any) => ({
        value: x.value ?? x.managerCode,
        label: x.text ?? x.managerName
      }));
      setManagers([{ value: 'ALL', label: 'ALL' }, ...list]);
    } catch (e) {
      console.error("Error loading managers", e);
    }
  };

  const loadEmployees = async (mngrCode: string) => {
    try {
      const res = await fetch(`${API_BASE}/employees-by-manager?divCode=1&mngrCode=${mngrCode}`);
      const data = await res.json();
      const list = data.map((x: any) => ({
        value: x.value,
        label: x.text
      }));
      setEmployees([{ value: 'ALL', label: 'ALL' }, ...list]);
    } catch (e) {
      console.error("Error loading employees", e);
    }
  };

  const formatMonthForAPI = (val: string) => {
    if (!val) return "";
    const [year, month] = val.split('-');
    const m = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
    return `${m[parseInt(month) - 1]} ${year}`;
  };

  const handleProcess = async () => {
    if (!selectedBU || !selectedMonth) {
      alert('Select Business Unit and Month');
      return;
    }

    setLoading(true);
    const mngrCode = selectedManager?.value || 'ALL';
    const userCode = selectedEmployee?.value || 'ALL';
    const monthStr = formatMonthForAPI(selectedMonth);

    const url = `${API_BASE}/attendance-report?div=${selectedBU}&mngrCode=${mngrCode}&userCode=${userCode}&month=${monthStr}`;

    try {
      const res = await fetch(url);
      const data = await res.json();
      setAttendanceData(data);
    } catch (e) {
      console.error("Process error", e);
    }
    setLoading(false);
  };

  const handleClear = () => {
    setSelectedBU('');
    setSelectedManager({ value: 'ALL', label: 'ALL' });
    setSelectedEmployee({ value: 'ALL', label: 'ALL' });
    setSelectedMonth('');
    setAttendanceData([]);
    setSearch('');
  };

  const filteredData = attendanceData.filter(row =>
    Object.values(row).some(v =>
      String(v).toLowerCase().includes(search.toLowerCase())
    )
  );

  const exportExcel = () => {
    const ws = XLSX.utils.json_to_sheet(filteredData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Attendance");
    XLSX.writeFile(wb, "Manager_Attendance_Report.xlsx");
  };

  const handlePrint = () => {
    const content = document.getElementById('print-area')?.innerHTML;
    const win = window.open('', '', 'width=1100,height=800');
    if (win && content) {
      win.document.write(`
        <html>
          <head>
            <title>Manager Attendance Report</title>
            <style>
              table { width: 100%; border-collapse: collapse; font-family: sans-serif; font-size: 10px; }
              th, td { border: 1px solid #ddd; padding: 4px; text-align: center; }
              th { background: #f4f4f4; }
            </style>
          </head>
          <body>
            <h2>Manager Attendance Report</h2>
            ${content}
          </body>
        </html>
      `);
      win.document.close();
      win.print();
    }
  };

  const handleCopy = () => {
    const csv = XLSX.utils.sheet_to_csv(XLSX.utils.json_to_sheet(filteredData), { FS: "\t" });
    navigator.clipboard.writeText(csv);
    alert('Copied to clipboard!');
  };

  const getDayWithSuffix = (d: number) => {
    if (d >= 11 && d <= 13) return `${d}th`;
    switch (d % 10) {
      case 1: return `${d}st`;
      case 2: return `${d}nd`;
      case 3: return `${d}rd`;
      default: return `${d}th`;
    }
  };

  return (
    <DashboardLayout>
      <div className="erp-container">
        {/* HEADER */}
        <header className="top-header">
          <div className="header-left">
            <div className="header-title">Manager Attendance Report</div>
          </div>
          <button className="manual-btn">
            <Download size={14} /> User Manual
          </button>
        </header>

        {/* FILTER CARD */}
        <Paper className="form-card" style={{ padding: 0, overflow: 'hidden' }}>
          <div className="primary-header" style={{
            background: '#dc3545',
            color: 'white',
            padding: '10px 15px',
            margin: 0,
            borderRadius: '8px 8px 0 0',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            borderBottom: 'none'
          }}>
            Primary Information
            <div style={{ display: 'flex', gap: '8px' }}>
              <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold', fontSize: '16px' }}>_</button>
              <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold', fontSize: '16px' }}>X</button>
            </div>
          </div>

          <div style={{ padding: '20px' }}>
            <div className="form-section-content">
              <div className="form-row five-col">
                <Field
                  label={<>Business Unit <span style={{ color: 'red' }}>*</span></>}
                  select
                  value={selectedBU}
                  onChange={(e: any) => setSelectedBU(e.target.value)}
                >
                  <MenuItem value="">--Select--</MenuItem>
                  {businessUnits.map(b => <MenuItem key={b.value} value={b.value}>{b.text}</MenuItem>)}
                </Field>

                <div className="field-box">
                  <label>Manager <span style={{ color: 'red' }}>*</span></label>
                  <Autocomplete
                    size="small"
                    options={managers}
                    getOptionLabel={(option) => option.label || ""}
                    value={selectedManager}
                    isOptionEqualToValue={(opt, val) => opt.value === val?.value}
                    onChange={(e, newVal) => setSelectedManager(newVal)}
                    renderInput={(params) => (
                      <TextField {...params} placeholder="Search Manager..." variant="outlined" sx={{ '& .MuiOutlinedInput-root': { borderRadius: '6px', fontSize: '13px', backgroundColor: '#fff' } }} />
                    )}
                  />
                </div>

                <div className="field-box">
                  <label>Employee <span style={{ color: 'red' }}>*</span></label>
                  <Autocomplete
                    size="small"
                    options={employees}
                    getOptionLabel={(option) => option.label || ""}
                    value={selectedEmployee}
                    isOptionEqualToValue={(opt, val) => opt.value === val?.value}
                    onChange={(e, newVal) => setSelectedEmployee(newVal)}
                    renderInput={(params) => (
                      <TextField {...params} placeholder="Search Employee..." variant="outlined" sx={{ '& .MuiOutlinedInput-root': { borderRadius: '6px', fontSize: '13px', backgroundColor: '#fff' } }} />
                    )}
                  />
                </div>

                <Field
                  label={<>Month <span style={{ color: 'red' }}>*</span></>}
                  type="month"
                  value={selectedMonth}
                  onChange={(e: any) => setSelectedMonth(e.target.value)}
                />
              </div>
            </div>

            <div className="action-bar" style={{ justifyContent: 'center', gap: '15px', borderTop: '1px solid #eee', marginTop: '10px', paddingTop: '15px' }}>
              <button className="submit-btn" onClick={handleProcess} disabled={loading} style={{ minWidth: '120px' }}>
                <Check size={16} /> {loading ? '...' : 'Process'}
              </button>
              <button className="clear-btn" onClick={handleClear} style={{ minWidth: '120px' }}>
                <RotateCcw size={16} /> Clear
              </button>
            </div>
          </div>
        </Paper>

        {/* RESULTS CARD */}
        <Paper className="form-card" style={{ marginTop: '20px', padding: 0, overflow: 'hidden' }}>
          <div className="primary-header" style={{
            background: '#dc3545',
            color: 'white',
            padding: '10px 15px',
            margin: 0,
            borderRadius: '8px 8px 0 0',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            borderBottom: 'none'
          }}>
            Existing Details
            <div style={{ display: 'flex', gap: '8px' }}>
              <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold', fontSize: '16px' }}>_</button>
              <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer', fontWeight: 'bold', fontSize: '16px' }}>X</button>
            </div>
          </div>

          <div className="record-section" style={{ border: 'none' }}>
            <div className="record-header" style={{ padding: '12px 15px' }}>
              <div style={{ display: 'flex', gap: '8px' }}>
                <button className="visibility-btn" onClick={() => handleCopy()}>Copy</button>
                <button className="visibility-btn" onClick={exportExcel}>Excel</button>
                <button className="visibility-btn" onClick={handlePrint}>Print</button>
              </div>

              <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                <label style={{ fontSize: '13px', color: '#64748b', fontWeight: 600 }}>Live Search:</label>
                <div style={{ position: 'relative', display: 'flex', alignItems: 'center' }}>
                  <Search size={14} style={{ position: 'absolute', left: '10px', color: '#64748b' }} />
                  <input
                    type="text"
                    value={search}
                    placeholder="Search anything..."
                    onChange={e => setSearch(e.target.value)}
                    style={{ border: '1px solid #ccc', padding: '6px 10px 6px 30px', borderRadius: '4px', fontSize: '13px', width: '250px' }}
                  />
                </div>
              </div>
            </div>

            <div id="print-area" className="table-container">
              <table className="custom-table" style={{ minWidth: '1800px' }}>
                <thead>
                  <tr>
                    <th style={{ position: 'sticky', left: 0, zIndex: 10, backgroundColor: '#f8fafc' }}>Zone</th>
                    <th style={{ position: 'sticky', left: '80px', zIndex: 10, backgroundColor: '#f8fafc' }}>Branch</th>
                    <th>Emp Code</th>
                    <th style={{ textAlign: 'left' }}>Emp Name</th>
                    {attendanceDays.map(d => (
                      <th key={d}>{getDayWithSuffix(d)}</th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {filteredData.length === 0 ? (
                    <tr>
                      <td colSpan={attendanceDays.length + 4} style={{ textAlign: 'center', padding: '40px', color: '#666' }}>
                        {loading ? 'Processing...' : 'No records found'}
                      </td>
                    </tr>
                  ) : (
                    filteredData.map((row, i) => (
                      <tr key={i}>
                        <td style={{ position: 'sticky', left: 0, background: 'white', fontWeight: 600, borderRight: '1px solid #eee' }}>{row.zone}</td>
                        <td style={{ position: 'sticky', left: '80px', background: 'white', borderRight: '1px solid #eee' }}>{row.branchName}</td>
                        <td style={{ fontWeight: 'bold', color: '#dc3545' }}>{row.employeeCode}</td>
                        <td style={{ whiteSpace: 'nowrap', textAlign: 'left' }}>{row.employeeName}</td>
                        {attendanceDays.map((d, idx) => {
                          const val = (row[`col${idx + 1}`] || '');
                          const isPresent = val.includes('P');
                          const isAbsent = val.includes('A');
                          return (
                            <td key={idx} style={{
                              textAlign: 'center',
                              backgroundColor: isPresent ? '#f0fdf4' : isAbsent ? '#fef2f2' : 'transparent',
                              borderRight: '1px solid #f1f5f9',
                              fontSize: '10px'
                            }}>
                              <span style={{
                                fontWeight: (isPresent || isAbsent) ? '700' : 'normal',
                                color: isPresent ? '#166534' : isAbsent ? '#991b1b' : 'inherit'
                              }}>
                                {val.split('|')[0] || val}
                              </span>
                            </td>
                          );
                        })}
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </div>
          </div>
        </Paper>
      </div>
    </DashboardLayout>
  );
};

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
        slotProps={{ inputLabel: { shrink: true } }}
        variant="outlined"
        sx={{
          '& .MuiOutlinedInput-root': {
            borderRadius: '6px',
            fontSize: '13px',
            backgroundColor: '#fff',
          }
        }}
      >
        {select ? children : null}
      </TextField>
    </div>
  );
}

export default AttendanceReportForm;