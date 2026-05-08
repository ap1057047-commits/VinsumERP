"use client";
import React, { useState, useEffect } from "react";
import { useSelector } from "react-redux";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { TextInput } from "@/components/common/TextInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { packagingWareHouseOutAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { Dashboard } from "@mui/icons-material";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { enqueueSnackbar } from "notistack";

interface KitDetail {
  KIT_TYPE: string;
  RPE_TYPE: string;
  QTY: number;
  LBH: string;
}

interface GridPart {
  partName: string;
  flowId: string;
  quantity: number;
}

export default function PackagingWareHouseOutPage() {
  const username = useSelector((state: any) => state.auth.user.id);

  const [fromCustomers, setFromCustomers] = useState<
    Array<{ VAL: string; TEXT: string }>
  >([]);
  const [toCustomers, setToCustomers] = useState<
    Array<{ VAL: string; TEXT: string }>
  >([]);
  const [parts, setParts] = useState<Array<{ VAL: string; TEXT: string }>>([]);

  const [selectedFromCustomer, setSelectedFromCustomer] = useState("select");
  const [selectedToCustomer, setSelectedToCustomer] = useState("select");
  const [selectedPart, setSelectedPart] = useState("select");
  const [challanNo, setChallanNo] = useState("");
  const [outDate, setOutDate] = useState("");
  const [quantity, setQuantity] = useState("");

  const [errorFromCustomer, setErrorFromCustomer] = useState<string | null>(
    null,
  );
  const [errorToCustomer, setErrorToCustomer] = useState<string | null>(null);
  const [errorPart, setErrorPart] = useState<string | null>(null);
  const [errorChallanNo, setErrorChallanNo] = useState<string | null>(null);
  const [errorOutDate, setErrorOutDate] = useState<string | null>(null);
  const [errorQuantity, setErrorQuantity] = useState<string | null>(null);

  const [kitDetails, setKitDetails] = useState<KitDetail[]>([]);
  const [gridParts, setGridParts] = useState<GridPart[]>([]);
  const [stockAvailable, setStockAvailable] = useState<number | null>(null);
  const [loading, setLoading] = useState(false);

  // min Out Date should be tomorrow (only future dates allowed)
  const getTomorrowISO = () => {
    const d = new Date();
    d.setDate(d.getDate() + 1);
    const yyyy = d.getFullYear();
    const mm = String(d.getMonth() + 1).padStart(2, "0");
    const dd = String(d.getDate()).padStart(2, "0");
    return `${yyyy}-${mm}-${dd}`;
  };
  const minOutDate = getTomorrowISO();

  useEffect(() => {
    fetchFromCustomers();
  }, []);

  const fetchFromCustomers = async () => {
    try {
      const response = await packagingWareHouseOutAPI.getFromCustomers();
      // API returns lowercase `val`/`text`. Normalize to expected `VAL`/`TEXT` shape.
      const normalized = (response.data || []).map((c: any) => ({
        VAL: c.VAL ?? c.val ?? c.value ?? c.val?.toString?.() ?? "",
        TEXT: c.TEXT ?? c.text ?? c.label ?? c.text?.toString?.() ?? "",
      }));
      setFromCustomers(normalized);
    } catch (error: any) {
      enqueueSnackbar(
        error.response?.data?.error || "Failed to load from customers",
        { variant: "error" },
      );
    }
  };

  const handleFromCustomerChange = async (value: string) => {
    setSelectedFromCustomer(value);
    setErrorFromCustomer(null);
    setSelectedToCustomer("");
    setSelectedPart("");
    setToCustomers([]);
    setParts([]);
    setKitDetails([]);
    setStockAvailable(null);

    if (value) {
      try {
        const response = await packagingWareHouseOutAPI.getToCustomers(value);
        const normalized = (response.data || []).map((c: any) => ({
          VAL: c.VAL ?? c.val ?? c.value ?? c.val?.toString?.() ?? "",
          TEXT: c.TEXT ?? c.text ?? c.label ?? c.text?.toString?.() ?? "",
        }));
        setToCustomers(normalized);
      } catch (error: any) {
        enqueueSnackbar(
          error.response?.data?.error || "Failed to load to customers",
          { variant: "error" },
        );
      }
    }
  };

  const handleToCustomerChange = async (value: string) => {
    setSelectedToCustomer(value);
    setErrorToCustomer(null);
    setSelectedPart("");
    setParts([]);
    setKitDetails([]);
    setStockAvailable(null);

    if (value && selectedFromCustomer) {
      try {
        const response = await packagingWareHouseOutAPI.getParts(
          selectedFromCustomer,
          value,
        );
        const normalized = (response.data || []).map((c: any) => ({
          VAL: c.VAL ?? c.val ?? c.value ?? c.val?.toString?.() ?? "",
          TEXT: c.TEXT ?? c.text ?? c.label ?? c.text?.toString?.() ?? "",
        }));
        setParts(normalized);
      } catch (error: any) {
        enqueueSnackbar(error.response?.data?.error || "Failed to load parts", {
          variant: "error",
        });
      }
    }
  };

  const handlePartChange = async (value: string) => {
    setSelectedPart(value);
    setErrorPart(null);
    setKitDetails([]);
    setStockAvailable(null);

    if (value && selectedFromCustomer) {
      if (selectedFromCustomer === "select" || value === "select") return;
      try {
        // Fetch kit details and normalize keys to match table columns
        const kitResponse = await packagingWareHouseOutAPI.getKitDetails(value);
        const normalizedKits = (kitResponse.data || []).map((k: any) => ({
          KIT_TYPE: k.KIT_TYPE ?? k.kitType ?? k.kit_type ?? "",
          RPE_TYPE: k.RPE_TYPE ?? k.rpeType ?? k.rpe_type ?? "",
          QTY: k.QTY ?? k.qty ?? Number(k.qty) ?? 0,
          LBH: k.LBH ?? k.lbh ?? k.LBH ?? "",
        }));
        setKitDetails(normalizedKits);

        // Check stock
        const stockResponse = await packagingWareHouseOutAPI.checkStock(
          selectedFromCustomer,
          value,
        );
        if (stockResponse.data) {
          setStockAvailable(Number(stockResponse.data.availableQty) || 0);
        } else {
          setStockAvailable(0);
        }
      } catch (error: any) {
        enqueueSnackbar(
          error.response?.data?.error || "Failed to load part details",
          { variant: "error" },
        );
      }
    }
  };

  const handleAddPart = () => {
    setErrorPart(null);
    setErrorQuantity(null);

    if (!selectedPart) {
      setErrorPart("Please select a part");
      return;
    }

    if (!quantity || Number(quantity) <= 0) {
      setErrorQuantity("Please enter valid quantity");
      return;
    }

    const qty = Number(quantity);
    if (stockAvailable !== null && qty > stockAvailable) {
      enqueueSnackbar(`Insufficient stock! Available: ${stockAvailable}`, {
        variant: "error",
      });
      return;
    }

    // Check if already added
    if (gridParts.some((p) => p.partName === selectedPart)) {
      enqueueSnackbar("Part already added to grid", { variant: "error" });
      return;
    }

    setGridParts([
      ...gridParts,
      { partName: selectedPart, flowId: selectedPart, quantity: qty },
    ]);
    setSelectedPart("");
    setQuantity("");
    setKitDetails([]);
    setStockAvailable(null);
  };

  const handleRemovePart = (partName: string) => {
    setGridParts(gridParts.filter((p) => p.partName !== partName));
  };

  const handleSubmit = async () => {
    setErrorChallanNo(null);
    setErrorOutDate(null);

    if (!challanNo) {
      setErrorChallanNo("Please Enter Challan Number !");
      return;
    }

    if (!outDate) {
      setErrorOutDate("Please Enter Out Date !");
      return;
    }

    // Enforce outDate must be strictly in the future (after today)
    // parse as local yyyy-mm-dd to avoid timezone issues
    const parts = (outDate || "").split("-").map((p) => Number(p));
    if (parts.length !== 3 || parts.some((n) => Number.isNaN(n))) {
      setErrorOutDate("Invalid Out Date");
      return;
    }
    const [oy, om, od] = parts;
    const outYMD = new Date(oy, om - 1, od);
    const today = new Date();
    const todayYMD = new Date(
      today.getFullYear(),
      today.getMonth(),
      today.getDate(),
    );
    if (outYMD <= todayYMD) {
      setErrorOutDate("Out Date must be a future date");
      return;
    }

    if (gridParts.length === 0) {
      enqueueSnackbar("Please add at least one part to grid", {
        variant: "error",
      });
      return;
    }

    try {
      await packagingWareHouseOutAPI.submit({
        fromCustomer: selectedFromCustomer,
        toCustomer: selectedToCustomer,
        challanNo,
        outDate,
        parts: gridParts.map((p) => ({
          partName: p.partName,
          flowId: p.flowId,
          quantity: p.quantity,
        })),
      });

      enqueueSnackbar("Saved Successfully!!", { variant: "success" });
      // Reset form and refresh data without reloading the page
      setTimeout(() => {
        setSelectedFromCustomer("select");
        setSelectedToCustomer("select");
        setSelectedPart("select");
        setChallanNo("");
        setOutDate("");
        setQuantity("");
        setKitDetails([]);
        setGridParts([]);
        setStockAvailable(null);
        setParts([]);
        setToCustomers([]);
        fetchFromCustomers();
      }, 500);
    } catch (error: any) {
      enqueueSnackbar(error.response?.data?.error || "Failed to submit", {
        variant: "error",
      });
    }
  };

  const gridColumns = [
    {
      key: "partName" as keyof GridPart,
      header: "Part Name",
      align: "left" as const,
    },
    {
      key: "quantity" as keyof GridPart,
      header: "Quantity",
      align: "center" as const,
    },
    {
      key: "action" as any,
      header: "Action",
      align: "center" as const,
      render: (_value: any, row: GridPart) => (
        <button
          onClick={() => handleRemovePart(row.partName)}
          className="px-3 py-1 bg-red-500 hover:bg-red-600 text-white rounded"
        >
          Remove
        </button>
      ),
    },
  ];

  const kitColumns = [
    {
      key: "KIT_TYPE" as keyof KitDetail,
      header: "Kit Type",
      align: "left" as const,
    },
    {
      key: "RPE_TYPE" as keyof KitDetail,
      header: "RPE Type",
      align: "left" as const,
    },
    { key: "QTY" as keyof KitDetail, header: "Qty", align: "center" as const },
    {
      key: "LBH" as keyof KitDetail,
      header: "L * B * H",
      align: "center" as const,
    },
  ];

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Warehouse Outward" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <SelectInput
              label="From Customer"
              value={selectedFromCustomer}
              onChange={handleFromCustomerChange}
              options={[
                { value: "select", label: "--Select--" },
                ...fromCustomers.map((c) => ({
                  value: c.VAL,
                  label: c.TEXT,
                })),
              ]}
              error={errorFromCustomer}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <SelectInput
              label="To Customer"
              value={selectedToCustomer}
              onChange={handleToCustomerChange}
              options={[
                { value: "select", label: "--Select--" },
                ...toCustomers.map((c) => ({ value: c.VAL, label: c.TEXT })),
              ]}
              error={errorToCustomer}
              required
              disabled={selectedFromCustomer === "select" || loading}
            />
          </div>
          <div className="col-span-2">
            <TextInput
              label="Challan No"
              value={challanNo}
              onChange={(v) => {
                setChallanNo(v);
                setErrorChallanNo(null);
              }}
              error={errorChallanNo}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <DateInput
              label="Out Date"
              value={outDate}
              onChange={(v) => {
                setOutDate(v);
                setErrorOutDate(null);
              }}
              min={minOutDate}
              error={errorOutDate}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <SelectInput
              label="Part"
              value={selectedPart}
              onChange={handlePartChange}
              options={[
                { value: "select", label: "--Select--" },
                ...parts.map((p) => ({ value: p.VAL, label: p.TEXT })),
              ]}
              error={errorPart}
              disabled={selectedToCustomer === "select" || loading}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Quantity"
              value={quantity}
              onChange={(v) => {
                setQuantity(v);
                setErrorQuantity(null);
              }}
              error={errorQuantity}
              disabled={selectedPart === "select" || loading}
            />
          </div>
          <div className="col-span-3">
            <ActionButton
              label="Add"
              color={`${BUTTON_COLOR.ADD} ${BUTTON_HOVER_COLOR.ADD}`}
              onClick={handleAddPart}
              disabled={!selectedPart || loading}
            />
          </div>
          <div className="flex col-span-12 items-center gap-2">
            <ActionButton
              label="Submit"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={handleSubmit}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
            />
          </div>
        </div>

        {stockAvailable !== null && (
          <div className="mb-4 p-3 bg-blue-100 border border-blue-400 text-blue-700 rounded">
            Stock Available: {stockAvailable}
          </div>
        )}

        {kitDetails.length > 0 && (
          <div className="mb-4">
            <h3 className="text-lg font-semibold mb-2">Kit Details</h3>
            <GenericTable
              columns={kitColumns}
              data={kitDetails}
              showSerialNumber={true}
            />
          </div>
        )}

        {gridParts.length > 0 && (
          <div className="bg-white shadow-md rounded-lg p-6">
            <h3 className="text-lg font-semibold mb-4">Added Parts</h3>
            <GenericTable
              columns={gridColumns}
              data={gridParts}
              showSerialNumber={true}
            />
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
