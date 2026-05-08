export default function InvoiceMeta({ header, sesNumber, setSesNumber, sesError, setSesError }: { header: any; sesNumber: string; setSesNumber: (v: string) => void; sesError?: string | null; setSesError?: (v: string | null) => void }) {
    const invoiceNumber = header?.invoiceNumber || header?.invoiceNumber || "";
    const invoiceDate = header?.invoiceDate || header?.invoiceDate || "";
    const customerName = header?.customerName || header?.customerName || "";
    const customerAddress = header?.customerAddress || "";
    const contactPerson = header?.contactPerson || "";
    const department = header?.department || "";
    const customerEmail = header?.customerEmail || "";
    const customerGSTIN = header?.customerGSTIN || "";
    const branchStateNumber = header?.branchStateNumber || "";

    return (
        <>
            <tr>
                <td colSpan={6} className="border text-center text-xl font-bold py-3">MILKRUN TAX INVOICE</td>
            </tr>

            <tr>
                <td colSpan={3} className="border px-2 py-1 align-top">To,</td>
                <td className="border px-2 py-1 align-top">Invoice Number :</td>
                <td colSpan={2} className="border px-2 py-1 align-top">{invoiceNumber}</td>
            </tr>

            <tr>
                <td colSpan={3} className="border px-2 py-1 align-top font-semibold break-words">{customerName}</td>
                <td className="border px-2 py-1 align-top">Invoice Date :</td>
                <td colSpan={2} className="border px-2 py-1 align-top">{invoiceDate}</td>
            </tr>

            <tr>
                <td colSpan={3} rowSpan={2} className="border px-2 py-1 align-top break-words">{customerAddress}</td>
                <td className="border px-2 py-1 align-top">Vendor Code :</td>
                <td colSpan={2} className="border px-2 py-1 align-top bg-gray-100"></td>
            </tr>

            <tr>
                <td className="border px-2 py-1 align-top">Location :</td>
                <td colSpan={2} className="border px-2 py-1 align-top bg-gray-100">{header?.location || ''}</td>
            </tr>

            <tr>
                <td className="border px-2 py-1 align-top bg-gray-100">Contact Person :</td>
                <td colSpan={2} className="border px-2 py-1 align-top">{contactPerson}</td>
                <td className="border px-2 py-1 align-top">Department :</td>
                <td colSpan={2} className="border px-2 py-1 align-top bg-gray-100">{department}</td>
            </tr>

            <tr>
                <td className="border px-2 py-1 align-top">Estimate No :</td>
                <td colSpan={2} className="border px-2 py-1 align-top"></td>
                <td className="border px-2 py-1 align-top">TML Contact E-mail :</td>
                <td colSpan={2} className="border px-2 py-1 align-top bg-gray-100 break-words">{customerEmail}</td>
            </tr>

            <tr>
                <td className="border px-2 py-1 align-top">TML GSTN No :</td>
                <td colSpan={2} className="border px-2 py-1 align-top">{customerGSTIN}</td>
                <td className="border px-2 py-1 align-top">PO Number :</td>
                <td colSpan={2} className="border px-2 py-1 align-top bg-gray-100 text-xs break-words">THIS DOCKET FEED ONLY FOR CREDIT NOTE PURPOSE</td>
            </tr>

            <tr>
                <td colSpan={3} className="border px-2 py-1 align-top">State Code : {branchStateNumber}</td>
                <td className="border px-2 py-1 align-top">SES Number :</td>
                <td colSpan={2} className="border px-2 py-1 align-top">
                    <div className="flex flex-col">
                        <input
                            value={sesNumber}
                            onChange={(e) => { setSesNumber(e.target.value); setSesError && setSesError(null); }}
                            placeholder="Type SES Number"
                            className={`w-full text-xs px-2 py-1 border rounded-sm focus:outline-none ${sesError ? 'border-red-500' : ''}`}
                        />
                        <span className={`text-xs min-h-[1rem] ${sesError ? 'text-red-500' : 'text-transparent'}`}>
                            {sesError || ''}
                        </span>
                    </div>
                </td>
            </tr>
        </>
    );
}
