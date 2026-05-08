import { BillHeaderInfo } from "@/interfaces/billPrint";

export default function BillSummary({ info }: { info: BillHeaderInfo }) {
  return (
    <table className="w-full border mt-2">
      <tbody>
        <tr><td rowSpan={6} className="border w-3/5">REMARK:</td><td className="border text-right pr-1">SubTotal : <b>{info.totalAmount}</b></td></tr>
        <tr><td className="border text-right pr-1">Service Tax : <b>{info.stax}</b></td></tr>
        <tr><td className="border text-right pr-1">Swach Bharat cess : <b>{info.sbtax}</b></td></tr>
        <tr><td className="border text-right pr-1">Krishi Kalyan cess : <b>{info.kktax}</b></td></tr>
        <tr><td className="border text-right pr-1">Net Payable : <b>{info.billAmount}</b></td></tr>
        <tr><td className="border text-right pr-1">Amount in words : <b>One Thousand Only</b></td></tr>
      </tbody>
    </table>
  );
}
