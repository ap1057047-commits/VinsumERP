export default function ChallanSummary({ summary }: { summary: any }) {
  const cell = "border px-2 py-1 text-sm";

  return (
    <table className="w-full border-collapse border mb-2 text-sm">
      <tbody>
        <tr>
          <td className={cell}><b>Challan No:</b></td>
          <td className={cell}>{summary.header.challanNo}</td>
          <td className={cell}><b>Challan Date:</b></td>
          <td className={cell}>{summary.header.challanDate}</td>
          <td className={cell}><b>Origin:</b></td>
          <td className={cell}>{summary.header.fromBranch}</td>
          <td className={cell}><b>Destination:</b></td>
          <td className={cell}>{summary.header.toBranch}</td>
        </tr>
        <tr>
          <td className={cell}><b>Mode:</b></td>
          <td className={cell}>{summary.header.mode}</td>
          <td className={cell}><b>Vehicle No:</b></td>
          <td className={cell}>{summary.header.vehicleNo}</td>
          <td className={cell}><b>Pcs:</b></td>
          <td className={cell}>{summary.header.totalPcs}</td>
          <td className={cell}><b>Weight:</b></td>
          <td className={cell}>{summary.header.totalWeight}</td>
        </tr>
      </tbody>
    </table>
  );
}
