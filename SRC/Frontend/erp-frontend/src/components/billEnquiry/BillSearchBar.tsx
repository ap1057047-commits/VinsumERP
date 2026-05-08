import { data } from "jquery";
import { ActionButton } from "../common/ActionButton";
import { TextInput } from "../common/TextInput";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

interface Props {
  dataLoading: boolean;
  billNo: string;
  onChange: (v: string) => void;
  onSearch: () => void;
  onClear: () => void;
  error: string | null;
}

export default function BillSearchForm({
  dataLoading,
  billNo,
  onChange,
  onSearch,
  onClear,
  error,
}: Props) {
  return (
    <div className={`${CARD_STYLE} grid-cols-12`}>
      <div className="col-span-3">
        <TextInput
          label="Bill No"
          value={billNo}
          onChange={onChange}
          required
          disabled={dataLoading}
          error={error}
          placeholder="Enter bill no."
        />
      </div>

      <div className="col-span-3 flex items-center gap-2">
        <ActionButton
          label="Search"
          color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
          onClick={onSearch}
          loading={dataLoading}
        />
        <ActionButton
          label="Clear"
          color={`${BUTTON_COLOR.CLEAR} ${BUTTON_HOVER_COLOR.CLEAR}`}
          onClick={onClear}
          loading={dataLoading}
        />
      </div>
    </div>
  );
}
