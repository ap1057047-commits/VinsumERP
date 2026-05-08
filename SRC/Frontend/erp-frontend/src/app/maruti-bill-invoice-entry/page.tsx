"use client";
import React, { useEffect, useState } from "react";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { SelectInput } from "@/components/common/SelectInput";
import { TextInput } from "@/components/common/TextInput";
import { ActionButton } from "@/components/common/ActionButton";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { marutiBillAPI } from "@/lib/api";
import { NoData } from "@/components/common/NoData";

export default function MarutiBillInvoiceEntryPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [bills, setBills] = useState<{ label: string; value: string }[]>([]);
  const [billNo, setBillNo] = useState("");
  const [invNo, setInvNo] = useState("");
  const [errors, setErrors] = useState<any>({});
  const [loading, setLoading] = useState(false);
  const modifiedBy = useSelector((state: any) => state.auth.user.id);
  useEffect(() => {
    marutiBillAPI
      .getBills()
      .then((r) => setBills(r.data ?? []))
      .catch(() => setBills([]));
  }, []);

  const onSubmit = async () => {
    const e: any = {};
    if (!billNo) e.billNo = "Please select Bill No";
    if (!invNo) e.invNo = "Please enter Maruti Bill No";
    setErrors(e);
    if (Object.keys(e).length) return;

    setLoading(true);
    try {
      const resp = await marutiBillAPI.submit({ billNo, invNo, modifiedBy });
      enqueueSnackbar(resp.data?.message ?? "Data Submitted successfully!", {
        variant: "success",
      });
      // keep form state; optionally clear
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data ?? err?.message ?? "Error submitting data",
        { variant: "error" },
      );
    } finally {
      setLoading(false);
    }
  };

  const onReload = () => {
    setBillNo("");
    setInvNo("");
    setErrors({});
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Maruti Bill Invoice Entry" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <SelectInput
              label="Vinsum Bill No"
              value={billNo}
              options={[{ label: "Select", value: "" }, ...bills]}
              onChange={setBillNo}
              error={errors.billNo}
            />
          </div>

          <div className="col-span-3">
            <TextInput
              label="Maruti Bill No"
              value={invNo}
              onChange={setInvNo}
              error={errors.invNo}
            />
          </div>

          <div className="col-span-3 flex items-center gap-2">
            <ActionButton
              label="Submit"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={onSubmit}
              loading={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={onReload}
            />
          </div>
        </div>

        {!bills.length && (
          <NoData
            message="No bills found"
            description="No maruti bills available."
          />
        )}
      </div>
    </DashboardLayout>
  );
}
