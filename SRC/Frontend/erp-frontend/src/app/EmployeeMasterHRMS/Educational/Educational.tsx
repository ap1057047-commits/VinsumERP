"use client";

import React, { useState, useEffect } from "react";
import { Paper, Button, TextField, MenuItem, IconButton, Tooltip } from "@mui/material";
import { Plus, Trash2, Eye, Upload } from "lucide-react";
import Swal from "sweetalert2";
import axios from "axios";

export default function Educational({ initialData }: { initialData?: any }) {
    // State is now a list of editable row objects
    const [rows, setRows] = useState<any[]>([
        { QulId: "", BoardId: "", PassedYear: "", Marks: "", Rank: "", DocName: "", ProfileFile: null }
    ]);

    const [expRows, setExpRows] = useState<any[]>([
        { id: null, company: "", designation: "", description: "", startDate: "", endDate: "" }
    ]);

    const [dropdowns, setDropdowns] = useState({
        qualifications: [],
        universities: []
    });



    // Load Dropdowns & Existing Data
    useEffect(() => {
        // Force reset to avoid ghost data while loading
        setRows([{ QulId: "", BoardId: "", PassedYear: "", Marks: "", Rank: "", DocName: "", DocPath: "", ProfileFile: null }]);


        const loadInit = async () => {
            try {
                // Fetch Dropdowns
                const qRes = await axios.get(`http://localhost:5258/api/HRMS/qualification/list?divCode=1`);
                const uRes = await axios.get(`http://localhost:5258/api/HRMS/university/list?divCode=1`);

                setDropdowns({
                    qualifications: (qRes.data || []).map((i: any) => ({ ...i, value: String(i.value) })),
                    universities: (uRes.data || []).map((i: any) => ({ ...i, value: String(i.value) }))
                });

                // Fetch Existing Qualifications if Employee Selected
                if (initialData && initialData.EmplId) {
                    const existRes = await axios.get(`http://localhost:5258/api/HRMS/employee/qualifications?emplId=${initialData.EmplId}&divCode=1`);
                    if (existRes.data && existRes.data.length > 0) {
                        // Map existing data to rows
                        setRows(existRes.data.map((item: any) => ({
                            QulId: String(item.QulId || item.qulId || ""),
                            BoardId: String(item.BoardId || item.boardId || ""),
                            PassedYear: item.PassedYear || item.year || "",
                            Marks: item.Marks || item.marks || "",
                            Rank: item.Rank || item.rank || "",
                            DocName: item.DocName || item.docName || "",
                            DocPath: item.DocPath || item.docPath || "",
                            ProfileFile: null
                        })));
                    } else {
                        // Reset to single empty row if no data found
                        setRows([{ QulId: "", BoardId: "", PassedYear: "", Marks: "", Rank: "", DocName: "", DocPath: "", ProfileFile: null }]);
                    }

                    // 🏢 Fetch Existing Experience
                    const expRes = await axios.get(`http://localhost:5258/api/HRMS/employee/experience?emplId=${initialData.EmplId}&divCode=1`);
                    if (expRes.data && expRes.data.length > 0) {
                        setExpRows(expRes.data.map((item: any) => ({
                            id: item.id,
                            company: item.company || "",
                            designation: item.designation || "",
                            description: item.description || "",
                            startDate: item.startDate ? item.startDate.split('T')[0] : "",
                            endDate: item.endDate ? item.endDate.split('T')[0] : ""
                        })));
                    } else {
                        setExpRows([{ id: null, company: "", designation: "", description: "", startDate: "", endDate: "" }]);
                    }
                }
            } catch (error) {
                console.error("Error loading educational info:", error);
            }
        };
        loadInit();
    }, [initialData]);

    // ... (handlers) ...



    // Handle Input Change for a specific row
    const handleChange = (index: number, e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
        const { name, value } = e.target;
        const newRows = [...rows];
        newRows[index] = { ...newRows[index], [name]: value };
        setRows(newRows);
    };

    // Handle File Change for a specific row
    const handleFileChange = (index: number, e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files[0]) {
            const newRows = [...rows];
            newRows[index] = {
                ...newRows[index],
                ProfileFile: e.target.files[0],
                DocName: e.target.files[0].name
            };
            setRows(newRows);
        }
    };

    // Add New Empty Row
    const handleAddRow = () => {
        setRows([...rows, { QulId: "", BoardId: "", PassedYear: "", Marks: "", Rank: "", DocName: "", ProfileFile: null }]);
    };

    // Remove Row
    const handleRemoveRow = (index: number) => {
        const newRows = [...rows];
        newRows.splice(index, 1);
        setRows(newRows);
    };

    const handleSave = async () => {
        if (!initialData || !initialData.EmplId) {
            Swal.fire('Warning', 'Please search/select an employee first.', 'warning');
            return;
        }

        // Validation Loop
        for (let i = 0; i < rows.length; i++) {
            const r = rows[i];
            // Skip totally empty rows if you want, or enforce all. Assuming at least one row required if present.
            if (!r.QulId || !r.BoardId || !r.PassedYear) {
                Swal.fire('Validation Error', `Row ${i + 1}: Qualification, Board and Passing Year are required.`, 'warning');
                return;
            }
            if (r.Marks && (isNaN(Number(r.Marks)) || Number(r.Marks) > 100)) {
                Swal.fire('Validation Error', `Row ${i + 1}: Invalid Marks (0-100).`, 'warning');
                return;
            }
        }

        try {
            const formData = new FormData();
            formData.append("EmplId", initialData.EmplId);
            formData.append("DivCode", "1");
            formData.append("UpdatedBy", "Admin");

            rows.forEach((item, index) => {
                // Skip empty rows if needed, or validate
                formData.append(`Qualifications[${index}].NewQulId`, item.QulId);
                formData.append(`Qualifications[${index}].BoardId`, item.BoardId || "");
                formData.append(`Qualifications[${index}].PassedYear`, item.PassedYear || "");
                formData.append(`Qualifications[${index}].Marks`, item.Marks || "");
                formData.append(`Qualifications[${index}].Rank`, item.Rank || "");
                formData.append(`Qualifications[${index}].QulId`, item.QulId); // Send same ID for Logic

                if (item.ProfileFile) {
                    formData.append(`Qualifications[${index}].ProfileFile`, item.ProfileFile);
                }
            });

            const res = await axios.post("http://localhost:5258/api/HRMS/employee/qualifications/update", formData, {
                headers: { "Content-Type": "multipart/form-data" }
            });

            if (res.status === 200) {
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: 'Qualifications Updated Successfully!',
                    timer: 2000,
                    showConfirmButton: false
                });
            }
        } catch (error: any) {
            console.error("Save Error", error);
            Swal.fire('Error', 'Failed to save: ' + error.message, 'error');
        }
    };

    // 🏢 Experience Grid Handlers
    const handleExpChange = (index: number, e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
        const { name, value } = e.target;
        const newRows = [...expRows];
        newRows[index] = { ...newRows[index], [name]: value };
        setExpRows(newRows);
    };

    const handleAddExpRow = () => {
        setExpRows([...expRows, { id: null, company: "", designation: "", description: "", startDate: "", endDate: "" }]);
    };

    const handleRemoveExpRow = (index: number) => {
        const newRows = [...expRows];
        newRows.splice(index, 1);
        setExpRows(newRows);
    };

    const handleSaveExp = async () => {
        if (!initialData || !initialData.EmplId) {
            alert("Please search/select an employee first.");
            return;
        }

        try {
            const payload = {
                EmplId: initialData.EmplId,
                DivCode: 1,
                UpdatedBy: "Admin",
                ExperienceDetails: expRows.map(row => ({
                    Id: row.id,
                    Company: row.company,
                    Designation: row.designation,
                    Description: row.description,
                    StartDate: row.startDate || null,
                    EndDate: row.endDate || null
                }))
            };

            const res = await axios.post("http://localhost:5258/api/HRMS/employee/experience/update", payload);

            if (res.status === 200) {
                alert("Experience Updated Successfully!");
            }
        } catch (error: any) {
            console.error("Experience Save Error", error);
            alert("Failed to save experience: " + (error.response?.data || error.message));
        }
    };

    return (
        <Paper className="form-card" style={{ padding: '0px' }}>
            <div className="primary-header">
                Educational Qualifications
                <div style={{ display: 'flex', gap: '5px' }}>
                    <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                    <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                </div>
            </div>

            <div style={{ padding: '20px' }}>

                {/* HEADER ROW (Custom Label Row) */}
                <div style={{ display: 'flex', gap: '10px', marginBottom: '5px', paddingLeft: '0px' }}>
                    <div style={{ flex: 1, fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>QUALIFICATION</div>
                    <div style={{ flex: 1.5, fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>UNIVERSITY/BOARD</div>
                    <div style={{ width: '100px', fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>YEAR</div>
                    <div style={{ width: '100px', fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>%/CGPA</div>
                    <div style={{ width: '100px', fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>GRADE</div>
                    <div style={{ width: '80px', fontSize: '11px', fontWeight: 'bold', color: '#64748b', textAlign: 'center' }}>DOC</div>
                    <div style={{ width: '40px' }}></div>
                </div>

                {/* DYNAMIC ROWS */}
                {rows.map((row, index) => (
                    <div key={index} style={{ display: 'flex', gap: '10px', alignItems: 'center', marginBottom: '10px', flexWrap: 'nowrap' }}>

                        <TextField
                            select
                            name="QulId"
                            value={row.QulId}
                            onChange={(e) => handleChange(index, e)}
                            size="small"
                            style={{ flex: 1 }}
                            SelectProps={{ displayEmpty: true }}
                        >
                            <MenuItem value="" disabled style={{ color: '#aaa' }}>Select Qualification</MenuItem>
                            {dropdowns.qualifications.map((q: any) => (
                                <MenuItem key={q.value} value={q.value}>{q.text}</MenuItem>
                            ))}
                        </TextField>

                        <TextField
                            select
                            name="BoardId"
                            value={row.BoardId}
                            onChange={(e) => handleChange(index, e)}
                            size="small"
                            style={{ flex: 1.5 }}
                            SelectProps={{ displayEmpty: true }}
                        >
                            <MenuItem value="" disabled style={{ color: '#aaa' }}>Select Board/University</MenuItem>
                            {dropdowns.universities.map((u: any) => (
                                <MenuItem key={u.value} value={u.value}>{u.text}</MenuItem>
                            ))}
                        </TextField>

                        <TextField
                            name="PassedYear"
                            value={row.PassedYear}
                            onChange={(e) => handleChange(index, e)}
                            size="small"
                            style={{ width: '100px' }}
                            placeholder="YYYY"
                        />

                        <TextField
                            name="Marks"
                            value={row.Marks}
                            onChange={(e) => handleChange(index, e)}
                            size="small"
                            style={{ width: '100px' }}
                            placeholder="%"
                        />

                        <TextField
                            name="Rank"
                            value={row.Rank}
                            onChange={(e) => handleChange(index, e)}
                            size="small"
                            style={{ width: '100px' }}
                            placeholder="Grade"
                        />

                        {/* File Upload & View Button */}
                        <div style={{ width: '80px', display: 'flex', justifyContent: 'center', gap: '5px' }}>
                            {/* View Document (if exists) */}
                            {row.DocPath && (
                                <Tooltip title="View Document">
                                    <IconButton
                                        size="small"
                                        color="primary"
                                        onClick={() => window.open(`http://localhost:5258/api/HRMS/document/download?path=${encodeURIComponent(row.DocPath)}`, '_blank')}
                                    >
                                        <Eye size={16} />
                                    </IconButton>
                                </Tooltip>
                            )}

                            <input
                                accept="image/*,application/pdf"
                                style={{ display: 'none' }}
                                id={`file-input-${index}`}
                                type="file"
                                onChange={(e) => handleFileChange(index, e)}
                            />
                            <label htmlFor={`file-input-${index}`}>
                                <Tooltip title={row.DocName || "Upload Document"}>
                                    <IconButton color={row.ProfileFile || row.DocName ? "success" : "default"} component="span">
                                        <Upload size={16} />
                                    </IconButton>
                                </Tooltip>
                            </label>
                        </div>

                        {/* Action: Add (if last row) or Delete */}
                        <div style={{ width: '40px', display: 'flex', justifyContent: 'center' }}>
                            {index === rows.length - 1 ? (
                                <Tooltip title="Add New Row">
                                    <IconButton color="primary" onClick={handleAddRow}>
                                        <Plus size={18} />
                                    </IconButton>
                                </Tooltip>
                            ) : (
                                <Tooltip title="Remove Row">
                                    <IconButton color="error" onClick={() => handleRemoveRow(index)}>
                                        <Trash2 size={16} />
                                    </IconButton>
                                </Tooltip>
                            )}
                        </div>
                    </div>
                ))}

                <div className="action-bar" style={{ justifyContent: 'flex-end' }}>
                    <button className="submit-btn" onClick={handleSave}>
                        Save Qualifications
                    </button>
                </div>
            </div>

            <hr style={{ margin: '30px 0', border: '0', borderTop: '1px solid #cbd5e1' }} />

            <div className="primary-header">
                Experience Information
                <div style={{ display: 'flex', gap: '5px' }}>
                    <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                    <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                </div>
            </div>

            <div style={{ padding: '20px' }}>

                {/* EXPERIENCE HEADER */}
                <div style={{ display: 'flex', gap: '10px', marginBottom: '5px' }}>
                    <div style={{ width: '40px', fontSize: '11px', fontWeight: 'bold', color: '#64748b', textAlign: 'center' }}>Sr No</div>
                    <div style={{ flex: 1, fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>COMPANY NAME</div>
                    <div style={{ flex: 1, fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>DESIGNATION</div>
                    <div style={{ flex: 1, fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>JOB DESCRIPTION</div>
                    <div style={{ width: '150px', fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>START DATE</div>
                    <div style={{ width: '150px', fontSize: '11px', fontWeight: 'bold', color: '#64748b' }}>END DATE</div>
                    <div style={{ width: '40px' }}></div>
                </div>

                {/* EXPERIENCE ROWS */}
                {expRows.map((row, index) => (
                    <div key={index} style={{ display: 'flex', gap: '10px', alignItems: 'center', marginBottom: '10px' }}>
                        <div style={{ width: '40px', textAlign: 'center', color: '#64748b', fontSize: '14px' }}>{index + 1}</div>

                        <TextField
                            name="company"
                            value={row.company}
                            onChange={(e) => handleExpChange(index, e)}
                            size="small"
                            style={{ flex: 1 }}
                            placeholder="Company Name"
                        />

                        <TextField
                            name="designation"
                            value={row.designation}
                            onChange={(e) => handleExpChange(index, e)}
                            size="small"
                            style={{ flex: 1 }}
                            placeholder="Designation"
                        />

                        <TextField
                            name="description"
                            value={row.description}
                            onChange={(e) => handleExpChange(index, e)}
                            size="small"
                            style={{ flex: 1 }}
                            placeholder="Job Description"
                        />

                        <TextField
                            name="startDate"
                            type="date"
                            value={row.startDate}
                            onChange={(e) => handleExpChange(index, e)}
                            size="small"
                            style={{ width: '150px' }}
                            InputLabelProps={{ shrink: true }}
                        />

                        <TextField
                            name="endDate"
                            type="date"
                            value={row.endDate}
                            onChange={(e) => handleExpChange(index, e)}
                            size="small"
                            style={{ width: '150px' }}
                            InputLabelProps={{ shrink: true }}
                        />

                        <div style={{ width: '40px', display: 'flex', justifyContent: 'center' }}>
                            {index === expRows.length - 1 ? (
                                <Tooltip title="Add New Row">
                                    <IconButton color="primary" onClick={handleAddExpRow}>
                                        <Plus size={18} />
                                    </IconButton>
                                </Tooltip>
                            ) : (
                                <Tooltip title="Remove Row">
                                    <IconButton color="error" onClick={() => handleRemoveExpRow(index)}>
                                        <Trash2 size={16} />
                                    </IconButton>
                                </Tooltip>
                            )}
                        </div>
                    </div>
                ))}

                <div className="action-bar" style={{ justifyContent: 'flex-end' }}>
                    <button className="submit-btn" onClick={handleSaveExp}>
                        Save Experience
                    </button>
                </div>
            </div>
        </Paper>
    );
}
