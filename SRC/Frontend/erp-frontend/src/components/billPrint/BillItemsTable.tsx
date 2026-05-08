import { BillItem } from "@/interfaces/billPrint";

export default function BillItemsTable({ items }: { items: BillItem[] }) {
  return (
    <table className="w-full border mt-2">
      <thead className="bg-gray-100">
        <tr>
          {["Docket No", "Book Date", "From", "To", "Mode", "Wt/Pkgs", "Rate", "Sub Total"]
            .map(h => <th key={h} className="border px-1">{h}</th>)}
        </tr>
      </thead>
      <tbody>
        {items.map((i, idx) => (
          <tr key={idx}>
            <td className="border px-1">{i.docket_No_}</td>
            <td className="border px-1">{i.book_Date}</td>
            <td className="border px-1">{i.from}</td>
            <td className="border px-1">{i.to}</td>
            <td className="border px-1">{i.mode}</td>
            <td className="border px-1 text-right">{i.weight}</td>
            <td className="border px-1 text-right">{i.freight}</td>
            <td className="border px-1 text-right">{i.sub_Total}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
