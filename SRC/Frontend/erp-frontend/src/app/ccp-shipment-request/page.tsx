"use client";

import { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import { ccpShipmentAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useSelector } from "react-redux";
import { enqueueSnackbar } from "notistack";

export default function CcpShipmentRequestPage() {
  const [dwbText, setDwbText] = useState("");
  const [requestDate, setRequestDate] = useState("");
  const [shipmentId, setShipmentId] = useState("");
  const [isUpdate, setIsUpdate] = useState(false);
  const [loading, setLoading] = useState(false);
  const [dwbError, setDwbError] = useState<string | null>(null);
  const [requestDateError, setRequestDateError] = useState<string | null>(null);
  const [shipmentIdError, setShipmentIdError] = useState<string | null>(null);

  const UserId = useSelector((state: any) => state.auth.user.id);
  const handleSubmit = async () => {
    // clear previous
    setDwbError(null);
    setRequestDateError(null);
    setShipmentIdError(null);

    let ok = true;
    if (!dwbText) {
      setDwbError("Enter Docket numbers");
      ok = false;
    }
    if (!requestDate) {
      setRequestDateError("Enter request date");
      ok = false;
    }
    if (isUpdate && !shipmentId) {
      setShipmentIdError("Enter shipment id for update");
      ok = false;
    }
    if (!ok) return;
    try {
      setLoading(true);
      const res = await ccpShipmentAPI.submit({
        UserId,
        DwbNumbers: dwbText,
        RequestDate: requestDate,
        ShipmentId: shipmentId,
        IsUpdate: isUpdate,
      });
      if (res && res.data) {
        enqueueSnackbar(
          `Inserted: ${res.data.inserted || 0}, Updated: ${res.data.updated || 0}`,
          { variant: "success" },
        );
        setDwbText("");
        setRequestDate("");
        setShipmentId("");
        setIsUpdate(false);
      }
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data?.error || err?.message || "An error occurred",
        { variant: "error" },
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CCP Shipment Request / Update" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-8">
            <label className="text-sm text-gray-700 font-medium">
              Docket Numbers (comma separated)
              <span className="ml-1 text-red-500">*</span>
            </label>
            <textarea
              value={dwbText}
              onChange={(e) => setDwbText(e.target.value)}
              rows={6}
              className={`w-full h-24 border border-gray-300 selec rounded p-2 ${loading ? "bg-gray-100" : "bg-white"}`}
              disabled={loading}
            ></textarea>
            <span
              className={`text-xs min-h-[1rem] ${dwbError ? "text-red-500" : "text-transparent"}`}
            >
              {dwbError || "placeholder"}
            </span>
          </div>

          <div className="col-span-2">
            <DateInput
              label="Request Date"
              value={requestDate}
              onChange={setRequestDate}
              disabled={loading}
              error={requestDateError || undefined}
              required
            />
          </div>

          <div className="col-span-2">
            <label className="text-sm text-gray-700 font-medium">Mode</label>
            <div className="flex items-center gap-3">
              <label className="flex items-center gap-2">
                <input
                  type="checkbox"
                  checked={!isUpdate}
                  onChange={() => setIsUpdate(false)}
                  disabled={loading}
                />{" "}
                Request
              </label>
              <label className="flex items-center gap-2">
                <input
                  type="checkbox"
                  checked={isUpdate}
                  onChange={() => setIsUpdate(true)}
                  disabled={loading}
                />{" "}
                Update
              </label>
            </div>

            {isUpdate && (
              <TextInput
                label="Shipment ID"
                value={shipmentId}
                onChange={setShipmentId}
                disabled={loading}
                error={shipmentIdError}
              />
            )}
          </div>

          <div className="col-span-12 mt-4 flex items-center gap-3">
            <ActionButton
              label="Submit"
              onClick={handleSubmit}
              loading={loading}
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
            />
            <ActionButton
              label="Clear"
              onClick={() => {
                setDwbText("");
                setRequestDate("");
                setShipmentId("");
                setIsUpdate(false);
              }}
              disabled={loading}
              color={`${BUTTON_COLOR.CLEAR} ${BUTTON_HOVER_COLOR.CLEAR}`}
            />
          </div>

          {loading && (
            <div className="col-span-12">
              <Loader />
            </div>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
