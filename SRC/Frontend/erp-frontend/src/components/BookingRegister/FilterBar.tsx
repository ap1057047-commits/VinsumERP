"use client";

import { useEffect, useState } from "react";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import Autocomplete from "@mui/material/Autocomplete";
import TextField from "@mui/material/TextField";
import { bookingRegisterAPI } from "@/lib/api";
import { CARD_STYLE } from "@/constants/style.constant";

export default function BookingFilter({
  onShow,
  loading = false,
}: {
  onShow: (params: any) => void;
  loading?: boolean;
}) {
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [selection, setSelection] = useState("ALL");
  const [subTypes, setSubTypes] = useState<string[]>([]);
  const [selectionValue, setSelectionValue] = useState("");
  const [customer, setCustomer] = useState("");
  const [branch, setBranch] = useState("");
  const [customerOptions, setCustomerOptions] = useState<string[]>([]);
  const [branchOptions, setBranchOptions] = useState<string[]>([]);
  const [reportType, setReportType] = useState("SHOW");
  const [errors, setErrors] = useState<{ from?: string; to?: string }>({});

  useEffect(() => {
    // when selection changes to PRODUCT_CODE (Mode) or PAYMENT_TYPE (Basis), try to fetch subtypes
    const col = selection;
    if (col === "PRODUCT_CODE" || col === "PAYMENT_TYPE") {
      void (async () => {
        try {
          const res = await bookingRegisterAPI.getSubtypeList(col);
          setSubTypes(res.data || []);
        } catch {
          setSubTypes([]);
        }
      })();
    } else {
      setSubTypes([]);
      setSelectionValue("");
    }
  }, [selection]);

  const validateAndShow = () => {
    const newErr: { from?: string; to?: string } = {};
    if (!fromDate) newErr.from = "From Date is required";
    if (!toDate) newErr.to = "To Date is required";
    setErrors(newErr);
    if (Object.keys(newErr).length > 0) return;

    // derive selectionValue
    let selVal = selectionValue;
    if (
      selection === "SHIPPER_CODE" ||
      selection === "CONSIGNEE_CODE" ||
      selection === "BILL_CUSTOMER_CODE"
    ) {
      selVal = customer?.split(">")[1] ?? "";
    }
    if (selection === "Origin" || selection === "DESTINATION") {
      selVal = branch?.split(">")[1] ?? "";
    }

    // Always send selectionColumn and selectionValue (use empty string when not applicable)
    onShow({
      fromDate,
      toDate,
      selectionColumn: selection || "",
      selectionValue: selVal || "",
      reportType,
    });
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-2">
        <DateInput
          label="From date"
          value={fromDate}
          onChange={(v) => {
            setFromDate(v);
            setErrors((prev) => ({ ...prev, from: undefined }));
          }}
          required
          error={errors.from}
          disabled={loading}
        />
      </div>
      <div className="col-span-2">
        <DateInput
          label="To date"
          value={toDate}
          onChange={(v) => {
            setToDate(v);
            setErrors((prev) => ({ ...prev, to: undefined }));
          }}
          required
          error={errors.to}
          disabled={loading}
        />
      </div>

      <div className="col-span-2">
        <SelectInput
          label="Filter"
          value={selection}
          options={[
            { label: "Summary", value: "ALL" },
            { label: "Origin", value: "Origin" },
            { label: "Destination", value: "DESTINATION" },
            { label: "Consignor", value: "SHIPPER_CODE" },
            { label: "Consignee", value: "CONSIGNEE_CODE" },
            { label: "Bill Customer", value: "BILL_CUSTOMER_CODE" },
            { label: "Mode", value: "PRODUCT_CODE" },
            { label: "Basis", value: "PAYMENT_TYPE" },
          ]}
          onChange={setSelection}
          disabled={loading}
        />
      </div>

      <div className="col-span-3">
        {selection === "SHIPPER_CODE" ||
        selection === "CONSIGNEE_CODE" ||
        selection === "BILL_CUSTOMER_CODE" ? (
          <Autocomplete
            freeSolo
            options={customerOptions}
            value={customer}
            onChange={(_e, v) => setCustomer(v ?? "")}
            onInputChange={async (_e, v, reason) => {
              if (reason === "input" && v) {
                try {
                  const res = await bookingRegisterAPI.searchCustomers(v, 10);
                  setCustomerOptions(Array.isArray(res.data) ? res.data : []);
                } catch {
                  setCustomerOptions([]);
                }
              }
            }}
            disabled={loading}
            renderInput={(params) => (
              <TextField {...params} size="small" placeholder="Customer" />
            )}
          />
        ) : selection === "Origin" || selection === "DESTINATION" ? (
          <Autocomplete
            freeSolo
            options={branchOptions}
            value={branch}
            onChange={(_e, v) => setBranch(v ?? "")}
            onInputChange={async (_e, v, reason) => {
              if (reason === "input" && v) {
                try {
                  const res = await bookingRegisterAPI.searchBranch(v, 10);
                  setBranchOptions(Array.isArray(res.data) ? res.data : []);
                } catch {
                  setBranchOptions([]);
                }
              }
            }}
            disabled={loading}
            renderInput={(params) => (
              <TextField {...params} size="small" placeholder="Branch" />
            )}
          />
        ) : selection === "PRODUCT_CODE" || selection === "PAYMENT_TYPE" ? (
          <SelectInput
            label="Sub Type"
            value={selectionValue}
            options={subTypes.map((s) => ({ label: s, value: s }))}
            onChange={setSelectionValue}
            disabled={loading}
          />
        ) : (
          <div />
        )}
      </div>

      {/* <div className="col-span-2">
          <SelectInput label="Report" value={reportType} options={[{ label: 'Excel', value: 'EXCEL' }, { label: 'Show', value: 'SHOW' }]} onChange={setReportType} disabled={loading} />
        </div> */}

      <div className="col-span-1 flex gap-2 justify-center">
        <ActionButton
          label="View"
          color="bg-blue-600"
          onClick={validateAndShow}
          disabled={loading}
        />
      </div>
    </div>
  );
}
