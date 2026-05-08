export default function PartChallanForm() {
  const cell = "border border-red-600 px-2 py-2 text-sm";

  return (
    <table className="w-full border-collapse border border-red-600 mb-2">
      <tbody>
        <tr>
          <td className={cell}>Date:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>16/Dec/2025</option>
            </select>
          </td>

          <td className={cell}>To Branch:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>[Select]</option>
            </select>
          </td>

          <td className={cell}>Mode:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>ROAD</option>
              <option>TRAIN</option>
              <option>AIR</option>
            </select>
          </td>

          <td className={cell}>Vehicle / Train / Flt No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>
        </tr>

        <tr>
          <td className={cell}>Seal No.</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Docket No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>
            <button className="bg-cyan-400 hover:bg-cyan-500 text-white px-4 py-2 rounded">
              Search Docket
            </button>
          </td>

          <td className={cell}>
            <div className="flex items-center gap-2">
              <div className="w-10 h-4 bg-orange-500" />
              <span className="text-xs">* Eway Bill Expired</span>
            </div>
          </td>

          <td className={cell}>Remark:</td>
          <td className={cell} colSpan={2}>
            <input className="border px-2 py-1 w-full" />
          </td>
        </tr>

        <tr>
          <td className={cell} colSpan={4}>
            Please fill below detail to Start Sim base Tracking (Fleetx)
            <span className="text-red-600 font-semibold ml-2">
              Note:- BSNL's SIM will not be tracked
            </span>
          </td>

          <td className={cell}>Kanta Weight</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Truck Dispatch No. -</td>
          <td className={cell}></td>
        </tr>

        <tr>
          <td className={cell}>Driver Mob. No.</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Network</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>Select</option>
              <option>AIRTEL</option>
              <option>JIO</option>
              <option>VODAFONE</option>
            </select>
          </td>

          <td className={cell}>Expiry Date</td>
          <td className={cell}>
            <input type="date" className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Till Time</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>Select</option>
              <option>10 AM</option>
              <option>06 PM</option>
            </select>
          </td>
        </tr>
      </tbody>
    </table>
  );
}
