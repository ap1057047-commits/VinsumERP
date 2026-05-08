"use client";

import { useState, useEffect } from "react";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import MultiSelect from "@/components/common/MultiSelect";
import { SelectInput } from "@/components/common/SelectInput";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function FilterBar({
  dataLoading,
  zones,
  originBranches,
  destBranches,
  onZoneChange,
  onZoneChangeDest,
  onShow,
  onReload,
}: {
  dataLoading: boolean;
  zones: string[];
  originBranches: string[];
  destBranches: string[];
  onZoneChange: (zone: string) => void;
  onZoneChangeDest: (zone: string) => void;
  onShow: (
    fromDate: string,
    toDate: string,
    oZone?: string,
    dZone?: string,
    oBranches?: string[],
    dBranches?: string[],
    exportToExcel?: boolean,
  ) => void;
  onReload: () => void;
}) {
  const [fromDate, setFromDate] = useState<string>("");
  const [toDate, setToDate] = useState<string>("");
  const [oZone, setOZone] = useState<string>("");
  const [dZone, setDZone] = useState<string>("");
  const [oBranches, setOBranches] = useState<string[]>([]);
  const [dBranches, setDBranches] = useState<string[]>([]);
  const [errors, setErrors] = useState<{
    fromDate?: string;
    toDate?: string;
    oZone?: string;
    dZone?: string;
  }>({});

  useEffect(() => {
    onZoneChange(oZone);
  }, [oZone]);

  useEffect(() => {
    onZoneChangeDest(dZone);
  }, [dZone]);

  const validate = () => {
    const newErr: {
      fromDate?: string;
      toDate?: string;
      oZone?: string;
      dZone?: string;
    } = {};
    if (!fromDate) newErr.fromDate = "From Date is required";
    if (!toDate) newErr.toDate = "To Date is required";
    if (!oZone) newErr.oZone = "Origin Zone is required";
    if (!dZone) newErr.dZone = "Destination Zone is required";

    setErrors(newErr);

    return Object.keys(newErr).length === 0;
  };

  const onShowClick = (exportToExcel = false) => {
    if (!validate()) return;
    setErrors({});
    onShow(fromDate, toDate, oZone, dZone, oBranches, dBranches, exportToExcel);
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-12 gap-4`}>
      <div className="col-span-2">
        <DateInput
          label="From Date"
          value={fromDate}
          onChange={setFromDate}
          required
          disabled={dataLoading}
          error={errors.fromDate}
        />
      </div>
      <div className="col-span-2">
        <DateInput
          label="To Date"
          value={toDate}
          onChange={setToDate}
          required
          disabled={dataLoading}
          error={errors.toDate}
        />
      </div>

      <div className="col-span-1">
        <SelectInput
          label="O.Zone"
          value={oZone}
          options={[
            { label: "Select", value: "" },
            ...zones.map((z) => ({ label: z, value: z })),
          ]}
          onChange={setOZone}
          disabled={dataLoading}
          error={errors.oZone}
          required
        />
      </div>

      <div className="col-span-2">
        <MultiSelect
          label="Origin Branches"
          options={originBranches}
          value={oBranches}
          onChange={setOBranches}
          disabled={dataLoading}
          className=""
        />
      </div>

      <div className="col-span-1">
        <SelectInput
          label="D.Zone"
          value={dZone}
          options={[
            { label: "Select", value: "" },
            ...zones.map((z) => ({ label: z, value: z })),
          ]}
          onChange={setDZone}
          disabled={dataLoading}
          error={errors.dZone}
          required
        />
      </div>

      <div className="col-span-2">
        <MultiSelect
          label="Dest Branches"
          options={destBranches}
          value={dBranches}
          onChange={setDBranches}
          disabled={dataLoading}
          className=""
        />
      </div>

      <div className="col-span-2 flex gap-2 items-center">
        <ActionButton
          label="Show"
          color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
          onClick={() => onShowClick(false)}
          loading={dataLoading}
        />
        <ActionButton
          label="Reload"
          color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
          onClick={onReload}
          loading={dataLoading}
        />
      </div>
    </div>
  );
}
