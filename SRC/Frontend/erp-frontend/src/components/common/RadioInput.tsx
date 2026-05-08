type RadioInputProps = {
  label: string;
  value: string;
  checked: boolean;
  onChange: (value: string) => void;
  disabled?: boolean;
  name?: string;
  className?: string;
};

export const RadioInput = ({
  label,
  value,
  checked,
  onChange,
  disabled = false,
  name,
  className = "",
}: RadioInputProps) => {
  return (
    <label
      className={`flex items-center gap-2 cursor-pointer ${
        disabled ? "opacity-50 cursor-not-allowed" : ""
      } ${className}`}
    >
      <input
        type="radio"
        name={name}
        value={value}
        checked={checked}
        onChange={() => !disabled && onChange(value)}
        disabled={disabled}
        className="w-4 h-4 text-blue-600 border-gray-300 focus:ring-2 focus:ring-blue-500 cursor-pointer disabled:cursor-not-allowed"
      />
      <span className="text-sm font-medium text-gray-700 select-none">
        {label}
      </span>
    </label>
  );
};
