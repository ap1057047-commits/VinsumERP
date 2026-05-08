import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";
import { ActionButton } from "../common/ActionButton";
import { TextInput } from "../common/TextInput";

export default function SearchBar({ error, onChange, challanNo, dataLoading, onSearch }: { error: string | null, onChange: (v: string) => void, challanNo: string, dataLoading: boolean, onSearch: () => void }) {
  return (
    <div className="border border-gray-400 p-2 mb-2 flex items-center gap-4">
      <TextInput
        label="Challan No:"
        value={challanNo}
        onChange={onChange}
        required
        disabled={dataLoading}
        error={error}
        placeholder="Enter Challan No"
      />
      <div className="col-span-1">
        <ActionButton label='Search Challan' color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`} onClick={onSearch} disabled={dataLoading} />
      </div>
    </div>
  );
}
