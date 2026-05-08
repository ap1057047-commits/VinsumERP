"use client";
import { TextField } from "@mui/material";
import { ErrorMessage, useField, useFormikContext } from "formik";

interface CustomFileUploadProps {
    name: string;
    accept?: string;
    sizes?: "small" | "medium";
    disabled?: boolean;
    multiple?: boolean;
}

export default function CustomFileUpload({
    name,
    accept,
    sizes = "small",
    disabled,
    multiple = false,
}: CustomFileUploadProps) {
    const [, meta] = useField(name);
    const { setFieldValue } = useFormikContext<any>();

    return (
        <div>
            <TextField
                style={{ backgroundColor: "#f4f4f4" }}
                type="file"
                size={sizes}
                inputProps={{ accept, multiple }}
                fullWidth
                disabled={disabled}
                error={meta.touched && Boolean(meta.error)}
                onChange={(e: React.ChangeEvent<HTMLInputElement>) => {
                    if (e.currentTarget.files) {
                        setFieldValue(
                            name,
                            multiple ? Array.from(e.currentTarget.files) : e.currentTarget.files[0]
                        );
                    }
                }}
            />
            <div className="mt-1 text-xs text-red-600">
                <ErrorMessage name={name} />
            </div>
        </div>
    );
}