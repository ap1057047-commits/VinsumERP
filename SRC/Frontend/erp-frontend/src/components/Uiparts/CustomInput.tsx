"use client";
import React from "react";
import { TextField } from "@mui/material";
import { ErrorMessage, useField } from "formik";

export default function CustomInput({
  name,
  placeholder,
  listId,
  disabled,
  type = "text",
  value,
  onChange,
}: {
  name: string;
  placeholder?: string;
  listId?: string;
  disabled?: boolean;
  type?: string;
  /**
   * Optional controlled value. If provided, this component becomes a controlled input
   * and will call `onChange` when edited. If not provided, it binds to Formik via useField.
   */
  value?: string;
  /**
   * Optional external onChange handler. Signature matches React's input change event.
   */
  onChange?: (e: React.ChangeEvent<HTMLInputElement>) => void;
}) {
  const [field, meta, helpers] = useField<string>(name);

  // If consumer passed a controlled value, prefer that; otherwise use Formik field value
  const controlledValue = value !== undefined ? value : field.value ?? "";

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    // If consumer supplied onChange, call it
    if (onChange) {
      onChange(e);
    }

    // If not controlled from outside, update Formik
    if (value === undefined) {
      helpers.setValue(e.target.value);
    }
  };

  return (
    <div style={{ marginBottom: "1rem" }}>
      <TextField
        name={name}
        value={controlledValue}
        placeholder={placeholder}
        list={listId}
        disabled={disabled}
        size="small"
        type={type}
        fullWidth
        error={Boolean(meta.touched && meta.error)}
        onChange={handleChange}
        onBlur={field.onBlur}
      />
      <div className="mt-1 text-xs text-red-600">
        <ErrorMessage name={name} />
      </div>
    </div>
  );
}