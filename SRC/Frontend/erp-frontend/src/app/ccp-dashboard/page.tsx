"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { ccpDashboardAPI } from "@/lib/api";
import { SelectInput } from "@/components/common/SelectInput";
import MultiSelect from "@/components/common/MultiSelect";
import { ActionButton } from "@/components/common/ActionButton";
import { RadioInput } from "@/components/common/RadioInput";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

const months = [
  "JAN",
  "FEB",
  "MAR",
  "APR",
  "MAY",
  "JUN",
  "JUL",
  "AUG",
  "SEP",
  "OCT",
  "NOV",
  "DEC",
];

export default function CcpDashboardPage() {
  const [menus, setMenus] = useState<any[]>([]);
  const [branches, setBranches] = useState<any[]>([]);
  const [monthWise, setMonthWise] = useState(true);
  const [selectedMonth, setSelectedMonth] = useState(
    months[new Date().getMonth()],
  );
  const [selectedYear, setSelectedYear] = useState(
    String(new Date().getFullYear()),
  );
  const [selectedBranch, setSelectedBranch] = useState("");
  const [loading, setLoading] = useState(false);
  const [report, setReport] = useState<any[]>([]);
  const [selectedMenusFilter, setSelectedMenusFilter] = useState<string[]>([]);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const m = await ccpDashboardAPI.getMenu();
        setMenus(m.data || []);
        const b = await ccpDashboardAPI.getBranches();
        setBranches(b.data || []);
        // default select all menus when loaded
        const opts = (m.data || []).map(
          (mm: any) =>
            `${mm.MenuId ?? mm.menuId ?? ""} - ${mm.MenuDesc ?? mm.menuDesc ?? ""}`,
        );
        setSelectedMenusFilter(opts);
      } catch (err) {
        console.error(err);
      }
    })();
  }, []);

  const years = [] as string[];
  for (let y = 2023; y <= new Date().getFullYear(); y++) years.push(String(y));

  const handleSearch = async () => {
    try {
      setShowTable(true);
      setLoading(true);
      setReport([]);
      if (monthWise) {
        const res = await ccpDashboardAPI.getMonthlyReport(
          selectedMonth,
          selectedYear,
          selectedBranch,
        );
        const data = res.data || [];
        // Group by menu ID (first part of subMenuId before dot)
        const grouped = data.reduce((acc: any, item: any) => {
          const menuId = item.subMenuId.split(".")[0];
          if (!acc[menuId]) {
            const menuInfo = menus.find((m) => String(m.menuId) === menuId);
            acc[menuId] = {
              menuId,
              menuDesc: menuInfo?.menuDesc || "",
              rows: [],
            };
          }
          acc[menuId].rows.push({
            srNo: item.subMenuId,
            description: item.description,
            monthly: item.monthly,
          });
          return acc;
        }, {});
        setReport(Object.values(grouped));
      } else {
        const res = await ccpDashboardAPI.getDayReport(selectedBranch);
        const data = res.data || [];
        // Group by menu ID
        const grouped = data.reduce((acc: any, item: any) => {
          const menuId = item.subMenuId.split(".")[0];
          if (!acc[menuId]) {
            const menuInfo = menus.find((m) => String(m.menuId) === menuId);
            acc[menuId] = {
              menuId,
              menuDesc: menuInfo?.menuDesc || "",
              rows: [],
            };
          }
          acc[menuId].rows.push({
            srNo: item.subMenuId,
            description: item.description,
            in0To2Days: item.in0To2Days,
            in2To5Days: item.in2To5Days,
            in5To10Days: item.in5To10Days,
            above10Days: item.above10Days,
          });
          return acc;
        }, {});
        setReport(Object.values(grouped));
      }
    } catch (err) {
      console.error(err);
      setReport([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CCP Dashboard" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2 flex items-center gap-4">
            <RadioInput
              label="Month Wise"
              value="month"
              checked={monthWise}
              onChange={() => setMonthWise(true)}
              disabled={loading}
              name="reportType"
            />
            <RadioInput
              label="All"
              value="all"
              checked={!monthWise}
              onChange={() => setMonthWise(false)}
              disabled={loading}
              name="reportType"
            />
          </div>
          {monthWise && (
            <div className="col-span-1">
              <SelectInput
                label="Year"
                value={selectedYear}
                options={years.map((y) => ({ label: y, value: y }))}
                onChange={setSelectedYear}
                disabled={loading}
              />
            </div>
          )}
          {monthWise && (
            <div className="col-span-1">
              <SelectInput
                label="Month"
                value={selectedMonth}
                options={months.map((m) => ({ label: m, value: m }))}
                onChange={setSelectedMonth}
                disabled={loading}
              />
            </div>
          )}

          <div className="col-span-2">
            <SelectInput
              label="Branch"
              value={selectedBranch}
              options={[
                { label: "Select", value: "" },
                ...branches.map((b) => ({
                  label: `${b.branchCode}>${b.branchName}`,
                  value: b.branchCode,
                })),
              ]}
              onChange={setSelectedBranch}
              disabled={loading}
              required
            />
          </div>

          <div className="col-span-1">
            <ActionButton
              label="Search"
              color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
              onClick={handleSearch}
              loading={loading}
            />
          </div>
          {/* Menu filter dropdown shown after menus are loaded */}
          {menus && menus.length > 0 && (
            <div className="col-span-2">
              <MultiSelect
                label="Filter Menus"
                options={menus.map(
                  (mm: any) =>
                    `${mm.MenuId ?? mm.menuId ?? ""} - ${mm.MenuDesc ?? mm.menuDesc ?? ""}`,
                )}
                value={selectedMenusFilter}
                onChange={setSelectedMenusFilter}
                disabled={loading}
                placeholder="Select menus..."
              />
            </div>
          )}
        </div>

        {loading ? (
          <Loader />
        ) : report.length === 0 ? (
          <NoData
            message="No data"
            description="Run a search to view report."
          />
        ) : (
          <div className="space-y-4">
            {report
              .filter((menu: any) => {
                // filter by selectedMenusFilter (default: all selected)
                if (!selectedMenusFilter || selectedMenusFilter.length === 0)
                  return false;
                const allowed = selectedMenusFilter.map(
                  (s) => s.split(" - ")[0],
                );
                const id = String(menu.menuId ?? "");
                return allowed.includes(id);
              })
              .map((menu: any, idx: number) => (
                <div key={menu.menuId ?? String(idx)} className="card">
                  <div className="card-body">
                    <h5 className="card-title">
                      <span className="badge bg-secondary me-2">
                        {menu.menuId ?? ""}
                      </span>
                      {menu.menuDesc ?? ""}
                    </h5>
                    <div className="MainGridCont p-2">
                      {menu.rows && menu.rows.length > 0 ? (
                        <GenericTable<any>
                          columns={
                            menu.rows && menu.rows.length > 0
                              ? Object.keys(menu.rows[0]).map((k: string) => {
                                  const withSpaces = k
                                    .replace(/([A-Z])/g, " $1")
                                    .replace(/_/g, " ");
                                  const header =
                                    withSpaces.charAt(0).toUpperCase() +
                                    withSpaces.slice(1);
                                  return { key: k as any, header };
                                })
                              : []
                          }
                          data={menu.rows ?? []}
                          enablePagination={false}
                        />
                      ) : (
                        <NoData message="No rows" description="" />
                      )}
                    </div>
                  </div>
                </div>
              ))}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
