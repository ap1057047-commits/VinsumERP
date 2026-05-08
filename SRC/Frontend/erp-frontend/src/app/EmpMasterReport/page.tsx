"use client";

import React, { useState, useEffect } from "react";
import Select from "react-select";

// ✅ Mapping: dataField exactly wahi hona chahiye jo aapke Backend DTO mein hai
const columnMapping = [
  { dataField: "imgPath",          headerText: "Profile IMG" },
  { dataField: "contCode",         headerText: "Zone" },
  { dataField: "branchCode",       headerText: "Branch" },
  { dataField: "deptName",         headerText: "Department" },
  { dataField: "functionName",     headerText: "Designation" },
  { dataField: "roleName",         headerText: "Role" },
  { dataField: "emplId",           headerText: "Employee Id" },
  { dataField: "empName",          headerText: "Employee Name" },
  { dataField: "bloodGroup",       headerText: "Blood Group" },
  { dataField: "dateOfBirth",      headerText: "Date of Birth" },
  { dataField: "dateOfJoining",    headerText: "Date of Joining" },
  { dataField: "anniversaryDate",  headerText: "Aniversary Date" },
  { dataField: "religion",         headerText: "Religion" },
  { dataField: "gender",           headerText: "Gender" },
  { dataField: "hrStatus",         headerText: "Active Status" },
  { dataField: "hrReason",         headerText: "Hr Reason" },
  { dataField: "resignDate",       headerText: "Resign Date" },
  { dataField: "payrollStatus",    headerText: "Payroll Status" },
  { dataField: "maritalStatus",    headerText: "Marital Status" },
  { dataField: "personalEmail",    headerText: "Personal Email" },
  { dataField: "officeEmail",      headerText: "Official Email" },
  { dataField: "personalMobile",   headerText: "Personal Mobile" },
  { dataField: "officialMobile",   headerText: "Official Mobile" },
  { dataField: "adharNo",          headerText: "Aadhar No" },
  { dataField: "panNo",            headerText: "PAN No" },
  { dataField: "passport",         headerText: "Passport" },
  { dataField: "pfApplicable",     headerText: "PF Applicable" },
  { dataField: "uanNo",            headerText: "UAN No" },
  { dataField: "esiApplicable",    headerText: "ESI Applicable" },
  { dataField: "esiNo",            headerText: "ESI No" },
  { dataField: "medInsNo",         headerText: "Med Ins No" },
  { dataField: "cAddress",         headerText: "Current Address" },
  { dataField: "cState",           headerText: "Current State" },
  { dataField: "cCity",            headerText: "Current City" },
  { dataField: "cPincode",         headerText: "Current Pincode" },
  { dataField: "pAddress",         headerText: "Permanent Address" },
  { dataField: "pState",           headerText: "Permanent State" },
  { dataField: "pCity",            headerText: "Permanent City" },
  { dataField: "pPincode",         headerText: "Permanent Pincode" },
  { dataField: "bankBranch",       headerText: "Bank Branch" },
  { dataField: "bankName",         headerText: "Bank Name" },
  { dataField: "ifscCode",         headerText: "IFSC Code" },
  { dataField: "accountNo",        headerText: "Account No" },
  { dataField: "employeeType",     headerText: "Employee Type" },
  { dataField: "supervisorId",     headerText: "Supervisor ID" },
  { dataField: "hodName",          headerText: "HOD Name" },
  { dataField: "shiftDesc",        headerText: "Shift Description" },
  { dataField: "shiftFromTime",    headerText: "Shift From" },
  { dataField: "shiftToTime",      headerText: "Shift To" },
  { dataField: "punchAccess",      headerText: "Punch Access" },
];

const EmpMasterReport: React.FC = () => {
  const [selectedBranch, setSelectedBranch] = useState<any>(null);
  const [branchOptions, setBranchOptions] = useState<any[]>([]);
  const [employees, setEmployees] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchBranches = async () => {
      try {
        const res = await fetch("https://localhost:44351/api/HRMS/branches?divCode=1");
        const data = await res.json();
        setBranchOptions([{ value: "ALL", label: "All Branches" }, ...data.map((b: any) => ({ value: b.value, label: b.text }))]);
      } catch (err) { console.error(err); }
    };
    fetchBranches();
  }, []);

  const fetchEmployees = async (branchCode: string) => {
    try {
      setLoading(true);
      const url = `https://localhost:44351/api/HRMS/GetEmpMasterReport?divCode=1&branchCode=${branchCode === "ALL" ? "" : branchCode}`;
      const res = await fetch(url);
      const data = await res.json();
      setEmployees(data); 
    } catch (err) {
      alert("Error loading data");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="p-4 bg-gray-50 min-h-screen">
      <div className="bg-red-600 text-white p-3 font-bold rounded-t">
        Employee Master Report
      </div>

      <div className="bg-white p-5 border shadow-sm rounded-b relative">
        {/* Dropdown Section with High Z-Index */}
        <div className="flex gap-4 items-end mb-6 relative z-50">
          <div className="w-80">
            <label className="block text-sm font-bold mb-1">Branch</label>
            <Select 
              options={branchOptions} 
              value={selectedBranch} 
              onChange={setSelectedBranch} 
              isClearable 
              styles={{
                menuPortal: (base) => ({ ...base, zIndex: 9999 }), // FIX: Dropdown top par aayega
                menu: (provided) => ({ ...provided, zIndex: 9999 })
              }}
              menuPortalTarget={typeof document !== "undefined" ? document.body : null}
            />
          </div>
          <button onClick={() => selectedBranch && fetchEmployees(selectedBranch.value)} className="bg-red-600 text-white px-6 py-2 rounded">Submit</button>
          <button onClick={() => { setEmployees([]); setSelectedBranch(null); }} className="bg-blue-600 text-white px-6 py-2 rounded">Clear</button>
        </div>

        {loading ? (
          <div className="text-center py-10">Loading...</div>
        ) : (
          <div className="overflow-auto max-h-[500px] border relative z-10">
            <table className="min-w-full border-collapse text-[11px] bg-white">
              <thead className="bg-slate-700 text-white sticky top-0">
                <tr>
                  {columnMapping.map((col, i) => (
                    <th key={i} className="border px-3 py-2 text-left whitespace-nowrap">{col.headerText}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {employees.length > 0 ? (
                  employees.map((emp, idx) => (
                    <tr key={idx} className="hover:bg-gray-50 border-b">
                      {columnMapping.map((col, i) => (
                        <td key={i} className="border px-3 py-2 whitespace-nowrap">
                          {col.dataField === "imgPath" ? (
                            <div className="h-10 w-10 rounded-full border bg-gray-100 overflow-hidden">
                              <img 
                                src={emp[col.dataField]} 
                                className="h-full w-full object-cover" 
                                alt=""
                                onError={(e) => (e.currentTarget.style.display = 'none')}
                              />
                            </div>
                          ) : (
                            emp[col.dataField] || "-"
                          )}
                        </td>
                      ))}
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={columnMapping.length} className="text-center py-10">No records found.</td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
};

export default EmpMasterReport;