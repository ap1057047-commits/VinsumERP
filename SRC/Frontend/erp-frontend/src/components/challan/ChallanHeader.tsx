import { Challan } from "@/interfaces/challan";

export default function ChallanHeader({ challan }: { challan: Challan }) {
  return (
    <table className="w-full border">
      <tbody>
        <tr>
          <td><b>Challan No</b></td>
          <td>{challan.challanNo}</td>
          <td><b>Date</b></td>
          <td>{challan.challanDate}</td>
        </tr>
        <tr>
          <td><b>Origin</b></td>
          <td>{challan.origin}</td>
          <td><b>Destination</b></td>
          <td>{challan.destination}</td>
        </tr>
        <tr>
          <td><b>Vehicle</b></td>
          <td>{challan.vehicleNo}</td>
          <td><b>Mode</b></td>
          <td>{challan.mode}</td>
        </tr>
      </tbody>
    </table>
  );
}
