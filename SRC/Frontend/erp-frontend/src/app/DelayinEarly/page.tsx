
'use client';

import React, { useState, useEffect } from "react";
import Select from "react-select";

interface DropdownItem {
  value: string;
  text: string;
}


interface OptionType {
  value: string;
  label: string;
}



export default function DelayinEarlyPage() {

  const divCode = "1";

  const [zonal, setZonal] = useState<DropdownItem[]>([]);
  const [selectZonal, setSelectZonal] = useState('');

  const [branch, setBranch] = useState<DropdownItem[]>([]);
  const [selectBranch, setSelectBranch] = useState('');

  const [employee, setEmployee] = useState<DropdownItem[]>([]);
  const [selectEmployee, setSelectEmployee] = useState('');

  const [selectFromDate, setSelectFromDate] = useState('');
  const [selectToDate, setSelectToDate] = useState('');

  const [selectDelayInTime, setSelectDelayInTime] = useState('');
  const [selectEarlyOutTime, setSelectEarlyOutTime] = useState('');

  const [tableData, setTableData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);


const employeeOptions: OptionType[] = employee.map((item) => ({
  value: item.value,
  label: item.text
}));

const branchOptions: OptionType[] = branch.map((item) => ({
  value: item.value,
  label: item.text
}));

const zonalOptions: OptionType[] = zonal.map((item) => ({
  value: item.value,
  label: item.text
}));

  const selectStyle: React.CSSProperties = {
    width: '230px',
    height: '40px',
    border: '1px solid #ccc',
    borderRadius: '5px',
    padding: '5px 10px',
    margin: '10px'
  };

  const thStyle: React.CSSProperties = {
    border: "1px solid #ddd",
    padding: "10px",
    backgroundColor: "#f44336",
    color: "white",
    textAlign: "center",
    fontWeight: "bold"
  };

  const tdStyle: React.CSSProperties = {
    border: "1px solid #ddd",
    padding: "8px",
    textAlign: "center"
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    const months = ["JAN","FEB","MAR","APR","MAY","JUN","JUL","AUG","SEP","OCT","NOV","DEC"];
    const day = date.getDate();
    const month = months[date.getMonth()];
    const year = date.getFullYear();
    return `${day}-${month}-${year}`;
  };

  useEffect(() => {

    const loadZones = async () => {

      try {

        const response = await fetch(
          `https://localhost:44351/api/HRMS/attendance-report/zones?divCode=${divCode}`
        );

        const data = await response.json();

        if (Array.isArray(data)) {

          const mappedData = data.map((item: any) => ({
            value: item.branchCode,
            text: item.branchName
          }));

          setZonal([{ value: "ALL", text: "ALL" }, ...mappedData]);
        }

      } catch (error) {

        console.error(error);

      }

    };

    loadZones();

  }, [divCode]);


  useEffect(() => {

    const loadBranches = async () => {

      if (!selectZonal) {

        setBranch([]);
        return;

      }

      try {

        const response = await fetch(
          `https://localhost:44351/api/HRMS/GetBranches?zoneCode=${selectZonal}&divCode=${divCode}`
        );

        const data = await response.json();

        if (Array.isArray(data)) {

          const mappedData = data.map((item: any) => ({
            value: item.branchCode || item.value,
            text: item.branchName || item.text
          }));

          setBranch([{ value: "ALL", text: "ALL" }, ...mappedData]);

        }

      } catch (error) {

        console.error(error);

      }

    };

    loadBranches();

  }, [selectZonal, divCode]);

  useEffect(() => {

    const loadEmployees = async () => {

      if (!selectBranch) {

        setEmployee([]);
        return;

      }

      try {

        const response = await fetch(
          `https://localhost:44351/api/HRMS/employees/active?divCode=${divCode}&branchCode=${selectBranch}`
        );

        const data = await response.json();

        if (Array.isArray(data)) {

          const mappedData = data.map((item: any) => ({
            value: item.employeeCode || item.value,
            text: item.employeeName || item.text
          }));

          setEmployee([{ value: "ALL", text: "ALL" }, ...mappedData]);

        }

      } catch (error) {

        console.error(error);

      }

    };

    loadEmployees();

  }, [selectBranch, divCode]);

  const handleSubmit = async () => {

    try {

      setLoading(true);

      const fromDate = formatDate(selectFromDate);
      const toDate = formatDate(selectToDate);

      const url =
        `https://localhost:44351/api/HRMS/GetEarlyInTime?` +
        `Div=${divCode}` +
        `&ZoneCode=${selectZonal}` +
        `&Branch=${selectBranch}` +
        `&UserCode=${selectEmployee}` +
        `&FromDate=${fromDate}` +
        `&ToDate=${toDate}` +
        `&InTime=${encodeURIComponent(selectDelayInTime)}` +
        `&OutTime=${encodeURIComponent(selectEarlyOutTime)}`;

      const response = await fetch(url);

      const data = await response.json();

      if (Array.isArray(data)) {

        setTableData(data);

      }

    } catch (error) {

      console.error(error);

    } finally {

      setLoading(false);

    }

  };

  const handleClear = () => {

    setSelectZonal('');
    setSelectBranch('');
    setSelectEmployee('');
    setSelectFromDate('');
    setSelectToDate('');
    setSelectDelayInTime('');
    setSelectEarlyOutTime('');
    setTableData([]);

  };

  return (

    <div style={{ padding: '20px' }}>

      <div style={{ width: '100%', height: '50px', backgroundColor: 'red', marginBottom: '20px' }}>
        <h1 style={{ color: 'white', padding: '10px' }}>Delay In / Early Out (2.2.1)</h1>
      </div>

      {loading && <p style={{ color: 'blue' }}>Loading...</p>}

      <div style={{ display: 'flex', flexWrap: 'wrap' }}>

<div>
  <label style={{ fontWeight: "bold", marginLeft: "10px" }}>
    Zonal Office
  </label>
  <br />

  <Select
    options={zonalOptions}
    value={zonalOptions.find((opt) => opt.value === selectZonal) || null}
    onChange={(selected) => {
      const value = selected ? selected.value : "";
      setSelectZonal(value);
      setSelectBranch("");
      setSelectEmployee("");
    }}
    placeholder="Search Zonal Office..."
    isSearchable
    styles={{
      container: (base) => ({
        ...base,
        width: "230px",
        margin: "10px"
      })
    }}
  />
</div>

 <div>
  <label style={{ fontWeight: "bold", marginLeft: "10px" }}>
    Branch
  </label>
  <br />

  <Select
    options={branchOptions}
    value={branchOptions.find((opt) => opt.value === selectBranch) || null}
    onChange={(selected) => {
      setSelectBranch(selected ? selected.value : "");
      setSelectEmployee("");
    }}
    placeholder="Search Branch..."
    isSearchable
    styles={{
      container: (base) => ({
        ...base,
        width: "230px",
        margin: "10px"
      })
    }}
  />
</div>
      <div>
  <label style={{ fontWeight: "bold", marginLeft: "10px" }}>
    Employee
  </label>
  <br />

  <Select
    options={employeeOptions}
    value={employeeOptions.find((opt) => opt.value === selectEmployee) || null}
    onChange={(selected) =>
      setSelectEmployee(selected ? selected.value : "")
    }
    placeholder="Search Employee..."
    isSearchable
    styles={{
      container: (base) => ({
        ...base,
        width: "230px",
        margin: "10px"
      })
    }}
  />
</div>

        <div>
          <label style={{ fontWeight: 'bold', marginLeft: '10px' }}>From Date</label>
          <br />
          <input
            type="date"
            style={selectStyle}
            value={selectFromDate}
            onChange={(e) => setSelectFromDate(e.target.value)}
          />
        </div>

        <div>
          <label style={{ fontWeight: 'bold', marginLeft: '10px' }}>To Date</label>
          <br />
          <input
            type="date"
            style={selectStyle}
            value={selectToDate}
            onChange={(e) => setSelectToDate(e.target.value)}
          />
        </div>

        <div>
          <label style={{ fontWeight: 'bold', marginLeft: '10px' }}>Delay In Time</label>
          <br />
          <select
            style={selectStyle}
            value={selectDelayInTime}
            onChange={(e) => setSelectDelayInTime(e.target.value)}
          >
            <option value="">Select</option>
            <option value="0 Minutes">0 Minutes</option>
            <option value="5 Minutes">5 Minutes</option>
            <option value="10 Minutes">10 Minutes</option>
            <option value="15 Minutes">15 Minutes</option>
            <option value="20 Minutes">20 Minutes</option>
            <option value="25 Minutes">25 Minutes</option>
            <option value="30 Minutes">30 Minutes</option>
          </select>
        </div>

        <div>
          <label style={{ fontWeight: 'bold', marginLeft: '10px' }}>Early Out Time</label>
          <br />
          <select
            style={selectStyle}
            value={selectEarlyOutTime}
            onChange={(e) => setSelectEarlyOutTime(e.target.value)}
          >
            <option value="">Select</option>
            <option value="0 Minutes">0 Minutes</option>
            <option value="5 Minutes">5 Minutes</option>
            <option value="10 Minutes">10 Minutes</option>
            <option value="15 Minutes">15 Minutes</option>
            <option value="20 Minutes">20 Minutes</option>
            <option value="25 Minutes">25 Minutes</option>
            <option value="30 Minutes">30 Minutes</option>
            <option value="45 Minutes">45 Minutes</option>
            <option value="60 Minutes">60 Minutes</option>
          </select>
        </div>

      </div>

      <div style={{ marginTop: "20px" }}>

        <button
          onClick={handleSubmit}
          style={{ width: "120px", height: "40px", backgroundColor: "red", color: "white", marginRight: "10px" }}
        >
          Submit
        </button>

        <button
          onClick={handleClear}
          style={{ width: "120px", height: "40px", backgroundColor: "blue", color: "white" }}
        >
          Clear
        </button>

      </div>

      <div style={{ width: "100%", marginTop: "30px", overflowX: "auto" }}>

        <table style={{ width: "100%", borderCollapse: "collapse" }}>

          <thead>

            <tr>
              <th style={thStyle}>Zone</th>
              <th style={thStyle}>Branch Code</th>
              <th style={thStyle}>Branch Name</th>
              <th style={thStyle}>Employee Code</th>
              <th style={thStyle}>Employee Name</th>
              <th style={thStyle}>Department</th>
              <th style={thStyle}>Attendance Date</th>
              <th style={thStyle}>In Time</th>
              <th style={thStyle}>Out Time</th>
              <th style={thStyle}>In Status</th>
              <th style={thStyle}>Out Status</th>
              <th style={thStyle}>Working Hours</th>
              <th style={thStyle}>Attendance Source</th>
              <th style={thStyle}>Latitude</th>
              <th style={thStyle}>Longitude</th>
           
            </tr>

          </thead>

          <tbody>

            {tableData.length === 0 ? (

              <tr>
                <td colSpan={16} style={{ textAlign: "center", padding: "10px" }}>
                  No Data Found
                </td>
              </tr>

            ) : (

              tableData.map((row, index) => (

                <tr key={index}>

                  <td style={tdStyle}>{row.zone}</td>
                  <td style={tdStyle}>{row.branchCode}</td>
                  <td style={tdStyle}>{row.branchName}</td>
                  <td style={tdStyle}>{row.employeeCode}</td>
                  <td style={tdStyle}>{row.employeeName}</td>
                  <td style={tdStyle}>{row.department}</td>
                  <td style={tdStyle}>{row.attndDate}</td>
                  <td style={tdStyle}>{row.inTime}</td>
                  <td style={tdStyle}>{row.outTime}</td>
                  <td style={tdStyle}>{row.inStatus}</td>
                  <td style={tdStyle}>{row.outStatus}</td>
                  <td style={tdStyle}>{row.workingHours}</td>
                  <td style={tdStyle}>{row.attendanceSource}</td>
                  <td style={tdStyle}>{row.latitude}</td>
                  <td style={tdStyle}>{row.longitude}</td>
                

                </tr>

              ))

            )}

          </tbody>

        </table>

      </div>

    </div>

  );

}


