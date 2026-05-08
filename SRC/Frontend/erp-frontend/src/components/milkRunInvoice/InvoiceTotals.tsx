export default function InvoiceTotals({ header }: { header: any }) {
    const gross = header?.billAmount ?? header?.originBillAmount ?? 0;
    const cgst = header?.cgstAmount ?? 0;
    const sgst = header?.sgstAmount ?? 0;
    const total = header?.totalAmount ?? header?.total ?? gross + cgst + sgst;
    const words = header?.amountInWords ?? "";

    return (
        <table className="w-full table-auto border-collapse mt-2 text-xs">
            <tbody>
                <tr>
                    <td rowSpan={6} className="w-1/2 align-top px-3 py-2 border">
                        Rupees in words : <b>{words}</b>
                    </td>
                    <td className="px-3 py-2 border">Gross Total</td>
                    <td className="px-3 py-2 border text-right">{Number(gross).toFixed(2)}</td>
                </tr>
                <tr>
                    <td className="px-3 py-2 border">CGST ({header?.cgstPercent ?? ''})</td>
                    <td className="px-3 py-2 border text-right">{Number(cgst).toFixed(2)}</td>
                </tr>
                <tr>
                    <td className="px-3 py-2 border">SGST ({header?.sgstPercent ?? ''})</td>
                    <td className="px-3 py-2 border text-right">{Number(sgst).toFixed(2)}</td>
                </tr>
                <tr>
                    <td className="px-3 py-2 border">IGST ({header?.igstPercent ?? ''})</td>
                    <td className="px-3 py-2 border text-right">{Number(header?.igstAmount ?? 0).toFixed(2)}</td>
                </tr>
                <tr>
                    <td className="px-3 py-2 border">UGST ({header?.ugstPercent ?? ''})</td>
                    <td className="px-3 py-2 border text-right">{Number(header?.ugstAmount ?? 0).toFixed(2)}</td>
                </tr>
                <tr>
                    <td className="px-3 py-2 border font-semibold">Total</td>
                    <td className="px-3 py-2 border text-right font-semibold">{Number(total).toFixed(2)}</td>
                </tr>
            </tbody>
        </table>
    );
}
