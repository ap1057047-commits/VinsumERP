"use client";
import React, { useState } from "react";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import { ConfirmationModal } from "@/components/common/ConfirmationModal";
import { clnForTcsAPI } from "@/lib/api";
import { TextAreaInput } from "@/components/common/TextAreaInput";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function ClnForTcsDrsPage() {
  const username = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();

  const [challanNumbers, setChallanNumbers] = useState("");
  const [type, setType] = useState("");
  const [errorChallan, setErrorChallan] = useState<string | null>(null);
  const [errorType, setErrorType] = useState<string | null>(null);
  const [confirmModal, setConfirmModal] = useState({
    isOpen: false,
    message: "",
  });
  const [loading, setLoading] = useState(false);

  const handleSubmit = () => {
    setErrorChallan(null);
    setErrorType(null);

    if (!challanNumbers.trim()) {
      setErrorChallan("Challan Number is required");
      return;
    }

    if (!type) {
      setErrorType("Type is required");
      return;
    }

    setConfirmModal({
      isOpen: true,
      message: "Are you sure you want to submit these challans?",
    });
  };

  const handleConfirmSubmit = async () => {
    try {
      setLoading(true);
      const response = await clnForTcsAPI.submit({
        challanNumbers,
        type,
        createdBy: username || "SYSTEM",
      });

      enqueueSnackbar(response.data.message || "Save Successfully !!!", {
        variant: "success",
      });
      setChallanNumbers("");
      setType("");
    } catch (error: any) {
      const errorMsg = error.response?.data?.error || "Failed to save";
      enqueueSnackbar(errorMsg, { variant: "error" });
    } finally {
      setConfirmModal({ isOpen: false, message: "" });
      setLoading(false);
    }
  };

  const handleReload = () => {
    setChallanNumbers("");
    setType("");
    setErrorChallan(null);
    setErrorType(null);
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CLN for TCS & DRS" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-6">
            <TextAreaInput
              label="Challan Number"
              value={challanNumbers}
              onChange={(v) => {
                setChallanNumbers(v);
                setErrorChallan(null);
              }}
              placeholder="Enter challan numbers (comma-separated)"
              error={errorChallan}
              rows={4}
              required
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Type"
              value={type}
              onChange={(v) => {
                setType(v);
                setErrorType(null);
              }}
              options={[
                { value: "", label: "Select" },
                { value: "TCS", label: "Challan Add For TCS" },
                { value: "DRS", label: "Challan Add For DRS" },
              ]}
              error={errorType}
              required
            />
          </div>

          <div className="col-span-4 flex gap-2 pt-2">
            <ActionButton
              label="Submit"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={handleSubmit}
              disabled={loading}
            ></ActionButton>
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={handleReload}
              disabled={loading}
            ></ActionButton>
          </div>
        </div>

        <ConfirmationModal
          isOpen={confirmModal.isOpen}
          title="Confirm Submission"
          message={confirmModal.message}
          confirmLabel="Submit"
          cancelLabel="Cancel"
          confirmColor="bg-blue-600 hover:bg-blue-700"
          onConfirm={handleConfirmSubmit}
          onCancel={() => setConfirmModal({ isOpen: false, message: "" })}
        />
      </div>
    </DashboardLayout>
  );
}
