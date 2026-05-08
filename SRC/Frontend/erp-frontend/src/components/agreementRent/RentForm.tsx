"use client";

import { useEffect, useState } from "react";
import { DateInput } from "../common/DateInput";
import { SelectInput } from "../common/SelectInput";
import { TextInput } from "../common/TextInput";
import { agreementRentAPI } from "@/lib/api";
import AutoCompleteInput from "../common/AutoCompleteInput";
import { set } from "zod";

export default function RentForm({
  financialYear,
  financialYears,
  setFinancialYear,
  owner,
  setOwner,
  branchCode,
  branchAddress,
  setBranchAddress,
  branchAddresses,
  agmtFromDate,
  setAgmtFromDate,
  agmtToDate,
  setAgmtToDate,
  agmtType,
  setAgmtType,
  agmtStatus,
  setAgmtStatus,
  advanceDetails,
  setAdvanceDetails,
  agmtRentAmount,
  setAgmtRentAmount,
  securityDeposit,
  setSecurityDeposit,
  area,
  setArea,
}: {
  financialYear: string;
  financialYears: string[];
  setFinancialYear: (year: string) => void;
  owner: string;
  setOwner: (owner: string) => void;
  branchCode: string;
  branchAddress: string;
  setBranchAddress: (address: string) => void;
  branchAddresses: string[];
  agmtFromDate: string;
  setAgmtFromDate: (date: string) => void;
  agmtToDate: string;
  setAgmtToDate: (date: string) => void;
  agmtType: string;
  setAgmtType: (type: string) => void;
  agmtStatus: string;
  setAgmtStatus: (status: string) => void;
  advanceDetails: string;
  setAdvanceDetails: (details: string) => void;
  agmtRentAmount: string;
  setAgmtRentAmount: (amount: string) => void;
  securityDeposit: string;
  setSecurityDeposit: (deposit: string) => void;
  area: string;
  setArea: (area: string) => void;
}) {
  const [ownerQuery, setOwnerQuery] = useState("");
  const [ownerSuggestions, setOwnerSuggestions] = useState<string[]>([]);

  const fetchOwnerSuggestions = async (prefix: string): Promise<string[]> => {
    if (!prefix || prefix.length < 3) {
      setOwnerSuggestions([]);
      return [];
    }
    try {
      const res = await agreementRentAPI.searchOwner(prefix, branchCode || "");
      const data = res?.data || [];
      setOwnerSuggestions(data);
      return data;
    } catch {
      setOwnerSuggestions([]);
      return [];
    }
  };

  return (
    <div className="mt-2 grid grid-cols-16 gap-2 border border-gray-300 p-2 mb-2 text-sm items-center rounded">
      <div className="col-span-2">
        <SelectInput
          label="Financial Year"
          value={financialYear}
          onChange={setFinancialYear}
          options={financialYears.map((b: any) => ({
            label: b.text,
            value: b.value,
          }))}
          required
        />
      </div>

      <div className="col-span-3 relative">
        <label className="text-sm font-medium text-gray-700">
          Owner Name
          <span className="ml-1 text-red-500">*</span>
        </label>
        <AutoCompleteInput
          value={owner}
          onChange={setOwner}
          fetchSuggestions={fetchOwnerSuggestions}
        />
      </div>

      <div className="col-span-4">
        <SelectInput
          label="Branch Address"
          value={branchAddress}
          onChange={setBranchAddress}
          options={branchAddresses.map((b: any) => ({
            label: b.branch_address,
            value: b.branch_code,
          }))}
          required
        />
      </div>

      <div className="col-span-3">
        <DateInput
          label="Agreement From Date"
          value={agmtFromDate}
          onChange={setAgmtFromDate}
          required
        />
      </div>

      <div className="col-span-3 ">
        <DateInput
          label="Agreement To Date"
          value={agmtToDate}
          onChange={setAgmtToDate}
          required
        />
      </div>

      <div className="col-span-3">
        <SelectInput
          label="Status"
          value={agmtStatus}
          onChange={setAgmtStatus}
          options={["Active", "Inactive"].map((b) => ({
            label: b,
            value: b,
          }))}
          required
        />
      </div>
      <div className="col-span-3">
        <TextInput
          label="Agreement Rent Amount"
          required
          value={agmtRentAmount}
          onChange={setAgmtRentAmount}
        />
      </div>

      <div className="col-span-3">
        <TextInput
          label="Advance Details"
          required
          value={advanceDetails}
          onChange={setAdvanceDetails}
        />
      </div>

      <div className="col-span-3">
        <TextInput
          label="Security Deposit"
          required
          value={securityDeposit}
          onChange={setSecurityDeposit}
        />
      </div>
      <div className="col-span-3">
        <SelectInput
          label="Type"
          value={agmtType}
          onChange={setAgmtType}
          options={["Select", "Office", "Ware House", "Mess Rent"].map((b) => ({
            label: b,
            value: b,
          }))}
          required
        />
      </div>

      <div className="col-span-3">
        <TextInput
          label="Area (sq.ft)"
          required
          value={area}
          onChange={setArea}
        />
      </div>
    </div>
  );
}
