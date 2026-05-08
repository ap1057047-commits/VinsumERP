import { Challan } from "@/interfaces/challan";

export default function DocketGrid({ challan }: { challan: Challan }) {
  return (
    <table className="w-full border text-sm">
      <thead className="bg-gray-200">
        <tr>
          <th>DWB No</th>
          <th>Origin</th>
          <th>Destination</th>
          <th>Pcs</th>
          <th>Weight</th>
          <th>Short</th>
          <th>Extra</th>
          <th>Remark</th>
        </tr>
      </thead>
      <tbody>
        {challan.dockets.map((d) => (
          <tr key={d.dwbNo}>
            <td>{d.dwbNo}</td>
            <td>{d.origin}</td>
            <td>{d.destination}</td>
            <td>{d.pcs}</td>
            <td>{d.weight}</td>
            <td>
              <input className="border w-16" defaultValue={0} />
            </td>
            <td>
              <input className="border w-16" defaultValue={0} />
            </td>
            <td>
              <input className="border w-full" />
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
