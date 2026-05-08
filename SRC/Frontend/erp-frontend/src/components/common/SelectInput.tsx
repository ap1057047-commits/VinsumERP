type SelectOption = {
    label: string;
    value: string;
};

type SelectInputProps = {
    label: string;
    value: string;
    options: SelectOption[];
    onChange: (value: string) => void;

    disabled?: boolean;
    error?: string | null;
    required?: boolean;

    className?: string;
};

export const SelectInput = ({
    label,
    value,
    options,
    onChange,
    disabled = false,
    error,
    required = false,
    className = "",
}: SelectInputProps) => {
    return (
        <div className={`flex flex-col gap-1.5 ${className}`}>
            {/* Label */}
            <label className="text-sm font-medium text-gray-700">
                {label}
                {required && <span className="ml-1 text-red-500">*</span>}
            </label>

            {/* Select */}
            <select
                value={value}
                disabled={disabled}
                onChange={(e) => onChange(e.target.value)}
                className={`
          w-full h-10 px-3 rounded-md
          text-sm text-gray-900
          bg-white border
          transition-all duration-150
          focus:outline-none focus:ring-2 focus:ring-offset-1
          ${disabled
                        ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                        : error
                            ? "border-red-500 focus:ring-red-300"
                            : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
                    }
        `}
            >
                {options.map((opt, idx) => (
                    <option key={`${opt.value}-${idx}`} value={opt.value}>
                        {opt.label}
                    </option>
                ))}
            </select>

            {/* Error space */}
            <span
                className={`text-xs min-h-[1rem] ${error ? "text-red-500" : "text-transparent"
                    }`}
            >
                {error || "placeholder"}
            </span>
        </div>
    );
};
