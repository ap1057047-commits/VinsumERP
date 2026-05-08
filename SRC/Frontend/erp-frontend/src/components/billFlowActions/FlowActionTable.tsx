import { ChangeEvent } from "react";
import { DateInput } from "@/components/common/DateInput";

export default function FlowActionsTable({
  rows,
  setRows,
  rowErrors = {},
  loading = false,
}: {
  rows: any[];
  setRows: (r: any[]) => void;
  rowErrors?: Record<number, Record<string, string>>;
  loading?: boolean;
}) {
  const th = "border px-2 py-1 bg-gray-600 text-white text-sm";
  const td = "border px-2 py-1 text-sm bg-[#daedea]";

  const updateCell = (idx: number, key: string, value: any) => {
    const copy = [...rows];
    copy[idx] = { ...copy[idx], [key]: value };
    setRows(copy);
  };

  return (
    <div className="border overflow-x-auto">
      <table className="w-full border-collapse">
        <thead>
          <tr>
            <th className={th}>Sr.no</th>
            <th className={th}>INVOICE NO</th>
            <th className={th}>INVOICE DATE</th>
            <th className={th}>CUSTOMER NAME</th>
            <th className={th}>TOTAL AMOUNT</th>
            <th className={th}>FLOW ACTION TAKEN</th>
            <th className={th}>ACTION DATE</th>
            <th className={th}>NEW FLOW DATE</th>
            <th className={th}>REMARKS</th>
            <th className={th}>STATUS</th>
          </tr>
        </thead>

        <tbody>
          {rows.map((r, i) => (
            <tr key={r.InvoiceNo || i}>
              <td className={td}>
                <input
                  type="checkbox"
                  className="mr-2"
                  checked={!!r.selected}
                  onChange={(e: ChangeEvent<HTMLInputElement>) =>
                    updateCell(i, "selected", e.target.checked)
                  }
                />{" "}
                {i + 1}
              </td>
              <td className={td}>{r.InvoiceNo}</td>
              <td className={td}>{r.InvoiceDate}</td>
              <td className={td}>{r.CustomerName}</td>
              <td className={td}>{r.TotalAmount}</td>
              <td className={td}>
                <textarea
                  className={`w-full text-sm px-1 rounded ${rowErrors[i]?.FlowActionTaken ? "border-red-500" : "border"}`}
                  rows={2}
                  value={r.FlowActionTaken || ""}
                  onChange={(e) =>
                    updateCell(i, "FlowActionTaken", e.target.value)
                  }
                />
                {rowErrors[i]?.FlowActionTaken && (
                  <div className="text-xs text-red-500 mt-1">
                    {rowErrors[i].FlowActionTaken}
                  </div>
                )}
              </td>

              <td className={td}>
                {/* <div className="w-28"> */}
                <DateInput
                  label=""
                  value={r.ActionDate || ""}
                  onChange={(v) => updateCell(i, "ActionDate", v)}
                  error={rowErrors[i]?.ActionDate}
                  disabled={loading}
                  className="m-0"
                />
                {/* </div> */}
                {rowErrors[i]?.ActionDate && (
                  <div className="text-xs text-red-500 mt-1">
                    {rowErrors[i].ActionDate}
                  </div>
                )}
              </td>

              <td className={td}>
                {/* <div className="w-28"> */}
                <DateInput
                  label=""
                  value={r.NewFlowDate || ""}
                  onChange={(v) => updateCell(i, "NewFlowDate", v)}
                  error={rowErrors[i]?.NewFlowDate}
                  disabled={loading}
                  className="m-0"
                />
                {/* </div> */}
                {rowErrors[i]?.NewFlowDate && (
                  <div className="text-xs text-red-500 mt-1">
                    {rowErrors[i].NewFlowDate}
                  </div>
                )}
              </td>

              <td className={td}>
                <textarea
                  className={`w-full text-sm px-1 rounded ${rowErrors[i]?.Remarks ? "border-red-500" : "border"}`}
                  rows={2}
                  value={r.Remarks || ""}
                  onChange={(e) => updateCell(i, "Remarks", e.target.value)}
                  disabled={loading}
                />
                {rowErrors[i]?.Remarks && (
                  <div className="text-xs text-red-500 mt-1">
                    {rowErrors[i].Remarks}
                  </div>
                )}
              </td>

              <td className={td}>
                <select
                  className={`px-1 py-1 text-sm rounded w-full ${rowErrors[i]?.Status ? "border-red-500" : "border"}`}
                  value={r.Status || ""}
                  onChange={(e) => updateCell(i, "Status", e.target.value)}
                  disabled={loading}
                >
                  <option value="">Select</option>
                  <option value="OPEN">OPEN</option>
                  <option value="CLOSE">CLOSE</option>
                </select>
                {rowErrors[i]?.Status && (
                  <div className="text-xs text-red-500 mt-1">
                    {rowErrors[i].Status}
                  </div>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
