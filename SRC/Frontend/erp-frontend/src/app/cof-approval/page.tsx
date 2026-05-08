"use client";

import { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { ActionButton } from "@/components/common/ActionButton";
import Loader from "@/components/common/Loader";
import { cofApprovalAPI } from "@/lib/api";
import { useSelector } from "react-redux";
import { CARD_STYLE } from "@/constants/style.constant";
import { enqueueSnackbar } from "notistack";

export default function CofApprovalPage() {
  const [cofNo, setCofNo] = useState("");
  const [loading, setLoading] = useState(false);
  const [header, setHeader] = useState<any | null>(null);
  const [lines, setLines] = useState<any[]>([]);

  const reduxUserCode = useSelector((state: any) => state.auth.user?.id);
  const [userCodeOverride, setUserCodeOverride] = useState("");
  const [cofError, setCofError] = useState<string | null>(null);
  const userCode = useSelector((state: any) => state.auth.user?.id);
  const handleSearch = async () => {
    setCofError(null);
    const userCode = userCodeOverride || reduxUserCode || "";
    if (!cofNo) {
      setCofError("COF No required");
      return;
    }
    try {
      setLoading(true);
      const res = await cofApprovalAPI.getEntry(cofNo.trim(), userCode);
      if (res && res.data) {
        setHeader(res.data.header || null);
        setLines(res.data.lines || []);
        if (!res.data.header)
          enqueueSnackbar(
            "No record available or you do not have rights to approve this COF",
            { variant: "info" },
          );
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

  const handleApprove = async () => {
    setCofError(null);
    const userCode = userCodeOverride || reduxUserCode || "";
    if (!cofNo) {
      setCofError("COF No required");
      return;
    }
    try {
      setLoading(true);
      const res = await cofApprovalAPI.approve({
        CofNo: cofNo,
        UserCode: userCode,
      });
      if (res && res.data) {
        enqueueSnackbar("Approved successfully", { variant: "success" });
        await handleSearch();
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

  const handleReject = async () => {
    setCofError(null);
    const userCode = userCodeOverride || reduxUserCode || "";
    if (!cofNo) {
      setCofError("COF No required");
      return;
    }
    try {
      setLoading(true);
      const res = await cofApprovalAPI.reject({
        CofNo: cofNo,
        UserCode: userCode,
      });
      if (res && res.data) {
        enqueueSnackbar("Rejected successfully", { variant: "success" });
        await handleSearch();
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
      <div className="p-4">
        <PageHeader title="COF Approval" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-4">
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
          <div className="col-span-2">
            <ActionButton
              label="Search"
              onClick={handleSearch}
              loading={loading}
              color="bg-blue-600 hover:bg-blue-700"
            />
          </div>
        </div>

        <div className="mt-4">
          {loading ? (
            <Loader />
          ) : (
            <div>
              {header && (
                <div className="grid grid-cols-12 gap-3">
                  <div className="col-span-3">
                    <TextInput
                      label="Booking Branch"
                      value={String(
                        header?.Booking_Branch || header?.BookingBranch || "",
                      )}
                      onChange={() => {}}
                      disabled
                    />
                  </div>
                  <div className="col-span-3">
                    <TextInput
                      label="Customer Name"
                      value={String(
                        header?.Customer_Name || header?.CustomerName || "",
                      )}
                      onChange={() => {}}
                      disabled
                    />
                  </div>
                  <div className="col-span-3">
                    <TextInput
                      label="Dispatched From"
                      value={String(
                        header?.Dispatched_from || header?.DispatchedFrom || "",
                      )}
                      onChange={() => {}}
                      disabled
                    />
                  </div>
                  <div className="col-span-3">
                    <TextInput
                      label="Dispatched To"
                      value={String(
                        header?.Dispatched_to || header?.DispatchedTo || "",
                      )}
                      onChange={() => {}}
                      disabled
                    />
                  </div>

                  <div className="col-span-12 mt-4">
                    <div className="font-medium mb-2">Lines</div>
                    <div className="overflow-auto">
                      <table className="w-full table-auto border-collapse">
                        <thead>
                          <tr className="text-left border-b">
                            <th className="px-2 py-1">Docket No</th>
                            <th className="px-2 py-1">Invoice No</th>
                            <th className="px-2 py-1">Docket Date</th>
                            <th className="px-2 py-1">Invoice Date</th>
                            <th className="px-2 py-1">Booking Wt</th>
                            <th className="px-2 py-1">Delivery Wt</th>
                            <th className="px-2 py-1">Consignor</th>
                            <th className="px-2 py-1">Consignee</th>
                          </tr>
                        </thead>
                        <tbody>
                          {lines.map((ln, idx) => (
                            <tr key={idx} className="border-b">
                              <td className="px-2 py-1">
                                {ln.Docket_No ?? ln.DWBNO ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Invoice_No ?? ln.InvoiceNo ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Docket_Date ?? ln.DWB_DATE ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Invoice_Date ?? ln.Date ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Booking_Weight ?? ln.ACTUALWEIGHT ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Delivery_Weight ??
                                  ln.CHARGABLE_WEIGHT ??
                                  ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Consignor ?? ln.SHIPPER_CODE ?? ""}
                              </td>
                              <td className="px-2 py-1">
                                {ln.Consignee ?? ln.CONSIGNEE_CODE ?? ""}
                              </td>
                            </tr>
                          ))}
                          {lines.length === 0 && (
                            <tr>
                              <td
                                colSpan={8}
                                className="text-sm text-gray-500 p-2"
                              >
                                No lines.
                              </td>
                            </tr>
                          )}
                        </tbody>
                      </table>
                    </div>
                  </div>

                  <div className="col-span-12 mt-4 flex items-center gap-3">
                    <ActionButton
                      label="Approve"
                      onClick={handleApprove}
                      loading={loading}
                      color="bg-green-600 hover:bg-green-700"
                    />
                    <ActionButton
                      label="Reject"
                      onClick={handleReject}
                      loading={loading}
                      color="bg-red-600 hover:bg-red-700"
                    />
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
