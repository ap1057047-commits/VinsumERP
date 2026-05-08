"use client";
import React from "react";
import { Autocomplete, TextField } from "@mui/material";

export default function CustomeList({
  customerSug,
  value,
  onChange,
  disabled,
}: {
  customerSug: string[];
  value: string;
  onChange: (val: string) => void;
  disabled?: boolean;
}) {
  return (
    <Autocomplete
      id="customer-suggest"
      freeSolo
      options={customerSug}
      inputValue={value ?? ""}
      onInputChange={(_, newInputValue) => onChange(newInputValue ?? "")}
      renderInput={(params) => (
        <TextField {...params} label="Customer" size="small" fullWidth />
      )}
      disabled={disabled}
    />
  );
}
