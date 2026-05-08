"use client";
import { TextField } from "@mui/material";

interface CustomSearchInputProps {
  value: string;
  onChange: (e: React.ChangeEvent<HTMLInputElement>) => void;
  placeholder?: string;
  disabled?: boolean;
  type?: string;
  sizes?: "small" | "medium";
  name:string
}

export default function CustomSearchInput({
  value,
  onChange,
  placeholder,
  disabled,
  type = "text",
  sizes = "small",
  name,
}: CustomSearchInputProps) {
  return (
    <TextField
      value={value}
      onChange={onChange}
      placeholder={placeholder}
      disabled={disabled}
      size={sizes}
      type={type}
      name={name}
      fullWidth
    />
  );
}
