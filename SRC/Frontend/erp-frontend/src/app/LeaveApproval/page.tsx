'use client';

import React, { useEffect, useState } from 'react';
import {
  Paper,
  Box,
  Typography,
  Grid,
  TextField,
  Autocomplete,
  Button,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TablePagination,
  Card,
  Chip,
  InputAdornment
} from '@mui/material';
import { Search, CheckCircle, Cancel, Comment } from '@mui/icons-material';

interface OptionType {
  value: string;
  text: string;
}

interface LeaveRow {
  SR_NO: string;
  brancH_CODE: string;
  depT_NAME: string;
  emP_NAME: string;
  leavE_TYPE: string;
  status: string;
  froM_DATE: string;
  tO_DATE: string;
  loP_DAYS: number;
  useR_REMARKS: string;
  approveR_NAME: string;
  approveR_REMARK: string;
  approveD_ON: string;
  EMPLID: string;
}

const LeaveApprovalPage: React.FC = () => {
  const divCode = '1';
  const approverName = "virend mishra";

  // --- State ---
  const [selectedBranch, setSelectedBranch] = useState<string>('');
  const [selectedEmployee, setSelectedEmployee] = useState<string>('');
  const [branches, setBranches] = useState<OptionType[]>([]);
  const [employees, setEmployees] = useState<OptionType[]>([]);
  const [data, setData] = useState<LeaveRow[]>([]);
  const [remarks, setRemarks] = useState<Record<string, string>>({});
  const [searchTerm, setSearchTerm] = useState('');

  // Pagination
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);

  const API_BASE = `https://localhost:44351/api/HRMS`;

  // --- API Calls ---
  const fetchBranches = async () => {
    try {
      const res = await fetch(`${API_BASE}/branches?divCode=${divCode}`);
      const result = await res.json();
      const list = Array.isArray(result) ? result : result.data || [];
      const mapped = list.map((b: any) => ({
        value: b.value || b.BRANCH_CODE || b.brancH_CODE,
        text: b.text || b.BRANCH_NAME || b.brancH_NAME
      }));
      setBranches([{ value: '0', text: '--All Branch--' }, ...mapped]);
    } catch (e) { console.error(e); }
  };

  const fetchEmployees = async (brId: string) => {
    try {
      const res = await fetch(`${API_BASE}/EmployeeResultData?divCode=${divCode}&branchCode=${brId}`);
      const result = await res.json();
      const list = Array.isArray(result) ? result : result.data || [];
      const mapped = list.map((e: any) => ({
        value: e.emplid || e.EMPLID,
        text: (e.emP_NAME || e.employeeName || "").trim()
      }));
      setEmployees([{ value: '', text: '--All Employee--' }, ...mapped]);
    } catch (e) { console.error(e); }
  };

  const fetchTableData = async (brId: string, empId: string) => {
    try {
      const res = await fetch(`${API_BASE}/GetLeaveRejectDetail?divCode=${divCode}&branchCode=${brId}&empCode=${empId}`);
      const result = await res.json();
      setData(Array.isArray(result) ? result : result.data || []);
    } catch (e) { console.error(e); }
  };

  const handleUpdateStatus = async (row: LeaveRow, newStatus: 'A' | 'R') => {
    const empId = row.EMPLID;
    const srNo = row.SR_NO;
    const remark = remarks[empId] || '';

    const payload = { 
      DivCode: divCode, 
      EmpId: empId, 
      SrNo: srNo, 
      Status: newStatus, 
      Approver: approverName, 
      Remark: remark 
    };

    try {
      const res = await fetch(`${API_BASE}/UpdateLeaveStatus`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });

      const result = await res.json();
      if (res.ok && result.success !== false) {
        alert(`Leave ${newStatus === 'A' ? 'Approved' : 'Rejected'} Successfully!`);
        fetchTableData(selectedBranch, selectedEmployee);
      } else {
        alert("Error: " + (result.message || "Failed to update status"));
      }
    } catch (e) {
      alert("Failed to connect to server.");
    }
  };

  // --- Effects ---
  useEffect(() => { fetchBranches(); }, []);

  useEffect(() => {
    if (selectedBranch !== null && selectedBranch !== undefined && selectedBranch !== '') {
      setSelectedEmployee('');
      setData([]);
      fetchEmployees(selectedBranch);
      fetchTableData(selectedBranch, ''); // Initial fetch for All Employees
    }
  }, [selectedBranch]);

  useEffect(() => {
    if (selectedBranch) {
      fetchTableData(selectedBranch, selectedEmployee);
    }
  }, [selectedEmployee]);

  // --- Filtering & Pagination ---
  const filteredData = data.filter(row =>
    Object.values(row).some(val =>
      String(val).toLowerCase().includes(searchTerm.toLowerCase())
    )
  );

  const paginatedData = filteredData.slice(page * rowsPerPage, (page + 1) * rowsPerPage);

  const getStatusChip = (status: string) => {
    const s = status?.toUpperCase();
    if (s === 'APPROVED') return <Chip label="Approved" size="small" color="success" sx={{ fontWeight: 'bold' }} />;
    if (s === 'REJECTED') return <Chip label="Rejected" size="small" color="error" sx={{ fontWeight: 'bold' }} />;
    return <Chip label="Pending" size="small" color="warning" sx={{ fontWeight: 'bold' }} />;
  };

  return (
    <Box sx={{ p: 4, minHeight: '100vh', backgroundColor: '#f4f6f8' }}>
      {/* HEADER */}
      <Paper
        elevation={3}
        sx={{
          p: 2.5,
          backgroundColor: '#dc3545',
          color: 'white',
          borderRadius: '12px',
          mb: 4,
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between'
        }}
      >
        <Typography variant="h5" sx={{ fontWeight: 700 }}>
          Leave Approval Management
        </Typography>
        <Typography variant="subtitle2">
          Approver: {approverName}
        </Typography>
      </Paper>

      {/* FILTER BOX */}
      <Card sx={{ p: 3, borderRadius: '12px', mb: 3, borderTop: '4px solid #dc3545' }}>
        <Typography variant="subtitle1" gutterBottom sx={{ fontWeight: 600, color: '#444', mb: 2 }}>
          Selection Filters
        </Typography>
        <Grid container spacing={3}>
          <Grid size={{ xs: 12, md: 4 }}>
            <Autocomplete
              size="small"
              options={branches}
              getOptionLabel={(o) => o.text}
              value={branches.find(b => b.value === selectedBranch) || null}
              onChange={(_, newValue) => setSelectedBranch(newValue?.value || '')}
              renderInput={(params) => <TextField {...params} label="Select Branch" placeholder="Nothing selected" />}
            />
          </Grid>
          <Grid size={{ xs: 12, md: 4 }}>
            <Autocomplete
              size="small"
              options={employees}
              getOptionLabel={(o) => o.text}
              disabled={!selectedBranch}
              value={employees.find(e => e.value === selectedEmployee) || null}
              onChange={(_, newValue) => setSelectedEmployee(newValue?.value || '')}
              renderInput={(params) => <TextField {...params} label="Select Employee" placeholder="Nothing selected" />}
            />
          </Grid>
          <Grid size={{ xs: 12, md: 4 }}>
            <TextField
              fullWidth
              size="small"
              placeholder="Live search records..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              InputProps={{
                startAdornment: (
                  <InputAdornment position="start">
                    <Search sx={{ color: '#dc3545' }} />
                  </InputAdornment>
                ),
              }}
            />
          </Grid>
        </Grid>
      </Card>

      {/* DATA GRID */}
      <TableContainer component={Paper} sx={{ borderRadius: '12px', boxShadow: 3, overflow: 'hidden' }}>
        <Table stickyHeader size="small">
          <TableHead>
            <TableRow sx={{ '& th': { backgroundColor: '#dc3545', color: 'white', fontWeight: 'bold' } }}>
              <TableCell>Action</TableCell>
              <TableCell>Employee Name</TableCell>
              <TableCell>Leave Type</TableCell>
              <TableCell align="center">Status</TableCell>
              <TableCell>From Date</TableCell>
              <TableCell>To Date</TableCell>
              <TableCell align="center">LOP</TableCell>
              <TableCell>User Remarks</TableCell>
              <TableCell sx={{ minWidth: 200 }}>Approver Remarks</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {paginatedData.length === 0 ? (
              <TableRow>
                <TableCell colSpan={9} align="center" sx={{ py: 5, color: 'gray', fontStyle: 'italic' }}>
                  No leave applications found for the selected criteria.
                </TableCell>
              </TableRow>
            ) : (
              paginatedData.map((row) => (
                <TableRow key={row.SR_NO} sx={{ '&:hover': { backgroundColor: '#fff5f5' } }}>
                  <TableCell>
                    <Box sx={{ display: 'flex', gap: 1 }}>
                      <Button
                        variant="contained"
                        size="small"
                        color="success"
                        startIcon={<CheckCircle />}
                        onClick={() => handleUpdateStatus(row, 'A')}
                        sx={{ fontSize: '0.7rem' }}
                      > Approve </Button>
                      <Button
                        variant="contained"
                        size="small"
                        color="error"
                        startIcon={<Cancel />}
                        onClick={() => handleUpdateStatus(row, 'R')}
                        sx={{ fontSize: '0.7rem' }}
                      > Reject </Button>
                    </Box>
                  </TableCell>
                  <TableCell sx={{ fontWeight: 'bold' }}>{row.emP_NAME}</TableCell>
                  <TableCell>
                    <Chip label={row.leavE_TYPE} size="small" variant="outlined" color="primary" />
                  </TableCell>
                  <TableCell align="center">{getStatusChip(row.status)}</TableCell>
                  <TableCell>{row.froM_DATE}</TableCell>
                  <TableCell>{row.tO_DATE}</TableCell>
                  <TableCell align="center" sx={{ fontWeight: 'bold' }}>{row.loP_DAYS}</TableCell>
                  <TableCell sx={{ maxWidth: 200, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                    {row.useR_REMARKS}
                  </TableCell>
                  <TableCell>
                    <TextField
                      fullWidth
                      size="small"
                      variant="standard"
                      placeholder="Enter remark..."
                      value={remarks[row.EMPLID] || ''}
                      onChange={(e) => setRemarks({ ...remarks, [row.EMPLID]: e.target.value })}
                      InputProps={{
                        startAdornment: <Comment sx={{ fontSize: 16, mr: 1, color: 'gray' }} />,
                      }}
                    />
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
        <TablePagination
          component="div"
          count={filteredData.length}
          page={page}
          onPageChange={(_, newPage) => setPage(newPage)}
          rowsPerPage={rowsPerPage}
          onRowsPerPageChange={(e) => {
            setRowsPerPage(parseInt(e.target.value, 10));
            setPage(0);
          }}
        />
      </TableContainer>
    </Box>
  );
};

export default LeaveApprovalPage;