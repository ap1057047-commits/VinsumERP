"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { ccpBillUploadAPI } from "@/lib/api";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { TextInput } from "@/components/common/TextInput";
import { ActionButton } from "@/components/common/ActionButton";
import { RadioInput } from "@/components/common/RadioInput";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { TableColumn } from "@/interfaces/table";
import { enqueueSnackbar } from "notistack";

export default function CcpBillUploadPage() {
  const [branches] = useState(["SELECT", "GGCO", "GGN2"]);
  const [customers, setCustomers] = useState<any[]>([]);
  const [branch, setBranch] = useState("");
  const [customer, setCustomer] = useState("");
  const [uploadDate, setUploadDate] = useState("");
  const [remarks, setRemarks] = useState("");
  const [status, setStatus] = useState("P");
  const [invoices, setInvoices] = useState<any[]>([]);
  const [selected, setSelected] = useState<Record<string, boolean>>({});
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const res = await ccpBillUploadAPI.getCustomers();
        setCustomers(res.data || []);
      } catch (err) {
        console.error(err);
      }
    })();
  }, []);

  const fetchPending = async (brn: string, cust: string) => {
    if (!brn || brn === "SELECT" || !cust) return;
    try {
      setShowTable(true);
      setLoading(true);
      const res = await ccpBillUploadAPI.getPendingInvoices(brn, cust);
      setInvoices(res.data || []);
      setSelected({});
    } catch (err) {
      console.error(err);
      setInvoices([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchPending(branch, customer);
  }, [branch, customer]);

  const toggleSelect = (invNo: string) => {
    setSelected((s) => ({ ...s, [invNo]: !s[invNo] }));
  };

  const totalSelected = Object.values(selected).filter(Boolean).length;

  const canSubmit =
    branch &&
    branch !== "SELECT" &&
    customer &&
    uploadDate &&
    remarks &&
    totalSelected > 0;

  const handleSubmit = async () => {
    if (!canSubmit) return;
    const invs = Object.keys(selected).filter((k) => selected[k]);
    try {
      setLoading(true);
      const payload = {
        Branch: branch,
        UploadDate: uploadDate,
        UserId: "", // replace with real user from auth if available
        Status: status,
        Remarks: remarks,
        Invoices: invs,
      };
      const res = await ccpBillUploadAPI.upload(payload);
      if (res.data?.success) {
        enqueueSnackbar(`Uploaded ${res.data.uploaded} invoices successfully`, {
          variant: "success",
        });
        // refresh
        fetchPending(branch, customer);
        setRemarks("");
        setUploadDate("");
        setStatus("P");
      } else {
        enqueueSnackbar("Upload failed", { variant: "error" });
      }
    } catch (err: any) {
      console.error(err);
      const errorMessage =
        err?.response?.data?.message || err?.message || "Upload failed";
      enqueueSnackbar(errorMessage, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const columns: TableColumn<any>[] = [
    {
      key: "select",
      header: "Select",
      render: (_v: any, r: any) => (
        <input
          type="checkbox"
          checked={!!selected[r.invNo]}
          onChange={() => toggleSelect(r.invNo)}
        />
      ),
      width: "80px",
    },
    {
      key: "invNo",
      header: "Invoice Number",
      render: (v: any, r: any) => r.invNo,
    },
    {
      key: "invDate",
      header: "Invoice Date",
      render: (v: any, r: any) => r.invDate,
    },
    {
      key: "billAmount",
      header: "Amount",
      render: (v: any, r: any) => r.billAmount,
      align: "right",
    },
  ];

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CCP Bill Upload (Tata Portal)" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <SelectInput
              label="Branch"
              value={branch}
              options={branches.map((b) => ({ label: b, value: b }))}
              onChange={setBranch}
              required
            />
          </div>

          <div className="col-span-3">
            <SelectInput
              label="Customer"
              value={customer}
              options={[
                { label: "SELECT", value: "" },
                ...customers.map((c: any) => ({
                  label: c.text,
                  value: c.text,
                })),
              ]}
              onChange={setCustomer}
              required
            />
          </div>

          <div className="col-span-2">
            <DateInput
              label="Portal Upload Date"
              value={uploadDate}
              onChange={setUploadDate}
              required
            />
          </div>

          <div className="col-span-2">
            <TextInput
              label="Total Invoice"
              value={String(totalSelected)}
              onChange={() => {}}
              disabled
              className="bg-gray-100"
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Remarks"
              value={remarks}
              onChange={setRemarks}
              required
            />
          </div>
        </div>

        <div className="mb-4 flex gap-4 items-center">
          <RadioInput
            label="Bill Pending"
            value="P"
            checked={status === "P"}
            onChange={setStatus}
            disabled={loading}
            name="status"
          />
          <RadioInput
            label="Bill Approve"
            value="A"
            checked={status === "A"}
            onChange={setStatus}
            disabled={loading}
            name="status"
          />
          <RadioInput
            label="Bill Reject"
            value="R"
            checked={status === "R"}
            onChange={setStatus}
            disabled={loading}
            name="status"
          />
          <div className="gap-2 flex items-center">
            <ActionButton
              label="Submit"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              disabled={!canSubmit || loading}
              onClick={handleSubmit}
            />
            <ActionButton
              label="Clear"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => {
                setSelected({});
                setRemarks("");
                setUploadDate("");
                setStatus("P");
              }}
            />
          </div>
        </div>

        {showTable && (
          <div className="card w-full mt-6">
            <div className="card-header font-bold">Bill Details</div>
            <div
              className="card-body"
              style={{ height: 350, overflowY: "auto" }}
            >
              <GenericTable<TableColumn<any>>
                columns={columns}
                data={invoices}
                enablePagination={true}
                showSerialNumber
                loading={loading}
                loadingComponent={<Loader />}
                noDataMessage="No invoices"
                noDataDescription="No pending invoices found"
              />
            </div>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
