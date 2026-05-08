export default function PickupForm() {
  const cell = "border border-red-600 px-2 py-2 text-sm";

  return (
    <table className="w-full border-collapse border border-red-600 mb-3">
      <tbody>
        <tr>
          <td className={cell}>Pickup Date:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>[Select]</option>
            </select>
          </td>

          <td className={cell}>Vehicle_Type:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>[Select]</option>
              <option>Market</option>
              <option>Vendor</option>
              <option>Own</option>
            </select>
          </td>

          <td className={cell}>Vehicle No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full bg-gray-100" />
          </td>

          <td className={cell}>Cons. E-Way Bill:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Docket No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>
            <button className="bg-cyan-400 hover:bg-cyan-500 text-white px-4 py-2 rounded">
              Search Docket No
            </button>
          </td>
        </tr>

        <tr>
          <td className={cell}>
            Location <br />(Touching):
          </td>
          <td className={cell} colSpan={2}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Opening Km.:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Closing Km.:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Kilometer:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full bg-gray-100" />
          </td>

          <td className={cell}>TCS / Fleet NO:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>Select</option>
            </select>
          </td>
        </tr>

        <tr>
          <td className={cell}>Remark:</td>
          <td className={cell} colSpan={9}>
            <input className="border px-2 py-1 w-full" />
          </td>
        </tr>
      </tbody>
    </table>
  );
}
