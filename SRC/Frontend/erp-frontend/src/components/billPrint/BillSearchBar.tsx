import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { ActionButton } from "../common/ActionButton";
import { TextInput } from "../common/TextInput";
import { RadioInput } from "../common/RadioInput";

interface Props {
  billNo: string;
  setBillNo: (v: string) => void;
  type: string;
  setType: (v: string) => void;
  onSearch: () => void;
  dataLoading?: boolean;
  error?: string | null;
}

export default function BillSearchBar({
  billNo,
  setBillNo,
  type,
  setType,
  onSearch,
  dataLoading = false,
  error,
}: Props) {
  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      {/* Left: Radio Group */}
      <div className="col-span-6 flex items-center gap-6 border border-gray-300 rounded-md px-4 py-3 bg-white">
        <RadioInput
          label="Only Docket"
          value="OD"
          checked={type === "OD"}
          onChange={setType}
          disabled={dataLoading}
          name="billType"
        />
        <RadioInput
          label="Docket with Invoice"
          value="DWI"
          checked={type === "DWI"}
          onChange={setType}
          disabled={dataLoading}
          name="billType"
        />
        <RadioInput
          label="Docket with Pkgs"
          value="DWP"
          checked={type === "DWP"}
          onChange={setType}
          disabled={dataLoading}
          name="billType"
        />
      </div>

      {/* Right: Bill No + Search */}
      <div className="col-span-4 flex items-end gap-2">
        <div className="flex-1">
          <TextInput
            label="Bill No."
            onChange={setBillNo}
            required
            disabled={dataLoading}
            value={billNo}
            error={error}
            placeholder="Enter bill no."
          />
        </div>
        <div className="pb-6">
          <ActionButton
            label="Search"
            color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
            onClick={onSearch}
            loading={dataLoading}
          />
        </div>
      </div>
    </div>
  );
}
