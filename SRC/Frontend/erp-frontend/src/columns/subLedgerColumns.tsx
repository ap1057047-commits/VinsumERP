// subLedgerColumns.ts
import { TableColumn } from "@/interfaces/table";
import { SubLedger } from "@/interfaces/subLedger";

export const subLedgerColumns = (
  rows: SubLedger[],
  setRows: React.Dispatch<React.SetStateAction<SubLedger[]>>
): TableColumn<SubLedger>[] => {
  const updateRow = (index: number, row: SubLedger) => {
    const copy = [...rows];
    copy[index] = row;
    setRows(copy);
  };

  return [
    {
      key: "SUB_LEDGER_TYPE",
      header: "Sub Ledger Type",
      render: (_value, row, index) => (
        <input
          className="w-full h-6 text-[11px] px-1 border border-blue-500 rounded"
          value={row.SUB_LEDGER_TYPE}
          onChange={(e) =>
            updateRow(index!, { ...row, SUB_LEDGER_TYPE: e.target.value.toUpperCase() })
          }
        />
      ),
    },
    {
      key: "SUB_LEDGER_TYPE_DESC",
      header: "Sub Ledger Type Desc",
      render: (_value, row, index) => (
        <input
          className="w-full h-6 text-[11px] px-1 border border-blue-500 rounded"
          value={row.SUB_LEDGER_TYPE_DESC}
          onChange={(e) =>
            updateRow(index!, { ...row, SUB_LEDGER_TYPE_DESC: e.target.value.toUpperCase() })
          }
        />
      ),
    },
    {
      key: "STATUS",
      header: "Status",
      render: (_value, row, index) => (
        <select
          className="w-full h-6 text-[11px] px-1 border border-blue-500 rounded"
          value={row.STATUS}
          onChange={(e) =>
            updateRow(index!, {
              ...row,
              STATUS: e.target.value as any,
            })
          }
        >
          <option value="">Select</option>
          <option value="ACTIVE">ACTIVE</option>
          <option value="INACTIVE">INACTIVE</option>
        </select>
      ),
    },
    {
      key: "UPDATE_BY",
      header: "Last Update User",
      render: (value) => value ?? "-",
    },
    {
      key: "Update_Date",
      header: "Last Update Date",
      render: (value) => value ?? "-",
    },
  ];
};
