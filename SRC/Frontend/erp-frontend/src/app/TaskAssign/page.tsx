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
  InputAdornment,
  Checkbox
} from '@mui/material';
import { 
  AssignmentInd, 
  CalendarMonth, 
  PlaylistAddCheck, 
  Business, 
  Person, 
  Topic, 
  Search 
} from '@mui/icons-material';
import CheckBoxOutlineBlankIcon from '@mui/icons-material/CheckBoxOutlineBlank';
import CheckBoxIcon from '@mui/icons-material/CheckBox';

const icon = <CheckBoxOutlineBlankIcon fontSize="small" />;
const checkedIcon = <CheckBoxIcon fontSize="small" />;

interface DropdownItem {
  value: string;
  text: string;
}

interface KraTask {
  deptCode: string;
  emplId: string;
  firstName: string;
  kraId: string;
  groupId: string;
  projectName: string;
  status: string;
  assignDate: string;
  completionDate: string;
}

const TaskAssignPage: React.FC = () => {
  const divCode = '1';
  const businessUnit = '1';
  const loggedInUser = "ADMIN"; // Replace with dynamic session user if available

  // --- Form State ---
  const [selectedDept, setSelectedDept] = useState<string>('');
  const [selectedEmployees, setSelectedEmployees] = useState<DropdownItem[]>([]);
  const [selectedKraGroup, setSelectedKraGroup] = useState<string>('');
  const [selectedKraSub, setSelectedKraSub] = useState<string>('');
  
  const [projectName, setProjectName] = useState('');
  const [priority, setPriority] = useState('');
  const [assignDate, setAssignDate] = useState('');
  const [completionDate, setCompletionDate] = useState('');
  const [remarks, setRemarks] = useState('');
  const [target, setTarget] = useState('');

  // --- Data State ---
  const [departments, setDepartments] = useState<DropdownItem[]>([]);
  const [employees, setEmployees] = useState<DropdownItem[]>([]);
  const [kraGroups, setKraGroups] = useState<DropdownItem[]>([]);
  const [kraSubs, setKraSubs] = useState<DropdownItem[]>([]);
  const [tasks, setTasks] = useState<KraTask[]>([]);
  
  // Table state
  const [searchTerm, setSearchTerm] = useState('');
  const [page, setPage] = useState(0);
  const [rowsPerPage, setRowsPerPage] = useState(10);

  const API_BASE = `http://localhost:5258/api/HRMS`;

  // --- Fetch Logic ---
  const fetchDepartments = async () => {
    try {
      const res = await fetch(`${API_BASE}/departments?divCode=${divCode}`);
      const data = await res.json();
      setDepartments(data.map((d: any) => ({ 
        value: d.value || d.Value || d.depT_CODE || d.deptCode, 
        text: d.text || d.Text || d.depT_NAME || d.deptName 
      })));
    } catch (e) { console.error(e); }
  };

  const fetchDeptDependents = async (deptId: string) => {
    try {
      // 1. Employees for Department
      const empRes = await fetch(`${API_BASE}/employees?divCode=${divCode}&departmentCode=${deptId}`);
      const empData = await empRes.json();
      setEmployees(empData.map((e: any) => ({ 
        value: e.value || e.Value || e.emplid || e.EMPLID, 
        text: e.text || e.Text || e.emP_NAME || e.firstName 
      })));

      // 2. KRA Groups for Department
      const kraRes = await fetch(`${API_BASE}/kra-master?departmentCode=${deptId}`);
      const kraData = await kraRes.json();
      setKraGroups(kraData.map((k: any) => ({ 
        value: k.value || k.Value || k.krA_ID || k.kraId, 
        text: k.text || k.Text || k.krA_NAME || k.kraName 
      })));
    } catch (e) { console.error(e); }
  };

  const fetchKraSubGroups = async (kraId: string) => {
    try {
      const res = await fetch(`${API_BASE}/KRASUBData?kraGroupId=${kraId}`);
      const data = await res.json();
      setKraSubs(data.map((s: any) => ({ 
        value: s.value || s.Value || s.krasuB_ID || s.KRASUB_ID, 
        text: s.text || s.Text || s.krasuB_NAME || s.KRASUB_NAME 
      })));
    } catch (e) { console.error(e); }
  };

  const fetchTasks = async () => {
    try {
      const res = await fetch(`${API_BASE}/list`);
      const data = await res.json();
      setTasks(data);
    } catch (e) { console.error(e); }
  };

  const handleSubmit = async () => {
    if (!selectedDept || selectedEmployees.length === 0 || !selectedKraGroup || !projectName || !assignDate || !completionDate) {
      alert("Please fill all mandatory fields!");
      return;
    }

    const payload = {
      divCode: parseInt(divCode),
      businessUnit: parseInt(businessUnit),
      deptCode: selectedDept,
      employeeIds: selectedEmployees.map(e => e.value),
      kraId: selectedKraGroup,
      kraSubId: selectedKraSub,
      projectName: projectName,
      priorityValue: priority,
      assignDate: assignDate,
      completionDate: completionDate,
      remarks: remarks,
      target: target,
      audUser: loggedInUser
    };

    try {
      const res = await fetch(`${API_BASE}/SubmitKraTask`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
      });
      const result = await res.json();
      if (res.ok && result.success) {
        alert("Tasks Assigned Effectively!");
        resetForm();
        fetchTasks();
      } else {
        alert("Error: " + result.message);
      }
    } catch (e) {
      alert("Submission failed!");
    }
  };

  const resetForm = () => {
    setSelectedEmployees([]);
    setProjectName('');
    setPriority('');
    setAssignDate('');
    setCompletionDate('');
    setRemarks('');
    setTarget('');
  };

  // --- Effects ---
  useEffect(() => { 
    fetchDepartments(); 
    fetchTasks();
  }, []);

  useEffect(() => {
    if (selectedDept) {
      fetchDeptDependents(selectedDept);
      setKraGroups([]);
      setEmployees([]);
      setSelectedKraGroup('');
      setSelectedKraSub('');
      setKraSubs([]);
    }
  }, [selectedDept]);

  useEffect(() => {
    if (selectedKraGroup) {
      fetchKraSubGroups(selectedKraGroup);
      setSelectedKraSub('');
    }
  }, [selectedKraGroup]);

  // --- Filtering ---
  const filteredTasks = tasks.filter(t => 
    Object.values(t).some(val => String(val).toLowerCase().includes(searchTerm.toLowerCase()))
  );
  const paginatedTasks = filteredTasks.slice(page * rowsPerPage, (page + 1) * rowsPerPage);

  return (
    <Box sx={{ p: 4, minHeight: '100vh', backgroundColor: '#f9fafb' }}>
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
          gap: 2
        }}
      >
        <AssignmentInd fontSize="large" />
        <Typography variant="h5" sx={{ fontWeight: 700 }}>
          Task Assignment Management (KRA)
        </Typography>
      </Paper>

      <Grid container spacing={3}>
        {/* TOP: FORM SECTION (FULL WIDTH) */}
        <Grid size={{ xs: 12 }}>
          <Card sx={{ p: 4, borderRadius: '16px', boxShadow: 4, borderTop: '6px solid #dc3545' }}>
            <Typography variant="h6" gutterBottom sx={{ fontWeight: 700, mb: 3, display: 'flex', alignItems: 'center', gap: 1 }}>
              <PlaylistAddCheck color="error" /> Create New Assignment
            </Typography>

            <Grid container spacing={3}>
              {/* Row 1 */}
              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  options={departments}
                  getOptionLabel={(o) => o.text}
                  value={departments.find(d => d.value === selectedDept) || null}
                  onChange={(_, v) => setSelectedDept(v?.value || '')}
                  renderInput={(params) => <TextField {...params} label="Department" size="small" />}
                />
              </Grid>

              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  multiple
                  options={employees}
                  disableCloseOnSelect
                  getOptionLabel={(option) => option.text}
                  value={selectedEmployees}
                  onChange={(_, v) => setSelectedEmployees(v)}
                  renderInput={(params) => <TextField {...params} label="Assign Employees" size="small" placeholder="Select..." />}
                />
              </Grid>

              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  options={kraGroups}
                  getOptionLabel={(o) => o.text}
                  value={kraGroups.find(k => k.value === selectedKraGroup) || null}
                  onChange={(_, v) => setSelectedKraGroup(v?.value || '')}
                  renderInput={(params) => <TextField {...params} label="KRA Group" size="small" />}
                />
              </Grid>

              <Grid size={{ xs: 12, md: 3 }}>
                <Autocomplete
                  options={kraSubs}
                  getOptionLabel={(o) => o.text}
                  value={kraSubs.find(s => s.value === selectedKraSub) || null}
                  onChange={(_, v) => setSelectedKraSub(v?.value || '')}
                  renderInput={(params) => <TextField {...params} label="KRA Sub-Group" size="small" />}
                />
              </Grid>

              {/* Row 2 */}
              <Grid size={{ xs: 12, md: 3 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  label="Project Name" 
                  value={projectName}
                  onChange={(e) => setProjectName(e.target.value)} 
                />
              </Grid>

              <Grid size={{ xs: 12, md: 2 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  label="Priority" 
                  value={priority}
                  onChange={(e) => setPriority(e.target.value)} 
                />
              </Grid>

              <Grid size={{ xs: 12, md: 2 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  label="Target Value" 
                  value={target}
                  onChange={(e) => setTarget(e.target.value)} 
                />
              </Grid>

              <Grid size={{ xs: 12, md: 2.5 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  type="date" 
                  label="Assign Date" 
                  InputLabelProps={{ shrink: true }}
                  value={assignDate}
                  onChange={(e) => setAssignDate(e.target.value)} 
                />
              </Grid>

              <Grid size={{ xs: 12, md: 2.5 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  type="date" 
                  label="Completion Date" 
                  InputLabelProps={{ shrink: true }}
                  value={completionDate}
                  onChange={(e) => setCompletionDate(e.target.value)} 
                />
              </Grid>

              {/* Row 3 */}
              <Grid size={{ xs: 12, md: 9 }}>
                <TextField 
                  fullWidth 
                  size="small" 
                  multiline 
                  rows={1} 
                  label="Remarks" 
                  value={remarks}
                  onChange={(e) => setRemarks(e.target.value)}
                />
              </Grid>

              <Grid size={{ xs: 12, md: 3 }}>
                <Button 
                  fullWidth 
                  variant="contained" 
                  size="large"
                  onClick={handleSubmit}
                  sx={{ 
                    backgroundColor: '#dc3545', 
                    '&:hover': { backgroundColor: '#c82333' },
                    fontWeight: 'bold',
                    py: 1,
                    borderRadius: '8px',
                    height: '40px'
                  }}
                >
                  CONFIRM ASSIGNMENT
                </Button>
              </Grid>
            </Grid>
          </Card>
        </Grid>

        {/* BOTTOM: GRID SECTION (FULL WIDTH) */}
        <Grid size={{ xs: 12 }}>
          <TableContainer component={Paper} sx={{ borderRadius: '16px', boxShadow: 4, height: '100%' }}>
            <Box sx={{ p: 3, display: 'flex', alignItems: 'center', justifyContent: 'space-between', backgroundColor: 'white' }}>
              <Typography variant="h6" sx={{ fontWeight: 700, color: '#333' }}>
                Assignment History
              </Typography>
              <TextField 
                size="small" 
                placeholder="Quick search..." 
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                InputProps={{
                  startAdornment: <Search sx={{ mr: 1, color: 'gray' }} />
                }}
                sx={{ width: 250 }}
              />
            </Box>
            <Table stickyHeader size="small">
              <TableHead>
                <TableRow sx={{ '& th': { backgroundColor: '#f8f9fa', color: '#444', fontWeight: 800 } }}>
                  <TableCell>Employee</TableCell>
                  <TableCell>Project Name</TableCell>
                  <TableCell>KRA Sub-Group</TableCell>
                  <TableCell>Priority</TableCell>
                  <TableCell>Assign Date</TableCell>
                  <TableCell>Exp. Comp. Date</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {paginatedTasks.map((t, idx) => (
                  <TableRow key={idx} hover>
                    <TableCell>
                       <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                         <Person fontSize="small" sx={{ color: '#dc3545' }} />
                         <Typography variant="body2" sx={{ fontWeight: 600 }}>{t.firstName}</Typography>
                         <Typography variant="caption" color="text.secondary">({t.emplId})</Typography>
                       </Box>
                    </TableCell>
                    <TableCell sx={{ color: '#007bff', fontWeight: 500 }}>{t.projectName}</TableCell>
                    <TableCell>{t.groupId}</TableCell>
                    <TableCell>
                      <Chip label={t.status || 'Normal'} size="small" sx={{ fontWeight: 'bold' }} />
                    </TableCell>
                    <TableCell>{t.assignDate}</TableCell>
                    <TableCell>{t.completionDate}</TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
            <TablePagination
              component="div"
              count={filteredTasks.length}
              page={page}
              onPageChange={(_, v) => setPage(v)}
              rowsPerPage={rowsPerPage}
              onRowsPerPageChange={(e) => setRowsPerPage(parseInt(e.target.value, 10))}
            />
          </TableContainer>
        </Grid>
      </Grid>
    </Box>
  );
};

export default TaskAssignPage;
