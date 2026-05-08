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

  useEffect(() => {
    loadBusinessUnits();
    loadZones();
    loadBranches('');
    loadLabours();
  }, []);

  useEffect(() => {
    if (selectedZone) {
      loadBranches(selectedZone);
    }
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
      value: x.value ?? x.zoneCode ?? x.branchCode,
      text: x.text ?? x.zoneName ?? x.branchName
    })));
  };

  const loadBranches = async (zoneCode: string) => {
    const res = await fetch(
      `${API_BASE}/GetBranches?zoneCode=${zoneCode || 'ALL'}&divCode=1`
    );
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

  const formatMonth = (value: string) => {
    const [year, month] = value.split('-');
    const m: any = {
      '01': 'JAN','02': 'FEB','03': 'MAR','04': 'APR',
      '05': 'MAY','06': 'JUN','07': 'JUL','08': 'AUG',
      '09': 'SEP','10': 'OCT','11': 'NOV','12': 'DEC'
    };
    return `${m[month]} ${year}`;
  };

  const handleProcess = async () => {
    if (!selectedBU || !selectedMonth) {
      alert('Select required fields');
      return;
    }

    setLoading(true);

    try {
      const url =
        `${API_BASE}/labour-attendance-time` +
        `?div=${selectedBU}` +
        `&zoneCode=${selectedZone || 'ALL'}` +
        `&branch=${selectedBranch || 'ALL'}` +
        `&month=${formatMonth(selectedMonth)}`;

      const res = await fetch(url);
      const data = await res.json();
      setAttendanceData(Array.isArray(data) ? data : []);

    } catch {
      alert("Error fetching report");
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

  const filteredData = attendanceData.filter(row =>
    Object.values(row).some(val =>
      String(val).toLowerCase().includes(search.toLowerCase())
    )
  );

  const exportToExcel = () => {
    const ws = XLSX.utils.json_to_sheet(filteredData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Attendance");
    XLSX.writeFile(wb, "Attendance_Report.xlsx");
  };

  const handlePrint = () => {
    const printContent = document.getElementById('print-area')?.innerHTML;
    const win = window.open('', '', 'width=900,height=650');

    if (win && printContent) {
      win.document.write(`<html><body>${printContent}</body></html>`);
      win.document.close();
      win.print();
    }
  };

  const handleCopy = () => {
    const text = JSON.stringify(filteredData, null, 2);
    navigator.clipboard.writeText(text);
    alert("Copied!");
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
    <div style={{ padding: 25, background: '#f3f4f6', minHeight: '100vh' }}>

      <div style={{
        background: '#dc2626',
        color: '#fff',
        padding: '15px',
        borderRadius: '8px',
        fontSize: '20px',
        fontWeight: 'bold',
        marginBottom: '20px'
      }}>
        Labour Attendance Report (Time) (2.2.1)
      </div>

      {/* FILTER */}
      <div style={{ background: '#fff', padding: '25px', borderRadius: '10px', marginBottom: '20px' }}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: '20px' }}>

          {/* DROPDOWNS */}
          {[
            { label: 'Business Unit', data: businessUnits, setter: setSelectedBU, value: selectedBU },
            { label: 'Zonal Office', data: zones, setter: setSelectedZone, value: selectedZone },
            { label: 'Branch Code', data: branches, setter: setSelectedBranch, value: selectedBranch },
            { label: 'Labour Code', data: labours, setter: setSelectedLabour, value: selectedLabour }
          ].map((field, i) => (
            <div key={i}>
              <label style={labelStyle}>{field.label}</label>
              <Select
                options={field.data.map(x => ({ value: x.value, label: x.text }))}
                value={field.data
                  .map(x => ({ value: x.value, label: x.text }))
                  .find(opt => opt.value === field.value) || null}
                onChange={(o: any) => field.setter(o?.value || '')}
              />
            </div>
          ))}

          {/* ✅ FIXED MONTH INPUT */}
          <div>
            <label style={labelStyle}>Attendance Month</label>
            <input
              type="month"
              value={selectedMonth}
              onChange={e => setSelectedMonth(e.target.value)}
              style={{ ...inputStyle, width: '100%' }}
            />
          </div>

        </div>

        <div style={{ marginTop: 20 }}>
          <button onClick={handleProcess} style={btnProcess}>{loading ? 'Processing...' : 'Process'}</button>
          <button onClick={clearForm} style={btnClear}>Clear</button>
        </div>
      </div>

      {/* BUTTONS */}
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 10 }}>
        <div>
          <button style={btnSmall} onClick={exportToExcel}>Export to Excel</button>
          <button style={btnSmall} onClick={handlePrint}>Print</button>
          <button style={btnSmall} onClick={handleCopy}>Copy</button>
        </div>

        <input placeholder="Search..." value={search} onChange={e => setSearch(e.target.value)} style={inputStyle}/>
      </div>

      {/* TABLE */}
      <div id="print-area" style={{ background: '#fff', borderRadius: '10px', overflow: 'auto' }}>
        <table style={{ width: '100%' }}>
          <thead>
            <tr style={{ background: 'red', color: '#fff' }}>
              <th style={th}>Zone</th>
              <th style={th}>Branch</th>
              <th style={th}>Labour Code</th>
              <th style={th}>Labour Name</th>
              <th style={th}>Status</th>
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
                  <td style={td}>{row.zoneName}</td>
                  <td style={td}>{row.branchName}</td>
                  <td style={td}>{row.labourCode}</td>
                  <td style={td}>{row.labourName}</td>
                  <td style={td}>{row.labourStatus}</td>
                  {attendanceDays.map((d, idx) => (
                    <td key={d} style={td}>{row[`col${idx + 1}`]}</td>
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

const labelStyle = { fontSize: '13px', fontWeight: 600, marginBottom: '6px', display: 'block' };
const inputStyle = { width: '250px', padding: '10px', borderRadius: '6px', border: '1px solid #ccc' };
const btnProcess = { background: '#16a34a', color: '#fff', padding: '10px 25px', borderRadius: 6, border: 'none', marginRight: '10px' };
const btnClear = { background: '#2563eb', color: '#fff', padding: '10px 25px', borderRadius: 6, border: 'none' };
const btnSmall = { marginRight: 8, padding: '6px 10px', border: '1px solid #ccc', borderRadius: 5 };
const th = { padding: '10px', border: '1px solid #e5e7eb', };
const td = { padding: '10px', border: '1px solid #e5e7eb' };
const empty = { padding: '20px', textAlign: 'center' };

export default AttendanceReportForm;