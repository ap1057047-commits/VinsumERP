"use client";

import React from "react";
import Autocomplete from "@mui/material/Autocomplete";
import TextField from "@mui/material/TextField";
import { ErrorMessage, useField } from "formik";

type OptionShape = { label: string; value: string };

export default function CustomAutoComplete({
    name,
    options = [],
    value,
    freeSolo = true,
    placeholder,
    onInputChange,
    onChange,
    disabled = false,
}: {
    name: string;
    options?: string[] | OptionShape[];
    value?: string;
    freeSolo?: boolean;
    placeholder?: string;
    onInputChange?: (val: string) => Promise<void> | void;
    onChange?: (val: string) => Promise<void> | void;
    disabled?: boolean;
}) {
    const [field, meta, helpers] = useField<string>(name);

    const isStringArray = (opts: any[]): opts is string[] => typeof opts[0] === "string";

    const stringOptions: string[] = Array.isArray(options)
        ? isStringArray(options as any)
            ? (options as string[])
            : (options as OptionShape[]).map((o) => o.label)
        : [];

    return (
        <div style={{ marginBottom: "1rem" }}>
            <Autocomplete
                freeSolo={freeSolo}
                disabled={disabled}
                options={stringOptions}
                value={field.value ?? value ?? ""}
                onInputChange={(_event: React.SyntheticEvent, newInputValue: string) => {
                    if (onInputChange) void onInputChange(newInputValue);
                }}
                onChange={(_event: React.SyntheticEvent, newValue: string | null) => {
                    const v = newValue ?? "";
                    helpers.setValue(v);
                    if (onChange) void onChange(v);
                }}
                renderInput={(params) => (
                    <TextField
                        {...params}
                        placeholder={placeholder}
                        size="small"
                        error={Boolean(meta.touched && meta.error)}
                        helperText={undefined}
                        fullWidth
                    />
                )}
            />

            <div className="mt-1 text-xs text-red-600">
                <ErrorMessage name={name} />
            </div>
        </div>
    );
}