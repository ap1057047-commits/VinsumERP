export default function BillHeader() {
  return (
    <table className="w-full border border-collapse table-fixed">
      <tbody>
        <tr>
          {/* Logo Cell */}
          <td
            rowSpan={5}
            className="border w-72 align-middle p-2"
          >
            {/* Fixed-size wrapper prevents layout jump */}
            <div
              style={{
                width: "260px",
                height: "120px",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                margin: "0 auto",
              }}
            >
              <img
                src="/VinsumLogo.png"
                alt="Vinsum Axpress"
                style={{
                  maxWidth: "100%",
                  maxHeight: "100%",
                  objectFit: "contain",
                  display: "block",
                }}
              />
            </div>
          </td>

          <td className="border text-lg font-bold text-center">
            Vinsum Axpress India Pvt. Ltd.
          </td>
        </tr>

        <tr>
          <td className="border text-center">
            Registered Office : Gurgaon
          </td>
        </tr>

        <tr>
          <td className="border text-center">
            Regional Office : Pune
          </td>
        </tr>

        <tr>
          <td className="border text-center">
            Phone No : 0124-4382628
          </td>
        </tr>

        <tr>
          <td className="border text-center">
            billing.scm@vinsumaxpress.com
          </td>
        </tr>
      </tbody>
    </table>
  );
}
