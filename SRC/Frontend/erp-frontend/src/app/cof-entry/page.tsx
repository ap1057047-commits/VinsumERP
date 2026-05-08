"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import { cofAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import GenericTable from "@/components/common/GenericTable";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";

export default function CofEntryPage() {
  const UserId = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();
  const [cofNo, setCofNo] = useState("");
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<any[]>([]);
  const [cofError, setCofError] = useState<string | null>(null);

  const [bookingBranch, setBookingBranch] = useState("");
  const [customerName, setCustomerName] = useState("");
  const [customerCode, setCustomerCode] = useState("");
  const [dispatchedFrom, setDispatchedFrom] = useState("");
  const [dispatchedTo, setDispatchedTo] = useState("");
  const [tptMode, setTptMode] = useState("");
  const [articles, setArticles] = useState("");
  const [deliveredStatus, setDeliveredStatus] = useState("");
  const [bookedWeight, setBookedWeight] = useState("");
  const [deliveredWeight, setDeliveredWeight] = useState("");
  const [pkgMode, setPkgMode] = useState("");
  const [remarks, setRemarks] = useState("");
  const [totalInvAmt, setTotalInvAmt] = useState("");

  const [lines, setLines] = useState<any[]>([]);

  useEffect(() => {
    // nothing on mount for now
  }, []);

  const handleSearch = async () => {
    setCofError(null);
    if (!cofNo) {
      setCofError("Enter Cof No to search");
      return;
    }
    try {
      setLoading(true);
      const res = await cofAPI.getEntry(cofNo.trim());
      if (res && res.data) {
        const d = res.data;
        // if no header, show inline error and clear form
        if (!d.header) {
          setCofError("COF not found");
          setLines([]);
          setBranches([]);
          setBookingBranch("");
          setCustomerName("");
          setCustomerCode("");
          setDispatchedFrom("");
          setDispatchedTo("");
          setTptMode("");
          setArticles("");
          setDeliveredStatus("");
          setBookedWeight("");
          setDeliveredWeight("");
          setPkgMode("");
          setRemarks("");
          setTotalInvAmt("");
          return;
        }

        setCofError(null);
        setBookingBranch(d.header?.Booking_Branch || "");
        setCustomerName(d.header?.Customer_Name || "");
        setCustomerCode(d.header?.Customer_Code || "");
        setDispatchedFrom(d.header?.Dispatched_from || "");
        setDispatchedTo(d.header?.Dispatched_to || "");
        setTptMode(d.header?.Tpt_mode || "");
        setArticles(d.header?.No_of_Article || "");
        setDeliveredStatus(d.header?.Delivery_status || "");
        setBookedWeight(d.header?.Actual_booking_wt || "");
        setDeliveredWeight(d.header?.Actual_delivery_wt || "");
        setPkgMode(d.header?.Pkg_Mode || "");
        setRemarks(d.header?.Remarks || "");
        setTotalInvAmt(d.header?.Total_Inv_Amt || "");
        setLines((d.lines || []).map((l: any) => ({ ...l, isNew: false })));
        setBranches(d.branches || []);
      }
    } catch (err) {
      enqueueSnackbar(String(err), { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const addEmptyLine = () =>
    setLines((s) => [
      ...s,
      {
        Docket_No: "",
        Invoice_No: "",
        Docket_Date: "",
        Invoice_Date: "",
        Booking_Weight: "",
        Delivery_Weight: "",
        Consignor: "",
        Consignee: "",
        isNew: true,
      },
    ]);

  const updateLine = (idx: number, key: string, value: any) => {
    setLines((s) => s.map((r, i) => (i === idx ? { ...r, [key]: value } : r)));
  };

  // sanitizers
  const sanitizeInteger = (v: string) =>
    v ? String(v).replace(/\D+/g, "") : "";
  const sanitizeDecimal = (v: string) => {
    if (!v) return "";
    // keep digits and dot, allow only one dot
    let cleaned = String(v).replace(/[^0-9.]/g, "");
    const parts = cleaned.split(".");
    if (parts.length <= 1) return cleaned;
    const first = parts.shift() || "";
    return first + "." + parts.join("");
  };

  const formatReadonlyDate = (v: any) => {
    if (!v) return "";
    const s = String(v).trim();
    const monthNames = [
      "Jan",
      "Feb",
      "Mar",
      "Apr",
      "May",
      "Jun",
      "Jul",
      "Aug",
      "Sep",
      "Oct",
      "Nov",
      "Dec",
    ];

    // ISO-like: 2023-08-25 or 2023-08-25T12:00
    if (/^\d{4}-\d{2}-\d{2}/.test(s)) {
      const d = new Date(s);
      if (!isNaN(d.getTime()))
        return `${d.getDate()} ${monthNames[d.getMonth()]} ${d.getFullYear()}`;
    }

    // dd/Mon/yyyy or dd/Mon/yyyy HH:mm
    const m = s.match(/^(\d{1,2})\/([A-Za-z]+)\/(\d{4})/);
    if (m) {
      const day = parseInt(m[1], 10);
      const mon = m[2].substr(0, 3);
      const year = parseInt(m[3], 10);
      const monIndex = monthNames.findIndex(
        (x) => x.toLowerCase() === mon.toLowerCase(),
      );
      const monLabel = monIndex >= 0 ? monthNames[monIndex] : mon;
      return `${day} ${monLabel} ${year}`;
    }

    // dd-mm-yyyy or dd/mm/yyyy numeric
    const n = s.match(/^(\d{1,2})[\-\/]?(\d{1,2})[\-\/]?(\d{4})/);
    if (n) {
      const day = parseInt(n[1], 10);
      const monthNum = parseInt(n[2], 10) - 1;
      const year = parseInt(n[3], 10);
      const monLabel = monthNames[monthNum] || "";
      return `${day} ${monLabel} ${year}`;
    }

    // fallback: try Date parse
    const dt = new Date(s);
    if (!isNaN(dt.getTime()))
      return `${dt.getDate()} ${monthNames[dt.getMonth()]} ${dt.getFullYear()}`;
    return s;
  };

  const handleSave = async () => {
    if (!cofNo) {
      enqueueSnackbar("Cof No required", { variant: "error" });
      return;
    }
    // validate new rows: all fields mandatory
    const human = {
      Docket_No: "Docket No",
      Invoice_No: "Invoice No",
      Docket_Date: "Docket Date",
      Invoice_Date: "Invoice Date",
      Booking_Weight: "Booking Weight",
      Delivery_Weight: "Delivery Weight",
      Consignor: "Consignor",
      Consignee: "Consignee",
    } as Record<string, string>;

    for (let i = 0; i < lines.length; i++) {
      const ln = lines[i];
      if (ln && ln.isNew) {
        const requiredKeys = Object.keys(human);
        const missing = requiredKeys.filter(
          (k) => !ln[k] || String(ln[k]).trim() === "",
        );
        if (missing.length) {
          enqueueSnackbar(
            `Row ${i + 1}: missing ${missing.map((m) => human[m]).join(", ")}`,
            { variant: "error" },
          );
          return;
        }
      }
    }
    try {
      setLoading(true);
      const payload = {
        CofNo: cofNo,
        BookingBranch: bookingBranch,
        CustomerCode: customerCode,
        CustomerName: customerName,
        DispatchedFrom: dispatchedFrom,
        DispatchedTo: dispatchedTo,
        TptMode: tptMode,
        NoOfArticle: articles,
        DeliveryStatus: deliveredStatus,
        ActualBookedWeight: bookedWeight,
        DeliveredWeight: deliveredWeight,
        PkgMode: pkgMode,
        Remarks: remarks,
        TotalInvAmt: totalInvAmt,
        Lines: lines,
        UserId: UserId,
      };
      // recursively convert all payload values to strings (arrays/objects preserved)
      const deepStringify = (v: any): any => {
        if (v === null || v === undefined) return "";
        if (Array.isArray(v)) return v.map(deepStringify);
        if (typeof v === "object") {
          const out: any = {};
          for (const [k, val] of Object.entries(v)) out[k] = deepStringify(val);
          return out;
        }
        return String(v);
      };

      const finalPayload = deepStringify(payload);
      const res = await cofAPI.save(finalPayload);
      if (res && res.data) {
        enqueueSnackbar("Saved", { variant: "success" });
        // refresh the view by invoking the search action
        await handleSearch();
      }
    } catch (err: any) {
      enqueueSnackbar(err?.response?.data?.error || String(err), {
        variant: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="COF Entry" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <TextInput
              label="COF No"
              value={cofNo}
              onChange={(v) => {
                setCofNo(v);
                setCofError(null);
              }}
              required
              error={cofError}
            />
          </div>
          <div className="col-span-2 flex items-center gap-2">
            <ActionButton
              label="Search"
              onClick={handleSearch}
              loading={loading}
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
            />
          </div>

          {(loading ||
            bookingBranch ||
            customerName ||
            customerCode ||
            branches.length > 0 ||
            lines.length > 0) && (
            <div className="col-span-12 mt-2">
              {loading ? (
                <Loader />
              ) : (
                <div>
                  {/* messages shown via Snackbar */}

                  <div className="grid grid-cols-12 gap-3">
                    <div className="col-span-3">
                      <SelectInput
                        label="Booking Branch"
                        value={bookingBranch}
                        options={branches.map((b) => ({
                          label: b.label,
                          value: b.value,
                        }))}
                        onChange={setBookingBranch}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Customer Name"
                        value={customerName}
                        onChange={setCustomerName}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Dispatched From"
                        value={dispatchedFrom}
                        onChange={setDispatchedFrom}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Dispatched To"
                        value={dispatchedTo}
                        onChange={setDispatchedTo}
                      />
                    </div>

                    <div className="col-span-3">
                      <SelectInput
                        label="Mode (Transport)"
                        value={tptMode}
                        options={[
                          { label: "", value: "" },
                          { label: "BY ROAD", value: "BY ROAD" },
                          { label: "TRAIN", value: "TRAIN" },
                          { label: "AIR", value: "AIR" },
                        ]}
                        onChange={setTptMode}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="No. of Articles"
                        value={articles}
                        onChange={setArticles}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Delivered Status"
                        value={deliveredStatus}
                        onChange={setDeliveredStatus}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Actual Booked Weight"
                        value={bookedWeight}
                        onChange={setBookedWeight}
                      />
                    </div>

                    <div className="col-span-3">
                      <TextInput
                        label="Delivered Weight"
                        value={deliveredWeight}
                        onChange={setDeliveredWeight}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Packing Mode"
                        value={pkgMode}
                        onChange={setPkgMode}
                      />
                    </div>
                    <div className="col-span-3">
                      <TextInput
                        label="Total Invoice Amount"
                        value={totalInvAmt}
                        onChange={setTotalInvAmt}
                      />
                    </div>
                    <div className="col-span-12">
                      <TextInput
                        label="Remarks"
                        value={remarks}
                        onChange={setRemarks}
                      />
                    </div>

                    <div className="col-span-12 mt-4">
                      <div className="flex items-center justify-between mb-2">
                        <div className="font-medium font-bold">Lines</div>
                        <ActionButton
                          label="Add New Row"
                          onClick={addEmptyLine}
                          color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
                        />
                      </div>
                      <div className="overflow-auto">
                        <GenericTable
                          columns={[
                            {
                              header: "Docket No",
                              key: "Docket_No",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Docket_No",
                                        sanitizeInteger(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                            {
                              header: "Invoice No",
                              key: "Invoice_No",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Invoice_No",
                                        sanitizeInteger(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                            {
                              header: "Docket Date",
                              key: "Docket_Date",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <DateInput
                                    label=""
                                    className="m-0"
                                    type="date"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(ri, "Docket_Date", val)
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">
                                    {formatReadonlyDate(v)}
                                  </span>
                                ),
                            },
                            {
                              header: "Invoice Date",
                              key: "Invoice_Date",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <DateInput
                                    label=""
                                    className="m-0"
                                    type="date"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(ri, "Invoice_Date", val)
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">
                                    {formatReadonlyDate(v)}
                                  </span>
                                ),
                            },
                            {
                              header: "Booking Weight",
                              key: "Booking_Weight",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Booking_Weight",
                                        sanitizeDecimal(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                            {
                              header: "Delivery Weight",
                              key: "Delivery_Weight",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Delivery_Weight",
                                        sanitizeDecimal(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                            {
                              header: "Consignor",
                              key: "Consignor",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Consignor",
                                        sanitizeInteger(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                            {
                              header: "Consignee",
                              key: "Consignee",
                              render: (v: any, row: any, ri: number = 0) =>
                                row.isNew ? (
                                  <TextInput
                                    label=""
                                    className="m-0"
                                    value={v || ""}
                                    onChange={(val: string) =>
                                      updateLine(
                                        ri,
                                        "Consignee",
                                        sanitizeInteger(val),
                                      )
                                    }
                                  />
                                ) : (
                                  <span className="text-sm">{v || ""}</span>
                                ),
                            },
                          ]}
                          data={lines}
                          noDataMessage={
                            "No lines. Click 'Add New Row' to insert."
                          }
                          enableGlobalSearch={false}
                        />
                      </div>
                    </div>

                    <div className="col-span-12 mt-4 flex items-center gap-3">
                      <ActionButton
                        label="Save"
                        onClick={handleSave}
                        loading={loading}
                        color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
                      />
                      <ActionButton
                        label="Clear"
                        onClick={() => window.location.reload()}
                        disabled={loading}
                        color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
                      />
                    </div>
                  </div>
                </div>
              )}
            </div>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
