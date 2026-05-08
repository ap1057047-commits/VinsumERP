import { useState } from "react";
import { ActionButton } from "../common/ActionButton";
import { DateInput } from "../common/DateInput";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function FilterBar({
  dataLoading,
  onShow,
  onExcel,
}: {
  dataLoading: boolean;
  onShow: (fromDate: string, toDate: string) => void;
  onExcel: (fromDate: string, toDate: string, exportToExcel: boolean) => void;
}) {
  const [fromDate, setFromDate] = useState<string>("");
  const [toDate, setToDate] = useState<string>("");
  const [error, setError] = useState<{ fromDate?: string; toDate?: string }>({
    fromDate: "",
    toDate: "",
  });

  const handleShow = (exportToExcel = false) => {
    const newError: { fromDate?: string; toDate?: string } = {};

    if (!fromDate) {
      newError.fromDate = "From Date is required";
    }

    if (!toDate) {
      newError.toDate = "To Date is required";
    }

    // Optional: date range validation
    if (fromDate && toDate && toDate < fromDate) {
      newError.toDate = "To Date cannot be before From Date";
    }

    // If any error exists, stop execution
    if (Object.keys(newError).length > 0) {
      setError(newError);
      return;
    }

    // Clear previous errors
    setError({});
    if (!exportToExcel) {
      onShow(fromDate, toDate);
    } else {
      onExcel(fromDate, toDate, exportToExcel);
    }
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-3">
        <DateInput
          label="From Date"
          value={fromDate}
          max={toDate}
          disabled={dataLoading}
          required
          error={error?.fromDate}
          onChange={setFromDate}
        />
      </div>

      <div className="col-span-3">
        <DateInput
          label="To Date"
          value={toDate}
          min={fromDate}
          disabled={dataLoading}
          required
          error={error?.toDate}
          onChange={setToDate}
        />
      </div>

      <div className="col-span-3 flex items-center gap-2">
        <ActionButton
          label="Show"
          color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
          onClick={() => handleShow(false)}
          loading={dataLoading}
        />
        <ActionButton
          label="Export to Excel"
          color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
          onClick={() => handleShow(true)}
          loading={dataLoading}
        />
      </div>
    </div>
  );
}
