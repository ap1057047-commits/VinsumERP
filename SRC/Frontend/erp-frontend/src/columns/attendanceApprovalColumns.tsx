// attendanceApprovalColumns.ts
import { TableColumn } from "@/interfaces/table";
import { AttendanceApproval } from "@/interfaces/attendance";
import { approvalAPI } from "@/lib/api";
import { VariantType } from "notistack";

export const attendanceApprovalColumns = (
  user: string,
  enqueueSnackbar: (message: string, options?: { variant?: VariantType }) => void
): TableColumn<AttendanceApproval>[] => [
  {
    key: "App_No",
    header: "App_No",
  },
  {
    key: "UserName",
    header: "UserName",
  },
  {
    key: "Department",
    header: "Department",
  },
  {
    key: "intime",
    header: "Time_In",
  },
  {
    key: "outtime",
    header: "Time_Out",
  },
  {
    key: "Reason",
    header: "Reason",
    render: (value) => (
      <div className="max-w-[400px] whitespace-normal">{value}</div>
    ),
  },
  {
    key: "L1_Approved_Code",
    header: "L1-Approved-HOD",
  },
  {
    key: "L1_Approved_Status",
    header: "Status",
  },
  {
    key: "L2_Approved_Code",
    header: "L2-Approved-HR",
  },
  {
    key: "L2_Approved_Status",
    header: "Status",
  },
  {
    key: "actions", // virtual key
    header: "",
    render: (_value, row) => {
      return (
        <div className="space-y-1 flex flex-col">
          <button
            className="w-full bg-teal-500 text-white text-xs py-1 rounded mt-1"
            onClick={async () => {
              try {
                const res: any = await approvalAPI.approve({
                  AppNo: row.App_No.toString(),
                  ModifiedBy: user,
                });
                enqueueSnackbar(res?.data?.message || "Approved successfully", { variant: "success" });
                if (res?.data?.success) {
                  try {
                    window.dispatchEvent(new CustomEvent("approvals:changed"));
                  } catch {}
                }
              } catch (err: any) {
                enqueueSnackbar(
                  err?.response?.data?.error || err?.message || "Approval failed",
                  { variant: "error" }
                );
              }
            }}
          >
            Approve
          </button>
          <button
            className="w-full bg-red-600 text-white text-xs py-1 rounded mb-1"
            onClick={async () => {
              try {
                const res = await approvalAPI.reject({
                  AppNo: row.App_No.toString(),
                  ModifiedBy: user,
                });
                enqueueSnackbar(res?.data?.message || "Rejected successfully", { variant: "success" });
                if (res?.data?.success) {
                  try {
                    window.dispatchEvent(new CustomEvent("approvals:changed"));
                  } catch {}
                }
              } catch (err: any) {
                enqueueSnackbar(
                  err?.response?.data?.error || err?.message || "Rejection failed",
                  { variant: "error" }
                );
              }
            }}
          >
            Reject
          </button>
        </div>
      );
    },
  },
];

export const attendanceApprovalColumnsWithoutActions: TableColumn<AttendanceApproval>[] =
  [
    {
      key: "App_No",
      header: "App_No",
    },
    {
      key: "UserName",
      header: "UserName",
    },
    {
      key: "Department",
      header: "Department",
    },
    {
      key: "intime",
      header: "Time_In",
    },
    {
      key: "outtime",
      header: "Time_Out",
    },
    {
      key: "Reason",
      header: "Reason",
      render: (value) => (
        <div className="max-w-[400px] whitespace-normal">{value}</div>
      ),
    },
    {
      key: "L1_Approved_Code",
      header: "L1-Approved-HOD",
    },
    {
      key: "L1_Approved_Status",
      header: "Status",
    },
    {
      key: "L2_Approved_Code",
      header: "L2-Approved-HR",
    },
    {
      key: "L2_Approved_Status",
      header: "Status",
    },
  ];
