// flowActionColumns.ts
import { TableColumn } from "@/interfaces/table";
import { BillFlowRow } from "@/interfaces/billFlow";

// export const flowActionColumns: TableColumn<BillFlowRow>[] = [
//   {
//     key: "invoicE_NO", // dummy key just to satisfy typing
//     header: "Sr. No",
//     render: (_value, _row, index?: number) => (
//       <div className="flex items-center gap-2">
//         <input type="checkbox" />
//         <span>{(index ?? 0) + 1}</span>
//       </div>
//     ),
//   },
//   {
//     key: "invoicE_NO",
//     header: "INVOICE NO",
//   },
//   {
//     key: "invoicE_DATE",
//     header: "INVOICE DATE",
//   },
//   {
//     key: "customeR_NAME",
//     header: "CUSTOMER NAME",
//   },
//   {
//     key: "totaL_AMOUNT",
//     header: "TOTAL AMOUNT",
//     align: "right",
//     render: (value) => Number(value).toFixed(2),
//   },
//   {
//     key: "floW_ACTION_TAKEN", // virtual key
//     header: "FLOW ACTION TAKEN",
//     render: () => (
//       <textarea
//         className="border w-full text-sm px-1"
//         rows={2}
//       />
//     ),
//   },
//   {
//     key: "actioN_DATE", // virtual key
//     header: "ACTION DATE",
//     render: () => (
//         <input
//             className="border w-28 px-1 text-sm"
//             placeholder="DD-MM-YY"
//             type="date"
//         />
//     ),
//   },
//   {
//     key: "neW_FLOW_DATE", // virtual key
//     header: "NEW FLOW DATE",
//     render: () => (
//       <input
//         className="border w-28 px-1 text-sm"
//         placeholder="DD-MM-YY"
//       />
//     ),
//   },
//   {
//     key: "remarks", // virtual key
//     header: "REMARKS",
//     render: () => (
//       <textarea
//         className="border w-full text-sm px-1"
//         rows={2}
//       />
//     ),
//   },
//   {
//     key: "status", // virtual key
//     header: "STATUS",
//     render: () => (
//       <select className="border px-1 py-1 text-sm">
//         <option value="">Select</option>
//         <option value="OPEN">OPEN</option>
//         <option value="CLOSE">CLOSE</option>
//       </select>
//     ),
//   },
// ];

export const flowActionDisplayColumns: TableColumn<BillFlowRow>[] = [
  {
    key: "invoicE_NO", // dummy key just to satisfy typing
    header: "Sr. No",
    sortable: true
  },
  {
    key: "invoicE_NO",
    header: "INVOICE NO",
    sortable: true
  },
  {
    key: "invoicE_DATE",
    header: "INVOICE DATE",
    sortable: true
  },
  {
    key: "customeR_NAME",
    header: "CUSTOMER NAME",
    sortable: true
  },
  {
    key: "totaL_AMOUNT",
    header: "TOTAL AMOUNT",
    sortable: true,
  },
  {
    key: "floW_ACTION_TAKEN", // virtual key
    header: "FLOW ACTION TAKEN",
    sortable: true
  },
  {
    key: "actioN_DATE", // virtual key
    header: "ACTION DATE",
    sortable: true
  },
  {
    key: "neW_FLOW_DATE", // virtual key
    header: "NEW FLOW DATE",
    sortable: true
  },
  {
    key: "remarks", // virtual key
    header: "REMARKS",
    sortable: true
  },
  {
    key: "status", // virtual key
    header: "STATUS",
    sortable: true
  },
];

