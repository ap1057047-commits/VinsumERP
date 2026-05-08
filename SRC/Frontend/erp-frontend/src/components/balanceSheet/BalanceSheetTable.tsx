import { LedgerGroup } from "@/interfaces/balanceSheet";

export default function BalanceSheetTable({
  left,
  right,
}: {
  left: LedgerGroup[];
  right: LedgerGroup[];
}) {
  return (
    <div className="grid grid-cols-2 gap-2 border border-gray-400">

      {[left, right].map((side, idx) => (
        <div key={idx} className="border-r last:border-r-0">

          {side.map((group) => (
            <table
              key={group.title}
              className="w-full border-collapse text-sm"
            >
              <thead>
                <tr className="bg-gray-200">
                  <th className="border px-2 py-1 text-left">
                    {group.title}
                  </th>
                  <th className="border px-2 py-1 text-right">
                    {group.total}
                  </th>
                </tr>
              </thead>

              <tbody>
                {group.rows.map((row) => (
                  <tr key={row.name}>
                    <td className="border px-2 py-1">{row.name}</td>
                    <td className="border px-2 py-1 text-right">
                      {row.amount}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          ))}

        </div>
      ))}
    </div>
  );
}
