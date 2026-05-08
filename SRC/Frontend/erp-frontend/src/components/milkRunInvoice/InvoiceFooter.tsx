export default function InvoiceFooter({ header }: { header: any }) {
    const label = "bg-gray-600 text-white px-2 py-1 w-48 whitespace-nowrap";
    const cell = "border px-2 py-1 break-words";
    const branchGST = header?.branchGST || "";
    const branchState = header?.branchStateCode || "";
    const branchStateNumber = header?.branchStateNumber || "";
    const sac = header?.sac || "";

    return (
        <table className="w-full border mt-2 text-xs table-fixed">
            <tbody>
                <tr>
                    <td className={label} colSpan={1}>PAN No :</td>
                    <td className={cell} colSpan={4}>AASCA2569B</td>
                </tr>
                <tr>
                    <td className={label} colSpan={1}>Vendor GSTN No :</td>
                    <td className={cell} colSpan={4}>
                        {branchGST} &nbsp;&nbsp; State : {branchState} &nbsp; Code : {branchStateNumber}
                    </td>
                </tr>

                <tr>
                    <td className={label} colSpan={1}>Cin No :</td>
                    <td className={cell} colSpan={4}>U60200HR2019PTC080177</td>
                </tr>

                <tr>
                    <td className={label} colSpan={1}>HSN/SAC Code :</td>
                    <td className={cell} colSpan={4}>
                        {sac} &nbsp;&nbsp; Mode : PKG
                    </td>
                </tr>

                <tr>
                    <td colSpan={3} className="border px-2 py-3 align-top">
                        TAX IS PAYABLE ON REVERSE CHARGE AT RECIPIENT END (YES/NO) : <b>{header?.taxPayable ?? "NO"}</b>
                    </td>

                    <td colSpan={2} className="border p-2 text-center align-top">
                        <div className="border h-24 flex flex-col justify-between p-2">
                            <div>For Vinsum Axpress India Pvt. Ltd.</div>
                            <div className="pb-2">Authorised Signature</div>
                        </div>
                    </td>
                </tr>

                <tr>
                    <td colSpan={3} className="border px-2 py-2">
                        Freight Indent No.
                    </td>
                    <td colSpan={2} rowSpan={4} className="border text-center p-2 align-top">
                        <img src="/qr-sample.png" alt="QR" className="h-36 mx-auto object-contain" />
                    </td>
                </tr>

                <tr>
                    <td colSpan={3} className="border px-2 py-2">
                        Collection Indent No.
                    </td>
                </tr>

                <tr>
                    <td colSpan={3} className="border px-2 py-2">
                        Delivery Indent No.
                    </td>
                </tr>

                <tr>
                    <td className="border px-2 py-2">
                        Ack No. <b>132418203253196</b>
                    </td>
                    <td colSpan={2} className="border px-2 py-2">
                        Ack Date. <b>04-May-2024 02:21:00 PM</b>
                    </td>
                </tr>

                <tr>
                    <td colSpan={5} className="border px-2 py-2">
                        IRN. <b>{header?.irn ?? ""}</b>
                    </td>
                </tr>
            </tbody>
        </table>
    );
}
