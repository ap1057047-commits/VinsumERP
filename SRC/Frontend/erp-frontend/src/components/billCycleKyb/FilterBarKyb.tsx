import { useEffect, useState } from "react";
import { SelectInput } from "../common/SelectInput";
import { DateInput } from "../common/DateInput";
import { ActionButton } from "../common/ActionButton";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { billCycleKybApi } from "@/lib/api";
import { useSelector } from "react-redux";

export default function FilterBarKYB({
  dataLoading,
  onShow,
  onExcel,
}: {
  dataLoading: boolean;
  onShow: (fromDate: string, toDate: string, zone: string) => void;
  onExcel: (
    fromDate: string,
    toDate: string,
    zone: string,
    exportToExcel: boolean,
  ) => void;
}) {
  const [fromDate, setFromDate] = useState<string>("");
  const [toDate, setToDate] = useState<string>("");
  const [zone, setZone] = useState<string>("");
  const [zones, setZones] = useState<string[]>([]);
  const [error, setError] = useState<{
    fromDate?: string;
    toDate?: string;
    zone?: string;
  }>({});

  const branchCode = useSelector((state: any) => state.auth.selectedBranchCode);

  useEffect(() => {
    const fetchZones = async () => {
      try {
        const res = await billCycleKybApi.getZones(branchCode);
        if (res && res.data && Array.isArray(res.data) && res.data.length > 0) {
          const zoneList = res.data.map((item: { zone: string }) => item.zone);
          setZones(zoneList);
        }
      } catch (err: any) {
        console.error("Error in FilterBarKYB useEffect:", err.message);
      }
    };
    fetchZones();
  }, [branchCode]);

  const handleShow = (exportToExcel = false) => {
    const newError: { fromDate?: string; toDate?: string; zone?: string } = {};

    if (!fromDate) {
      newError.fromDate = "From Date is required";
    }

    if (!toDate) {
      newError.toDate = "To Date is required";
    }

    if (!zone) {
      newError.zone = "Zone is required";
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
      onShow(fromDate, toDate, zone);
    } else {
      onExcel(fromDate, toDate, zone, exportToExcel);
    }
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-16`}>
      <div className="col-span-2">
        <SelectInput
          label="Branch"
          value={zone}
          disabled={dataLoading}
          required
          error={error?.zone}
          onChange={setZone}
          options={[
            { label: "Select", value: "" },
            ...zones.map((z) => ({
              label: z,
              value: z,
            })),
          ]}
        />
      </div>

      <div className="col-span-4">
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

      <div className="col-span-4">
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
          disabled={dataLoading}
        />
        <ActionButton
          label="Export to Excel"
          color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
          onClick={() => handleShow(true)}
          disabled={dataLoading}
        />
      </div>
    </div>
  );
}
