import {
  approveRequest,
  rejectRequest,
} from "@/services/attendanceApi";
import { AttendanceApproval } from "@/interfaces/attendance";

export default function ApprovalTable({
  rows,
}: {
  rows: AttendanceApproval[];
}) {
  return (
    <div className="overflow-x-auto mb-6">
      <table className="w-full border border-gray-400 border-collapse text-[11px]">
        <thead className="bg-gray-600 text-white">
          <tr>
            <th className="border px-1">S/No</th>
            <th className="border px-1">App_No</th>
            <th className="border px-1">UserName</th>
            <th className="border px-1">Department</th>
            <th className="border px-1">Time_In</th>
            <th className="border px-1">Time_Out</th>
            <th className="border px-1 w-[35%]">Reason</th>
            <th className="border px-1">L1-Approved-HOD</th>
            <th className="border px-1">Status</th>
            <th className="border px-1">L2-Approved-HR</th>
            <th className="border px-1">Status</th>
            <th className="border px-1"></th>
          </tr>
        </thead>

        <tbody>
          {rows.map((r, i) => (
            <tr key={i} className="bg-white">
              <td className="border text-center">{i + 1}</td>
              <td className="border px-1">{r.appNo}</td>
              <td className="border px-1">{r.userName}</td>
              <td className="border px-1">{r.department}</td>
              <td className="border px-1">{r.timeIn}</td>
              <td className="border px-1">{r.timeOut}</td>
              <td className="border px-1">{r.reason}</td>
              <td className="border px-1">{r.l1Code}</td>
              <td className="border px-1">{r.l1Status}</td>
              <td className="border px-1">{r.l2Code}</td>
              <td className="border px-1">{r.l2Status}</td>
              <td className="border px-1 space-y-1">
                <button
                  className="w-full bg-teal-500 text-white text-xs py-1 rounded"
                  onClick={() => approveRequest(r.appNo)}
                >
                  Approve
                </button>
                <button
                  className="w-full bg-red-600 text-white text-xs py-1 rounded"
                  onClick={() => rejectRequest(r.appNo)}
                >
                  Reject
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
