type DateInputProps = {
  label: string;
  value: string;
  onChange: (value: string) => void;

  min?: string;
  max?: string;

  error?: string | null;
  required?: boolean;
  disabled?: boolean;

  type?: "date" | "month" | "datetime-local";
  format?: "MMM-yyyy" | "dd-MMM-yyyy" | "default";

  className?: string;
  showTime?: boolean;
};

export const DateInput = ({
  label,
  value,
  onChange,
  min,
  max,
  error,
  required = false,
  disabled = false,
  type = "date",
  format = "default",
  showTime = false,
  className = "",
}: DateInputProps) => {
  const monthNames = [
    "Jan",
    "Feb",
    "Mar",
    "Apr",
    "May",
    "Jun",
    "Jul",
    "Aug",
    "Sep",
    "Oct",
    "Nov",
    "Dec",
  ];

  const toInputDateTime = (val?: string) => {
    if (!val) return "";
    // if already ISO-ish (contains T), assume it's in yyyy-MM-ddTHH:mm
    if (val.includes("T")) return val;
    // expect dd/MMM/yyyy HH:mm
    const parts = val.trim().split(' ');
    if (parts.length < 2) return "";
    const datePart = parts[0];
    const timePart = parts[1];
    const dparts = datePart.split('/');
    if (dparts.length !== 3) return "";
    const day = dparts[0].padStart(2, '0');
    const mon = dparts[1];
    const year = dparts[2];
    const monIndex = monthNames.findIndex(m => m.toLowerCase() === mon.toLowerCase().substring(0,3));
    if (monIndex < 0) return "";
    const monthNum = String(monIndex + 1).padStart(2, '0');
    // time should be HH:mm
    const t = timePart.split(':');
    const hh = (t[0] || '00').padStart(2,'0');
    const mm = (t[1] || '00').padStart(2,'0');
    return `${year}-${monthNum}-${day}T${hh}:${mm}`;
  };

  const fromInputDateTime = (iso?: string) => {
    if (!iso) return "";
    if (!iso.includes('T')) return iso;
    const [datePart, timePart] = iso.split('T');
    const dparts = datePart.split('-');
    if (dparts.length !== 3) return "";
    const year = dparts[0];
    const monthNum = parseInt(dparts[1], 10) - 1;
    const day = dparts[2];
    const mon = monthNames[monthNum] || '';
    const t = (timePart || '').split(':');
    const hh = (t[0] || '00');
    const mm = (t[1] || '00');
    return `${day}/${mon}/${year} ${hh}:${mm}`;
  };
  
  // helpers to produce native date and time input values
  const toDateISO = (val?: string) => {
    if (!val) return "";
    // expect dd/MMM/yyyy HH:mm
    const parts = val.trim().split(' ');
    const datePart = parts[0] || "";
    const dparts = datePart.split('/');
    if (dparts.length !== 3) return "";
    const day = dparts[0].padStart(2, '0');
    const mon = dparts[1];
    const year = dparts[2];
    const monIndex = monthNames.findIndex(m => m.toLowerCase() === mon.toLowerCase().substring(0,3));
    if (monIndex < 0) return "";
    const monthNum = String(monIndex + 1).padStart(2, '0');
    return `${year}-${monthNum}-${day}`;
  };

  const toTimeISO = (val?: string) => {
    if (!val) return "";
    const parts = val.trim().split(' ');
    const timePart = parts[1] || "";
    const t = timePart.split(':');
    const hh = (t[0] || '00').padStart(2,'0');
    const mm = (t[1] || '00').padStart(2,'0');
    return `${hh}:${mm}`;
  };

  const fromDateAndTime = (dateISO?: string, timeISO?: string) => {
    if (!dateISO) return "";
    const dparts = dateISO.split('-');
    if (dparts.length !== 3) return "";
    const year = dparts[0];
    const monthNum = parseInt(dparts[1], 10) - 1;
    const day = dparts[2];
    const mon = monthNames[monthNum] || '';
    const t = (timeISO || '').split(':');
    const hh = (t[0] || '00');
    const mm = (t[1] || '00');
    return `${day}/${mon}/${year} ${hh}:${mm}`;
  };
  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const inputValue = e.target.value;

    if (showTime) {
      // we expect two separate inputs; this handler will be used for both
      const target = e.target as HTMLInputElement;
      const name = target.name;
      const dateISO = name === 'date' ? inputValue : toDateISO(value);
      const timeISO = name === 'time' ? inputValue : toTimeISO(value);
      const combined = fromDateAndTime(dateISO, timeISO);
      onChange(combined);
      return;
    }

    if (type === "month" && format === "MMM-yyyy" && inputValue) {
      const [year, monthNum] = inputValue.split("-");
      const monthNames = [
        "Jan",
        "Feb",
        "Mar",
        "Apr",
        "May",
        "Jun",
        "Jul",
        "Aug",
        "Sep",
        "Oct",
        "Nov",
        "Dec",
      ];
      const formattedMonth = `${monthNames[parseInt(monthNum) - 1]}-${year}`;
      onChange(formattedMonth);
    } else {
      onChange(inputValue);
    }
  };

  const getInputValue = () => {
    if (showTime) return toInputDateTime(value) || "";
    if (type === "month" && format === "MMM-yyyy" && value) {
      const monthNames = [
        "Jan",
        "Feb",
        "Mar",
        "Apr",
        "May",
        "Jun",
        "Jul",
        "Aug",
        "Sep",
        "Oct",
        "Nov",
        "Dec",
      ];
      const parts = value.split("-");
      if (parts.length === 2) {
        const monthIndex = monthNames.indexOf(parts[0]);
        if (monthIndex !== -1) {
          const monthNum = String(monthIndex + 1).padStart(2, "0");
          return `${parts[1]}-${monthNum}`;
        }
      }
    }
    return value;
  };

  return (
    <div className={`flex flex-col gap-1.5 ${className}`}>
      {/* Label */}
      <label className="text-sm font-medium text-gray-700">
        {label}
        {required && <span className="ml-1 text-red-500">*</span>}
      </label>

      {/* Input */}
      {showTime ? (
        <div className="flex gap-2">
          <input
            type="date"
            name="date"
            value={toDateISO(value)}
            min={min}
            max={max}
            disabled={disabled}
            onChange={handleChange}
            className={`
              w-1/2 h-10 px-3 rounded-md
              text-sm text-gray-900
              border bg-white
              transition-all duration-150
              focus:outline-none focus:ring-2 focus:ring-offset-1
              ${
                disabled
                  ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                  : error
                  ? "border-red-500 focus:ring-red-300"
                  : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
              }
            `}
          />
          <input
            type="time"
            name="time"
            value={toTimeISO(value)}
            disabled={disabled}
            onChange={handleChange}
            className={`
              w-1/2 h-10 px-3 rounded-md
              text-sm text-gray-900
              border bg-white
              transition-all duration-150
              focus:outline-none focus:ring-2 focus:ring-offset-1
              ${
                disabled
                  ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                  : error
                  ? "border-red-500 focus:ring-red-300"
                  : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
              }
            `}
          />
        </div>
      ) : (
        <input
          type={type}
          value={getInputValue()}
          min={min}
          max={max}
          disabled={disabled}
          onChange={handleChange}
          className={`
            w-full h-10 px-3 rounded-md
            text-sm text-gray-900
            border bg-white
            transition-all duration-150
            focus:outline-none focus:ring-2 focus:ring-offset-1
            ${
              disabled
                ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                : error
                ? "border-red-500 focus:ring-red-300"
                : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
            }
          `}
        />
      )}

      {/* Error / Helper space */}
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
