"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import { SelectInput } from "@/components/common/SelectInput";
import { TextInput } from "@/components/common/TextInput";
import { sanitizeNumeric } from "@/lib/validators";
import { ActionButton } from "@/components/common/ActionButton";
import Loader from "@/components/Uiparts/Loader";
import GenericTable from "@/components/common/GenericTable";
import { assignRoleAPI } from "@/lib/api";

export default function AssignRoleMktVhlReqPage() {
  const [mode, setMode] = useState<"USER" | "BRANCH">("USER");

  // USER mode
  const [user, setUser] = useState("");
  const [allUsers, setAllUsers] = useState<string[]>([]);
  const [userRows, setUserRows] = useState<any[]>([]); // rows contain BranchCode, UserCode, ApprovalLevel, Zone, SrNo

  // BRANCH mode
  const [branch, setBranch] = useState("");
  const [branches, setBranches] = useState<any[]>([{ label: "[Select]", value: "" }]);
  const [limit, setLimit] = useState("0");
  const [branchRows, setBranchRows] = useState<any[]>([]); // rows: UserCode, UserName, ApprovalLevel, Status, SrNo
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    assignRoleAPI.getBranches().then((r) => {
      const data = r.data || [];
      const opts = [{ label: "[Select]", value: "" }].concat(
        data.map((b: any) => ({ label: b.TEXT ?? b.text ?? String(b), value: b.VAL ?? b.val ?? b.VAL ?? String(b) }))
      );
      setBranches(opts);
    }).catch(()=>{});
  }, []);

  useEffect(() => {
    // Branch entries should load when branch changes or when mode is BRANCH
    if (mode === "BRANCH") {
      if (!branch) { setBranchRows([]); return; }
      assignRoleAPI.getBranchEntries(branch).then((r) => {
        const data = r.data || { entries: [] };
        const entriesRaw = Array.isArray(data) ? data : (data.entries || []);
        const entries = (Array.isArray(entriesRaw) ? entriesRaw : []).map((it: any) => ({
          UserCode: it.userCode ?? it.UserCode ?? "",
          UserName: it.userName ?? it.UserName ?? it.user ?? it.User ?? "",
          ApprovalLevel: it.approvalLevel ?? it.ApprovalLevel ?? "",
          Status: it.status ?? it.Status ?? "N",
          SrNo: it.srNo ?? it.SrNo ?? 0,
        }));
        setBranchRows(entries);
        setLimit(data.limit ?? limit);
      }).catch(()=>{});
    } else {
      // in USER mode we only load entries after an explicit selection
      setUserRows([]);
    }
  }, [mode, branch]);

  const searchUsers = async (prefix: string) => {
    // Local filter using prefetched list to avoid per-prefix API calls
    try {
      const data = allUsers || [];
      if (!prefix) return data.slice();
      const q = String(prefix).toLowerCase();
      return data.filter((s) => String(s).toLowerCase().includes(q));
    } catch {
      return [];
    }
  };

  useEffect(() => {
    // prefetch all users once to avoid repeated backend prefix calls
    let cancelled = false;
    const doPrefetch = async () => {
      try {
        const r = await assignRoleAPI.searchUsers("");
        if (cancelled) return;
        setAllUsers(Array.isArray(r.data) ? r.data.map((s:any)=>String(s)) : []);
      } catch {
        // ignore
      }
    };
    doPrefetch();
    return () => { cancelled = true; };
  }, []);

  // Reset mode-specific state when switching modes
  useEffect(() => {
    setUserRows([]);
    setBranchRows([]);
    setUser("");
    setBranch("");
    setLimit("0");
  }, [mode]);

  const save = async () => {
    setIsSaving(true);
    try {
      if (mode === "USER") {
        if (!user) { alert('Validation: Select User'); return; }
        // send all entries for the user; set Checked based on Status
        const items = (userRows || []).map((r:any) => ({ UserCode: r.BranchCode ?? r.BranchCode ?? "", Checked: (r.Status ?? 'N')!=='N', ApprovalLevel: r.ApprovalLevel ?? "" }));
        await assignRoleAPI.saveAssignRole({ Mode: 'USER', UserCode: user, Items: items });
        alert('Saved');
        const userCode = String(user).includes('>') ? String(user).split('>')[0].trim() : String(user);
        const r = await assignRoleAPI.getUserEntries(userCode);
        const data = r.data || [];
        const mapped = Array.isArray(data)
          ? data.map((it: any) => ({
              BranchCode: it.branchCode ?? it.BranchCode ?? "",
              UserCode: it.userCode ?? it.UserCode ?? "",
              ApprovalLevel: it.approvalLevel ?? it.ApprovalLevel ?? "",
              Status: (it.srNo ?? it.SrNo ?? 0) === 1 ? 'Y' : 'N',
              Zone: it.zone ?? it.Zone ?? "",
              SrNo: it.srNo ?? it.SrNo ?? 0,
            }))
          : [];
        setUserRows(mapped);
      } else {
        if (!branch) { alert('Validation: Select Branch'); return; }
        const items = (branchRows || []).map((r:any) => {
          const userCode = String(r.UserCode ?? r.userCode ?? r.User ?? r.userName ?? "").trim();
          return { UserCode: userCode, Checked: (r.Status ?? 'N') !== 'N', ApprovalLevel: r.ApprovalLevel ?? '' };
        }).filter((it:any) => String(it.UserCode || "").trim() !== "");
        if (items.length === 0) { alert('No valid users to save for this branch'); return; }
        await assignRoleAPI.saveAssignRole({ Mode: 'BRANCH', Branch: branch, Limit: String(limit ?? ''), Items: items });
        alert('Saved');
          const r = await assignRoleAPI.getBranchEntries(branch);
          const data = r.data || { entries: [] };
          const entriesRaw = Array.isArray(data) ? data : (data.entries || []);
          const mapped = (Array.isArray(entriesRaw) ? entriesRaw : []).map((it: any) => ({
            UserCode: it.userCode ?? it.UserCode ?? "",
            UserName: it.userName ?? it.UserName ?? it.user ?? it.User ?? "",
            ApprovalLevel: it.approvalLevel ?? it.ApprovalLevel ?? "",
            Status: it.status ?? it.Status ?? "N",
            SrNo: it.srNo ?? it.SrNo ?? 0,
          }));
          setBranchRows(mapped);
          setLimit(data.limit ?? limit);
      }
    } catch (err:any) {
      const msg = err?.response?.data ? JSON.stringify(err.response.data) : err.message || 'Error';
      alert(msg);
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Assign Role - Market Vehicle Request" />
          {isSaving && <Loader />}
        <div className="mb-4 flex gap-2">
          <ActionButton label="User-wise" color={mode==='USER'?'bg-blue-600':'bg-gray-400'} onClick={()=>setMode('USER')} />
          <ActionButton label="Branch-wise" color={mode==='BRANCH'?'bg-blue-600':'bg-gray-400'} onClick={()=>setMode('BRANCH')} />
        </div>

        {mode === 'USER' ? (
          <div className="max-w-4xl p-4 border">
            <label className="block">User</label>
            <div className="flex gap-2 items-end">
              <div className="flex-1">
                <AutoCompleteInput value={user} onChange={(v)=>setUser(v)} fetchSuggestions={searchUsers} initialSuggestions={allUsers} prefetch={false} minChars={1}
                  onSelect={async (selected) => {
                    setUser(selected);
                    // extract user code from display string like "USERCODE > USERNAME"
                    const userCode = String(selected).includes('>') ? String(selected).split('>')[0].trim() : String(selected);
                    try {
                      const r = await assignRoleAPI.getUserEntries(userCode);
                      const data = r.data || [];
                      const mapped = Array.isArray(data)
                        ? data.map((it: any) => ({
                            BranchCode: it.branchCode ?? it.BranchCode ?? "",
                            UserCode: it.userCode ?? it.UserCode ?? "",
                            ApprovalLevel: it.approvalLevel ?? it.ApprovalLevel ?? "",
                            Status: (it.srNo ?? it.SrNo ?? 0) === 1 ? 'Y' : 'N',
                            Zone: it.zone ?? it.Zone ?? "",
                            SrNo: it.srNo ?? it.SrNo ?? 0,
                          }))
                        : [];
                      setUserRows(mapped);
                    } catch {
                      setUserRows([]);
                    }
                  }}
                />
                {userRows.length > 0 && (
                  <div className="mt-2">
                    <ActionButton label="Save" color="bg-green-600" onClick={save} loading={isSaving} />
                  </div>
                )}
              </div>
            </div>
            {userRows.length > 0 && (
            <div className="mt-4">
              <GenericTable
                columns={[
                  { key: 'sr', header: 'Sr', render: (_v:any,_r:any,i:number)=>i+1 },
                  { key: 'status', header: 'Active', render: (v:any,r:any,i:number)=> (
                    <input type="checkbox" checked={(r.Status||'N')!=='N'} onChange={(e)=>{ const copy=[...userRows]; const checked = e.target.checked; copy[i]={...copy[i], Status: checked? 'Y':'N', ApprovalLevel: checked ? (copy[i]?.ApprovalLevel ?? '') : ''}; setUserRows(copy); }} />
                  ) },
                  { key: 'branch', header: 'Branch', render: (v:any,r:any)=> r.BranchCode ?? '' },
                  { key: 'zone', header: 'Zone', render: (v:any,r:any)=> r.Zone ?? '' },
                  { key: 'approval', header: 'Approval Level', render: (v:any,r:any,i:number)=> (
                    <SelectInput
                      label=""
                      value={r.ApprovalLevel||""}
                      disabled={(r.Status||'N')==='N'}
                      options={[{ label: "Select", value: "" }, { label: "L1", value: "L1" }, { label: "L2", value: "L2" }, { label: "L3", value: "L3" }, { label: "L4", value: "L4" }]}
                      onChange={(val:any)=>{ const copy=[...userRows]; copy[i]={...copy[i], ApprovalLevel: String(val)}; setUserRows(copy); }}
                    />
                  ) },
                ]}
                data={userRows}
                enablePagination={true}
                defaultPageSize={10}
                pageSizeOptions={[10,20,50]}
                enableGlobalSearch={true}
                globalSearchPlaceholder="Search branches or zone..."
                globalSearchKeys={["BranchCode","Zone"]}
              />
            </div>
            )}
          </div>
        ) : (
          <div className="max-w-4xl p-4 border">
            <div className="flex gap-4 items-start">
              <div className="flex-1 min-w-0">
                <div className="min-w-0">
                  <SelectInput label="Branch" value={branch} options={branches} onChange={(v:any)=>setBranch(v)} />
                </div>
                {branchRows.length > 0 && (
                  <div className="mt-2">
                    <ActionButton label="Save" color="bg-green-600" onClick={save} loading={isSaving} />
                  </div>
                )}
              </div>
              <div className="w-40 flex-shrink-0">
                <TextInput label="Limit" value={limit} onChange={(v) => setLimit(sanitizeNumeric(v))} />
              </div>
            </div>
            {branchRows.length > 0 && (
            <div className="mt-4">
              <GenericTable
                columns={[
                  { key: 'sr', header: 'Sr', render: (_v:any,_r:any,i:number)=>i+1 },
                  { key: 'user', header: 'User', render: (v:any,r:any)=> r.UserName ?? r.UserCode ?? '' },
                  { key: 'status', header: 'Active', render: (v:any,r:any,i:number)=> (
                    <input type="checkbox" checked={(r.Status||'N')!=='N'} onChange={(e)=>{ const copy=[...branchRows]; const checked = e.target.checked; copy[i]={...copy[i], Status: checked? 'Y':'N', ApprovalLevel: checked ? (copy[i]?.ApprovalLevel ?? '') : ''}; setBranchRows(copy); }} />
                  ) },
                  { key: 'approval', header: 'Approval Level', render: (v:any,r:any,i:number)=> (
                    <SelectInput
                      label=""
                      value={r.ApprovalLevel||""}
                      disabled={(r.Status||'N')==='N'}
                      options={[{ label: "Select", value: "" }, { label: "L1", value: "L1" }, { label: "L2", value: "L2" }, { label: "L3", value: "L3" }, { label: "L4", value: "L4" }]}
                      onChange={(val:any)=>{ const copy=[...branchRows]; copy[i]={...copy[i], ApprovalLevel: String(val)}; setBranchRows(copy); }}
                    />
                  ) },
                ]}
                data={branchRows}
                enablePagination={true}
                defaultPageSize={10}
                pageSizeOptions={[10,20,50]}
                enableGlobalSearch={true}
                globalSearchPlaceholder="Search users or name..."
                globalSearchKeys={["UserCode","UserName"]}
              />
            </div>
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
