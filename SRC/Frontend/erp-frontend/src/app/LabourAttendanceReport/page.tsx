'use client';

import React, { useEffect, useState } from 'react';
import Select from 'react-select';
import * as XLSX from 'xlsx';

interface DropdownItem {
  value: string;
  text: string;
}

interface ReportRow {
  [key: string]: any;
}

const AttendanceReportForm = () => {

  const API_BASE = 'http://localhost:5258/api/HRMS';

  // STATES
  const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
  const [zones, setZones] = useState<DropdownItem[]>([]);
  const [branches, setBranches] = useState<DropdownItem[]>([]);
  const [labours, setLabours] = useState<DropdownItem[]>([]);

  const [selectedBU, setSelectedBU] = useState('');
  const [selectedZone, setSelectedZone] = useState('');
  const [selectedBranch, setSelectedBranch] = useState('');
  const [selectedLabour, setSelectedLabour] = useState('');
  const [selectedMonth, setSelectedMonth] = useState('');

  const [loading, setLoading] = useState(false);
  const [attendanceData, setAttendanceData] = useState<ReportRow[]>([]);
  const [search, setSearch] = useState('');

  const attendanceDays = Array.from({ length: 31 }, (_, i) =>
    (i + 1).toString().padStart(2, '0')
  );

  // LOAD DATA
  useEffect(() => {
    loadBusinessUnits();
    loadZones();
    loadBranches('');
    loadLabours();
  }, []);

  useEffect(() => {
    if (selectedZone) loadBranches(selectedZone);
  }, [selectedZone]);

  const loadBusinessUnits = async () => {
    const res = await fetch(`${API_BASE}/business-units?divCode=1`);
    const data = await res.json();
    setBusinessUnits(data.map((x: any) => ({
      value: x.value ?? x.divCode,
      text: x.text ?? x.unitName
    })));
  };

  const loadZones = async () => {
    const res = await fetch(`${API_BASE}/attendance-report/zones?divCode=1`);
    const data = await res.json();
    setZones(data.map((x: any) => ({
      value: x.value ?? x.branchCode,
      text: x.text ?? x.branchName
    })));
  };

  const loadBranches = async (zoneCode: string) => {
    const res = await fetch(`${API_BASE}/GetBranches?zoneCode=${zoneCode || 'ALL'}&divCode=1`);
    const data = await res.json();
    setBranches(data.map((x: any) => ({
      value: x.value ?? x.branchCode,
      text: x.text ?? x.branchName
    })));
  };

  const loadLabours = async () => {
    const res = await fetch(`${API_BASE}/Labour/list?divCode=1`);
    const data = await res.json();
    setLabours(data.map((x: any) => ({
      value: x.value ?? x.labourCode,
      text: x.text ?? x.labourName
    })));
  };

  // PROCESS
  const handleProcess = async () => {
    if (!selectedBU || !selectedMonth) {
      alert('Select required fields');
      return;
    }

    setLoading(true);

    try {
      const url =
        `${API_BASE}/labour-attendance` +
        `?divCode=${selectedBU}` +
        `&month=${selectedMonth}` +
        `&labourCode=${selectedLabour || 'ALL'}`;

      const res = await fetch(url);
      const data = await res.json();
      setAttendanceData(data);

    } catch {
      alert("Error fetching data");
    } finally {
      setLoading(false);
    }
  };

  const clearForm = () => {
    setSelectedBU('');
    setSelectedZone('');
    setSelectedBranch('');
    setSelectedLabour('');
    setSelectedMonth('');
    setAttendanceData([]);
  };

  // SEARCH
  const filteredData = attendanceData.filter(row =>
    Object.values(row).some(val =>
      String(val).toLowerCase().includes(search.toLowerCase())
    )
  );

  // EXPORT
  const exportToExcel = () => {
    const ws = XLSX.utils.json_to_sheet(filteredData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Attendance");
    XLSX.writeFile(wb, "Attendance_Report.xlsx");
  };

  // PRINT
  const handlePrint = () => {
    const content = document.getElementById('print-area')?.innerHTML;
    const win = window.open('', '', 'width=900,height=650');
    if (win && content) {
      win.document.write(`<html><body>${content}</body></html>`);
      win.document.close();
      win.print();
    }
  };

  // COPY
  const handleCopy = () => {
    navigator.clipboard.writeText(JSON.stringify(filteredData, null, 2));
    alert('Copied!');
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
    <div style={{ padding: '20px', backgroundColor: '#f3f4f6', minHeight: '100vh' }}>

      {/* HEADER */}
      <div style={headerStyle}>
        Labour Attendance Report
      </div>

      {/* FILTER */}
      <div style={cardStyle}>
        <div style={{ display: 'flex', gap: '20px', flexWrap: 'wrap' }}>

          <div>
            <label style={labelStyle}>Business Unit</label>
            <Select
              placeholder="Select"
              options={businessUnits.map(x => ({ value: x.value, label: x.text }))}
              onChange={(o: any) => setSelectedBU(o?.value)}
              styles={{ container: base => ({ ...base, width: 180 }) }}
            />
          </div>

          <div>
            <label style={labelStyle}>Zone Office</label>
            <Select
              placeholder="Select"
              options={zones.map(x => ({ value: x.value, label: x.text }))}
              onChange={(o: any) => setSelectedZone(o?.value)}
              styles={{ container: base => ({ ...base, width: 180 }) }}
            />
          </div>

          <div>
            <label style={labelStyle}>Branch Code</label>
            <Select
              placeholder="Select"
              options={branches.map(x => ({ value: x.value, label: x.text }))}
              onChange={(o: any) => setSelectedBranch(o?.value)}
              styles={{ container: base => ({ ...base, width: 180 }) }}
            />
          </div>

          <div>
            <label style={labelStyle}>Labour Code</label>
            <Select
              placeholder="Select"
              options={labours.map(x => ({ value: x.value, label: x.text }))}
              onChange={(o: any) => setSelectedLabour(o?.value)}
              styles={{ container: base => ({ ...base, width: 180 }) }}
            />
          </div>

          <div>
            <label style={labelStyle}>Attendance Month</label>
            <input type="month" value={selectedMonth} onChange={e => setSelectedMonth(e.target.value)} style={inputStyle} />
          </div>

        </div>

        <div style={{ marginTop: 20 }}>
          <button onClick={handleProcess} style={btnProcess}>
            {loading ? 'Processing...' : 'Process'}
          </button>

          <button onClick={clearForm} style={btnClear}>
            Clear
          </button>
        </div>
      </div>

      {/* BUTTONS */}
      <div style={topBar}>
        <div>
          <button style={btnSmall} onClick={exportToExcel}>Export Excel</button>
          <button style={btnSmall} onClick={handlePrint}>Print</button>
          <button style={btnSmall} onClick={handleCopy}>Copy</button>
        </div>

        <input placeholder="Search..." value={search} onChange={e => setSearch(e.target.value)} style={inputStyle} />
      </div>

      {/* TABLE */}
      <div id="print-area" style={tableContainer}>
        <table style={{ width: '100%', borderCollapse: 'collapse' }}>
          <thead>
            <tr style={{ background: 'red', color: '#fff' }}>
              <th style={th}>Zone</th>
              <th style={th}>Branch</th>
              <th style={th}>Labour Code</th>
              <th style={th}>Labour Name</th>
              {attendanceDays.map(d => (
                <th key={d} style={th}>{getDayWithSuffix(parseInt(d))}</th>
              ))}
            </tr>
          </thead>

          <tbody>
            {filteredData.length === 0 ? (
              <tr><td colSpan={40} style={empty}>No Data Found</td></tr>
            ) : (
              filteredData.map((row, i) => (
                <tr key={i}>
                  <td style={td}>{row.zoneCode}</td>
                  <td style={td}>{row.branchCode}</td>
                  <td style={td}>{row.labourCode}</td>
                  <td style={td}>{row.labourName}</td>
                  {attendanceDays.map(day => (
                    <td key={day} style={td}>{row[`day${day}`]}</td>
                  ))}
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

    </div>
  );
};

// STYLES
const headerStyle = { background: '#c40000', color: '#fff', padding: '14px 20px', fontSize: '18px', fontWeight: 'bold', borderRadius: '4px', marginBottom: '15px' };
const cardStyle = { background: '#fff', padding: '18px', borderRadius: '6px', marginBottom: '16px' };
const topBar = { display: 'flex', justifyContent: 'space-between', marginBottom: 10 };

const labelStyle = { fontSize: '12px', fontWeight: 600, marginBottom: '4px', display: 'block' };
const inputStyle = { width: '180px', padding: '6px', borderRadius: '4px', border: '1px solid #ccc' };

const btnProcess = { background: '#dc2626', color: '#fff', padding: '9px 26px', borderRadius: 6, border: 'none', marginRight: '10px' };
const btnClear = { background: '#2563eb', color: '#fff', padding: '9px 26px', borderRadius: 6, border: 'none' };
const btnSmall = { marginRight: 8, padding: '6px 10px', border: '1px solid #ccc', borderRadius: 5 };

const th = { padding: '8px', border: '1px solid #9ca3af' };
const td = { padding: '8px', border: '1px solid #e5e7eb' };
const empty = { padding: '20px', textAlign: 'center' };
const tableContainer = { background: '#fff', borderRadius: '6px', overflowX: 'auto' };

export default AttendanceReportForm;