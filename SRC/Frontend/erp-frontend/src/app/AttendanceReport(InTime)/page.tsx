'use client';

import React, { useEffect, useState, useMemo } from 'react';
import {
  Paper,
  TextField,
  MenuItem,
  TablePagination,
  Autocomplete,
  Grid,
  Box,
  Button,
  Typography,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  CircularProgress,
  IconButton,
  Tooltip,
} from '@mui/material';
import {
  Search as SearchIcon,
  Refresh as RefreshIcon,
  FileDownload as ExcelIcon,
  Print as PrintIcon,
  ContentCopy as CopyIcon,
  FilterList as FilterIcon
} from '@mui/icons-material';
import * as XLSX from 'xlsx';
import Swal from 'sweetalert2';
import DashboardLayout from "@/components/DashboardLayout";

interface DropdownItem {
  value: string;
  text: string;
}

interface ReportRow {
  zone: string;
  branchName: string;
  employeeCode: string;
  employeeName: string;
  department: string;
  doj: string;
  designation: string;
  hoD_L1: string;
  hoD_L2: string;
  [key: string]: any;
}

const AttendanceReportForm = () => {
  const API_BASE = 'http://localhost:5258/api/HRMS';

  const [businessUnits, setBusinessUnits] = useState<DropdownItem[]>([]);
  const [zones, setZones] = useState<DropdownItem[]>([]);
  const [branches, setBranches] = useState<DropdownItem[]>([]);
  const [labours, setLabours] = useState<DropdownItem[]>([]);

  const [selectedBU, setSelectedBU] = useState('');
  const [selectedZone, setSelectedZone] = useState('ALL');
  const [selectedBranch, setSelectedBranch] = useState('ALL');
  const [selectedLabour, setSelectedLabour] = useState('ALL');
  const [selectedMonth, setSelectedMonth] = useState('');

  const [loading, setLoading] = useState(false);
  const [attendanceData, setAttendanceData] = useState<ReportRow[]>([]);
  const [search, setSearch] = useState('');

  // Pagination State
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);

  const attendanceDays = [
    ...Array.from({ length: 6 }, (_, i) => (i + 26).toString().padStart(2, '0')),
    ...Array.from({ length: 25 }, (_, i) => (i + 1).toString().padStart(2, '0'))
  ];

  useEffect(() => {
    loadBusinessUnits();
    loadZones();
    loadLabours();
  }, []);

  useEffect(() => {
    loadBranches(selectedZone);
  }, [selectedZone]);

  const loadBusinessUnits = async () => {
    try {
      const res = await fetch(`${API_BASE}/business-units?divCode=1`);
      const data = await res.json();
      setBusinessUnits(data.map((x: any) => ({
        value: x.value ?? x.divCode,
        text: x.text ?? x.unitName
      })));
    } catch (e) { console.error(e); }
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
    } catch (e) { console.error(e); }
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
    } catch (e) { console.error(e); }
  };

  const loadLabours = async () => {
    try {
      const res = await fetch(`${API_BASE}/Labour/list?divCode=1`);
      const data = await res.json();
      const mapped = data.map((x: any) => ({
        value: x.value ?? x.labourCode,
        text: x.text ?? x.labourName
      }));
      setLabours([{ value: 'ALL', text: 'ALL' }, ...mapped]);
    } catch (e) { console.error(e); }
  };

  const formatMonth = (value: string) => {
    if (!value) return "";
    const [year, month] = value.split('-');
    const m: any = {
      '01': 'JAN', '02': 'FEB', '03': 'MAR', '04': 'APR',
      '05': 'MAY', '06': 'JUN', '07': 'JUL', '08': 'AUG',
      '09': 'SEP', '10': 'OCT', '11': 'NOV', '12': 'DEC'
    };
    return `${m[month]} ${year}`;
  };

  const handleProcess = async () => {
    if (!selectedBU || !selectedMonth) {
      Swal.fire('Error', 'Please select Business Unit and Month', 'error');
      return;
    }

    setLoading(true);
    setPage(0);

    try {
      const url = `${API_BASE}/attendance-in-time?div=${selectedBU}&zoneCode=${selectedZone || 'ALL'}&branch=${selectedBranch || 'ALL'}&month=${formatMonth(selectedMonth)}`;
      const res = await fetch(url);
      const data = await res.json();
      setAttendanceData(Array.isArray(data) ? data : []);
      if (!Array.isArray(data) || data.length === 0) {
        Swal.fire('Info', 'No records found', 'info');
      }
    } catch {
      Swal.fire('Error', 'Failed to fetch report', 'error');
    } finally {
      setLoading(false);
    }
  };

  const clearForm = () => {
    setSelectedBU('');
    setSelectedZone('ALL');
    setSelectedBranch('ALL');
    setSelectedLabour('ALL');
    setSelectedMonth('');
    setAttendanceData([]);
    setSearch('');
  };

  // Live Search Logic
  const filteredData = useMemo(() => {
    return attendanceData.filter(row =>
      Object.values(row).some(val =>
        String(val).toLowerCase().includes(search.toLowerCase())
      )
    );
  }, [attendanceData, search]);

  const paginatedData = useMemo(() => {
    return filteredData.slice(page * rowsPerPage, page * rowsPerPage + rowsPerPage);
  }, [filteredData, page, rowsPerPage]);

  const exportToExcel = () => {
    if (filteredData.length === 0) return;
    const ws = XLSX.utils.json_to_sheet(filteredData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Attendance");
    XLSX.writeFile(wb, "Attendance_InTime_Report.xlsx");
  };

  const handlePageChange = (event: any, newPage: number) => setPage(newPage);
  const handleRowsPerPageChange = (event: any) => {
    setRowsPerPage(parseInt(event.target.value, 10));
    setPage(0);
  };

  const getDayWithSuffix = (day: string) => {
    const d = parseInt(day);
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
      <div style={{ padding: '20px' }}>
        {/* HEADER */}
        <Paper elevation={0} sx={{
          background: '#dc3545',
          color: '#fff',
          p: 2,
          borderRadius: '8px',
          mb: 3,
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center'
        }}>
          <Typography variant="h6" sx={{ fontWeight: 'bold' }}>
            Attendance Report (In Time) (2.2.1)
          </Typography>
        </Paper>

        {/* FILTERS PANEL */}
        <Paper elevation={2} sx={{ p: 3, borderRadius: '12px', mb: 3, borderTop: '4px solid #dc3545' }}>
          <Typography variant="subtitle1" gutterBottom sx={{ fontWeight: 600, color: '#444', mb: 2 }}>
            Selection Criteria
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
                  <TextField
                    {...params}
                    label="Business Unit"
                    placeholder="Nothing selected"
                    sx={{ backgroundColor: 'white' }}
                  />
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
                  <TextField
                    {...params}
                    label="Zonal Office"
                    placeholder="Nothing selected"
                    sx={{ backgroundColor: 'white' }}
                  />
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
                  <TextField
                    {...params}
                    label="Branch Code"
                    placeholder="Nothing selected"
                    sx={{ backgroundColor: 'white' }}
                  />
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
                  <TextField
                    {...params}
                    label="Employee Code"
                    placeholder="Nothing selected"
                    sx={{ backgroundColor: 'white' }}
                  />
                )}
              />
            </Grid>

            <Grid size={{ xs: 12, sm: 6, md: 4 }}>
              <TextField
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
              startIcon={<RefreshIcon />}
              onClick={handleProcess}
              disabled={loading}
              sx={{ px: 4 }}
            >
              {loading ? 'Processing...' : 'Process'}
            </Button>
            <Button
              variant="outlined"
              color="primary"
              onClick={clearForm}
              sx={{ px: 4 }}
            >
              Clear
            </Button>
          </Box>
        </Paper>

        {/* RESULTS PANEL */}
        <Paper elevation={2} sx={{ borderRadius: '12px', overflow: 'hidden' }}>
          <Box sx={{
            p: 2,
            background: '#f8f9fa',
            borderBottom: '1px solid #eee',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            flexWrap: 'wrap',
            gap: 2
          }}>
            <Box sx={{ display: 'flex', gap: 1 }}>
              <Button size="small" variant="outlined" startIcon={<ExcelIcon />} onClick={exportToExcel} disabled={filteredData.length === 0}>
                Export Excel
              </Button>
              <Button size="small" variant="outlined" startIcon={<PrintIcon />} onClick={() => window.print()} disabled={filteredData.length === 0}>
                Print
              </Button>
              <Button size="small" variant="outlined" startIcon={<CopyIcon />} disabled={filteredData.length === 0}>
                Copy
              </Button>
            </Box>

            <TextField
              size="small"
              placeholder="Live Search..."
              value={search}
              onChange={(e) => { setSearch(e.target.value); setPage(0); }}
              InputProps={{
                startAdornment: <SearchIcon sx={{ color: 'gray', mr: 1, fontSize: 20 }} />,
              }}
              sx={{ width: { xs: '100%', sm: '300px' }, backgroundColor: 'white' }}
            />
          </Box>

          <TableContainer sx={{ maxHeight: '600px' }}>
            <Table stickyHeader size="small">
              <TableHead>
                <TableRow>
                  <TableCell sx={thStyle}>Zone</TableCell>
                  <TableCell sx={thStyle}>Branch Name</TableCell>
                  <TableCell sx={thStyle}>Emp Code</TableCell>
                  <TableCell sx={thStyle}>Name</TableCell>
                  <TableCell sx={thStyle}>Department</TableCell>
                  <TableCell sx={thStyle}>DOJ</TableCell>
                  <TableCell sx={thStyle}>Designation</TableCell>
                  {attendanceDays.map(d => (
                    <TableCell key={d} sx={thStyle} align="center">{getDayWithSuffix(d)}</TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {loading ? (
                  <TableRow>
                    <TableCell colSpan={attendanceDays.length + 7} align="center" sx={{ py: 10 }}>
                      <CircularProgress size={40} color="error" />
                      <Typography sx={{ mt: 2, color: 'gray' }}>Fetching attendance data...</Typography>
                    </TableCell>
                  </TableRow>
                ) : paginatedData.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={attendanceDays.length + 7} align="center" sx={{ py: 10, color: 'gray' }}>
                      No attendance records found for selected criteria.
                    </TableCell>
                  </TableRow>
                ) : (
                  paginatedData.map((row, i) => (
                    <TableRow key={i} hover>
                      <TableCell sx={{ fontSize: '12px', fontWeight: 600 }}>{row.zone}</TableCell>
                      <TableCell sx={{ fontSize: '11px' }}>{row.branchName}</TableCell>
                      <TableCell sx={{ fontSize: '11px', color: '#dc3545', fontWeight: 'bold' }}>{row.employeeCode}</TableCell>
                      <TableCell sx={{ fontSize: '11px', whiteSpace: 'nowrap' }}>{row.employeeName}</TableCell>
                      <TableCell sx={{ fontSize: '11px' }}>{row.department}</TableCell>
                      <TableCell sx={{ fontSize: '11px' }}>{row.doj}</TableCell>
                      <TableCell sx={{ fontSize: '11px', whiteSpace: 'nowrap' }}>{row.designation}</TableCell>
                      {attendanceDays.map((d, idx) => (
                        <TableCell key={d} align="center" sx={{
                          fontSize: '10px',
                          borderLeft: '1px solid #f0f0f0',
                          color: row[`col${idx + 1}`]?.includes('A') ? 'red' : 'inherit',
                          fontWeight: row[`col${idx + 1}`]?.includes('P') ? 'bold' : 'normal'
                        }}>
                          {row[`col${idx + 1}`] || '-'}
                        </TableCell>
                      ))}
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </TableContainer>

          <TablePagination
            rowsPerPageOptions={[10, 25, 50, 100]}
            component="div"
            count={filteredData.length}
            rowsPerPage={rowsPerPage}
            page={page}
            onPageChange={handlePageChange}
            onRowsPerPageChange={handleRowsPerPageChange}
          />
        </Paper>
      </div>
    </DashboardLayout>
  );
};

const thStyle = {
  background: '#dc3545 !important',
  color: 'white !important',
  fontWeight: 'bold',
  fontSize: '12px',
  whiteSpace: 'nowrap',
  padding: '12px 8px',
  borderRight: '1px solid rgba(255,255,255,0.2)'
};

export default AttendanceReportForm;