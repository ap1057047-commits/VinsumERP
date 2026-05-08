'use client';

import React, { useEffect, useMemo, useState } from 'react';

type ChargeRow = {
  chargeID: string;
  chargeDesc: string;     // e.g. "FREIGHT", "CGST", "SGST", "IGST", "X"
  rangeFrom: number;      // validation min
  rangeTo: number;        // validation max
  minCharge?: number;     // (kept for parity)
  amount: number;         // editable
};

type TaxTriple = {
  text: string;           // UI label e.g. "CGST: 9%, SGST: 9%"
  value: string;          // raw encoded: "CGST|9|...,...,IGST|18|..."
};

type DwbData = {
  docketNo: string;
  date: string;
  origin: string;         // "BR-Name-GSTIN"
  destination: string;    // "BR-Name-GSTIN"
  basis: string;          // "PAID - ..." or "FOD - ..."
  consignor: string;
  consignee: string;
  billing: string;
  customerGSTIN: string;  // 15 chars or ""
  productCode: string;    // selected mode value (Code)
  serviceMode: string;    // selected service value
  actualWeight: number;
  chargeableWeight: number;
  totalCharge?: number;
};

type ModeOption = { value: string; label: string; sac?: string };
type ServiceOption = { value: string; label: string };

function parseTaxPercents(encoded: string) {
  // encoded example: "CGST|9|Col|Ac,SGST|9|Col|Ac,IGST|18|Col|Ac"
  const parts = encoded.split(',');
  const get = (idx: number) => {
    const cell = parts[idx]?.split('|') ?? [];
    const desc = (cell[0] || '').toUpperCase(); // CGST / SGST / IGST / or ""
    const per = Number(cell[1] || 0);
    return { desc, per };
  };
  const t1 = get(0);
  const t2 = get(1);
  const t3 = get(2);
  return {
    cgst: [t1, t2, t3].find(t => t.desc === 'CGST')?.per ?? 0,
    sgst: [t1, t2, t3].find(t => t.desc === 'SGST')?.per ?? 0,
    igst: [t1, t2, t3].find(t => t.desc === 'IGST')?.per ?? 0,
  };
}

function currency(n: number) {
  if (!Number.isFinite(n)) return '';
  return n.toLocaleString('en-IN', { maximumFractionDigits: 0 });
}

