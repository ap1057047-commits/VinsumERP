"use client";
import { useMemo, useState } from "react";
import { Autocomplete, Checkbox, TextField } from "@mui/material";
import CheckBoxOutlineBlankIcon from "@mui/icons-material/CheckBoxOutlineBlank";
import CheckBoxIcon from "@mui/icons-material/CheckBox";
import { ErrorMessage } from "formik";

type MultiOption = { label: string; value: string };

const icon = <CheckBoxOutlineBlankIcon fontSize="small" />;
const checkedIcon = <CheckBoxIcon fontSize="small" />;

export default function CustomeListBox({
  name,
  value,
  options,
  disabled,
  onChange,
  placeholder,
  label,
  loading,
  onSearch,
}: {
  name: string;
  value: string[];
  options: MultiOption[];
  disabled?: boolean;
  loading?: boolean;
  placeholder?: string;
  label?: string;
  onChange: (nextValues: string[]) => void;
  onSearch?: (query: string) => void;
}) {
  const [inputValue, setInputValue] = useState("");
  const selectedOptions = useMemo(
    () => (options ?? []).filter((o) => value.includes(o.value)),
    [options, value]
  );

  return (
    <div>
      <Autocomplete<MultiOption, true, false, false>
        multiple
        disableCloseOnSelect
        options={options ?? []}
        value={selectedOptions}
        inputValue={inputValue}
        onInputChange={(_, v, reason) => {
          if (reason === "input") {
            setInputValue(v);
            onSearch?.(v);
          } else if (reason === "clear") {
            setInputValue("");
            onSearch?.("");
          } // ignore "reset" so selecting an option doesn't clear the input
        }}
        getOptionLabel={(o) => o?.label ?? ""}
        isOptionEqualToValue={(o, v) => {
          if (!v) return false;
          if (typeof v === "string") return o.value === v;
          const vv = v as { value: string };
          return typeof vv.value === "string" ? o.value === vv.value : false;
        }}
        onChange={(_, newVal) => onChange(newVal.map((v) => v.value))}
        disabled={disabled}
        loading={loading}
        filterSelectedOptions
        renderOption={(props, option, { selected }) => {
          const { key, ...optionProps } =
            props as { key: React.Key } & React.HTMLAttributes<HTMLLIElement>;
          return (
            <li key={key} {...optionProps}>
              <Checkbox icon={icon} checkedIcon={checkedIcon} style={{ marginRight: 8 }} checked={selected} />
              {option.label}
            </li>
          );
        }}
        renderInput={(params) => (
          <TextField
            {...params}
            size="small"
            label={label ?? ""}
            placeholder={placeholder ?? "Search & select..."}
          />
        )}
      />
      <div className="mt-1 text-xs text-red-600">
        <ErrorMessage name={name} />
      </div>
    </div>
  );
}
