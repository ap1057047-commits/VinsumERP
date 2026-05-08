import { AttendanceReport } from "@/interfaces/attendance";

export default function ReportTable({
  rows,
}: {
  rows: AttendanceReport[];
}) {
  if (!rows.length) return null;

  return (
    <table className="w-full border border-gray-400 border-collapse text-[11px]">
      <thead className="bg-gray-600 text-white">
        <tr>
          <th className="border px-1">App_No</th>
          <th className="border px-1">Date</th>
          <th className="border px-1">User</th>
          <th className="border px-1">Department</th>
          <th className="border px-1">In</th>
          <th className="border px-1">Out</th>
          <th className="border px-1">Reason</th>
          <th className="border px-1">L1 Status</th>
          <th className="border px-1">L2 Status</th>
        </tr>
      </thead>
      <tbody>
        {rows.map((r, i) => (
          <tr key={i}>
            <td className="border px-1">{r.appNo}</td>
            <td className="border px-1">{r.date}</td>
            <td className="border px-1">{r.userName}</td>
            <td className="border px-1">{r.department}</td>
            <td className="border px-1">{r.timeIn}</td>
            <td className="border px-1">{r.timeOut}</td>
            <td className="border px-1">{r.reason}</td>
            <td className="border px-1">{r.l1Status}</td>
            <td className="border px-1">{r.l2Status}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
