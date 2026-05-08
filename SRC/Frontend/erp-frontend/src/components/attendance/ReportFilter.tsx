import { useState } from "react";
import { fetchReport } from "@/services/attendanceApi";
import { AttendanceReport } from "@/interfaces/attendance";

export default function ReportFilter({
  onResult,
}: {
  onResult: (r: AttendanceReport[]) => void;
}) {
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");

  const submit = async () => {
    if (!from || !to) {
      alert("From Date and To Date required");
      return;
    }
    onResult(await fetchReport(from, to));
  };

  return (
    <div className="flex items-center gap-3 mb-4 text-sm">
      <span>From Date:</span>
      <input
        type="date"
        className="border px-2 py-1 text-xs"
        onChange={(e) => setFrom(e.target.value)}
      />

      <span>To Date:</span>
      <input
        type="date"
        className="border px-2 py-1 text-xs"
        onChange={(e) => setTo(e.target.value)}
      />

      <button
        className="bg-blue-600 text-white px-3 py-1 text-xs rounded"
        onClick={submit}
      >
        Show
      </button>
    </div>
  );
}
