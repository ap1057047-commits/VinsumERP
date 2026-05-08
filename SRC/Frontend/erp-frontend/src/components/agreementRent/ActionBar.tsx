export default function ActionBar({
  branches,
  rentIds,
  form,
  onBranchChange,
  onRentChange,
  onSubmit,
}: any) {
  return (
    <table className="tbl">
      <tr>
        <td>Branch Code :</td>
        <td>
          <select
            className="in-fx250"
            value={form.branch}
            onChange={(e) => onBranchChange(e.target.value)}
          >
            <option value="">Select</option>
            {branches.map((b: string) => (
              <option key={b}>{b}</option>
            ))}
          </select>
        </td>

        <td>RENT ID :</td>
        <td>
          <select
            className="in-fx250"
            value={form.rentId}
            onChange={(e) => onRentChange(e.target.value)}
          >
            <option value="">Select</option>
            {rentIds.map((r: string) => (
              <option key={r}>{r}</option>
            ))}
          </select>
        </td>

        <td>
          <button className="btn btn-save" onClick={onSubmit}>
            Submit
          </button>
        </td>

        <td>
          <button className="btn btn-clear" onClick={() => location.reload()}>
            Reload
          </button>
        </td>
      </tr>
    </table>
  );
}