export default function Add1019Page() {
  // ---------- UI State ----------
  const [message, setMessage] = useState<string>('');
  const [pendingVisible, setPendingVisible] = useState<boolean>(false);
  const [dwbVisible, setDwbVisible] = useState<boolean>(false);
  const [isUpdateEnabled, setIsUpdateEnabled] = useState<boolean>(false);

  const [docketSearch, setDocketSearch] = useState<string>('');
  const [dwb, setDwb] = useState<DwbData | null>(null);

  const [modes, setModes] = useState<ModeOption[]>([]);
  const [services, setServices] = useState<ServiceOption[]>([]);
  const [selectedMode, setSelectedMode] = useState<string>('');
  const [selectedService, setSelectedService] = useState<string>('');

  const [taxOptions, setTaxOptions] = useState<TaxTriple[]>([]);
  const [selectedTaxValue, setSelectedTaxValue] = useState<string>('');

  const [ratePerKg, setRatePerKg] = useState<number>(0);
  const [grid, setGrid] = useState<ChargeRow[]>([]);
  const [total, setTotal] = useState<number>(0);

  // ---------- Effects: initial ----------
  useEffect(() => {
    setMessage('');
    setPendingVisible(false);
    setDwbVisible(false);
    setIsUpdateEnabled(false);

    // TODO: wire to your API
    // 1) fetch pending grid (if needed)
    // 2) pre-load modes
    (async () => {
      // Example static data (replace with fetch to /api/modes)
      setModes([
        { value: 'AIR', label: 'AIR - AIR EXPRESS - 996511', sac: '996511' },
        { value: 'SUR', label: 'SUR - SURFACE - 996791', sac: '996791' },
      ]);
    })();
  }, []);

  // ---------- Helpers ----------
  const taxPercents = useMemo(() => parseTaxPercents(selectedTaxValue || ',,'), [selectedTaxValue]);

  const calculateTotals = useMemo(() => {
    return () => {
      if (!selectedTaxValue) {
        setMessage('Please Select Taxes Applicable !');
        return;
      }
      let runningTotal = 0;
      let baseTotal = 0;

      // compute freight and base non-tax rows first
      const nextGrid = grid.map(row => {
        if (row.chargeDesc.toUpperCase() === 'FREIGHT' && ratePerKg > 0 && (dwb?.chargeableWeight ?? 0) > 0) {
          const result = Math.round((dwb?.chargeableWeight || 0) * ratePerKg);
          runningTotal += result;
          baseTotal += result;
          return { ...row, amount: result };
        }
        if (!['CGST', 'SGST', 'IGST'].includes(row.chargeDesc.toUpperCase())) {
          // validate range
          if (row.amount < row.rangeFrom || row.amount > row.rangeTo) {
            setMessage('Validation : Min range should be greate than rangefrom');
            throw new Error('range'); // bail out
          }
          runningTotal += Math.round(row.amount);
          baseTotal += Math.round(row.amount);
          return row;
        }
        return row;
      });

      // then compute taxes based on baseTotal
      const afterTaxGrid = nextGrid.map(row => {
        const cd = row.chargeDesc.toUpperCase();
        if (cd === 'CGST') {
          const amt = Math.round((baseTotal * taxPercents.cgst) / 100);
          runningTotal += amt;
          return { ...row, amount: amt };
        }
        if (cd === 'SGST') {
          const amt = Math.round((baseTotal * taxPercents.sgst) / 100);
          runningTotal += amt;
          return { ...row, amount: amt };
        }
        if (cd === 'IGST') {
          const amt = Math.round((baseTotal * taxPercents.igst) / 100);
          runningTotal += amt;
          return { ...row, amount: amt };
        }
        return row;
      });

      setGrid(afterTaxGrid);
      setTotal(runningTotal);
      setMessage('');
    };
  }, [grid, ratePerKg, dwb?.chargeableWeight, taxPercents, selectedTaxValue]);

  // Recalculate on key fields change
  useEffect(() => {
    if (!selectedTaxValue) return;
    try {
      calculateTotals();
    } catch {
      /* message already set */
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [ratePerKg, selectedTaxValue, dwb?.chargeableWeight]);

  // ---------- UI Actions ----------
  const onSearch = async () => {
    setMessage('');
    if (!docketSearch || docketSearch.trim().length < 8) {
      setMessage('Validation : Please Check Docket No !');
      return;
    }

    // TODO: call your API: /api/dwb?docket=xxxx
    // Below is mocked data that mirrors your server fill.
    const found: DwbData = {
      docketNo: docketSearch.trim(),
      date: '01 Oct 2025',
      origin: 'MUM - Mumbai - 27ABCDE1234F1Z5',
      destination: 'DEL - Delhi - 07ABCDE1234F1Z1',
      basis: 'PAID - Paid Basis',
      consignor: 'Shipper Name',
      consignee: 'Consignee Name',
      billing: 'Billing Customer',
      customerGSTIN: '27ABCDE1234F1Z5', // try "" to simulate unregistered
      productCode: 'SUR',
      serviceMode: 'STANDARD',
      actualWeight: 120,
      chargeableWeight: 135,
      totalCharge: 0,
    };

    // Mock grid rows similar to ChargesMaster (editable "Value")
    const rows: ChargeRow[] = [
      { chargeID: '1', chargeDesc: 'FREIGHT', rangeFrom: 0, rangeTo: 999999, minCharge: 0, amount: 0 },
      { chargeID: '2', chargeDesc: 'FUEL SURCHARGE', rangeFrom: 0, rangeTo: 999999, minCharge: 0, amount: 0 },
      { chargeID: '3', chargeDesc: 'CGST', rangeFrom: 0, rangeTo: 999999, minCharge: 0, amount: 0 },
      { chargeID: '4', chargeDesc: 'SGST', rangeFrom: 0, rangeTo: 999999, minCharge: 0, amount: 0 },
      { chargeID: '5', chargeDesc: 'IGST', rangeFrom: 0, rangeTo: 999999, minCharge: 0, amount: 0 },
    ];

    setDwb(found);
    setSelectedMode(found.productCode);
    setSelectedService(found.serviceMode);
    setRatePerKg(0);
    setGrid(rows);
    setDwbVisible(true);
    setIsUpdateEnabled(true);

    // load services for the selected mode
    await loadServices(found.productCode);

    // load taxes (server in your code uses complex rules; you can return the pre-filtered set)
    await loadTaxes(found.productCode, found.customerGSTIN, found.origin, found.destination, found.basis);
  };

  const loadServices = async (mode: string) => {
    // TODO: replace with /api/services?mode=MODE
    const svc: ServiceOption[] = [
      { value: 'STANDARD', label: 'STANDARD' },
      { value: 'EXPRESS', label: 'EXPRESS' },
    ];
    setServices(svc);
  };

  const loadTaxes = async (_mode: string, _custGSTIN: string, _origin: string, _dest: string, _basis: string) => {
    // TODO: replace with /api/taxes?... (server should already filter based on your fillTax logic)
    const demo: TaxTriple[] = [
      {
        text: 'CGST: 9%, SGST: 9%',
        value: 'CGST|9|Col|Ac,SGST|9|Col|Ac,IGST|0|Col|Ac',
      },
      {
        text: 'IGST: 18%',
        value: 'CGST|0|Col|Ac,SGST|0|Col|Ac,IGST|18|Col|Ac',
      },
      {
        text: '0 %',
        value: 'CGST|0|Col|Ac,SGST|0|Col|Ac,IGST|0|Col|Ac',
      },
    ];
    setTaxOptions(demo);
    setSelectedTaxValue(''); // force user to choose like WebForms
  };

  const onModeChange = async (val: string) => {
    setSelectedMode(val);
    setSelectedService('');
    await loadServices(val);
    // when mode changes, taxes should be recalculated server-side (SAC based)
    await loadTaxes(val, dwb?.customerGSTIN || '', dwb?.origin || '', dwb?.destination || '', dwb?.basis || '');
  };

  const onServiceChange = (val: string) => {
    setSelectedService(val);
  };

  const onTaxChange = (val: string) => {
    setSelectedTaxValue(val);
    // totals auto-recompute by effect
  };

  const onGridAmountChange = (rowIdx: number, value: string) => {
    const n = value === '' ? 0 : Number(value);
    if (!Number.isFinite(n)) return;
    setGrid(prev => {
      const next = [...prev];
      next[rowIdx] = { ...next[rowIdx], amount: n };
      return next;
    });
  };

  const onUpdateFreight = async () => {
    setMessage('');
    // Front validations (mirroring WebForms)
    if (!dwb?.docketNo) {
      setMessage('Validation : Please search Docket First !');
      return;
    }
    if (!selectedMode) {
      setMessage('Validation : Please Select DWB Mode !');
      return;
    }
    if (!selectedService) {
      setMessage('Validation : Please Select Service Type !');
      return;
    }
    if (!selectedTaxValue) {
      setMessage('Validation : Please Select Tax !');
      return;
    }
    if (!dwb.chargeableWeight) {
      setMessage('Validation : Please Fill Charge Weight !');
      return;
    }
    if (!Number.isFinite(ratePerKg)) {
      setMessage('Validation : Please Enter rate !');
      return;
    }
    // Validate ranges for non-tax rows
    for (const row of grid) {
      if (!['CGST', 'SGST', 'IGST'].includes(row.chargeDesc.toUpperCase())) {
        if (row.amount < row.rangeFrom || row.amount > row.rangeTo) {
          setMessage('Validation : Please Fill Right Freight !');
          return;
        }
      }
    }

    // Compute final total (ensure sync)
    try {
      calculateTotals();
    } catch {
      return;
    }

    // TODO: call your API /api/dwb/update with:
    // - DwbID/DocketNo
    // - Mode, ServiceType, RatePerKg, CHG Weight
    // - Grid rows with ChargeID, ChargeType, ChargeAmount
    // - TOTAL_CHARGE (total)
    alert('Docket Updated Successfully ! (mock)\n\nTotal: ' + currency(total));
    // Optionally reset:
    // window.location.href = '/add-1019';
  };

  // ---------- Render ----------
  return (
    <div style={{ padding: 16 }}>
      <table className="tbl xGrid" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <tbody>
          <tr className="tblheader">
            <td colSpan={6} style={{ fontWeight: 700, textAlign: 'center', padding: 8, border: '1px solid #ddd' }}>
              DWB UPDATION (MANUAL RATES)
            </td>
          </tr>
        </tbody>
      </table>

      <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginTop: 12 }}>
        <div
          id="divMsg"
          style={{ backgroundColor: 'yellow', flex: 1, padding: 8, minHeight: 32 }}
          dangerouslySetInnerHTML={{ __html: message }}
        />
        <button
          className="btn btn-clear"
          onClick={() => {
            // simulate reload
            window.location.href = '/add-1019';
          }}
        >
          Reload
        </button>
      </div>

      <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginTop: 12 }}>
        <label style={{ width: 80 }}>DWB No:</label>
        <input
          value={docketSearch}
          onChange={e => setDocketSearch(e.target.value.replace(/\D/g, '').slice(0, 8))}
          style={{ width: 150 }}
          placeholder="########"
        />
        <button className="btn btn-report" onClick={onSearch}>
          Search Docket
        </button>
      </div>

      {dwbVisible && dwb && (
        <div style={{ marginTop: 16, border: '1px solid #ddd', padding: 8 }}>
          <table className="tbl" style={{ width: '100%' }}>
            <tbody>
              <tr>
                <td>DWBNo</td>
                <td><input readOnly value={dwb.docketNo} /></td>
                <td>Date</td>
                <td><input readOnly value={dwb.date} /></td>
                <td>From</td>
                <td><input readOnly value={dwb.origin} /></td>
                <td>To</td>
                <td><input readOnly value={dwb.destination} /></td>
              </tr>
              <tr>
                <td>Basis</td>
                <td><input readOnly value={dwb.basis} /></td>
                <td>Consignor</td>
                <td><input readOnly value={dwb.consignor} /></td>
                <td>Consignee</td>
                <td><input readOnly value={dwb.consignee} /></td>
                <td>Billing Party</td>
                <td><input readOnly value={dwb.billing} /></td>
              </tr>
              <tr>
                <td>Mode</td>
                <td>
                  <select value={selectedMode} onChange={e => onModeChange(e.target.value)}>
                    <option value="">[Select]</option>
                    {modes.map(m => (
                      <option key={m.value} value={m.value}>{m.label}</option>
                    ))}
                  </select>
                </td>
                <td>Service Mode</td>
                <td>
                  <select value={selectedService} onChange={e => onServiceChange(e.target.value)}>
                    <option value="">[Select]</option>
                    {services.map(s => (
                      <option key={s.value} value={s.value}>{s.label}</option>
                    ))}
                  </select>
                </td>
                <td>Taxes Applicable %</td>
                <td>
                  <select value={selectedTaxValue} onChange={e => onTaxChange(e.target.value)} style={{ width: 300 }}>
                    <option value="">[Select]</option>
                    {taxOptions.map((t, i) => (
                      <option key={i} value={t.value}>{t.text}</option>
                    ))}
                  </select>
                </td>
                <td>Customer GSTIN</td>
                <td><input readOnly value={dwb.customerGSTIN} /></td>
              </tr>
              <tr>
                <td>ActWeight</td>
                <td><input readOnly value={dwb.actualWeight} /></td>
                <td>CHGWeight</td>
                <td><input readOnly value={dwb.chargeableWeight} /></td>
                <td>Rate</td>
                <td colSpan={3}>
                  <input
                    inputMode="decimal"
                    value={Number.isFinite(ratePerKg) ? String(ratePerKg) : ''}
                    onChange={(e) => {
                      const v = e.target.value;
                      if (v === '' || /^\d*\.?\d{0,2}$/.test(v)) {
                        setRatePerKg(v === '' ? 0 : Number(v));
                      }
                    }}
                  />
                </td>
              </tr>
            </tbody>
          </table>

          {/* Charges grid */}
          <div style={{ marginTop: 12 }}>
            <table className="GridViewTableCss" style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr>
                  <th style={{ textAlign: 'left', borderBottom: '1px solid #ddd', padding: 6 }}>ChargeDesc</th>
                  <th style={{ textAlign: 'left', borderBottom: '1px solid #ddd', padding: 6 }}>Value</th>
                </tr>
              </thead>
              <tbody>
                {grid.map((row, idx) => (
                  <tr key={row.chargeID}>
                    <td style={{ padding: 6 }}>{row.chargeDesc}</td>
                    <td style={{ padding: 6 }}>
                      <input
                        value={row.amount}
                        onChange={e => onGridAmountChange(idx, e.target.value)}
                        onBlur={() => {
                          // re-validate and recompute on blur
                          try {
                            calculateTotals();
                          } catch {/* message already set */}
                        }}
                        disabled={row.chargeDesc.toUpperCase() === 'CGST' ||
                                  row.chargeDesc.toUpperCase() === 'SGST' ||
                                  row.chargeDesc.toUpperCase() === 'IGST'}
                      />
                      <div style={{ fontSize: 12, opacity: 0.6 }}>
                        Range: {row.rangeFrom} – {row.rangeTo}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {/* Total + Update */}
          <div style={{ display: 'flex', alignItems: 'center', gap: 12, marginTop: 12 }}>
            <div>
              <div style={{ fontWeight: 600 }}>TOTAL:</div>
              <input readOnly value={currency(total)} />
            </div>
            <button className="btn-save" disabled={!isUpdateEnabled} onClick={onUpdateFreight}>
              Freight Update
            </button>
          </div>
        </div>
      )}

      {/* Pending section (optional) */}
      {pendingVisible && (
        <div style={{ marginTop: 24 }}>
          <div style={{ background: 'crimson', color: 'white', padding: 8, textAlign: 'center', fontWeight: 700 }}>
            DWB Pending for Updation
          </div>
          {/* TODO: plug GridView1 equivalent */}
        </div>
      )}
    </div>
  );
}
