"use client";
import { useEffect } from "react";
import { useFormikContext } from "formik";
import type { FormValues } from "@/components/Types/types";

export default function CustomerSuggest({
  setCustomerSug,
}: {
  setCustomerSug: React.Dispatch<React.SetStateAction<string[]>>;
}) {
  const { values } = useFormikContext<FormValues>();

  useEffect(() => {
    const controller = new AbortController();
    const need =
      values.filterType === "SHIPPER_CODE" || values.filterType === "CONSIGNEE_CODE";

    if (need && values.customer.trim().length >= 1) {
      const base = process.env.NEXT_PUBLIC_BASE_URL ?? "";
      const url = `${base}DeliveryReport/customers?q=${encodeURIComponent(values.customer)}`;
      fetch(url, { signal: controller.signal })
        .then((r) => r.json())
        .then((vals: string[]) => setCustomerSug(Array.isArray(vals) ? vals : []))
        .catch(() => setCustomerSug([]));
    } else {
      setCustomerSug([]);
    }

    return () => controller.abort();
  }, [values.filterType, values.customer, setCustomerSug]);

  return null;
}
