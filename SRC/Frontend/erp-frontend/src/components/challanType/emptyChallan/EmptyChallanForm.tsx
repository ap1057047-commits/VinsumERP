import { commonAPI } from "@/lib/api";
import { useState } from "react";
import { useSelector } from "react-redux";

export default function EmptyChallanForm({
  vehicles,
  branches,
}: {
  vehicles: { vehicleNo: string }[];
  branches: string[];
}) {
  const [fleets, setFleets] = useState<string[]>([]);

  const selectedBranch = useSelector((state: any) => state.auth.selectedBranch);
  
  const fetchFleets = async (vehicleNo: string) =>{
    try{
      const result = await commonAPI.getFleetNumbers(vehicleNo, selectedBranch);
      setFleets(result.data || []);
    }catch(error){
      console.error("Failed to fetch fleets:", error);
      setFleets([]);
    }
  }
  const cell = "border px-2 py-2 text-sm";

  return (
    <table className="w-full border-collapse border mt-2">
      <tbody>
        <tr>
          <td className={cell}>Vehicle No:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm" onChange={(e) => fetchFleets(e.target.value)}> 
              <option>Nothing-Selected</option>
              {vehicles.map((v,idx) => (
                <option key={idx} value={v.vehicleNo}>{v.vehicleNo}</option>
              ))} 
            </select>
          </td>

          <td className={cell}>Fleet No</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>[Select]</option>
              {fleets.map((f) => (
                <option key={f}>{f}</option>
              ))}
            </select>
          </td>

          <td className={cell}>From Branch:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              {branches.map((b) => (
                <option key={b}>{b}</option>
              ))}
            </select>
          </td>

          <td className={cell}>To Branch:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>Select</option>
              {branches.map((b) => (
                <option key={b}>{b}</option>
              ))}
            </select>
          </td>

          <td className={cell}>
            {/* Buttons injected by ActionBar */}
          </td>
        </tr>

        <tr>
          <td className={cell}>Remarks:</td>
          <td className={cell} colSpan={7}>
            <input
              className="border px-2 py-1 w-full text-sm"
              placeholder="Enter remarks"
            />
          </td>
        </tr>
      </tbody>
    </table>
  );
}
