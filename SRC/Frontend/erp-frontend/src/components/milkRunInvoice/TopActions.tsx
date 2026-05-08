"use client";

import { printBill } from "@/utils/printBill";
import { ActionButton } from "../common/ActionButton";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useState } from "react";
import { TextInput } from "../common/TextInput";
import { enqueueSnackbar } from "notistack";

export default function TopActions({
  billNo,
  setBillNo,
  sesNumber,
  sesError,
  setSesError,
  onSearch,
  loading = false,
}: {
  billNo: string;
  setBillNo: (v: string) => void;
  sesNumber: string;
  sesError?: string | null;
  setSesError?: (v: string | null) => void;
  onSearch: () => void;
  loading?: boolean;
}) {
  const [billError, setBillError] = useState<string | null>(null);

  const handlePrint = () => {
    if (!sesNumber || !sesNumber.trim()) {
      setSesError && setSesError("SES Number is required");
      enqueueSnackbar("SES Number is required", { variant: "error" });
      return;
    }
    setSesError && setSesError(null);
    printBill("bill-print");
  };

  const handleSearchClick = () => {
    if (!billNo || !billNo.trim()) {
      setBillError("Bill No is required");
      return;
    }
    setBillError(null);
    onSearch();
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-3">
        <TextInput
          label="Bill No"
          value={billNo}
          onChange={(value: string) => setBillNo(value)}
          disabled={loading}
          required={true}
          error={billError}
          placeholder="Bill No."
        />
      </div>

      <div className="col-span-4 flex gap-2 items-center">
        <ActionButton
          label="Search"
          color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
          onClick={handleSearchClick}
          disabled={loading}
        />
        <ActionButton
          label="Print"
          color={`${BUTTON_COLOR.PRINT} ${BUTTON_HOVER_COLOR.PRINT}`}
          onClick={handlePrint}
          disabled={loading}
        />
        <ActionButton
          label="Reload"
          color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
          onClick={() => window.location.reload()}
          disabled={loading}
        />
      </div>
    </div>
  );
}
