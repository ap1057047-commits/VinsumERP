import { PendingSupplementaryRow } from "@/interfaces/challan";

export default function PendingSupplementaryTable({
  rows,
}: {
  rows: PendingSupplementaryRow[];
}) {
  if (rows.length === 0) return null;

  return (
    <div className="flex justify-center">
      <table className="border-collapse border w-[60%] text-sm">
        <thead>
          <tr>
            <th
              colSpan={5}
              className="bg-gray-600 text-white text-center py-2 border"
            >
              Pending Supplementary Challan Details
            </th>
          </tr>
          <tr className="bg-gray-600 text-white">
            {["Docket", "Prv Cln No.", "From Brn", "To Brn", "Pcs"].map((h) => (
              <th key={h} className="border px-2 py-1 text-center">
                {h}
              </th>
            ))}
          </tr>
        </thead>

        <tbody>
          {rows.map((r, i) => (
            <tr key={i} className="bg-gray-200 text-center">
              <td className="border px-2 py-1">{r.docket}</td>
              <td className="border px-2 py-1">{r.previousChallanNo}</td>
              <td className="border px-2 py-1">{r.fromBranch}</td>
              <td className="border px-2 py-1">{r.toBranch}</td>
              <td className="border px-2 py-1">{r.pcs}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
