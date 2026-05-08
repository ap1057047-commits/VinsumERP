'use client';

import React, { useEffect, useState } from 'react';
import * as XLSX from 'xlsx';

// ✅ 1. Interface (Matches API exactly)
interface EmployeeSummary {
  actR_CODE: string;
  brancH_NAME: string;
  totaL_STAFF: number;
  puncH_BY_MOBILE: number;
  puncH_BY_BIOMAX: number;
  totaL_STAFF_ON_OD: number;
  totaL_STAFF_ON_LEAVE: number;
  totaL_ABSENT: number;
  iN_PUNCH_MISS: number;
  ouT_PUNCH_MISS: number;
  stafF_LATE_COMING: number;
  stafF_EARLY_DEPARTURE: number;
}

const EmployeeSummaryReport = () => {
  const API_URL = "http://localhost:5258/api/HRMS/employee-summary";

  const [data, setData] = useState<EmployeeSummary[]>([]);
  const [filteredData, setFilteredData] = useState<EmployeeSummary[]>([]);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  // ✅ Pagination States
  const [currentPage, setCurrentPage] = useState(1);
  const [recordsPerPage] = useState(10); // Ek page par 10 records

  const fetchData = async () => {
    try {
      setLoading(true);
      setError("");
      const res = await fetch(API_URL);
      if (!res.ok) throw new Error(`API Error: ${res.status}`);
      const json = await res.json();
      const finalData = Array.isArray(json) ? json : (json.data || []);
      setData(finalData);
      setFilteredData(finalData);
      setCurrentPage(1); // Reset to page 1 on new fetch
    } catch (err: any) {
      setError("Failed to load data. Please check CORS or API connection.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  // ✅ Search Logic
  useEffect(() => {
    const lowerSearch = search.toLowerCase();
    const result = data.filter(item => 
      item.brancH_NAME?.toLowerCase().includes(lowerSearch) ||
      item.actR_CODE?.toLowerCase().includes(lowerSearch)
    );
    setFilteredData(result);
    setCurrentPage(1); // Search karne par page 1 par wapas le jaye
  }, [search, data]);

  // ✅ Pagination Calculation
  const indexOfLastRecord = currentPage * recordsPerPage;
  const indexOfFirstRecord = indexOfLastRecord - recordsPerPage;
  const currentRecords = filteredData.slice(indexOfFirstRecord, indexOfLastRecord);
  const totalPages = Math.ceil(filteredData.length / recordsPerPage);

  const exportToExcel = () => {
    const worksheet = XLSX.utils.json_to_sheet(filteredData);
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, "Summary");
    XLSX.writeFile(workbook, "Employee_Summary.xlsx");
  };

  return (
    <div style={{ padding: '15px', fontFamily: 'Calisto MT, serif', backgroundColor: '#fff' }}>
      
      {/* 🔴 Top Red Header */}
      <div style={{ backgroundColor: 'red', color: 'white', padding: '12px 20px', fontSize: '18px', fontWeight: 'bold', marginBottom: '20px' }}>
        Attendance Summary Report (2.2.1)
      </div>

      {/* 🔘 Gray Primary Info Bar */}
      <div style={{ backgroundColor: 'slategray', color: 'white', padding: '10px 15px', borderRadius: '4px 4px 0 0', fontSize: '16px' }}>
        Primary Information
      </div>

      {/* 📦 Main Content Card */}
      <div style={{ border: '1px solid #ccc', padding: '20px', backgroundColor: '#fff', boxShadow: '0 2px 4px rgba(0,0,0,0.1)' }}>
        
        {/* Tools Section */}
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-end', marginBottom: '20px' }}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: '12px' }}>
            <h3 style={{ margin: 0, color: '#333' }}>Yesterday's Employee Summary Report</h3>
            <button onClick={exportToExcel} style={btnSuccess}>📥 Download Excel</button>
          </div>

          <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end' }}>
            <input
              type="text"
              placeholder="Search by Branch or Zone..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              style={searchInputStyle}
            />
          </div>
        </div>

        {/* 📊 Table Section */}
        <div style={{ overflowX: 'auto' }}>
          {loading && <p style={{ textAlign: 'center' }}>Loading data...</p>}
          {error && <p style={{ color: 'red', textAlign: 'center' }}>{error}</p>}

          <table style={{ width: '100%', borderCollapse: 'collapse', border: '1px solid #dee2e6' }}>
            <thead style={{ backgroundColor: 'slategray', color: 'white' }}>
              <tr style={{ fontSize: '12px', textAlign: 'center' }}>
                <th style={thStyle}>Zone</th>
                <th style={thStyle}>Branch</th>
                <th style={thStyle}>Total Staff</th>
                <th style={thStyle}>Total PUNCH BY (MOBILE)</th>
                <th style={thStyle}>Total PUNCH BY (BIOMAX)</th>
                <th style={thStyle}>Total Staff on Official Duty</th>
                <th style={thStyle}>Total Staff Absent</th>
                <th style={thStyle}>Total Staff on Leave</th>
                <th style={thStyle}>Total In Punch Miss</th>
                <th style={thStyle}>Total Out Punch Miss</th>
                <th style={thStyle}>Total Late Coming</th>
                <th style={thStyle}>Total Early Departure</th>
              </tr>
            </thead>
            <tbody>
              {currentRecords.length > 0 ? (
                currentRecords.map((item, index) => (
                  <tr key={index} style={{ textAlign: 'center', fontSize: '13px', backgroundColor: index % 2 === 0 ? '#fff' : '#f8f9fa' }}>
                    <td style={{ ...tdStyle, fontWeight: 'bold' }}>{item.actR_CODE}</td>
                    <td style={tdStyle}>{item.brancH_NAME}</td>
                    <td style={tdStyle}>{item.totaL_STAFF}</td>
                    <td style={tdStyle}>{item.puncH_BY_MOBILE}</td>
                    <td style={tdStyle}>{item.puncH_BY_BIOMAX}</td>
                    <td style={tdStyle}>{item.totaL_STAFF_ON_OD}</td>
                    <td style={tdStyle}>{item.totaL_ABSENT}</td>
                    <td style={tdStyle}>{item.totaL_STAFF_ON_LEAVE}</td>
                    <td style={tdStyle}>{item.iN_PUNCH_MISS}</td>
                    <td style={tdStyle}>{item.ouT_PUNCH_MISS}</td>
                    <td style={tdStyle}>{item.stafF_LATE_COMING}</td>
                    <td style={tdStyle}>{item.stafF_EARLY_DEPARTURE}</td>
                  </tr>
                ))
              ) : (
                !loading && <tr><td colSpan={12} style={{ textAlign: 'center', padding: '30px' }}>No records found.</td></tr>
              )}
            </tbody>
          </table>
        </div>

        {/* 🔢 Pagination UI */}
        <div style={{ display: 'flex', justifyContent: 'center', marginTop: '20px', gap: '5px' }}>
          <button 
            disabled={currentPage === 1} 
            onClick={() => setCurrentPage(prev => prev - 1)}
            style={currentPage === 1 ? pagBtnDisabled : pagBtnActive}
          > Previous </button>

          {[...Array(totalPages)].map((_, i) => (
            <button 
              key={i} 
              onClick={() => setCurrentPage(i + 1)}
              style={currentPage === i + 1 ? pagNumActive : pagNumBtn}
            > {i + 1} </button>
          ))}

          <button 
            disabled={currentPage === totalPages || totalPages === 0} 
            onClick={() => setCurrentPage(prev => prev + 1)}
            style={currentPage === totalPages || totalPages === 0 ? pagBtnDisabled : pagBtnActive}
          > Next </button>
        </div>
      </div>
    </div>
  );
};

// --- Styles ---
const thStyle: React.CSSProperties = { padding: '12px 8px', border: '1px solid #ccc', verticalAlign: 'middle' };
const tdStyle: React.CSSProperties = { padding: '10px 5px', border: '1px solid #dee2e6' };
const btnSuccess: React.CSSProperties = { backgroundColor: '#28a745', color: 'white', border: 'none', padding: '10px 20px', borderRadius: '4px', cursor: 'pointer', fontSize: '15px', width: 'fit-content' };
const searchInputStyle: React.CSSProperties = { padding: '10px 12px', width: '300px', border: '1px solid #ccc', borderRadius: '5px', fontSize: '14px', outline: 'none' };

// Pagination Styles
const pagBtnActive: React.CSSProperties = { padding: '8px 15px', border: '1px solid slategray', backgroundColor: 'white', cursor: 'pointer', borderRadius: '4px' };
const pagBtnDisabled: React.CSSProperties = { padding: '8px 15px', border: '1px solid #ddd', backgroundColor: '#eee', color: '#888', cursor: 'not-allowed', borderRadius: '4px' };
const pagNumBtn: React.CSSProperties = { padding: '8px 12px', border: '1px solid #ddd', backgroundColor: 'white', cursor: 'pointer', borderRadius: '4px' };
const pagNumActive: React.CSSProperties = { padding: '8px 12px', border: '1px solid slategray', backgroundColor: 'slategray', color: 'white', fontWeight: 'bold', borderRadius: '4px' };

export default EmployeeSummaryReport;