// interfaces/table.ts
export type SortDirection = "asc" | "desc" | null;

export interface TableColumn<T> {
  key: keyof T;
  header: string;
  sortable?: boolean;
  filterable?: boolean;
  width?: string;
  align?: "left" | "center" | "right";
  render?: (value: any, row: T, rowIndex?: number) => React.ReactNode;
}
