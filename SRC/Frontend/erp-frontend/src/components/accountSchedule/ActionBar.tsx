import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";
import { ActionButton } from "../common/ActionButton";

export default function ActionBar(
  { onSubmit,loading }: { onSubmit: () => void,loading?: boolean },
) {
  return (
    <div className="flex justify-end gap-3">
      <ActionButton
        label="Submit"
        color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
        onClick={onSubmit}
        disabled={loading}
      />
      <ActionButton
        label="Reload"
        color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
        onClick={() => location.reload()}
        disabled={loading}
      />
    </div>
  );
}
