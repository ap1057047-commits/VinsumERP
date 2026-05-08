type TextInputProps = {
    label: string;
    value: string;
    onChange: (value: string) => void;

    placeholder?: string;
    error?: string | null;
    required?: boolean;
    disabled?: boolean;

    className?: string;
};

export const TextInput = ({
    label,
    value,
    onChange,
    placeholder,
    error,
    required = false,
    disabled = false,
    className = "",
}: TextInputProps) => {
    return (
        <div className={`flex flex-col gap-1.5 ${className}`}>
            {/* Label */}
            <label className="text-sm font-medium text-gray-700">
                {label}
                {required && <span className="ml-1 text-red-500">*</span>}
            </label>

            {/* Input */}
            <input
                type="text"
                value={value}
                placeholder={placeholder}
                disabled={disabled}
                onChange={(e) => onChange(e.target.value)}
                className={`
          w-full h-10 px-3 rounded-md
          text-sm text-gray-900
          border bg-white
          transition-all duration-150
          focus:outline-none focus:ring-2 focus:ring-offset-1
          ${disabled
                        ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                        : error
                            ? "border-red-500 focus:ring-red-300"
                            : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
                    }
        `}
            />

            {/* Error / helper space */}
            <span
                className={`text-xs min-h-[1rem] ${error ? "text-red-500" : "text-transparent"
                    }`}
            >
                {error || "placeholder"}
            </span>
        </div>
    );
};
