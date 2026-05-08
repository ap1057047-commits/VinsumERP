// billApprovalColumns.ts
import { ActionButton } from "@/components/common/ActionButton";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";
import { TableColumn } from "@/interfaces/table";

export interface BranchExpense {
  actions?: any;
  Branch: string;
  Request_No: number;
  Bill_No: string;
  Bill_Date: string;
  Vendor_Name: string;
  Bill_Period_From: string;
  Bill_Period_To: string;
  Discription: string;
  Amount: number;
  Approval_Status: string;
  Approved_By: any;
  Approved_Date: any;
  Remarks: any;
  FILE_PATH?: string;
}

const renderRowActions = (
  r: any,
  onDownloadAttachment: (srNo: string) => void,
  titleAvailable: string,
  titleMissing: string
) => (
  <div className="flex gap-2">
    <ActionButton
      label="Attachment"
      color={`${BUTTON_COLOR.PRINT} ${BUTTON_HOVER_COLOR.PRINT}`}
      onClick={() =>
        r.FILE_PATH
          ? onDownloadAttachment(r.Request_No || r.Request_No || r.Request_No)
          : undefined
      }
      disabled={!r.FILE_PATH}
      title={r.FILE_PATH ? titleAvailable : titleMissing}
      className="text-xs"
    />
  </div>
);
export const branchExpenseColumns = (
  onDownloadAttachment: (srNo: string) => void,
  tooltipMessages?: { available?: string; missing?: string }
): TableColumn<BranchExpense>[] => {
  const avail = tooltipMessages?.available || "Download attachment";
  const miss = tooltipMessages?.missing || "No attachment available";
  return [
    {
      key: "actions", // virtual key
      header: "",
      render: (_value, row) =>
        renderRowActions(row, onDownloadAttachment, avail, miss),
    },
    {
      key: "Branch",
      header: "Branch",
    },
    {
      key: "Request_No",
      header: "Request No",
      align: "right",
    },
    {
      key: "Bill_No",
      header: "Bill No",
    },
    {
      key: "Bill_Date",
      header: "Bill Date",
    },
    {
      key: "Vendor_Name",
      header: "Vendor Name",
    },
    {
      key: "Bill_Period_From",
      header: "Period From",
    },
    {
      key: "Bill_Period_To",
      header: "Period To",
    },
    {
      key: "Discription",
      header: "Description",
    },
    {
      key: "Amount",
      header: "Amount",
      align: "right",
      render: (value) => Number(value).toFixed(2),
    },
    {
      key: "Approval_Status",
      header: "Approval Status",
    },
    {
      key: "Approved_By",
      header: "Approved By",
      render: (value) => (value && Object.keys(value).length ? value : "-"),
    },
    {
      key: "Approved_Date",
      header: "Approved Date",
      render: (value) => (value && Object.keys(value).length ? value : "-"),
    },
    {
      key: "Remarks",
      header: "Remarks",
      render: (value) => (value && Object.keys(value).length ? value : "-"),
    },
  ];
};
