import { useEffect, useState } from 'react';
import { ActionButton } from '../common/ActionButton';
import { DateInput } from '../common/DateInput';
import { SelectInput } from '../common/SelectInput';
import { BUTTON_COLOR, BUTTON_HOVER_COLOR, CARD_STYLE } from '@/constants/style.constant';
import { awbDocketAPI } from '@/lib/api';

export default function FilterBar({
  dataLoading,
  onShow,
  onExcel,
}: {
  dataLoading: boolean;
  onShow: (fromDate: string, toDate: string, branchCode: string) => void;
  onExcel: (fromDate: string, toDate: string, branchCode: string, exportToExcel: boolean) => void;
}) {
  const [branches, setBranches] = useState<Array<{ branchCode: string; branchName: string }>>([]);
  const [loading, setLoading] = useState(false);
  const [fromDate, setFromDate] = useState<string>('');
  const [toDate, setToDate] = useState<string>('');
  const [selectedBranch, setSelectedBranch] = useState<string>('');
  const [error, setError] = useState<{ fromDate?: string, toDate?: string }>({ fromDate: '', toDate: '' });

  useEffect(() => {
    const fetchBranches = async () => {
      try {
        setLoading(true);
        const res = await awbDocketAPI.getBranches();
        setBranches(res.data);
      } catch (error) {
        console.error('Failed to fetch branches:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchBranches();
  }, []);

  const handleShow = (exportToExcel = false) => {
    const newError: { fromDate?: string; toDate?: string } = {};

    if (!fromDate) {
      newError.fromDate = "From Date is required";
    }

    if (!toDate) {
      newError.toDate = "To Date is required";
    }

    // Optional: date range validation
    if (fromDate && toDate && toDate < fromDate) {
      newError.toDate = "To Date cannot be before From Date";
    }

    // If any error exists, stop execution
    if (Object.keys(newError).length > 0) {
      setError(newError);
      return;
    }

    setError({ fromDate: '', toDate: '' });

    if (!exportToExcel) {
      onShow(fromDate, toDate, selectedBranch);
    }
    else {
      onExcel(fromDate, toDate, selectedBranch, exportToExcel);
    }
  };

  return (
    <div className={`${CARD_STYLE} grid-cols-16`}>
      <div className="col-span-4">
        <DateInput
          label="From Date"
          value={fromDate}
          max={toDate}
          disabled={dataLoading}
          required
          error={error?.fromDate}
          onChange={setFromDate}
        />
      </div>

      <div className="col-span-4">
        <DateInput
          label="To Date"
          value={toDate}
          min={fromDate}
          disabled={dataLoading}
          required
          error={error?.toDate}
          onChange={setToDate}
        />
      </div>

      <div className="col-span-3">
        <SelectInput
          label="Branch"
          value={selectedBranch}
          disabled={dataLoading}
          onChange={setSelectedBranch}
          options={[
            { label: "ALL", value: "all" },
            ...(branches?.map((branch) => ({
              label: branch.branchName,
              value: branch.branchCode,
            })) || []),
          ]}
        />
      </div>

      <div className="col-span-3 flex items-center gap-2">
        <ActionButton label='Show' color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`} onClick={() => handleShow(false)} disabled={dataLoading} />
        <ActionButton label='Export to Excel' color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`} onClick={() => handleShow(true)} disabled={dataLoading} />
      </div>
    </div>
  );
}
