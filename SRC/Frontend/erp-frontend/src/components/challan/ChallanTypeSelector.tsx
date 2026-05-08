import { CARD_STYLE } from "@/constants/style.constant";
import { SelectInput } from "../common/SelectInput";

const challanTypeOptions = [
  { label: "Select Challan Type", value: "" },
  { label: "Long Route Challan", value: "RC" },
  { label: "Pickup Challan", value: "PC" },
  { label: "Local B2B Challan", value: "LC" },
  { label: "Supplementary Challan", value: "SC" },
  { label: "Long Route Part Challan", value: "LRPC" },
  { label: "Empty Challan", value: "EMPTY" },
];

export default function ChallanTypeSelector({
  selectedType,
  onChange,
}: {
  selectedType: string;
  onChange: (value: string) => void;
}) {
  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-4">
        <SelectInput
          label="Challan Type"
          value={selectedType}
          onChange={onChange}
          options={challanTypeOptions}
        />
      </div>
    </div>
  );
}
