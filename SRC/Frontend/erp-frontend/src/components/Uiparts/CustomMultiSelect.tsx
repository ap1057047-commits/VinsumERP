"use client";
import { Select, MenuItem, FormControl, OutlinedInput, SelectChangeEvent, Checkbox, ListItemText } from "@mui/material";

type MultiOption = { label: string; value: string };

export default function CustomMultiSelect({
  value,
  name,
  options,
  disabled,
  label,
  onChange,
  error,
}: {
  name: string;
  value: string[];
  options: MultiOption[];
  disabled?: boolean;
  label?: string | string[];
  onChange: (e: SelectChangeEvent<string[]>) => void;
  error?: string | undefined;
}) {
  const labelText = Array.isArray(label) ? label[0] : label ?? "";

  const allValues = options.map((o) => o.value);

  const handleChange = (e: SelectChangeEvent<string[]>) => {
    // MUI may return a string when autofill is used
    const raw = e.target.value as unknown;
    const selected = Array.isArray(raw) ? raw as string[] : String(raw).split(",");

    // Toggle select-all
    if (selected.includes("__all__")) {
      const currentlyAll = allValues.length > 0 && allValues.every((v) => value.includes(v));
      const next = currentlyAll ? [] : allValues.slice();
      // call provided onChange with same event-shape expected by pages
      onChange({ target: { value: next } } as any);
      return;
    }

    onChange(e);
  };
  return (
    <div>
      {labelText && (
        <label className="text-sm font-medium text-gray-700 mb-1 block">{labelText}</label>
      )}
      <FormControl fullWidth variant="outlined" disabled={disabled}>
        <Select
          size="small"
          name={name}
          multiple
          value={value}
          onChange={handleChange}
          renderValue={(selected) => {
            const sel = Array.isArray(selected) ? selected : [];
            if (sel.length === 0) return "";
            return sel.map((v) => options.find((o) => o.value === v)?.label ?? v).join(", ");
          }}
          displayEmpty
          input={<OutlinedInput label={labelText} />}
        >
          <MenuItem value="__all__">
            <Checkbox checked={allValues.length > 0 && allValues.every((v) => value.includes(v))} />
            <ListItemText primary="Select All" />
          </MenuItem>
          {options.map((o) => (
            <MenuItem key={o.value} value={o.value}>
              <Checkbox checked={value.indexOf(o.value) > -1} />
              <ListItemText primary={o.label} />
            </MenuItem>
          ))}
        </Select>
        <div className="mt-1 text-xs text-red-600 ">
          {error ? error : null}
        </div>
      </FormControl>
    </div>
  );
}
