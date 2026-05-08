import React from "react";
import { TableColumn } from "@/interfaces/table";
import { ActionButton } from "@/components/common/ActionButton";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";

export interface BranchPaymentRequestRow {
  REQUEST_NO: string;
  BRANCH: string;
  ACCOUNT_DESCRIPTION: string;
  FROM_DATE: string;
  TO_DATE: string;
  NARRATION: string;
  VENDOR_NAME: string;
  AMOUNT: number | null;
  Status?: string;
  CREATED_BY?: string;
  CREATED_ON?: string;
  APPROVED_BY?: string;
  Actions?: any;
}

function formatAmount(value: any): string {
  if (value == null || value === "") return "0.00";
  const num = Number(value);
  return Number.isFinite(num) ? num.toFixed(2) : "0.00";
}

export const branchPaymentRequestApprovalColumns = (
  onApprove: (requestNo: string) => void,
  onReject: (requestNo: string) => void
): TableColumn<BranchPaymentRequestRow>[] => [
  {
    key: "BRANCH",
    header: "Branch",
    sortable: true,
    filterable: true,
  },
  {
    key: "ACCOUNT_DESCRIPTION",
    header: "Account Description",
  },
  {
    key: "FROM_DATE",
    header: "From Date",
    sortable: true,
  },
  {
    key: "TO_DATE",
    header: "To Date",
    sortable: true,
  },
  {
    key: "NARRATION",
    header: "Narration",
  },
  {
    key: "VENDOR_NAME",
    header: "Vendor Name",
    sortable: true,
    filterable: true,
  },
  {
    key: "AMOUNT",
    header: "Amount",
    align: "right",
    render: (value) => formatAmount(value),
    sortable: true,
  },
  {
    key: "CREATED_BY",
    header: "Created By",
    sortable: true,
    filterable: true,
  },
  {
    key: "CREATED_ON",
    header: "Created On",
    sortable: true,
  },
  {
    key: "Actions",
    header: "Actions",
    render: (_v, row) => (
      <div className="flex gap-2 justify-center">
        <ActionButton
          label="Approve"
          color={`${BUTTON_COLOR.APPROVE} ${BUTTON_HOVER_COLOR.APPROVE}`}
          onClick={() => onApprove(row.REQUEST_NO.toString())}
          className="text-xs"
        />
        <ActionButton
          label="Reject"
          color={`${BUTTON_COLOR.REJECT} ${BUTTON_HOVER_COLOR.REJECT}`}
          onClick={() => onReject(row.REQUEST_NO.toString())}
          className="text-xs"
        />
      </div>
    ),
  },
];

export const branchPaymentRequestApprovalColumnsWithoutActions =
  (): TableColumn<BranchPaymentRequestRow>[] => [
    {
      key: "BRANCH",
      header: "Branch",
    },
    {
      key: "ACCOUNT_DESCRIPTION",
      header: "Account Description",
    },
    {
      key: "FROM_DATE",
      header: "From Date",
    },
    {
      key: "TO_DATE",
      header: "To Date",
    },
    {
      key: "NARRATION",
      header: "Narration",
    },
    {
      key: "VENDOR_NAME",
      header: "Vendor Name",
    },
    {
      key: "AMOUNT",
      header: "Amount",
      align: "right",
      render: (value) => formatAmount(value),
    },
    {
      key: "Status",
      header: "Status",
    },
    {
      key: "CREATED_BY",
      header: "Created By",
    },
    {
      key: "CREATED_ON",
      header: "Created On",
    },
    {
      key: "APPROVED_BY",
      header: "Approved By",
    },
  ];
