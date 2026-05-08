"use client";

import React, { useEffect, useState } from "react";
import { useSnackbar } from "notistack";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import { useSelector } from "react-redux";
import { api, commonAPI } from "@/lib/api";
import {
  sanitizeNumeric,
  sanitizeVehicleNo,
  sanitizeAlphaNumeric,
  isDateTimeLike,
  maxLength,
} from "@/lib/validators";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";
import FileUploader from "@/components/common/FileUploader";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function VehicleTrackUpdatePage() {
  const { enqueueSnackbar } = useSnackbar();
  const userid = useSelector((state: any) => state.auth.user.id) || "system";
  const [vehicleNo, setVehicleNo] = useState("");
  const [trackingId, setTrackingId] = useState("");
  const [vehicleType, setVehicleType] = useState("");
  const [contactNo, setContactNo] = useState("");
  const [wgtCapacity, setWgtCapacity] = useState("");
  const [loadWt, setLoadWt] = useState("");
  const [wtSlip, setWtSlip] = useState("");
  const [origin, setOrigin] = useState("");
  const [destination, setDestination] = useState("");
  const [targetTransit, setTargetTransit] = useState("0");
  const [departedOn, setDepartedOn] = useState("");
  const [arrivedOn, setArrivedOn] = useState("");
  const [runedTime, setRunedTime] = useState("");
  const [tcsNo, setTcsNo] = useState("");
  const [remarks, setRemarks] = useState("");

  // detail / file upload
  const [detailReachedAt, setDetailReachedAt] = useState("");
  const [detailTrackDate, setDetailTrackDate] = useState("");
  const [detailRemarks, setDetailRemarks] = useState("");
  const [detailFile, setDetailFile] = useState<File | null>(null);
  const [detailImageBase64, setDetailImageBase64] = useState<string | null>(
    null,
  );
  const [details, setDetails] = useState<any[]>([]);
  const [pendingDetail, setPendingDetail] = useState<any | null>(null);

  const [branches, setBranches] = useState<{ label: string; value: string }[]>([
    { label: "[Select]", value: "" },
  ]);

  const [errors, setErrors] = useState<Record<string, string | null>>({});
  const [headerLocked, setHeaderLocked] = useState(false);
  const [suggestionLocked, setSuggestionLocked] = useState(false);

  // helper to pick first available key from server shapes
  const pick = (a: any, ...keys: string[]) => {
    if (!a) return undefined;
    for (const k of keys) {
      if (a[k] !== undefined && a[k] !== null) return a[k];
    }
    return undefined;
  };

  const normalize = (v: any) => {
    if (v === undefined || v === null) return "";
    try {
      const s = String(v);
      return s.trim();
    } catch {
      return "";
    }
  };

  // field editability rules:
  // - when neither locked: all editable
  // - when suggestionLocked: only contactNo, wtSlip, targetTransit, departedOn, remarks editable
  // - when headerLocked: only arrivedOn editable
  const isFieldEditable = (field: string) => {
    if (!headerLocked && !suggestionLocked) return true;
    if (headerLocked) return field === "arrivedOn";
    if (suggestionLocked)
      return [
        "contactNo",
        "wtSlip",
        "targetTransit",
        "departedOn",
        "remarks",
      ].includes(field);
    return true;
  };

  useEffect(() => {
    // load branches
    commonAPI
      .getBranches()
      .then((r) => {
        const data = r.data || [];
        const mapBranch = (b: any) => {
          if (!b) return { label: "", value: "" };
          if (typeof b === "string") return { label: b, value: b };
          if (b.TEXT || b.VAL)
            return { label: b.TEXT || String(b), value: b.VAL || String(b) };
          if (b.name && b.code) return { label: b.name, value: b.code };
          if (b.Name && b.Code) return { label: b.Name, value: b.Code };
          // fallback: try common properties
          if (b.label && b.value)
            return { label: String(b.label), value: String(b.value) };
          return { label: JSON.stringify(b), value: JSON.stringify(b) };
        };
        const opts = [{ label: "[Select]", value: "" }, ...data.map(mapBranch)];
        setBranches(opts);
      })
      .catch(() => {});
  }, []);

  // when vehicleNo changed (selected), fetch entry/header suggestions
  useEffect(() => {
    let mounted = true;
    const id = setTimeout(async () => {
      try {
        if (!vehicleNo || vehicleNo.trim().length === 0) return;
        const r = await api.get(
          `/VehicleTracking/entry?vehicleNo=${encodeURIComponent(vehicleNo)}`,
        );
        if (!mounted) return;
        const data = r.data || {};
        if (data.header) {
          const h = data.header;
          // prefer explicit hdnTrackingID at top-level, then nested header HdnTrackingID, then header.TrackingId
          const hdnTop = data.hdnTrackingID;
          const hdnNested = pick(
            h,
            "HdnTrackingID",
            "HdnTrackingId",
            "HdnTrackingID",
          );
          const trackingIdVal =
            hdnTop && typeof hdnTop === "string" && hdnTop !== "N"
              ? String(hdnTop)
              : hdnNested || pick(h, "TrackingId", "trackingId");
          setTrackingId(trackingIdVal || "");
          setVehicleType(String(pick(h, "VehicleType", "vehicleType") ?? ""));
          setContactNo(normalize(pick(h, "ContactNo", "contactNo")));
          setWgtCapacity(
            pick(h, "WtCapacity", "WtCapacity", "wtCapacity")
              ? String(pick(h, "WtCapacity", "WtCapacity", "wtCapacity"))
              : "",
          );
          setLoadWt(
            pick(h, "LoadWt", "loadWt")
              ? String(pick(h, "LoadWt", "loadwt", "loadWt"))
              : "",
          );
          setWtSlip(normalize(pick(h, "WtSlip", "wtSlip")));
          setOrigin(normalize(pick(h, "Origin", "origin")));
          setDestination(normalize(pick(h, "Destination", "destination")));
          const tVal = pick(h, "TargetHours", "targetHours", "TargetTransit");
          setTargetTransit(
            tVal !== undefined && tVal !== null && String(tVal).trim() !== ""
              ? String(tVal)
              : "0",
          );
          setDepartedOn(String(pick(h, "DepartedOn", "departedOn") ?? ""));
          setRemarks(String(pick(h, "Remarks", "remarks") ?? ""));
          setTcsNo(String(pick(h, "TcsNo", "tcsNo", "TCS_NO") ?? ""));
          const rawRuned = pick(h, "RunedHours", "runedHours");
          const coerceRuned = (val: any) => {
            if (val === undefined || val === null) return "";
            if (typeof val === "object") {
              if ((val as any).Value !== undefined)
                return String((val as any).Value);
              // common property names to check
              const candidates = [
                "RunedHours",
                "runedHours",
                "RUNED_HOURS",
                "value",
                "Value",
                "v",
              ];
              for (const k of candidates) {
                if ((val as any)[k] !== undefined && (val as any)[k] !== null)
                  return String((val as any)[k]);
              }
              // look for any primitive property value
              for (const k of Object.keys(val)) {
                const v = (val as any)[k];
                if (v === undefined || v === null) continue;
                if (
                  typeof v === "string" ||
                  typeof v === "number" ||
                  typeof v === "boolean"
                ) {
                  const s = String(v);
                  if (s && s !== "[object Object]") return s;
                }
              }
              return "";
            }
            return String(val);
          };
          setRunedTime(coerceRuned(rawRuned));
          // normalize detail rows from server into expected UI shape
          const rawDetails = Array.isArray(data.details) ? data.details : [];
          const mapped = rawDetails.map((d: any) => ({
            ReachedAt: normalize(
              pick(d, "ReachedAt", "REACHED_AT", "reachedAt"),
            ),
            TrackDate: normalize(
              pick(d, "TrackDate", "TRACK_DATE", "trackDate"),
            ),
            Remarks: normalize(pick(d, "Remarks", "REMARKS", "remarks")),
            ImageName: normalize(
              pick(
                d,
                "ImageName",
                "image_name",
                "image_type",
                "FileName",
                "FilePath",
                "filePath",
              ),
            ),
            ImageBase64: undefined,
            isPending: false,
            RunedHours: pick(d, "RunedHours", "RUNED_HOURS") ?? undefined,
          }));
          setDetails(mapped);
          setHeaderLocked(true);
          setSuggestionLocked(false);
        } else if (data.suggestion) {
          const s: any = data.suggestion || {};
          // support both server shapes: camelCase (vehicleType) and PascalCase (VehicleType)
          const pick = (a: any, ...keys: string[]) => {
            for (const k of keys) {
              if (a[k] !== undefined && a[k] !== null) return a[k];
            }
            return undefined;
          };

          const vehicleTypeVal = pick(s, "vehicleType", "VehicleType");
          const loadWtVal = pick(s, "loadWt", "LoadWt", "Load_Wt");
          const originVal = pick(s, "origin", "Origin");
          const destinationVal = pick(s, "destination", "Destination");
          const createdOnVal = pick(s, "createdOn", "CreatedOn", "Created_On");
          const tcsNoVal = pick(s, "tcsNo", "TcsNo", "TCS_NO");
          const hoursVal = pick(s, "hours", "Hours", "TargetHours");
          const carryingCapVal = pick(
            s,
            "carryingCap",
            "CarryingCap",
            "Carrying_Cap",
          );

          if (vehicleTypeVal !== undefined)
            setVehicleType(String(vehicleTypeVal));
          if (loadWtVal !== undefined) setLoadWt(String(loadWtVal));
          if (originVal !== undefined) setOrigin(String(originVal));
          if (destinationVal !== undefined)
            setDestination(String(destinationVal));
          if (createdOnVal !== undefined) setDepartedOn(String(createdOnVal));
          if (tcsNoVal !== undefined) setTcsNo(String(tcsNoVal));
          if (hoursVal !== undefined) setTargetTransit(String(hoursVal));
          else setTargetTransit("0");
          if (carryingCapVal !== undefined)
            setWgtCapacity(String(carryingCapVal));

          // suggestion means no existing header: mark trackingId empty (API returns hdnTrackingID='N')
          const hdn = data.hdnTrackingID;
          setTrackingId(
            hdn && typeof hdn === "string" && hdn !== "N" ? String(hdn) : "",
          );
          setHeaderLocked(false);
          setSuggestionLocked(true);
        } else {
          // no header or suggestion -> make all fields editable
          setHeaderLocked(false);
          setSuggestionLocked(false);
          setTrackingId("");
          setDetails([]);
        }
      } catch {
        // ignore
      }
    }, 300);
    return () => {
      mounted = false;
      clearTimeout(id);
    };
  }, [vehicleNo]);

  const fetchVehicleSuggestions = async (prefix: string) => {
    try {
      // use VehicleTracking controller vehicles endpoint (matches legacy SQL)
      const r = await api.get(
        `/VehicleTracking/vehicles?prefix=${encodeURIComponent(prefix)}`,
      );
      const data = r.data || [];
      if (!Array.isArray(data)) return [];
      return Array.from(
        new Set(
          data.map((d: any) => String(d).trim()).filter((s: string) => !!s),
        ),
      );
    } catch {
      return [];
    }
  };

  const addDetailRow = () => {
    if (!detailReachedAt && !detailTrackDate) {
      enqueueSnackbar("Please provide Reached At or Track Date to add detail", {
        variant: "warning",
      });
      return;
    }
    const newDetail = {
      ReachedAt: detailReachedAt,
      TrackDate: detailTrackDate,
      Remarks: detailRemarks,
      ImageName: detailFile ? detailFile.name : undefined,
      ImageBase64: detailImageBase64,
      isPending: true,
    };
    setDetails((s) => [...s, newDetail]);
    setPendingDetail(newDetail);
    // clear inputs
    setDetailReachedAt("");
    setDetailTrackDate("");
    setDetailRemarks("");
    setDetailFile(null);
    setDetailImageBase64(null);
  };

  const downloadDetail = async (d: any) => {
    if (!trackingId) {
      enqueueSnackbar("TrackingId required", { variant: "warning" });
      return;
    }
    try {
      const q = `/VehicleTracking/download?trackingId=${encodeURIComponent(trackingId)}&reachedAt=${encodeURIComponent(d.ReachedAt || "")}&trackDate=${encodeURIComponent(d.TrackDate || "")}`;
      const resp = await api.get(q, { responseType: "blob" } as any);
      const url = URL.createObjectURL(resp.data);
      const a = document.createElement("a");
      a.href = url;
      a.download = d.ImageName || "attachment";
      document.body.appendChild(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(url);
    } catch (err) {
      enqueueSnackbar("Download failed", { variant: "error" });
    }
  };

  // parse date in format dd/MMM/yyyy HH:mm (e.g. 01/Dec/2025 14:30)
  const parseLegacyDateTime = (s?: string): Date | null => {
    if (!s) return null;
    const txt = s.trim();
    if (!txt) return null;
    // expected: dd/MMM/yyyy HH:mm
    const parts = txt.split(" ");
    if (parts.length < 2) return null;
    const datePart = parts[0];
    const timePart = parts[1];
    const dparts = datePart.split("/");
    if (dparts.length !== 3) return null;
    const day = parseInt(dparts[0], 10);
    const monStr = dparts[1].toLowerCase();
    const year = parseInt(dparts[2], 10);
    const months: Record<string, number> = {
      jan: 0,
      feb: 1,
      mar: 2,
      apr: 3,
      may: 4,
      jun: 5,
      jul: 6,
      aug: 7,
      sep: 8,
      oct: 9,
      nov: 10,
      dec: 11,
    };
    const m = months[monStr.substring(0, 3)] ?? months[monStr];
    if (m === undefined) return null;
    const tparts = timePart.split(":");
    const hh = parseInt(tparts[0] || "0", 10);
    const mm = parseInt(tparts[1] || "0", 10);
    const dt = new Date(
      year,
      m,
      isNaN(day) ? 1 : day,
      isNaN(hh) ? 0 : hh,
      isNaN(mm) ? 0 : mm,
    );
    if (isNaN(dt.getTime())) return null;
    return dt;
  };

  // compute runedTime (integer hours) whenever departedOn/arrivedOn change
  useEffect(() => {
    if (!departedOn || !arrivedOn) {
      setRunedTime("");
      return;
    }
    const d = parseLegacyDateTime(departedOn);
    const a = parseLegacyDateTime(arrivedOn);
    if (!d || !a) {
      setRunedTime("");
      return;
    }
    const diffMs = a.getTime() - d.getTime();
    if (isNaN(diffMs) || diffMs < 0) {
      setRunedTime("");
      return;
    }
    const hours = Math.floor(diffMs / (1000 * 60 * 60));
    setRunedTime(String(hours));
  }, [departedOn, arrivedOn]);

  const validate = () => {
    const e: Record<string, string | null> = {};
    if (!vehicleNo) e.vehicleNo = "Please select vehicle number";
    if (!vehicleType) e.vehicleType = "Please select vehicle type";
    if (!wgtCapacity) e.wgtCapacity = "Please enter weight capacity";
    if (!loadWt) e.loadWt = "Please enter load weight";
    if (!origin) e.origin = "Please select origin";
    if (!destination) e.destination = "Please select destination";
    if (!targetTransit) e.targetTransit = "Please enter target transit hours";
    if (!departedOn || !isDateTimeLike(departedOn))
      e.departedOn = "Please provide Departed DateTime in dd/MMM/yyyy HH:mm";
    if (arrivedOn && !isDateTimeLike(arrivedOn))
      e.arrivedOn = "Arrived DateTime should be dd/MMM/yyyy HH:mm";
    if (!tcsNo) e.tcsNo = "Please enter Tcs No";

    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const onSave = async () => {
    if (!validate()) return;

    // If user has filled any detail fields, require an attached image
    const hasDetailInput = Boolean(
      pendingDetail ||
      detailReachedAt ||
      detailTrackDate ||
      detailRemarks ||
      detailImageBase64 ||
      detailFile,
    );
    const detailImagePresent = Boolean(
      (pendingDetail &&
        (pendingDetail.ImageBase64 || pendingDetail.ImageName)) ||
      detailImageBase64 ||
      detailFile,
    );
    if (hasDetailInput && !detailImagePresent) {
      enqueueSnackbar(
        "Please attach an image/file for the tracking detail before saving (max 500 KB).",
        { variant: "warning" },
      );
      return;
    }

    const payload = {
      TrackingId: trackingId || "",
      VehicleNo: vehicleNo,
      VehicleType: vehicleType,
      ContactNo: contactNo,
      WtCapacity: wgtCapacity,
      LoadWt: loadWt,
      WtSlip: wtSlip,
      Origin: origin,
      Destination: destination,
      TargetTransit: targetTransit,
      DepartedOn: departedOn,
      ArrivedOn: arrivedOn,
      TcsNo: tcsNo,
      Remarks: remarks,
      CreatedBy: userid,
      Detail: pendingDetail
        ? {
            ReachedAt: pendingDetail.ReachedAt,
            TrackDate: pendingDetail.TrackDate,
            Remarks: pendingDetail.Remarks,
            ImageName: pendingDetail.ImageName,
            ImageBase64: pendingDetail.ImageBase64,
          }
        : detailReachedAt ||
            detailTrackDate ||
            detailRemarks ||
            detailImageBase64
          ? {
              ReachedAt: detailReachedAt,
              TrackDate: detailTrackDate,
              Remarks: detailRemarks,
              ImageName: detailFile ? detailFile.name : undefined,
              ImageBase64: detailImageBase64,
            }
          : null,
    };

    try {
      await api.post("/VehicleTracking/Save", payload);
      enqueueSnackbar("Data Successfully Saved!", { variant: "success" });
      // clear form
      clearForm();
    } catch (err: any) {
      const msg = err?.response?.data
        ? JSON.stringify(err.response.data)
        : err.message || "Error";
      enqueueSnackbar(msg, { variant: "error" });
    }
  };

  const clearForm = (keepVehicle = false) => {
    if (!keepVehicle) setVehicleNo("");
    setTrackingId("");
    setVehicleType("");
    setContactNo("");
    setWgtCapacity("");
    setLoadWt("");
    setWtSlip("");
    setOrigin("");
    setDestination("");
    setTargetTransit("0");
    setDepartedOn("");
    setArrivedOn("");
    setRunedTime("");
    setTcsNo("");
    setRemarks("");
    setErrors({});
    setDetailReachedAt("");
    setDetailTrackDate("");
    setDetailRemarks("");
    setDetailFile(null);
    setDetailImageBase64(null);
    setPendingDetail(null);
    setHeaderLocked(false);
    setSuggestionLocked(false);
  };

  const onDetailFileChange = (f?: File) => {
    if (!f) {
      setDetailFile(null);
      setDetailImageBase64(null);
      return;
    }
    setDetailFile(f);
    const reader = new FileReader();
    reader.onload = () => {
      const res = reader.result as string;
      const comma = res.indexOf(",");
      setDetailImageBase64(comma >= 0 ? res.substring(comma + 1) : res);
    };
    reader.readAsDataURL(f);
  };

  // (no Formik sync required; using common FileUploader directly)

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Vehicle Tracking Entry" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <label className="text-sm font-medium text-gray-700">
              Vehicle No.<span className="ml-1 text-red-500">*</span>
            </label>
            <AutoCompleteInput
              value={vehicleNo}
              onChange={(v) => {
                const raw = (v || "").toString();
                const val = raw.includes(">") ? raw.split(">")[0] || "" : raw;
                const sanitized = sanitizeVehicleNo(val.trim());
                // if user picks the same vehicle again, do not clear existing details
                if (
                  sanitized &&
                  vehicleNo &&
                  sanitized.toUpperCase() === vehicleNo.trim().toUpperCase()
                ) {
                  setVehicleNo(sanitized);
                  return;
                }
                // otherwise reset page but preserve vehicle field placeholder
                clearForm(true);
                setVehicleNo(sanitized);
              }}
              disabled={false}
              fetchSuggestions={fetchVehicleSuggestions}
              placeholder=""
              error={errors.vehicleNo ?? undefined}
              minChars={1}
            />
          </div>
          <div className="col-span-2">
            <SelectInput
              label="Vehicle Type"
              value={vehicleType}
              options={[
                { label: "Please Select", value: "" },
                { label: "Market", value: "MARKET" },
                { label: "Vendor", value: "VENDOR" },
                { label: "Own", value: "OWN" },
              ]}
              onChange={setVehicleType}
              error={errors.vehicleType ?? undefined}
              disabled={!isFieldEditable("vehicleType")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Contact No"
              value={contactNo}
              onChange={(v) => setContactNo(maxLength(sanitizeNumeric(v), 10))}
              error={errors.contactNo}
              placeholder=""
              disabled={!isFieldEditable("contactNo")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Weight Capacity"
              value={wgtCapacity}
              onChange={(v) => setWgtCapacity(sanitizeNumeric(v))}
              error={errors.wgtCapacity}
              placeholder=""
              disabled={!isFieldEditable("wgtCapacity")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Load Weight"
              value={loadWt}
              onChange={(v) => setLoadWt(sanitizeNumeric(v))}
              error={errors.loadWt}
              placeholder=""
              disabled={!isFieldEditable("loadWt")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Weight Slip"
              value={wtSlip}
              onChange={(v) => setWtSlip(v.toUpperCase())}
              error={errors.wtSlip}
              placeholder=""
              disabled={!isFieldEditable("wtSlip")}
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Origin"
              value={origin}
              options={branches}
              onChange={setOrigin}
              error={errors.origin}
              disabled={!isFieldEditable("origin")}
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Destination"
              value={destination}
              options={branches}
              onChange={setDestination}
              error={errors.destination}
              disabled={!isFieldEditable("destination")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Target Transit (hrs)"
              value={targetTransit}
              onChange={(v) => setTargetTransit(sanitizeNumeric(v))}
              error={errors.targetTransit}
              placeholder=""
              disabled={!isFieldEditable("targetTransit")}
            />
          </div>

          <div className=" col-span-2 min-w-0">
            <DateInput
              label="Departed On"
              value={departedOn}
              onChange={(v) => setDepartedOn(maxLength(v, 17))}
              error={errors.departedOn}
              showTime={true}
              className="min-w-0"
              disabled={!isFieldEditable("departedOn")}
            />
          </div>

          <div className="col-span-2 min-w-0">
            <DateInput
              label="Arrived On"
              value={arrivedOn}
              onChange={(v) => setArrivedOn(maxLength(v, 17))}
              error={errors.arrivedOn}
              showTime={true}
              className="min-w-0"
              disabled={!isFieldEditable("arrivedOn")}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Runed Time"
              value={runedTime}
              onChange={() => {}}
              error={errors.runedTime}
              placeholder=""
              disabled={true}
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Tcs No"
              value={tcsNo}
              onChange={(v) => setTcsNo(v.toUpperCase())}
              error={errors.tcsNo}
              placeholder=""
              disabled={!isFieldEditable("tcsNo")}
            />
          </div>

          <div className="col-span-3">
            <TextInput
              label="Remarks"
              value={remarks}
              onChange={(v) => setRemarks(v)}
              error={errors.remarks}
              placeholder="Remarks"
              disabled={!isFieldEditable("remarks")}
            />
          </div>
        </div>

        <div className="mt-4 flex gap-3 justify-center">
          <ActionButton
            label="Save"
            color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
            onClick={onSave}
          />
          <ActionButton
            label="Clear"
            color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
            onClick={clearForm}
          />
        </div>

        <div className="max-w-5xl w-full mx-auto p-4 mt-6">
          <div className="overflow-x-auto">
            {/* GenericTable for details (first row is the input row) */}
            {(() => {
              const tableData = [
                ...(details || []),
                {
                  __isInput: true,
                  ReachedAt: detailReachedAt,
                  TrackDate: detailTrackDate,
                  Remarks: detailRemarks,
                  ImageName: detailFile ? detailFile.name : undefined,
                  ImageBase64: detailImageBase64,
                },
              ];

              const columns: TableColumn<any>[] = [
                {
                  key: "ReachedAt" as any,
                  header: "Reached At",
                  render: (_v, r) =>
                    r.__isInput ? (
                      <TextInput
                        label=""
                        value={detailReachedAt}
                        onChange={(v) => setDetailReachedAt(v)}
                        placeholder=""
                      />
                    ) : (
                      r.ReachedAt || ""
                    ),
                },
                {
                  key: "TrackDate" as any,
                  header: "Track Date",
                  render: (_v, r) =>
                    r.__isInput ? (
                      <DateInput
                        label=""
                        value={detailTrackDate}
                        onChange={(v) => setDetailTrackDate(maxLength(v, 17))}
                        showTime={true}
                        className="min-w-0"
                      />
                    ) : (
                      r.TrackDate || ""
                    ),
                },
                {
                  key: "Remarks" as any,
                  header: "Remarks",
                  render: (_v, r) =>
                    r.__isInput ? (
                      <TextInput
                        label=""
                        value={detailRemarks}
                        onChange={(v) => setDetailRemarks(v)}
                        placeholder=""
                      />
                    ) : (
                      r.Remarks || ""
                    ),
                },
                {
                  key: "ImageName" as any,
                  header: "Attachment",
                  render: (_v, r) =>
                    r.__isInput ? (
                      <div>
                        <FileUploader
                          key={vehicleNo || "uploader"}
                          maxSizeKB={500}
                          accept="image/*,.pdf"
                          multiple={false}
                          onChange={(f) => {
                            if (!f) onDetailFileChange(undefined);
                            else if (Array.isArray(f)) onDetailFileChange(f[0]);
                            else onDetailFileChange(f);
                          }}
                        />
                      </div>
                    ) : (
                      // For older/saved entries: do not show path/name; show a readonly chooser instead
                      <div>
                        <FileUploader
                          disabled={true}
                          accept="image/*,.pdf"
                          multiple={false}
                        />
                      </div>
                    ),
                  align: "left",
                },
                {
                  key: "Action" as any,
                  header: "Action",
                  render: (_v, r) =>
                    r.__isInput ? (
                      <button
                        type="button"
                        disabled
                        className="px-2 py-1 bg-gray-300 text-white rounded text-xs cursor-not-allowed"
                      >
                        Download
                      </button>
                    ) : // for saved rows allow downloading the attached file
                    r.ImageName ? (
                      <button
                        type="button"
                        onClick={() => downloadDetail(r)}
                        className="px-2 py-1 bg-blue-600 text-white rounded text-xs"
                      >
                        Download
                      </button>
                    ) : r.isPending ? (
                      <span className="text-xs text-orange-600">Pending</span>
                    ) : (
                      <span className="text-xs text-gray-500">-</span>
                    ),
                  align: "center",
                },
              ];

              return (
                <GenericTable<any>
                  columns={columns}
                  data={tableData}
                  enablePagination={false}
                  showSerialNumber={false}
                />
              );
            })()}
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}
