"use client";
import {
  Select,
  MenuItem,
  FormControl,
} from "@mui/material";
import { Field, ErrorMessage, useFormikContext } from "formik";
import React from "react";

type Option<T extends string | number> = { label: string; value: T };

type Props<T extends string | number> = {
  name: string;
  options: Option<T>[];
  disabled?: boolean;
  includeAllOption?: boolean;
  allLabel?: string;
  onChange?: (value: T) => unknown; // allow Promise or void
  value?: T;
};

export default function CustomSelect<T extends string | number>({
  name,
  options,
  disabled,
  includeAllOption,
  allLabel = "ALL",
  onChange,
  value,
}: Props<T>) {
  const formik = useFormikContext<Record<string, unknown> | any>();

  // derive currentValue: prefer explicit `value` prop, else Formik's value
  const currentValue = (value ?? formik?.values?.[name]) as T | "";

  return (
    <div>
      <FormControl fullWidth variant="outlined" disabled={disabled}>
        <Field
          as={Select}
          name={name}
          size="small"
          value={currentValue ?? ""}
          onChange={(e: React.ChangeEvent<{ value: unknown }>) => {
            const val = e.target.value as T;

            // Keep Formik updated if available
            if (formik && typeof formik.setFieldValue === "function") {
              // setFieldValue may return a Promise — that's fine
              void formik.setFieldValue(name, val);
            }

            // Call external handler; it may return a Promise
            if (onChange) {
              // we intentionally ignore returned Promise here
              // caller can handle it if needed
              void onChange(val);
            }
          }}
        >
          {includeAllOption && <MenuItem value={"ALL" as unknown as T}>{allLabel}</MenuItem>}
          {options.map((o) => (
            <MenuItem key={String(o.value)} value={o.value}>
              {o.label}
            </MenuItem>
          ))}
        </Field>

        <div className="mt-1 text-xs text-red-600">
          <ErrorMessage name={name} />
        </div>
      </FormControl>
    </div>
  );
}