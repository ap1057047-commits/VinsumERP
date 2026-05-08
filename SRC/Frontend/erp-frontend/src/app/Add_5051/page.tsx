"use client";

import { useEffect, useState } from "react";
import { AccountSchedule } from "@/interfaces/accountSchedule";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { accountScheduleColumns } from "@/columns/accountScheduleColumns";
import GenericTable from "@/components/common/GenericTable";
import ActionBar from "@/components/accountSchedule/ActionBar";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { accountScheduleAPI } from "@/lib/api";
import { SelectInput } from "@/components/common/SelectInput";
import { TextInput } from "@/components/common/TextInput";
import { useSelector } from "react-redux";
import { CARD_STYLE } from "@/constants/style.constant";
import { useSnackbar } from "notistack";

export default function AccountScheduleMasterPage() {
  const [rows, setRows] = useState<AccountSchedule[]>([]);
  const [loading, setLoading] = useState(false);
  const [nature, setNature] = useState("0");
  const [newCode, setNewCode] = useState("");
  const [currentDesc, setCurrentDesc] = useState("");
  const [desc, setDesc] = useState("Add New Schedule");
  const [status, setStatus] = useState("ACTIVE");
  const [accountNatures, setAccountNatures] = useState<string[]>([]);
  const user = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();
  const [errors, setErrors] = useState<{
    nature?: string;
    desc?: string;
  }>({});

  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    const fetchAccountNatures = async () => {
      try {
        const res = await accountScheduleAPI.GetAccountNatures();
        setAccountNatures(res?.data || []);
      } catch (err) {
        setAccountNatures([]);
      }
    };

    fetchAccountNatures();
  }, []);

  const fetchByNature = async (n: string) => {
    setLoading(true);
    try {
      const res = await accountScheduleAPI.getByNature(n);
      setRows(res?.data || []);
    } catch (err) {
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const handleNatureChange = (value: string) => {
    setNature(value);
    fetchByNature(value);
    setShowTable(true);
    // fetchNewCode(value);
  };

  // const fetchNewCode = async (n: string) => {
  //   try {
  //     const res = await accountScheduleAPI.getNewScheduleCode(n);
  //     setNewCode(res?.data?.Code || res?.data?.code || "");
  //   } catch {
  //     setNewCode("");
  //   }
  // };

  const save = async () => {
    const selNature = (nature || "").toString().trim();
    const newDesc = (desc || "").toString().trim();

    const nextErrors: typeof errors = {};
    if (!selNature || selNature === "0") {
      nextErrors.nature = "Please select a valid GL Nature.";
    }

    if (!newDesc) {
      nextErrors.desc = "Please enter a valid Schedule Description.";
    }

    if (Object.keys(nextErrors).length > 0) {
      setErrors(nextErrors);
      return;
    }

    // clear prior errors
    setErrors({});

    const payload = {
      Items: [
        {
          SCHEDULE_CODE: newCode,
          SCHEDULE_DESC: desc,
          GL_NATURE: nature,
          STATUS: status || "",
        },
      ],
      User: user,
    };

    setLoading(true);
    try {
      const res = await accountScheduleAPI.save(payload);
      setErrors({});
      const inserted = res?.data?.inserted || 0;
      const updated = res?.data?.updated || 0;
      enqueueSnackbar(`Saved: ${inserted} inserted, ${updated} updated`, { variant: "success" });
      await fetchByNature(nature);
    } catch (err: any) {
      const msg = err?.message || "Save failed";
      enqueueSnackbar(msg, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Account Schedule Master" />

        <ActionBar onSubmit={save} loading={loading} />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <SelectInput
              label="GL Nature"
              options={accountNatures.map((n: any) => ({
                label: n.text,
                value: n.value,
              }))}
              value={nature}
              onChange={(v) => handleNatureChange(v)}
              required
              disabled={loading}
              error={errors.nature}
            />
          </div>
          {/* <div className="col-span-2">
            <TextInput
              label="Schedule Code"
              value={newCode}
              onChange={setNewCode}
              required
              disabled
            />
          </div> */}
          <div className="col-span-4">
            <SelectInput
              label="Current Schedule Description"
              value={currentDesc}
              options={[
                { label: "Add New Schedule", value: "" },
                ...rows.map((r) => ({
                  label: r.SCHEDULE_DESC,
                  value: r.SCHEDULE_CODE,
                })),
              ]}
              onChange={(v) => {
                setCurrentDesc(v);
                setNewCode(v ? v : "");
                setDesc(
                  v
                    ? rows.find((r) => r.SCHEDULE_CODE == v)?.SCHEDULE_DESC ||
                        "Add New Schedule"
                    : "Add New Schedule"
                );
              }}
              disabled={loading}
              required
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Updated Schedule Description"
              value={desc}
              onChange={setDesc}
              disabled={loading}
              required
              error={errors.desc}
            />
          </div>
          <div className="col-span-2">
            <SelectInput
              label="Status"
              value={status}
              options={[
                { label: "ACTIVE", value: "ACTIVE" },
                { label: "INACTIVE", value: "INACTIVE" },
              ]}
              onChange={setStatus}
              disabled={loading}
            />
          </div>
        </div>

        {showTable ? (
          <GenericTable<AccountSchedule>
            columns={accountScheduleColumns}
            data={rows}
            enablePagination={false}
            enableGlobalSearch={false}
            enableExport={false}
            loading={loading}
            loadingComponent={<Loader />}
            noDataMessage="No account schedules available."
            noDataDescription="There are no account schedules to display."  
          />
        ) : null}
      </div>
    </DashboardLayout>
  );
}
