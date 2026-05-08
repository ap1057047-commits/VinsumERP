import React, { useState, useRef, useEffect } from "react";

type MultiSelectProps = {
  label?: string;
  options: string[];
  value: string[];
  onChange: (values: string[]) => void;
  disabled?: boolean;
  placeholder?: string;
  className?: string;
  error?: string | null;
  required?: boolean;
};

export const MultiSelect = ({
  label,
  options,
  value,
  onChange,
  disabled = false,
  placeholder = "Select...",
  className = "",
  error = null,
  required = false,
}: MultiSelectProps) => {
  const [open, setOpen] = useState(false);
  const [filter, setFilter] = useState("");
  const ref = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    const onDoc = (e: MouseEvent) => {
      if (!ref.current) return;
      if (!ref.current.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener("click", onDoc);
    return () => document.removeEventListener("click", onDoc);
  }, []);

  const toggleOption = (opt: string) => {
    if (value.includes(opt)) onChange(value.filter((v) => v !== opt));
    else onChange([...value, opt]);
  };

  const allVisible = options.filter((o) =>
    o.toLowerCase().includes(filter.toLowerCase())
  );
  const isAllSelected =
    allVisible.length > 0 && allVisible.every((o) => value.includes(o));

  const toggleSelectAll = () => {
    if (isAllSelected) {
      onChange(value.filter((v) => !allVisible.includes(v)));
    } else {
      const next = Array.from(new Set([...value, ...allVisible]));
      onChange(next);
    }
  };

  return (
    <div className={`flex flex-col gap-1.5 ${className}`} ref={ref}>
      {label && (
        <label className="text-sm font-medium text-gray-700">
          {label}
          {required && <span className="ml-1 text-red-500">*</span>}
        </label>
      )}

      <div className="relative">
        <button
          type="button"
          disabled={disabled}
          onClick={() => setOpen((s) => !s)}
          className={`w-full text-left border border-gray-300 rounded px-3 py-2 flex items-center justify-between ${
            disabled ? "bg-gray-100 cursor-not-allowed" : "bg-white"
          }`}
        >
          <span className="text-sm text-gray-800">
            {value.length === 0 ? placeholder : `${value.length} selected`}
          </span>
          <span className="text-xs text-gray-500">{open ? "▲" : "▼"}</span>
        </button>

        {open && (
          <div
            className="absolute z-40 w-full mt-1 bg-white border border-gray-300 rounded shadow-lg"
            style={{ maxHeight: 260, overflow: "auto" }}
          >
            <div className="p-2">
              <input
                className="w-full border border-gray-300 rounded px-2 py-1 text-sm mb-2"
                placeholder="Search..."
                value={filter}
                onChange={(e) => setFilter(e.target.value)}
              />
              <label className="flex items-center gap-2 text-sm mb-2">
                <input
                  type="checkbox"
                  checked={isAllSelected}
                  onChange={toggleSelectAll}
                />
                <span>Select All</span>
              </label>
              <div className="flex flex-col gap-1">
                {options
                  .filter((o) => o.toLowerCase().includes(filter.toLowerCase()))
                  .map((opt) => (
                    <label
                      key={opt}
                      className="flex items-center gap-2 text-sm"
                    >
                      <input
                        type="checkbox"
                        checked={value.includes(opt)}
                        onChange={() => toggleOption(opt)}
                      />
                      <span className="truncate">{opt}</span>
                    </label>
                  ))}
                {options.filter((o) =>
                  o.toLowerCase().includes(filter.toLowerCase())
                ).length === 0 && (
                  <div className="text-xs text-gray-500">No results</div>
                )}
              </div>
            </div>
          </div>
        )}
      </div>

      {/* Error / helper space */}
      <span
        className={`text-xs min-h-[1rem] ${
          error ? "text-red-500" : "text-transparent"
        }`}
      >
        {error || "placeholder"}
      </span>
    </div>
  );
};

export default MultiSelect;
