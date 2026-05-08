import { BillHeaderInfo } from "@/interfaces/billPrint";

export default function BillPartyDetails({ info }: { info: BillHeaderInfo }) {
  return (
    <table className="w-full border mt-2 p-10">
      <tbody>
        <tr>
          <td rowSpan={4} className="border p-2 w-3/5">
            To,<br />
            <b>{info.customerName}</b><br />
            {info.address}<br />
            {info.city}
          </td>
          <td className="border pl-1">Bill Date: <b>{info.billDate}</b></td>
        </tr>
        <tr><td className="border pl-1">Bill No: <b>{info.billNo}</b></td></tr>
        <tr><td className="border pl-1">Bill Branch: <b>{info.billBranch}</b></td></tr>
        <tr><td className="border pl-1">Pan No: <b>AAKCA7375F</b></td></tr>
      </tbody>
    </table>
  );
}
