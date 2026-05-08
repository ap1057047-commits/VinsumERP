"use client";
import { TextField } from "@mui/material";
import { useField, ErrorMessage } from "formik";

export default function CustomDatePicker({ name }: { name: string }) {
  const [field, meta] = useField(name);

  return (
    <div>
      <TextField
        {...field}
        type="date"
        error={meta.touched && Boolean(meta.error)}
        size="small"
        className="w-full"
      />
      <div className="mt-1 text-xs text-red-600 ">
        <ErrorMessage name={name} />
      </div>
    </div>
  );
}
