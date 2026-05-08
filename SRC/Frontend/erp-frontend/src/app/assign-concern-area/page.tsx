"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { assignAPI } from "@/lib/api";

export default function AssignConcernAreaPage() {
  const [branches, setBranches] = useState<any[]>([{ label: "[Select]", value: "" }]);
  const [departments, setDepartments] = useState<any[]>([{ label: "[Select]", value: "" }]);

  const [branch, setBranch] = useState("");
  const [branchEntries, setBranchEntries] = useState<string[]>([]);
  const [branchRows, setBranchRows] = useState<string[]>([]); // includes input row as last empty string

  const [department, setDepartment] = useState("");
  const [departmentName, setDepartmentName] = useState("");
  const [departmentEntries, setDepartmentEntries] = useState<string[]>([]);
  const [departmentRows, setDepartmentRows] = useState<string[]>([]);

  const [allEmployeesCache, setAllEmployeesCache] = useState<string[] | null>(null);

  const formatEmployee = (s: any) => {
    if (!s) return "";
    if (typeof s === "string") return s;
    const branchVal = s.branch ?? s.BRANCH ?? s.BRANCH_ID ?? s.Branch ?? "";
    const user = s.userName ?? s.USER_NAME ?? s.UserName ?? s.USERNAME ?? s.DESCR ?? s.Descr ?? "";
    const code = s.emplId ?? s.EMPLID ?? s.EmplId ?? s.UserCode ?? s.userCode ?? "";
    const parts: string[] = [];
    if (branchVal) parts.push(String(branchVal));
    if (user) parts.push(String(user));
    if (code) parts.push(String(code));
    return parts.join(" > ");
  };

  useEffect(() => {
    assignAPI.getBranches().then((r) => {
      const data = r.data || [];
      const mapItem = (b: any) => {
        if (!b) return { label: "", value: "" };
        if (typeof b === "string") return { label: b, value: b };
        const label = b.text ?? b.TEXT ?? b.Text ?? b.TEXT ?? (b.TEXT ?? b.text ?? "");
        const value = b.val ?? b.VAL ?? b.Val ?? b.VAL ?? (b.VAL ?? b.val ?? label);
        return { label: String(label), value: String(value) };
      };
      const items = Array.isArray(data) ? data.map(mapItem) : [];
      items.sort((a,b) => String(a.value || "").localeCompare(String(b.value || "")));
      const opts = [{ label: "[Select]", value: "" }, ...items];
      setBranches(opts);
    }).catch(()=>{});
    assignAPI.getDepartments().then((r) => {
      const data = r.data || [];
      const mapItem = (d: any) => {
        if (!d) return { label: "", value: "" };
        if (typeof d === "string") return { label: d, value: d };
        const label = d.text ?? d.TEXT ?? d.Text ?? "";
        const value = d.val ?? d.VAL ?? d.Val ?? d.VAL ?? (d.VAL ?? d.val ?? label);
        return { label: String(label), value: String(value) };
      };
      const opts = [{ label: "[Select]", value: "" }, ...data.map(mapItem)];
      setDepartments(opts);
    }).catch(()=>{});
    // prefetch all employees once and cache them for local filtering
    (async () => {
      try {
        const res = await assignAPI.searchEmployees("");
        const data = res.data || [];
        if (Array.isArray(data) && data.length > 0) {
          setAllEmployeesCache(data.map((it:any)=>formatEmployee(it)).filter(Boolean));
        }
      } catch { /* ignore */ }
    })();
  }, []);

  useEffect(() => {
    if (!branch) { setBranchEntries([]); setBranchRows([""]); return; }
    assignAPI.getBranchEntries(branch).then((r) => {
      const data = r.data || [];
      const mapped = Array.isArray(data)
        ? data.map((it: any) => {
            if (!it) return "";
            if (typeof it === "string") return it;
            const branchVal = it.branch ?? it.BRANCH ?? it.BRANCH_ID ?? it.Branch ?? "";
            const user = it.userName ?? it.USER_NAME ?? it.UserName ?? it.USERNAME ?? it.USERNAME ?? it.USERNAME ?? it.DESCR ?? it.Descr ?? "";
            const code = it.emplId ?? it.EMPLID ?? it.EmplId ?? it.UserCode ?? it.userCode ?? "";
            const parts: string[] = [];
            if (branchVal) parts.push(String(branchVal));
            if (user) parts.push(String(user));
            if (code) parts.push(String(code));
            return parts.join(" > ");
          })
        : [];
      const rows = [...mapped.filter(Boolean), ""];
      setBranchEntries(rows.slice(0, rows.length - 1));
      setBranchRows(rows);
    }).catch(()=>{});
  }, [branch]);

  useEffect(() => {
    if (!department) { setDepartmentEntries([]); setDepartmentRows([""]); setDepartmentName(""); return; }
    assignAPI.getDepartmentEntries(department).then((r) => {
      const data = r.data || [];
      const mapped = Array.isArray(data)
        ? data.map((it: any) => {
            if (!it) return "";
            if (typeof it === "string") return it;
            const dept = it.department ?? it.DEPTID ?? it.DEPT ?? it.Department ?? "";
            const user = it.userName ?? it.USER_NAME ?? it.UserName ?? it.USERNAME ?? it.DESCR ?? it.Descr ?? "";
            const code = it.emplId ?? it.EMPLID ?? it.EmplId ?? it.Responsible_Person ?? "";
            const parts: string[] = [];
            if (dept) parts.push(String(dept));
            if (user) parts.push(String(user));
            if (code) parts.push(String(code));
            return parts.join(" > ");
          })
        : [];
      const rows = [...mapped.filter(Boolean), ""];
      setDepartmentEntries(rows.slice(0, rows.length - 1));
      setDepartmentRows(rows);
      // find department name from departments list
      const found = (departments || []).find((d:any)=>String(d.value)===String(department));
      setDepartmentName(found ? found.label : "");
    }).catch(()=>{});
  }, [department, departments]);

  const fetchEmployees = async (prefix: string) => {
    try {
      // if we have a full local cache, filter locally to avoid repeated API calls
      if (allEmployeesCache) {
        const q = prefix ? String(prefix).toLowerCase() : "";
        return allEmployeesCache.filter((s) => !q || s.toLowerCase().includes(q)).slice(0, 200);
      }
      const r = await assignAPI.searchEmployees(prefix);
      const data = r.data || [];
      if (!Array.isArray(data)) return [];
      return data.map((s: any) => formatEmployee(s));
    } catch {
      return [];
    }
  };

  const addBranchRow = () => {
    // prevent adding if any blank row exists
    const rows = Array.isArray(branchRows) ? [...branchRows] : [];
    if (rows.some((r) => !r || String(r).trim() === "")) {
      alert('Validation: Please fill the existing empty row before adding a new one');
      return;
    }
    for (let i = 0; i < rows.length; i++) {
      if (!String(rows[i]).includes('>')) { alert('Validation: Please Select Employee From List Only'); return; }
    }
    setBranchRows((s) => [...(Array.isArray(s) ? s : []), ""]);
  };

  const addDepartmentRow = () => {
    const rows = Array.isArray(departmentRows) ? [...departmentRows] : [];
    if (rows.some((r) => !r || String(r).trim() === "")) {
      alert('Validation: Please fill the existing empty row before adding a new one');
      return;
    }
    for (let i = 0; i < rows.length; i++) {
      if (!String(rows[i]).includes('>')) { alert('Validation: Please Select Employee From List Only'); return; }
    }
    setDepartmentRows((s) => [...(Array.isArray(s) ? s : []), ""]);
  };

  const submitBranch = async () => {
    if (!branch) { alert('Validation: Please Select Branch'); return; }
    const employees = branchRows.filter(Boolean).map((r)=>String(r));
    if (employees.length === 0) { alert('Validation : Please Enter at least one Item Detail!!'); return; }
    for (const e of employees) if (!e.includes('>')) { alert('Validation: Please Select Employee From List Only'); return; }
    try {
      await assignAPI.saveBranch({ Branch: branch, Employees: employees });
      alert('Successfully Saved !!!');
      // reload entries
      const r = await assignAPI.getBranchEntries(branch);
      const data = r.data || [];
      setBranchRows(Array.isArray(data) ? [...data.filter(Boolean), ""] : [""]);
    } catch (err:any) {
      const msg = err?.response?.data ? JSON.stringify(err.response.data) : err.message || 'Error';
      alert(msg);
    }
  };

  const submitDepartment = async () => {
    if (!department) { alert('Validation: Please Select Department'); return; }
    const employees = departmentRows.filter(Boolean).map((r)=>String(r));
    if (employees.length === 0) { alert('Validation : Please Enter at least one Item Detail!!'); return; }
    for (const e of employees) if (!e.includes('>')) { alert('Validation: Please Select Employee From List Only'); return; }
    try {
      await assignAPI.saveDepartment({ Department: department, DepartmentName: departmentName, Employees: employees });
      alert('Successfully Saved !!!');
      const r = await assignAPI.getDepartmentEntries(department);
      const data = r.data || [];
      setDepartmentRows(Array.isArray(data) ? [...data.filter(Boolean), ""] : [""]);
    } catch (err:any) {
      const msg = err?.response?.data ? JSON.stringify(err.response.data) : err.message || 'Error';
      alert(msg);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Assign Concern Area Office, Officer & Representative" />
        <div className="grid grid-cols-2 gap-6">
          <div>
            <div className="max-w-2xl mx-auto p-4 border">
              <label className="block">Branch</label>
              <SelectInput label="" value={branch} options={branches} onChange={(v:any)=>setBranch(v)} />
              <div className="mt-4">
                <GenericTable
                  columns={[
                    { key: 'sr', header: 'Sr No.', render: (_v:any, r:any, i:number) => i+1 },
                    { key: 'emp', header: 'Employee', render: (_v:any, r:any, i:number) => {
                      // render editable AutoCompleteInput for all rows (existing + input)
                      return (
                        <AutoCompleteInput
                          value={branchRows[i]||""}
                          onChange={(v)=>{ const copy = [...branchRows]; copy[i]=v; setBranchRows(copy); }}
                          fetchSuggestions={(prefix)=>{
                            // suppress auto-open when value is a prepopulated entry
                            if (i < (branchEntries||[]).length && prefix === (branchRows[i]||"")) return Promise.resolve([]);
                            return fetchEmployees(prefix);
                          }}
                          minChars={1}
                        />
                      );
                    } },
                  ]}
                  data={branchRows}
                  enablePagination={false}
                  showSerialNumber={false}
                />
                <div className="mt-2 flex justify-end gap-2">
                  <ActionButton label="Add Row" color="bg-blue-600" onClick={addBranchRow} />
                </div>
                <div className="mt-4 text-right">
                  <ActionButton label="Submit" color="bg-green-600" onClick={submitBranch} />
                </div>
              </div>
            </div>
          </div>

          <div>
            <div className="max-w-2xl mx-auto p-4 border">
              <label className="block">Department</label>
              <SelectInput label="" value={department} options={departments} onChange={(v:any)=>setDepartment(v)} />
              <div className="mt-4">
                <GenericTable
                  columns={[
                    { key: 'sr', header: 'Sr No.', render: (_v:any, r:any, i:number) => i+1 },
                    { key: 'emp', header: 'Employee', render: (_v:any, r:any, i:number) => {
                      return (
                        <AutoCompleteInput
                          value={departmentRows[i]||""}
                          onChange={(v)=>{ const copy = [...departmentRows]; copy[i]=v; setDepartmentRows(copy); }}
                          fetchSuggestions={(prefix)=>{
                            if (i < (departmentEntries||[]).length && prefix === (departmentRows[i]||"")) return Promise.resolve([]);
                            return fetchEmployees(prefix);
                          }}
                          minChars={1}
                        />
                      );
                    } },
                  ]}
                  data={departmentRows}
                  enablePagination={false}
                  showSerialNumber={false}
                />
                <div className="mt-2 flex justify-end gap-2">
                  <ActionButton label="Add Row" color="bg-blue-600" onClick={addDepartmentRow} />
                </div>
                <div className="mt-4 text-right">
                  <ActionButton label="Submit" color="bg-green-600" onClick={submitDepartment} />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}
