"use client";

import { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import { ccpDocketAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";

export default function CcpDocketGrnUpdatePage() {
  const UserId = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();
  const [dwbNo, setDwbNo] = useState("");
  const [loading, setLoading] = useState(false);
  const [dwbRow, setDwbRow] = useState<any>(null);
  const [paymentBasisOpts, setPaymentBasisOpts] = useState<any[]>([]);
  const [productOpts, setProductOpts] = useState<any[]>([]);

  // form fields
  const [bookingBranch, setBookingBranch] = useState("");
  const [bookingDate, setBookingDate] = useState("");
  const [productCode, setProductCode] = useState("");
  const [serviceType, setServiceType] = useState("");
  const [paymentBasis, setPaymentBasis] = useState("");
  const [paymentBy, setPaymentBy] = useState("");
  const [billCustomerLocation, setBillCustomerLocation] = useState("");
  const [totalAmount, setTotalAmount] = useState("");
  const [deliveryBranch, setDeliveryBranch] = useState("");
  const [pinCode, setPinCode] = useState("");
  const [consignorCode, setConsignorCode] = useState("");
  const [consigneeCode, setConsigneeCode] = useState("");
  const [billingCode, setBillingCode] = useState("");
  const [totalPkgs, setTotalPkgs] = useState("");
  const [actualWeight, setActualWeight] = useState("");
  const [cbmWeight, setCbmWeight] = useState("");
  const [rate, setRate] = useState("");
  const [chargedWeight, setChargedWeight] = useState("");

  const [dwbError, setDwbError] = useState<string | null>(null);

  // allow digits only for code fields
  const sanitizeInteger = (v: string) =>
    v ? String(v).replace(/\D+/g, "") : "";

  const handleSearch = async () => {
    setDwbError(null);
    if (!dwbNo || dwbNo.trim().length < 7) {
      setDwbError("Enter a valid docket no");
      return;
    }
    try {
      setLoading(true);
      const res = await ccpDocketAPI.getDwb(dwbNo.trim());
      if (res && res.data) {
        const data = res.data;
        setDwbRow(data.dwb || null);
        // map legacy backend shape { code, text } -> { value, label }
        setPaymentBasisOpts(
          (data.paymentBasis || []).map((p: any) => ({
            label: p.text ?? p.TEXT ?? String(p),
            value: p.code ?? p.CODE ?? String(p),
          })),
        );
        setProductOpts(
          (data.productCodes || []).map((p: any) => ({
            label: p.text ?? p.TEXT ?? String(p),
            value: p.code ?? p.CODE ?? String(p),
          })),
        );

        if (data.dwb) {
          setBookingBranch(data.dwb.ORIGIN || data.dwb.Origin || "");
          setBookingDate(data.dwb.DWB_DATE || data.dwb.DwbDate || "");
          setTotalAmount(data.dwb.TOTAL_CHARGE || data.dwb.TOTAL_CHARGE || "");
          // set selected product/payment from payload to match legacy form
          setProductCode(data.dwb.PRODUCT_CODE ?? data.dwb.ProductCode ?? "");
          setPaymentBasis(
            data.dwb.PAYMENT_TYPE ??
              data.dwb.PaymentType ??
              data.dwb.PAYMENT_TYPE ??
              "",
          );
          setTotalPkgs(data.dwb.TOTAL_PCS || "");
          setActualWeight(data.dwb.ACTUALWEIGHT || "");
          setCbmWeight(data.dwb.CFT_WEIGHT || "");
          setRate(data.dwb.Rate || "");
          setChargedWeight(data.dwb.CHARGABLE_WEIGHT || "");
        }
      }
    } catch (err) {
      enqueueSnackbar(String(err), { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async () => {
    try {
      setLoading(true);
      const payload = {
        DwbNo: dwbNo,
        BookingBranch: bookingBranch,
        BookingDate: bookingDate,
        ProductCode: productCode,
        ServiceType: serviceType,
        PaymentBasis: paymentBasis,
        PaymentBy: paymentBy,
        BillCustomerLocation: billCustomerLocation,
        TotalAmount: totalAmount ? parseFloat(totalAmount) : undefined,
        DeliveryBranch: deliveryBranch,
        PinCode: pinCode,
        ConsignorCode: consignorCode,
        ConsigneeCode: consigneeCode,
        BillingCode: billingCode,
        TotalPkgs: totalPkgs ? parseInt(totalPkgs) : undefined,
        ActualWeight: actualWeight ? parseFloat(actualWeight) : undefined,
        CbmWeight: cbmWeight ? parseFloat(cbmWeight) : undefined,
        Rate: rate ? parseFloat(rate) : undefined,
        ChargedWeight: chargedWeight ? parseFloat(chargedWeight) : undefined,
        UserId: UserId,
      };
      const res = await ccpDocketAPI.update(payload);
      if (res && res.data) {
        enqueueSnackbar(`Updated: ${res.data.updated ?? 0}`, {
          variant: "success",
        });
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
      <div className="p-2">
        <PageHeader title="CCP Docket GRN Update" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <TextInput
              label="Docket No"
              required
              value={dwbNo}
              onChange={setDwbNo}
              error={dwbError}
            />
          </div>
          <div className="col-span-2">
            <ActionButton
              label="Search"
              onClick={handleSearch}
              loading={loading}
              color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
            />
          </div>
        </div>
      </div>

      {loading ? (
        <Loader />
      ) : dwbRow ? (
        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <TextInput
              label="Booking Branch"
              value={bookingBranch}
              onChange={setBookingBranch}
              disabled
            />
          </div>
          <div className="col-span-3">
            <DateInput
              label="Booking Date"
              value={bookingDate}
              onChange={setBookingDate}
            />
          </div>
          <div className="col-span-3">
            <SelectInput
              label="Product Code"
              value={productCode}
              options={productOpts.map((p) => ({
                label: p.label,
                value: p.value,
              }))}
              onChange={setProductCode}
            />
          </div>
          <div className="col-span-3">
            <SelectInput
              label="Payment Basis"
              value={paymentBasis}
              options={paymentBasisOpts.map((p) => ({
                label: p.label,
                value: p.value,
              }))}
              onChange={setPaymentBasis}
            />
          </div>

          <div className="col-span-3">
            <TextInput
              label="Total Amount"
              value={String(totalAmount)}
              onChange={setTotalAmount}
              disabled
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Total Pkgs"
              value={String(totalPkgs)}
              onChange={setTotalPkgs}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Actual Weight"
              value={String(actualWeight)}
              onChange={setActualWeight}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Charged Weight"
              value={String(chargedWeight)}
              onChange={setChargedWeight}
            />
          </div>

          <div className="col-span-3">
            <TextInput
              label="Delivery Branch"
              value={deliveryBranch}
              onChange={setDeliveryBranch}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Consignor Code"
              value={consignorCode}
              onChange={(v: string) => setConsignorCode(sanitizeInteger(v))}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Consignee Code"
              value={consigneeCode}
              onChange={(v: string) => setConsigneeCode(sanitizeInteger(v))}
            />
          </div>
          <div className="col-span-3">
            <TextInput
              label="Billing Code"
              value={billingCode}
              onChange={(v: string) => setBillingCode(sanitizeInteger(v))}
            />
          </div>

          <div className="col-span-12 mt-4 flex items-center gap-3">
            <ActionButton
              label="Update"
              onClick={handleUpdate}
              loading={loading}
              color={`${BUTTON_COLOR.UPDATE} ${BUTTON_HOVER_COLOR.UPDATE}`}
            />
            <ActionButton
              label="Clear"
              onClick={() => {
                setDwbNo("");
                setDwbRow(null);
              }}
              disabled={loading}
              color={`${BUTTON_COLOR.CLEAR} ${BUTTON_HOVER_COLOR.CLEAR}`}
            />
          </div>
        </div>
      ) : null}
    </DashboardLayout>
  );
}
