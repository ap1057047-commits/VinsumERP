"use client";
import React, { useEffect, useRef, useState } from "react";
import Link from "next/link";
import { ChevronDown, Bell, LogOut, Key, Search } from "lucide-react";
import api from "@/lib/api";
import styles from "./style.module.css";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import { updateSelectedBranchCode } from "@/store/slices/authSlice";

type MenuRow = {
  menuNo: number;
  mainMenu: number;
  subMenu: number;
  subMenuChild: number;
  menuDisplayName: string;
  formUrl?: string | null;
  reactUrl?: string | null;
  displaySrNo?: number;
  formVersion?: number;
  entryDate?: string | null;
};

type MenuColumn = {
  title: string;
  items: { label: string; formUrl?: string | null; reactUrl?: string | null }[];
};

type MainMenuGroup = {
  mainMenuNo: number;
  mainTitle: string;
  columns: MenuColumn[];
};

type Branch = { branchCode: string; branchDisplay: string };

type SearchMenu = {
  text: string;
  formUrl: string;
  reactUrl?: string;
};

export default function MasterHeader() {
  const dispatch = useAppDispatch();
  const { userDetail, selectedBranchCode } = useAppSelector((s) => s.auth);
  const [menuRows, setMenuRows] = useState<MenuRow[]>([]);
  const [menuGroups, setMenuGroups] = useState<MainMenuGroup[]>([]);
  const [branches, setBranches] = useState<Branch[]>([]);
  const [selectedBranch, setSelectedBranch] = useState<Branch | null>(null);

  const [searchTerm, setSearchTerm] = useState("");
  const [searchResults, setSearchResults] = useState<SearchMenu[]>([]);
  const searchRef = useRef<HTMLDivElement | null>(null);
  const searchTimeout = useRef<NodeJS.Timeout | null>(null);

  const [userDropdownOpen, setUserDropdownOpen] = useState(false);

  // ---------- fetch menus ----------
  useEffect(() => {
    fetchMenu();
    fetchBranches();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [
    userDetail?.userCode,
    userDetail?.branch,
    userDetail?.erpType,
    userDetail?.userType,
  ]);

  async function fetchMenu() {
    try {
      // build query params from userDetail (if available)
      const q = new URLSearchParams();
      if (userDetail) {
        q.set("UserType", String(userDetail.userType ?? ""));
        q.set("UserCode", String(userDetail.userCode ?? ""));
        q.set("BranchCode", String(userDetail.branch ?? ""));
        q.set("ErpType", String(userDetail.erpType ?? ""));
      }
      const url = `/menus?${q.toString()}`;
      const res = await api.get(url);
      // expecting array of rows as provided in your example
      const rows: MenuRow[] = res.data || [];
      // sort identical to server ordering: mainMenu, subMenu, displaySrNo (if present)
      rows.sort((a, b) => {
        if (a.mainMenu !== b.mainMenu) return a.mainMenu - b.mainMenu;
        if (a.subMenu !== b.subMenu) return a.subMenu - b.subMenu;
        // try displaySrNo fallback
        const da = a.displaySrNo ?? 99;
        const db = b.displaySrNo ?? 99;
        return da - db;
      });
      setMenuRows(rows);
      const grouped = buildMenuGroups(rows);
      setMenuGroups(grouped);
    } catch (err) {
      console.error("Failed to load menus", err);
    }
  }

  // ---------- fetch branches ----------
  async function fetchBranches() {
    try {
      const q = new URLSearchParams();
      if (userDetail) {
        q.set("UserType", String(userDetail.userType ?? ""));
        q.set("UserCode", String(userDetail.userCode ?? ""));
        q.set("CurrentBranchCode", String(userDetail.branch ?? ""));
      }
      const url = `/branches?${q.toString()}`;
      const res = await api.get(url);
      const data: Branch[] = res.data || [];
      setBranches(data);
      setSelectedBranch(
        data.find((x) => x.branchCode == selectedBranchCode) ?? null,
      );
    } catch (err) {
      console.error("Failed to load branches", err);
    }
  }

  // ---------- group builder (implements .NET logic) ----------
  function buildMenuGroups(rows: MenuRow[]): MainMenuGroup[] {
    // We'll iterate just like .NET: keep track of current mainMenu, current subMenu column
    const groupsMap: Map<number, MainMenuGroup> = new Map();

    // For each row in sorted rows
    for (let i = 0; i < rows.length; i++) {
      const r = rows[i];
      const main = r.mainMenu;
      const sub = r.subMenu;
      const child = r.subMenuChild;

      // Ensure main group exists
      if (!groupsMap.has(main)) {
        // Try to find a main title: look back or use this row if it has subMenu==0 && subMenuChild==0
        let mainTitle = `Menu ${main}`;
        // search for a row with same main where subMenu == 0 and subMenuChild == 0 (prefer earlier rows)
        const foundMain = rows.find(
          (x) => x.mainMenu === main && x.subMenu === 0 && x.subMenuChild === 0,
        );
        if (foundMain) mainTitle = foundMain.menuDisplayName || mainTitle;

        groupsMap.set(main, {
          mainMenuNo: main,
          mainTitle,
          columns: [],
        });
      }

      const group = groupsMap.get(main)!;

      // If this row is a column title (sub > 0 && child == 0) => create new column
      if (sub > 0 && child === 0) {
        // create column with this title
        group.columns.push({
          title: r.menuDisplayName || "No Title",
          items: [],
        });
      } else if (sub > 0 && child > 0) {
        // this is a real clickable item; it must go into the last column created for this sub
        // Find the column corresponding to this sub (we created columns in order when sub>0 & child==0).
        // To match .NET logic where sub menus are grouped, we ensure that the last column corresponds to same sub value.
        // But since we don't store sub id per column, we'll place child under the most recent column.
        if (group.columns.length === 0) {
          // No column defined yet for this main => create anonymous column
          group.columns.push({
            title: "",
            items: [],
          });
        }
        // add item into the last column (this mirrors .NET: items after a sub title go into that sub's UL)
        const lastCol = group.columns[group.columns.length - 1];
        lastCol.items.push({
          label: r.menuDisplayName,
          formUrl: r.formUrl,
          reactUrl: r.reactUrl,
        });
      } else if (sub === 0 && child === 0) {
        // main menu row; already used for title; nothing else to do
        // (we created mainTitle earlier)
      }
    }

    // Convert map to ordered array
    const arr = Array.from(groupsMap.values());
    return arr;
  }

  // ---------- search ----------
  async function doSearch(query: string) {
    setSearchTerm(query);

    if (searchTimeout.current) {
      clearTimeout(searchTimeout.current);
    }

    searchTimeout.current = setTimeout(async () => {
      if (query.trim().length < 2) {
        setSearchResults([]);
        return;
      }

      try {
        const q = new URLSearchParams();
        if (userDetail) {
          q.set("UserType", String(userDetail.userType ?? ""));
          q.set("UserCode", String(userDetail.userCode ?? ""));
          q.set("BranchCode", String(userDetail.branch ?? ""));
          q.set("ErpType", String(userDetail.erpType ?? ""));
        }

        const res = await api.get(
          `/search-menu?PrefixText=${encodeURIComponent(query)}&${q.toString()}`,
        );

        setSearchResults(res.data || []);
      } catch (err) {
        console.error("search-menu failed", err);
      }
    }, 400);
  }

  // close search dropdown on outside click
  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (searchRef.current && !searchRef.current.contains(e.target as Node)) {
        setSearchResults([]);
      }
    };
    document.addEventListener("mousedown", handler);
    return () => document.removeEventListener("mousedown", handler);
  }, []);

  // ---------- branch change ----------
  const handleBranchChange = (branchCode: string) => {
    const b = branches.find((x) => x.branchCode === branchCode);
    if (b) {
      setSelectedBranch(b);
      dispatch(updateSelectedBranchCode(b.branchCode));
    }
  };

  // ---------- logout ----------
  const handleLogout = () => {
    if (typeof window !== "undefined") {
      localStorage.clear();
      window.location.href = "/";
    }
  };

  const menuItemRefs = useRef<{ [key: number]: HTMLLIElement | null }>({});
  const dropdownRefs = useRef<{ [key: number]: HTMLDivElement | null }>({});

  function adjustDropdownPosition(menuNo: number) {
    const menuEl = menuItemRefs.current[menuNo];
    const dropEl = dropdownRefs.current[menuNo];
    if (!menuEl || !dropEl) return;

    // reset first
    dropEl.classList.remove(styles.rightAligned);

    const rect = dropEl.getBoundingClientRect();

    const overflowsRight = rect.right > window.innerWidth;

    if (overflowsRight) {
      dropEl.classList.add(styles.rightAligned);
    }
  }

  const getCleanLink = (link: {
    label: string;
    formUrl?: string | null;
    reactUrl?: string | null;
  }) => {
    if (link.reactUrl) {
      return link.reactUrl;
    } else if (link.formUrl) {
      return link.formUrl;
    } else {
      return "#";
    }
  };

  return (
    <header className={styles.header}>
      {/* top bar */}
      <div className={styles.topBar}>
        <div className={styles.topBarContainer}>
          {/* LEFT — LOGO */}
          <div className={styles.logoBlock}>
            <img
              src="/VinsumLogo.png"
              alt="VINSUM"
              className={styles.topLogo}
            />
          </div>

          {/* RIGHT — BRANCH + SEARCH + PROFILE */}
          <div className={styles.rightTools}>
            {/* BRANCH DROPDOWN */}
            <select
              className={styles.branchSelect}
              value={selectedBranch?.branchCode ?? ""}
              onChange={(e) => handleBranchChange(e.target.value)}
            >
              {branches.map((b) => (
                <option key={b.branchCode} value={b.branchCode}>
                  {b.branchDisplay}
                </option>
              ))}
            </select>

            {/* SEARCH MENU */}
            <div className={styles.searchSection} ref={searchRef}>
              <input
                className={styles.searchInput}
                placeholder="Search Menu Item..."
                value={searchTerm}
                onChange={(e) => doSearch(e.target.value)}
              />
              <Search size={16} className={styles.searchIcon} />

              {searchResults.length > 0 && (
                <div className={styles.searchDropdown}>
                  {searchResults.map((r, idx) => (
                    <Link
                      key={idx}
                      href={
                        r.reactUrl && r.reactUrl.trim()
                          ? r.reactUrl
                          : (r.formUrl ?? "#")
                      }
                      className={styles.searchResult}
                    >
                      {r.text.split("|")[1].trim()}
                    </Link>
                  ))}
                </div>
              )}
            </div>

            {/* PROFILE */}
            <div
              className={styles.profileBox}
              onClick={() => setUserDropdownOpen((p) => !p)}
              role="button"
            >
              <div className={styles.profileIcon}>
                <span className={styles.profileInitial}>
                  {userDetail?.userName?.charAt(0) ?? "U"}
                </span>
              </div>

              <div className={styles.profileInfo}>
                <div className={styles.profileName}>
                  {userDetail?.userName?.toUpperCase() ?? "USERNAME"}
                </div>
                <div className={styles.profileRole}>
                  {userDetail?.role ?? "A"}
                </div>
              </div>

              <ChevronDown size={16} />

              {userDropdownOpen && (
                <div className={styles.userDropdown}>
                  <button className={styles.userDropdownBtn}>
                    <Key size={14} /> Change Password
                  </button>
                  <button
                    className={styles.userDropdownBtn}
                    onClick={handleLogout}
                  >
                    <LogOut size={14} /> Logout
                  </button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* nav / mega menu */}
      <nav className={styles.navbar}>
        <div className={styles.navListContainer}>
          <ul className={styles.navList}>
            {menuGroups.map((mg) => (
              <li
                key={mg.mainMenuNo}
                className={styles.navItem}
                ref={(el) => {
                  if (el) menuItemRefs.current[mg.mainMenuNo] = el;
                }}
                onMouseEnter={() => adjustDropdownPosition(mg.mainMenuNo)}
              >
                <span className={styles.navTitle}>{mg.mainTitle}</span>

                <div
                  className={`${styles.dropdownContainer}`}
                  ref={(el) => {
                    if (el) dropdownRefs.current[mg.mainMenuNo] = el;
                  }}
                >
                  <div className={styles.menuRow}>
                    {mg.columns.map((col, ci) => (
                      <div key={ci} className={styles.menuCol}>
                        <div className={styles.colHeader}>{col.title}</div>
                        <ul className={styles.colList}>
                          {col.items.map((it, xi) => (
                            <li key={xi}>
                              <Link
                                href={getCleanLink(it)}
                                className={styles.colLink}
                                style={{
                                  color: it.reactUrl ? "#191970" : "#4a5565",
                                  fontWeight: it.reactUrl ? 700 : 500,
                                }}
                              >
                                {it.label}
                              </Link>
                            </li>
                          ))}
                        </ul>
                      </div>
                    ))}
                  </div>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </nav>
    </header>
  );
}
