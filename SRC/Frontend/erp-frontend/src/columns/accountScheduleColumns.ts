// accountScheduleColumns.ts
import { TableColumn } from "@/interfaces/table";
import { AccountSchedule } from "@/interfaces/accountSchedule";

export const accountScheduleColumns: TableColumn<AccountSchedule>[] = [
  {
    key: "SCHEDULE_CODE",
    header: "Schedule Code",
  },
  {
    key: "SCHEDULE_DESC",
    header: "Schedule Name",
  },
  {
    key: "Update_User",
    header: "Last Update User",
  },
  {
    key: "Update_Date",
    header: "Last Update Date",
  },
];
