import { useState } from "react";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function FilterBar({
  onShow,
  onUpdate,
  loading = false,
}: {
  onShow: (fromDate: string, toDate: string) => void;
  onUpdate: () => void;
  loading?: boolean;
}) {
  const [fromDate, setFromDate] = useState<string>("");
  const [toDate, setToDate] = useState<string>("");
  const [errors, setErrors] = useState<{ from?: string; to?: string }>({});

  const validateAndShow = () => {
    const newErr: { from?: string; to?: string } = {};
    if (!fromDate) newErr.from = "From Date is required";
    if (!toDate) newErr.to = "To Date is required";
    setErrors(newErr);
    if (Object.keys(newErr).length > 0) return;
    onShow(fromDate, toDate);
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-3">
        <DateInput
          label="From Date"
          value={fromDate}
          onChange={setFromDate}
          required
          error={errors.from}
          disabled={loading}
        />
      </div>
      <div className="col-span-3">
        <DateInput
          label="To Date"
          value={toDate}
          onChange={setToDate}
          required
          error={errors.to}
          disabled={loading}
        />
      </div>

      <div className="col-span-3 flex items-center gap-2">
        <ActionButton
          label="Show"
          color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
          onClick={validateAndShow}
          loading={loading}
        />
        <ActionButton
          label="Update"
          color={`${BUTTON_COLOR.UPDATE} ${BUTTON_HOVER_COLOR.UPDATE}`}
          onClick={onUpdate}
          disabled={loading}
        />
        <ActionButton
          label="Refresh"
          color={`${BUTTON_COLOR.REFRESH} ${BUTTON_HOVER_COLOR.REFRESH}`}
          onClick={() => window.location.reload()}
          disabled={loading}
        />
      </div>
    </div>
  );
}
