"use client";

import React, { useState, useEffect } from "react";
import { Paper, Button, TextField, MenuItem } from "@mui/material";
import axios from "axios";
import { Save, Edit3, RotateCcw } from "lucide-react";
import Swal from "sweetalert2";

// Helper Components
function Row({ cols, children }: any) {
    return <div className={`form-row ${cols}-col`}>{children}</div>;
}

function Field({ label, select = false, type = "text", name, value, onChange, children, disabled = false }: any) {
    return (
        <div className="field-box">
            <label>{label}</label>
            <TextField
                size="small"
                fullWidth
                select={select}
                type={type}
                name={name}
                value={value}
                onChange={onChange}
                disabled={disabled}
                InputLabelProps={{ shrink: true }}
            >
                {select ? (children ? children : <MenuItem value="">Select</MenuItem>) : null}
            </TextField>
        </div>
    );
}

export default function Personal({ initialData, onSuccess }: { initialData?: any, onSuccess?: (empId: string) => void }) {
    // Initial State
    const initialFormState = {
        DivCode: 1,
        BusinessUnit: 1,
        EmployeeType: "",
        FirstName: "",
        MiddleName: "",
        LastName: "",
        Dob: "",
        Doj: "",
        Gender: "",
        ActiveStatus: "Y",
        MaritalStatus: "",
        Anniversary: "",
        PersonalEmail: "",
        OfficeEmail: "",
        PersonalMobile: "",
        OfficialMobile: "",
        BloodGroup: "",
        Religion: "",
        PanNo: "",
        AadharNo: "",
        PassportNo: "",
        SupervisorId: "",
        ManagerId: "",
        BranchCode: "",
        Department: "",
        CreatedBy: "Admin",
        HrStatus: "Y",
        PayrollStatus: "Y",
        ResignDate: "",
        PfApplicable: "N",
        UanNo: "",
        EsiApplicable: "N",
        EsiNo: "",
        InsuranceNo: "",
        MobilePunch: "N",
        FacePunch: "N",
        ImgPath: ""
    };

    const [formData, setFormData] = useState(initialFormState);
    const [profileFile, setProfileFile] = useState<File | null>(null);

    // Dropdown Data States
    const [businessUnits, setBusinessUnits] = useState<any[]>([]);
    const [activeEmployees, setActiveEmployees] = useState<any[]>([]);

    // Load Dropdown Data
    useEffect(() => {
        const loadDropdowns = async () => {
            try {
                const buRes = await axios.get("http://localhost:5258/api/HRMS/business-units?divCode=1");
                if (buRes.data) setBusinessUnits(buRes.data);

                const empRes = await axios.get("http://localhost:5258/api/HRMS/employees/active?divCode=1");
                if (empRes.data) setActiveEmployees(empRes.data);
            } catch (error) {
                console.error("Failed to load dropdowns", error);
            }
        };
        loadDropdowns();
    }, []);

    // Load Initial Data if provided (Edit Mode)
    useEffect(() => {
        if (initialData) {
            setFormData(prev => ({ ...prev, ...initialData }));
        }
    }, [initialData]);

    // Handle Input Change
    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setFormData((prev) => ({ ...prev, [name]: value }));
    };

    // Handle File Change
    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files[0]) {
            setProfileFile(e.target.files[0]);
        }
    };

    // Validation Logic
    const validateForm = () => {
        if (!formData.FirstName) return "First Name is required.";
        if (!formData.LastName) return "Last Name is required.";
        if (!formData.Dob) return "Date of Birth is required.";
        if (!formData.Doj) return "Date of Joining is required.";

        // Mobile Validation
        if (!formData.PersonalMobile) return "Personal Mobile is required.";
        if (!/^\d{10}$/.test(formData.PersonalMobile)) return "Personal Mobile must be 10 digits.";

        // Email Validation (Optional but check format if present)
        if (formData.PersonalEmail && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.PersonalEmail)) {
            return "Invalid Personal Email format.";
        }

        // Aadhar Validation
        if (!formData.AadharNo) return "Aadhar Number is required.";
        if (!/^\d{12}$/.test(formData.AadharNo)) return "Aadhar Number must be 12 digits.";

        // PAN Validation
        if (!formData.PanNo) return "PAN Number is required.";
        if (!/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/.test(formData.PanNo)) return "Invalid PAN Number format (e.g., ABCDE1234F).";

        return null; // No error
    };

    // Handle Submit (Create Only per logic)
    const handleSubmit = async () => {
        const error = validateForm();
        if (error) {
            Swal.fire('Validation Error', error, 'warning');
            return;
        }

        try {
            const data = new FormData();

            // Append all form fields
            Object.entries(formData).forEach(([key, value]) => {
                data.append(key, String(value));
            });

            // Append File
            if (profileFile) {
                data.append("ProfileFile", profileFile);
            }

            // API Call
            // Matches HRMSController.cs: [HttpPost("employee/create")]
            const response = await axios.post("http://localhost:5258/api/HRMS/employee/create", data, {
                headers: {
                    "Content-Type": "multipart/form-data",
                },
            });

            if (response.data && (response.data.Success || response.data.success)) {
                const newId = response.data.EmployeeCode || response.data.employeeCode;
                Swal.fire({
                    icon: 'success',
                    title: 'Employee Created Successfully!',
                    text: `Employee Code ${newId} Generated Successfully`,
                    confirmButtonColor: '#3085d6'
                });

                if (onSuccess && newId) {
                    onSuccess(newId);
                } else {
                    // Reset Form if no callback (e.g. debugging/direct use)
                    setFormData(initialFormState);
                    setProfileFile(null);
                }
            } else {
                const msg = response.data.Message || response.data.message || JSON.stringify(response.data);
                Swal.fire('Error', 'Failed: ' + msg, 'error');
            }
        } catch (error: any) {
            console.error("Error creating employee:", error);
            Swal.fire('Error', 'Failed: ' + (error.response?.data?.Message || error.message), 'error');
        }
    };

    // Handle Update (For Edit Mode)
    const handleUpdate = async () => {
        const error = validateForm();
        if (error) {
            Swal.fire('Validation Error', error, 'warning');
            return;
        }

        if (!initialData || !initialData.EmplId) {
            Swal.fire('Warning', 'No employee selected for update.', 'warning');
            return;
        }

        try {
            const data = new FormData();
            Object.entries(formData).forEach(([key, value]) => {
                data.append(key, String(value));
            });
            // Ensure EmplId is passed for the backend to know distinct record
            data.append("EmplId", initialData.EmplId);

            if (profileFile) {
                data.append("ProfileImage", profileFile); // Backend expects "ProfileImage" for updates
            }

            // Matches HRMSController.cs: [HttpPost("update-personal")]
            const response = await axios.post("http://localhost:5258/api/HRMS/update-personal", data, {
                headers: { "Content-Type": "multipart/form-data" },
            });

            if (response.status === 200) {
                Swal.fire({
                    icon: 'success',
                    title: 'Saved!',
                    text: 'Personal Info Saved Successfully!',
                    timer: 2000,
                    showConfirmButton: false
                });
            } else {
                Swal.fire('Error', 'Update Failed: ' + response.data, 'error');
            }
        } catch (error: any) {
            console.error("Update Error:", error);
            Swal.fire('Error', 'Update Failed: ' + (error.response?.data || error.message), 'error');
        }
    };

    // Handle Reset
    const handleReset = () => {
        setFormData(initialFormState);
        setProfileFile(null);
    };

    return (
        <>
            <Paper className="form-card">
                <div className="primary-card">
                    <div className="primary-header">
                        Primary Information
                        <div style={{ display: 'flex', gap: '5px' }}>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>_</button>
                            <button style={{ background: 'none', border: 'none', color: 'white', cursor: 'pointer' }}>X</button>
                        </div>
                    </div>

                    <div className="primary-body">
                        {/* LEFT FORM */}
                        <div className="primary-form">

                            <Row cols="four">
                                <Field label="Business Unit" name="BusinessUnit" value={formData.BusinessUnit} onChange={handleChange} select>
                                    {businessUnits.map((bu: any) => (
                                        <MenuItem key={bu.value} value={bu.value}>{bu.text}</MenuItem>
                                    ))}
                                </Field>
                                <Field label="First Name" name="FirstName" value={formData.FirstName} onChange={handleChange} />
                                <Field label="Middle Name" name="MiddleName" value={formData.MiddleName} onChange={handleChange} />
                                <Field label="Last Name" name="LastName" value={formData.LastName} onChange={handleChange} />
                            </Row>

                            <Row cols="five">
                                <Field label="DOB" name="Dob" type="date" value={formData.Dob} onChange={handleChange} />
                                <Field label="DOJ" name="Doj" type="date" value={formData.Doj} onChange={handleChange} />
                                <Field label="PAN Number" name="PanNo" value={formData.PanNo} onChange={handleChange} />
                                <Field label="Aadhar Number" name="AadharNo" value={formData.AadharNo} onChange={handleChange} />
                                <Field label="Passport No" name="PassportNo" value={formData.PassportNo} onChange={handleChange} />
                            </Row>

                            <Row cols="six">
                                <Field label="Religion" name="Religion" value={formData.Religion} onChange={handleChange} select>
                                    <MenuItem value="Hindu">Hindu</MenuItem>
                                    <MenuItem value="Muslim">Muslim</MenuItem>
                                    <MenuItem value="Christian">Christian</MenuItem>
                                    <MenuItem value="Sikh">Sikh</MenuItem>
                                    <MenuItem value="Others">Others</MenuItem>
                                </Field>
                                <Field label="Gender" name="Gender" value={formData.Gender} onChange={handleChange} select>
                                    <MenuItem value="M">Male</MenuItem>
                                    <MenuItem value="F">Female</MenuItem>
                                </Field>
                                <Field label="Blood Group" name="BloodGroup" value={formData.BloodGroup} onChange={handleChange} select>
                                    <MenuItem value="A+">A RhD positive(A+)</MenuItem>
                                    <MenuItem value="A-">A RhD negative(A-)</MenuItem>
                                    <MenuItem value="B+">B RhD positive(B+)</MenuItem>
                                    <MenuItem value="B-">B RhD negative(B-)</MenuItem>
                                    <MenuItem value="O+">O RhD positive(O+)</MenuItem>
                                    <MenuItem value="O-">O RhD negative(O-)</MenuItem>
                                    <MenuItem value="AB+">AB RhD positive(AB+)</MenuItem>
                                    <MenuItem value="AB-">AB RhD negative(AB-)</MenuItem>
                                </Field>
                                <Field label="Marital Status" name="MaritalStatus" value={formData.MaritalStatus} onChange={handleChange} select>
                                    <MenuItem value="M">Married</MenuItem>
                                    <MenuItem value="U">Unmarried</MenuItem>
                                </Field>
                                <Field label="Anniversary Date" name="Anniversary" type="date" value={formData.Anniversary} onChange={handleChange} />
                                <Field label="Employment Type" name="EmployeeType" value={formData.EmployeeType} onChange={handleChange} select>
                                    <MenuItem value="P">Permanent</MenuItem>
                                    <MenuItem value="C">Contingent</MenuItem>
                                    <MenuItem value="I">Intern</MenuItem>
                                </Field>
                            </Row>

                            <Row cols="five">
                                <Field label="Confirmation Date" name="ConfirmationDate" type="date" />
                                <Field label="Supervisor Name" name="SupervisorId" value={formData.SupervisorId} onChange={handleChange} select>
                                    {activeEmployees.map((emp: any) => (
                                        <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                    ))}
                                </Field>
                                <Field label="Manager Name" name="ManagerId" value={formData.ManagerId} onChange={handleChange} select>
                                    {activeEmployees.map((emp: any) => (
                                        <MenuItem key={emp.value} value={emp.value}>{emp.text}</MenuItem>
                                    ))}
                                </Field>
                                <Field label="Personal Email Id" name="PersonalEmail" value={formData.PersonalEmail} onChange={handleChange} />
                                <Field label="Personal Mobile" name="PersonalMobile" value={formData.PersonalMobile} onChange={handleChange} />
                            </Row>

                            <Row cols="five">
                                <Field label="Company Email Id" name="OfficeEmail" value={formData.OfficeEmail} onChange={handleChange} />
                                <Field label="Company Mobile" name="OfficialMobile" value={formData.OfficialMobile} onChange={handleChange} />
                                <Field label="Active" name="ActiveStatus" value={formData.ActiveStatus} onChange={handleChange} select>
                                    <MenuItem value="Y">Yes</MenuItem>
                                    <MenuItem value="N">No</MenuItem>
                                </Field>
                                <Field label="HR Status" name="HrStatus" value={formData.HrStatus} onChange={handleChange} select>
                                    <MenuItem value="Y">Active</MenuItem>
                                    <MenuItem value="R">Resigned</MenuItem>
                                    <MenuItem value="L">Long Absentee</MenuItem>
                                    <MenuItem value="T">Terminate</MenuItem>
                                </Field>
                                <Field label="Last Working Date" name="ResignDate" type="date" value={formData.ResignDate} onChange={handleChange} />
                            </Row>

                            <Row cols="six">
                                <Field label="PF" name="PfApplicable" value={formData.PfApplicable} onChange={handleChange} select>
                                    <MenuItem value="Y">Yes</MenuItem>
                                    <MenuItem value="N">No</MenuItem>
                                </Field>
                                <Field label="UAN Number" name="UanNo" value={formData.UanNo} onChange={handleChange} />
                                <Field label="ESI" name="EsiApplicable" value={formData.EsiApplicable} onChange={handleChange} select>
                                    <MenuItem value="Y">Yes</MenuItem>
                                    <MenuItem value="N">No</MenuItem>
                                </Field>
                                <Field label="IP Number" name="EsiNo" value={formData.EsiNo} onChange={handleChange} />
                                <Field label="Company Insurance Number" name="InsuranceNo" value={formData.InsuranceNo} onChange={handleChange} />
                                <Field label="Mobile Punch On" name="MobilePunch" value={formData.MobilePunch} onChange={handleChange} select>
                                    <MenuItem value="Y">Yes</MenuItem>
                                    <MenuItem value="N">No</MenuItem>
                                </Field>
                            </Row>
                            <Row cols="six">
                                <Field label="Face Punch On" name="FacePunch" value={formData.FacePunch} onChange={handleChange} select>
                                    <MenuItem value="Y">Yes</MenuItem>
                                    <MenuItem value="N">No</MenuItem>
                                </Field>
                            </Row>

                        </div>

                        {/* PHOTO */}
                        <div className="primary-photo">
                            <div className="photo-box">
                                {profileFile ? (
                                    <img src={URL.createObjectURL(profileFile)} alt="Profile" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                                ) : formData.ImgPath ? (
                                    <img src={`http://localhost:5258/${formData.ImgPath}`} alt="Profile" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                                ) : (
                                    "👤"
                                )}
                            </div>
                            <label className="manual-btn" style={{ backgroundColor: '#64748b', cursor: 'pointer', width: '100%', justifyContent: 'center' }}>
                                Browse...
                                <input type="file" className="hidden" style={{ display: 'none' }} onChange={handleFileChange} />
                            </label>
                        </div>

                    </div>
                </div>
            </Paper>

            {/* ACTIONS */}
            <div className="action-bar">
                <button className="submit-btn" onClick={handleSubmit}>
                    <Save size={16} /> Submit
                </button>
                <button
                    className="update-btn"
                    onClick={handleUpdate}
                    disabled={!initialData}
                >
                    <Edit3 size={16} /> Update
                </button>
                <button className="clear-btn" onClick={handleReset}>
                    <RotateCcw size={16} /> Clear
                </button>
            </div>
        </>
    );
}
