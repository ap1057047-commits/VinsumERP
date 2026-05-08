type TextAreaInputProps = {
  label: string;
  value: string;
  onChange: (value: string) => void;

  placeholder?: string;
  rows?: number;
  error?: string | null;
  required?: boolean;
  disabled?: boolean;

  className?: string;
};

export const TextAreaInput = ({
  label,
  value,
  onChange,
  placeholder,
  rows = 3,
  error = null,
  required = false,
  disabled = false,
  className = "",
}: TextAreaInputProps) => {
  return (
    <div className={`flex flex-col gap-1.5 ${className}`}>
      <label className="text-sm font-medium text-gray-700">
        {label}
        {required && <span className="ml-1 text-red-500">*</span>}
      </label>

      <textarea
        rows={rows}
        value={value}
        placeholder={placeholder}
        disabled={disabled}
        onChange={(e) => onChange(e.target.value)}
        className={`w-full px-3 rounded-md text-sm text-gray-900 border bg-white transition-all duration-150 focus:outline-none focus:ring-2 focus:ring-offset-1 ${
          disabled
            ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
            : error
            ? "border-red-500 focus:ring-red-300"
            : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
        }`}
      />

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
