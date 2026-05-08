'use client';

import React, { useEffect, useState, useMemo } from 'react';
import {
  Box,
  Typography,
  Paper,
  Grid,
  Button,
  TextField,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TablePagination,
  CircularProgress,
  IconButton,
  Tooltip,
  MenuItem,
  Select,
  FormControl,
  InputLabel,
  Autocomplete
} from '@mui/material';
import {
  Search as SearchIcon,
  FileDownload as ExportIcon,
  Print as PrintIcon,
  ContentCopy as CopyIcon,
  Clear as ClearIcon,
  PlayArrow as ProcessIcon
} from '@mui/icons-material';
import * as XLSX from 'xlsx';

// --- Types ---
interface DropdownItem {
  value: string;
  text: string;
}

interface ReportRow {
  zoneName: string;
  branchName: string;
  labourCode: string;
  labourName: string;
  labourStatus: string;
  [key: string]: any;
}

// --- Component ---
const AttendanceReportForm = () => {
  const API_BASE = 'http://localhost:5258/api/HRMS';

  // --- State ---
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

  // Pagination State
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);

  const attendanceDays = useMemo(() =>
    Array.from({ length: 31 }, (_, i) => (i + 1).toString().padStart(2, '0')),
    []);

  // --- Effects ---
  useEffect(() => {
    loadBusinessUnits();
    loadZones();
    loadBranches('ALL');
    loadLabours();
  }, []);

  useEffect(() => {
    if (selectedZone) {
      loadBranches(selectedZone);
    }
  }, [selectedZone]);

  // --- Data Loading ---
  const loadBusinessUnits = async () => {
    try {
      const res = await fetch(`${API_BASE}/business-units?divCode=1`);
      const data = await res.json();
      setBusinessUnits(data.map((x: any) => ({
        value: x.value ?? x.divCode,
        text: x.text ?? x.unitName
      })));
    } catch (err) { console.error(err); }
  };

  const loadZones = async () => {
    try {
      const res = await fetch(`${API_BASE}/attendance-report/zones?divCode=1`);
      const data = await res.json();
      const mapped = data.map((x: any) => ({
        value: x.value ?? x.zoneCode ?? x.branchCode,
        text: x.text ?? x.zoneName ?? x.branchName
      }));
      setZones([{ value: 'ALL', text: 'ALL' }, ...mapped]);
    } catch (err) { console.error(err); }
  };

  const loadBranches = async (zoneCode: string) => {
    try {
      const res = await fetch(`${API_BASE}/GetBranches?zoneCode=${zoneCode || 'ALL'}&divCode=1`);
      const data = await res.json();
      const mapped = data.map((x: any) => ({
        value: x.value ?? x.branchCode,
        text: x.text ?? x.branchName
      }));
      setBranches([{ value: 'ALL', text: 'ALL' }, ...mapped]);
    } catch (err) { console.error(err); }
  };

  const loadLabours = async () => {
    try {
      const res = await fetch(`${API_BASE}/Labour/list?divCode=1`);
      const data = await res.json();
      setLabours(data.map((x: any) => ({
        value: x.value ?? x.labourCode,
        text: x.text ?? x.labourName
      })));
    } catch (err) { console.error(err); }
  };

  const formatMonth = (value: string) => {
    if (!value) return "";
    const [year, month] = value.split('-');
    const m: any = {
      '01': 'JAN', '02': 'FEB', '03': 'MAR', '04': 'APR',
      '05': 'MAY', '06': 'JUN', '07': 'JUL', '08': 'AUG',
      '09': 'SEP', '10': 'OCT', '11': 'NOV', '12': 'DEC'
    };
    return `${m[month]}-${year}`;
  };

  const handleProcess = async () => {
    if (!selectedBU || !selectedMonth) {
      alert('Please select Business Unit and Month');
      return;
    }

    setLoading(true);
    setPage(0);

    try {
      const url = `${API_BASE}/GetAttendResultReport?div=${selectedBU}&zoneCode=${selectedZone || 'ALL'}&branch=${selectedBranch || 'ALL'}&month=${formatMonth(selectedMonth)}`;
      const res = await fetch(url);
      const data = await res.json();
      setAttendanceData(Array.isArray(data) ? data : []);
    } catch (error) {
      console.error(error);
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
    setSearch('');
    setPage(0);
  };

  // --- Filters & Helpers ---
  const filteredData = useMemo(() => {
    return attendanceData.filter(row => {
      const matchesSearch = Object.values(row).some(val =>
        String(val).toLowerCase().includes(search.toLowerCase())
      );
      const matchesLabour = !selectedLabour || row.labourCode === selectedLabour;
      return matchesSearch && matchesLabour;
    });
  }, [attendanceData, search, selectedLabour]);

  const paginatedData = useMemo(() => {
    return filteredData.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage);
  }, [filteredData, page, rowsPerPage]);

  const getDayWithSuffix = (d: number) => {
    if (d >= 11 && d <= 13) return `${d}th`;
    switch (d % 10) {
      case 1: return `${d}st`;
      case 2: return `${d}nd`;
      case 3: return `${d}rd`;
      default: return `${d}th`;
    }
  };

  // --- Export Actions ---
  const exportToExcel = () => {
    const ws = XLSX.utils.json_to_sheet(filteredData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Attendance");
    XLSX.writeFile(wb, "Labour_Attendance_Report.xlsx");
  };

  const handlePrint = () => {
    window.print();
  };

  const handleCopy = () => {
    const text = JSON.stringify(filteredData, null, 2);
    navigator.clipboard.writeText(text);
    alert("Data copied to clipboard!");
  };

  return (
    <Box sx={{ p: 3, backgroundColor: '#f8f9fa', minHeight: '100vh' }}>

      {/* HEADER */}
      <Paper elevation={3} sx={{
        p: 2,
        backgroundColor: '#dc3545',
        color: 'white',
        borderRadius: '8px',
        mb: 3,
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'space-between'
      }}>
        <Typography variant="h5" sx={{ fontWeight: 'bold' }}>
          Labour Attendance Report (2.2.1)
        </Typography>
        <Typography variant="body2" sx={{ opacity: 0.8 }}>
          v1.0.4
        </Typography>
      </Paper>

      {/* FILTER CARD */}
      <Paper elevation={2} sx={{ p: 3, borderRadius: '12px', mb: 3, borderTop: '4px solid #dc3545' }}>
        <Typography variant="subtitle1" gutterBottom sx={{ fontWeight: 600, color: '#444', mb: 2 }}>
          Primary Information (Filters)
        </Typography>

        <Grid container spacing={3}>
          <Grid size={{ xs: 12, sm: 6, md: 4 }}>
            <Autocomplete<DropdownItem>
              size="small"
              options={businessUnits}
              getOptionLabel={(option) => option.text || ""}
              value={businessUnits.find(bu => bu.value === selectedBU) || null}
              onChange={(_, newValue) => setSelectedBU(newValue?.value || "")}
              renderInput={(params) => (
                <TextField {...params} label="Business Unit" sx={{ backgroundColor: 'white' }} />
              )}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 4 }}>
            <Autocomplete<DropdownItem>
              size="small"
              options={zones}
              getOptionLabel={(option) => option.text || ""}
              value={zones.find(z => z.value === selectedZone) || null}
              onChange={(_, newValue) => setSelectedZone(newValue?.value || "")}
              renderInput={(params) => (
                <TextField {...params} label="Zonal Office" sx={{ backgroundColor: 'white' }} />
              )}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 4 }}>
            <Autocomplete<DropdownItem>
              size="small"
              options={branches}
              getOptionLabel={(option) => option.text || ""}
              value={branches.find(b => b.value === selectedBranch) || null}
              onChange={(_, newValue) => setSelectedBranch(newValue?.value || "")}
              renderInput={(params) => (
                <TextField {...params} label="Branch Code" sx={{ backgroundColor: 'white' }} />
              )}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 4 }}>
            <Autocomplete<DropdownItem>
              size="small"
              options={labours}
              getOptionLabel={(option) => option.text || ""}
              value={labours.find(l => l.value === selectedLabour) || null}
              onChange={(_, newValue) => setSelectedLabour(newValue?.value || "")}
              renderInput={(params) => (
                <TextField {...params} label="Labour Code" sx={{ backgroundColor: 'white' }} />
              )}
            />
          </Grid>

          <Grid size={{ xs: 12, sm: 6, md: 4 }}>
            <TextField
            <input
            <input
              type="month"
              label="Attendance Month"
              size="small"
              fullWidth
              InputLabelProps={{ shrink: true }}
              value={selectedMonth}
              onChange={(e) => setSelectedMonth(e.target.value)}
              sx={{ backgroundColor: 'white' }}
            />
          </Grid>
        </Grid>

        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button
            variant="contained"
            color="success"
            startIcon={<ProcessIcon />}
            onClick={handleProcess}
            disabled={loading}
            sx={{ px: 4 }}
          >
            {loading ? <CircularProgress size={24} color="inherit" /> : 'Process'}
          </Button>
          <Button
            variant="outlined"
            color="primary"
            startIcon={<ClearIcon />}
            onClick={clearForm}
            sx={{ px: 4 }}
          >
            Clear
          </Button>
        </Box>
      </Paper>

      {/* ACTION BAR & LIVE SEARCH */}
      <Box sx={{ mb: 2, display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 2 }}>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Button size="small" variant="outlined" startIcon={<ExportIcon />} onClick={exportToExcel}>Excel</Button>
          <Button size="small" variant="outlined" startIcon={<PrintIcon />} onClick={handlePrint}>Print</Button>
          <Button size="small" variant="outlined" startIcon={<CopyIcon />} onClick={handleCopy}>Copy</Button>
        </Box>

        <TextField
          size="small"
          placeholder="Live Search..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={{ width: { xs: '100%', sm: 300 }, backgroundColor: 'white' }}
          InputProps={{
            startAdornment: <SearchIcon sx={{ color: 'text.secondary', mr: 1 }} />,
          }}
        />
      </Box>

      {/* TABLE DATA */}
      <TableContainer component={Paper} elevation={2} sx={{ borderRadius: '12px', maxHeight: '600px', overflow: 'auto' }}>
        <Table stickyHeader size="small">
          <TableHead>
            <TableRow>
              <TableCell sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' }}>Zone</TableCell>
              <TableCell sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' }}>Branch</TableCell>
              <TableCell sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' }}>Code</TableCell>
              <TableCell sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' }}>Labour Name</TableCell>
              <TableCell sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' }}>Status</TableCell>
              {attendanceDays.map(d => (
                <TableCell key={d} align="center" sx={{ backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold', minWidth: '45px' }}>
                  {getDayWithSuffix(parseInt(d))}
                </TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {loading ? (
              <TableRow>
                <TableCell colSpan={40} align="center" sx={{ py: 10 }}>
                  <CircularProgress color="error" />
                  <Typography variant="body2" sx={{ mt: 1, color: 'text.secondary' }}>Loading data...</Typography>
                </TableCell>
              </TableRow>
            ) : paginatedData.length === 0 ? (
              <TableRow>
                <TableCell colSpan={40} align="center" sx={{ py: 5, color: 'text.secondary' }}>
                  No records found. Please update filters and click Process.
                </TableCell>
              </TableRow>
            ) : (
              paginatedData.map((row, index) => (
                <TableRow key={index} hover>
                  <TableCell sx={{ fontSize: '12px' }}>{row.zoneName}</TableCell>
                  <TableCell sx={{ fontSize: '12px' }}>{row.branchName}</TableCell>
                  <TableCell sx={{ fontSize: '12px', fontWeight: 'bold' }}>{row.labourCode}</TableCell>
                  <TableCell sx={{ fontSize: '12px' }}>{row.labourName}</TableCell>
                  <TableCell sx={{ fontSize: '12px' }}>{row.labourStatus}</TableCell>
                  {attendanceDays.map((d, idx) => {
                    const val = row[`col${idx + 1}`] || "";
                    let displayVal = val;
                    let color = 'inherit';
                    let bgColor = 'inherit';

                    if (val === "WO") {
                      displayVal = "WO";
                      color = "#0d6efd"; // Blue
                    } else if (val) {
                      // If numeric (timing), treat as P
                      if (/[0-9]/.test(val)) {
                        displayVal = "P";
                        color = "#198754"; // Green
                        bgColor = "#f0fdf4";
                      } else if (val === "A") {
                        displayVal = "A";
                        color = "#dc3545"; // Red
                        bgColor = "#fff5f5";
                      } else if (val === "P") {
                        displayVal = "P";
                        color = "#198754";
                        bgColor = "#f0fdf4";
                      }
                    } else {
                      // Empty means absent usually in these reports
                      displayVal = "A";
                      color = "#dc3545";
                      bgColor = "#fff5f5";
                    }

                    return (
                      <TableCell
                        key={idx}
                        align="center"
                        sx={{
                          fontSize: '11px',
                          fontWeight: 'bold',
                          color: color,
                          backgroundColor: bgColor,
                          borderRight: '1px solid #eee'
                        }}
                      >
                        {displayVal}
                      </TableCell>
                    );
                  })}
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>

      {/* PAGINATION */}
      <TablePagination
        rowsPerPageOptions={[10, 25, 50, 100]}
        component="div"
        count={filteredData.length}
        rowsPerPage={rowsPerPage}
        page={page}
        onPageChange={(_, newPage) => setPage(newPage)}
        onRowsPerPageChange={(e) => {
          setRowsPerPage(parseInt(e.target.value, 10));
          setPage(0);
        }}
        sx={{ backgroundColor: 'white', borderBottomLeftRadius: '12px', borderBottomRightRadius: '12px' }}
      />
    </Box>
  );
};

export default AttendanceReportForm;