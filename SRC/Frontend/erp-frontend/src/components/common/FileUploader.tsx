"use client";
import React, { useState, useEffect } from "react";

interface FileUploaderProps {
  label?: string;
  accept?: string;
  multiple?: boolean;
  disabled?: boolean;
  showPreview?: boolean;
  className?: string;
  maxSizeKB?: number;
  onChange?: (fileOrFiles: File | File[] | null) => void;
}

export default function FileUploader({
  label,
  accept,
  multiple = false,
  disabled = false,
  showPreview = false,
  className = "",
  maxSizeKB,
  onChange,
}: FileUploaderProps) {
  const [files, setFiles] = useState<File[] | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (onChange) {
      if (!files) onChange(null);
      else onChange(multiple ? files : files[0]);
    }
  }, [files, multiple, onChange]);

  return (
    <div className={`flex flex-col gap-1.5 ${className}`}>
      {label && (
        <label className="text-sm font-medium text-gray-700">{label}</label>
      )}

      <div>
        <label className={`flex items-center gap-3 px-3 py-2 rounded border ${disabled ? 'border-gray-200 bg-gray-50' : 'border-gray-300 bg-white'} ${disabled ? 'cursor-not-allowed' : 'cursor-pointer'}`}>
          <input
            type="file"
            accept={accept}
            multiple={multiple}
            disabled={disabled}
            onChange={(e) => {
              if (!e.currentTarget.files || e.currentTarget.files.length === 0) {
                setFiles(null);
                setError(null);
                return;
              }
              const arr = Array.from(e.currentTarget.files);
              if (maxSizeKB && arr.length > 0) {
                const maxBytes = maxSizeKB * 1024;
                const tooLarge = arr.some((f) => f.size > maxBytes);
                if (tooLarge) {
                  setFiles(null);
                  setError(`File exceeds maximum size of ${maxSizeKB} KB`);
                  return;
                }
              }
              setError(null);
              setFiles(arr);
            }}
            className="hidden"
          />
          <span className="text-sm text-gray-700">Choose file</span>
        </label>
      </div>

      <div className="text-xs min-h-[1rem] text-gray-700">
        {files && files.length > 0 ? (
          <div className="flex flex-col gap-1">
            {files.map((f, i) => (
              <div key={i} className="flex items-center gap-2">
                <span className="truncate max-w-xs">{f.name}</span>
                <span className="text-gray-400 text-[11px]">{Math.round(f.size/1024)} KB</span>
              </div>
            ))}
          </div>
        ) : (
          <div className="text-gray-400">No file selected</div>
        )}
      </div>

      {error && <div className="text-red-600 text-xs mt-1">{error}</div>}

      {showPreview && files && files.length > 0 && (
        <div className="mt-2 grid grid-cols-4 gap-2">
          {files.map((f, i) => (
            <FilePreview key={i} file={f} />
          ))}
        </div>
      )}
    </div>
  );
}

function FilePreview({ file }: { file: File }) {
  const [url, setUrl] = useState<string | null>(null);

  useEffect(() => {
    if (!file) return;
    if (file.type.startsWith("image/")) {
      const u = URL.createObjectURL(file);
      setUrl(u);
      return () => { URL.revokeObjectURL(u); };
    }
    setUrl(null);
  }, [file]);

  if (file.type.startsWith("image/") && url) {
    return <img src={url} alt={file.name} className="w-full h-20 object-cover rounded" />;
  }

  return (
    <div className="w-full h-20 flex items-center justify-center border rounded bg-gray-50 text-xs text-gray-500">{file.name}</div>
  );
}
