import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";

export default function InvoiceTable({ items }: { items: any[] }) {
    const columns: TableColumn<any>[] = [
        { key: "sno" as any, header: "S NO", align: "center", render: (_v, _r, idx) => idx! + 1 },
        { key: "lrNo" as any, header: "LR NUMBER", render: (v, r) => r.lR_NO ?? r.lrNo ?? "" },
        { key: "date" as any, header: "LR DATE", render: (v, r) => r.date ?? "" },
        { key: "box" as any, header: "BOX", render: (v, r) => r.box ?? "" },
        { key: "from" as any, header: "FROM", render: (v, r) => r.from ?? "" },
        { key: "destination" as any, header: "DESTINATION", render: (v, r) => r.destination ?? "" },
        { key: "descp" as any, header: "DESCRIPTION", render: (v, r) => r.descp ?? r.description ?? "" },
        {
            key: "vehicle" as any,
            header: "VEHICLE NO",
            render: (v, r) => (
                <input defaultValue={r.vehicle ?? r.vehicleNo ?? ""} className="border-none w-24" />
            ),
        },
        { key: "vehicleType" as any, header: "TYPE", render: (v, r) => r.vehiclE_TYPE ?? r.vehicleType ?? "", align: 'center' },
        { key: "rate" as any, header: "RATE", render: (v, r) => r.rate ?? "", align: "right" },
        { key: "freight" as any, header: "FREIGHT", render: (v, r) => r.freight ?? "", align: "right" },
        { key: "dwbChg" as any, header: "DWB", render: (v, r) => r.dwB_CHG ?? r.dwbChg ?? "", align: "right" },
        { key: "collHalting" as any, header: "COLL", render: (v, r) => r.colL_PT_HAL ?? r.collHalting ?? "", align: "right" },
        { key: "delHalting" as any, header: "DEL", render: (v, r) => r.delI_PT_HAL ?? r.delHalting ?? "", align: "right" },
        { key: "total" as any, header: "AMOUNT", render: (v, r) => r.total ?? r.amount ?? "", align: "right" },
    ];

    return (
        <div className="mt-2">
            <GenericTable<any>
                columns={columns}
                data={items || []}
                enablePagination={false}
                showSerialNumber={false}
            />
        </div>
    );
}
