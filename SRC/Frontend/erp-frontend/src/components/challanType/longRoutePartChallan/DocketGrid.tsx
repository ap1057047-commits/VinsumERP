import { PartDocketRow } from "@/interfaces/challan";

export default function DocketGrid({ rows }: { rows: PartDocketRow[] }) {
  return (
    <div className="border border-gray-400 h-[450px] overflow-x-auto">
      <table className="w-full border-collapse text-sm">
        <thead className="bg-gray-600 text-white sticky top-0">
          <tr>
            {[
              "S/No",
              "Docket No",
              "Origin",
              "Destination",
              "Consignor",
              "Consignee",
              "PCS",
              "Actual Weight",
              "Dispatch PCS",
              "Dispatch Weight",
            ].map((h) => (
              <th key={h} className="border px-2 py-1">
                {h}
              </th>
            ))}
          </tr>
        </thead>

        <tbody>
          {rows.map((r, i) => (
            <tr
              key={r.docketNo}
              className={r.expired ? "bg-orange-500" : ""}
            >
              <td className="border px-2 text-center">{i + 1}</td>
              <td className="border px-2">
                <label className="flex items-center gap-1">
                  <input type="checkbox" defaultChecked />
                  {r.docketNo}
                </label>
              </td>
              <td className="border px-2">{r.origin}</td>
              <td className="border px-2">{r.destination}</td>
              <td className="border px-2">{r.consignor}</td>
              <td className="border px-2">{r.consignee}</td>
              <td className="border px-2 text-right">{r.pcs}</td>
              <td className="border px-2 text-right">{r.weight}</td>
              <td className="border px-2">
                <input className="border w-20 px-1" defaultValue={r.pcs} />
              </td>
              <td className="border px-2">
                <input className="border w-20 px-1" defaultValue={r.weight} />
              </td>
            </tr>
          ))}
        </tbody>

        <tfoot className="bg-gray-100 font-bold">
          <tr>
            <td colSpan={6} className="border px-2 text-right">
              Total
            </td>
            <td className="border px-2 text-right">
              {rows.reduce((a, b) => a + b.pcs, 0)}
            </td>
            <td className="border px-2 text-right">
              {rows.reduce((a, b) => a + b.weight, 0)}
            </td>
            <td colSpan={2}></td>
          </tr>
        </tfoot>
      </table>
    </div>
  );
}
