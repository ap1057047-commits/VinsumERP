"use client";
import { useEffect } from "react";
import { useFormikContext } from "formik";
import type { FormValues } from "../../Types/types";

export default function SubtypeFetcher({
  setSubtypes,
}: {
  setSubtypes: React.Dispatch<React.SetStateAction<string[]>>;
}) {
  const { values, setFieldValue } = useFormikContext<FormValues>();
  useEffect(() => {
    setFieldValue("subType", "ALL", false);
    if (values.filterType === "PRODUCT_CODE" || values.filterType === "PAYMENT_TYPE") {
      fetch(`${process.env.NEXT_PUBLIC_BASE_URL}DeliveryReport/subtypes?filterType=${values.filterType}`)
        .then(r => r.json())
        .then((vals: string[]) => setSubtypes(Array.isArray(vals) ? vals : []))
        .catch(() => setSubtypes([]));
    } else {
      setSubtypes([]);
    }
  }, [values.filterType, setFieldValue, setSubtypes]);

  return null;
}
