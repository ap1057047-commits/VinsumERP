"use client";

import React, { useEffect, useRef, useState } from "react";
import Link from "next/link";
import {
  ChevronDown,
  Bell,
  LogOut,
  Key,
  Search,
  Menu,
  X,
  ShoppingCart,
  Truck,
  Box,
  FileText,
  Settings,
  User,
  Users,
  Layers,
  BarChart,
  CreditCard,
  Briefcase,
  MapPin,
  Package,
  Globe,
  ClipboardCheck,
  BookOpen,
} from "lucide-react";
import api from "@/lib/api";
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

interface LeftNavProps {
  collapsed: boolean;
  setCollapsed: React.Dispatch<React.SetStateAction<boolean>>;
}

export default function LeftNav({ collapsed, setCollapsed }: LeftNavProps) {
  const dispatch = useAppDispatch();
  const { userDetail, selectedBranchCode } = useAppSelector((s) => s.auth);
  const [menuRows, setMenuRows] = useState<MenuRow[]>([]);
  const [menuGroups, setMenuGroups] = useState<MainMenuGroup[]>([]);
  const [branches, setBranches] = useState<Branch[]>([]);
  const [selectedBranch, setSelectedBranch] = useState<Branch | null>(null);
  const [searchTerm, setSearchTerm] = useState("");
  const [searchResults, setSearchResults] = useState<SearchMenu[]>([]);
  const [expandedMenus, setExpandedMenus] = useState<Set<number>>(new Set());
  const [expandedColumns, setExpandedColumns] = useState<
    Map<number, Set<number>>
  >(new Map());
  const [isOpen, setIsOpen] = useState(true);
  const [openMode, setOpenMode] = useState<"stacked" | "modal">("stacked");
  const [showSearch, setShowSearch] = useState(false);

  // when switching to modal mode clear any expanded groups/columns
  useEffect(() => {
    if (openMode === "modal") {
      setExpandedMenus(new Set());
      setExpandedColumns(new Map());
    }
  }, [openMode]);
  const [singleModalOpen, setSingleModalOpen] = useState(false);

  // helpers
  const userInitials = userDetail?.userName
    ? (() => {
        const parts = userDetail.userName.split(" ").filter(Boolean);
        if (parts.length === 0) return "--";
        if (parts.length === 1) {
          return parts[0].substring(0, 2).toUpperCase();
        }
        // take first letters of first two words
        return parts
          .map((w: string) => w.charAt(0))
          .slice(0, 2)
          .join("")
          .toUpperCase();
      })()
    : "--";
  const [singlePayload, setSinglePayload] = useState<{
    type: "group" | "item";
    group?: MainMenuGroup;
    item?: { label: string; link: string };
  } | null>(null);

  const searchInputRef = useRef<HTMLInputElement>(null);
  const searchRef = useRef<HTMLDivElement | null>(null);
  const searchTimeout = useRef<NodeJS.Timeout | null>(null);

  // Fetch menu data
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
      const q = new URLSearchParams();
      if (userDetail) {
        q.set("UserType", String(userDetail.userType ?? ""));
        q.set("UserCode", String(userDetail.userCode ?? ""));
        q.set("BranchCode", String(userDetail.branch ?? ""));
        q.set("ErpType", String(userDetail.erpType ?? ""));
      }
      const url = `/menus?${q.toString()}`;
      const res = await api.get(url);
      const rows: MenuRow[] = res.data || [];
      rows.sort((a, b) => {
        if (a.mainMenu !== b.mainMenu) return a.mainMenu - b.mainMenu;
        if (a.subMenu !== b.subMenu) return a.subMenu - b.subMenu;
        const da = a.displaySrNo ?? 99;
        const db = b.displaySrNo ?? 99;
        return da - db;
      });
      setMenuRows(rows);
      const grouped = buildMenuGroups(rows);
      const sorted = sortMenuGroups(grouped);
      setMenuGroups(sorted);
      // reset any open groups/columns to avoid stale state
      setExpandedMenus(new Set());
      setExpandedColumns(new Map());
    } catch (err) {
      console.error("Failed to load menus", err);
    }
  }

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

  function buildMenuGroups(rows: MenuRow[]): MainMenuGroup[] {
    const groupsMap: Map<number, MainMenuGroup> = new Map();

    for (let i = 0; i < rows.length; i++) {
      const r = rows[i];
      const main = r.mainMenu;
      const sub = r.subMenu;
      const child = r.subMenuChild;

      if (!groupsMap.has(main)) {
        let mainTitle = `Menu ${main}`;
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

      if (sub > 0 && child === 0) {
        group.columns.push({
          title: r.menuDisplayName || "No Title",
          items: [],
        });
      } else if (sub > 0 && child > 0) {
        if (group.columns.length === 0) {
          group.columns.push({
            title: "",
            items: [],
          });
        }
        const lastCol = group.columns[group.columns.length - 1];
        lastCol.items.push({
          label: r.menuDisplayName,
          formUrl: r.formUrl,
          reactUrl: r.reactUrl,
        });
      }
    }

    const arr = Array.from(groupsMap.values());
    return arr;
  }

  // sort groups, columns and items alphabetically by title/label
  function sortMenuGroups(groups: MainMenuGroup[]): MainMenuGroup[] {
    const cloned = groups.map((g) => ({
      ...g,
      columns: g.columns.map((c) => ({
        ...c,
        items: [...c.items].sort((a, b) =>
          (a.label || "").localeCompare(b.label || ""),
        ),
      })),
    }));

    // sort columns by title
    cloned.forEach((g) => {
      g.columns.sort((a, b) => (a.title || "").localeCompare(b.title || ""));
    });

    // sort groups by mainTitle
    cloned.sort((a, b) => (a.mainTitle || "").localeCompare(b.mainTitle || ""));
    return cloned;
  }

  const toggleColumn = (mainMenuNo: number, colIdx: number) => {
    setExpandedColumns((prev) => {
      const map = new Map(prev);
      const set = map.get(mainMenuNo) ?? new Set<number>();
      if (set.has(colIdx)) set.delete(colIdx);
      else set.add(colIdx);
      map.set(mainMenuNo, set);
      return map;
    });
  };

  const openGroupModal = (group: MainMenuGroup) => {
    // ensure columns and items sorted when showing in modal
    const sortedGroup: MainMenuGroup = {
      ...group,
      columns: group.columns
        .map((c) => ({
          ...c,
          items: [...c.items].sort((a, b) =>
            (a.label || "").localeCompare(b.label || ""),
          ),
        }))
        .sort((a, b) => (a.title || "").localeCompare(b.title || "")),
    };
    setSinglePayload({ type: "group", group: sortedGroup });
    setSingleModalOpen(true);
  };

  const openItemModal = (label: string, link: string) => {
    setSinglePayload({ type: "item", item: { label, link } });
    setSingleModalOpen(true);
  };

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

  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (searchRef.current && !searchRef.current.contains(e.target as Node)) {
        setSearchResults([]);
      }
    };
    document.addEventListener("mousedown", handler);
    return () => document.removeEventListener("mousedown", handler);
  }, []);

  // if sidebar collapses clear any leftover query/results
  useEffect(() => {
    if (collapsed) {
      setSearchTerm("");
      setSearchResults([]);
      // also close modal if left open
      setShowSearch(false);
    }
  }, [collapsed]);

  // clear search term/results when modal is closed, focus when opened
  useEffect(() => {
    if (!showSearch) {
      setSearchResults([]);
      setSearchTerm("");
    } else {
      setTimeout(() => searchInputRef.current?.focus(), 0);
    }
  }, [showSearch]);

  const toggleMenu = (menuNo: number) => {
    setExpandedMenus((prev) => {
      const newSet = new Set(prev);
      if (newSet.has(menuNo)) {
        newSet.delete(menuNo);
      } else {
        newSet.add(menuNo);
      }
      return newSet;
    });
  };

  const handleBranchChange = async (branchCode: string) => {
    const branch = branches.find((b) => b.branchCode === branchCode);
    if (branch) {
      setSelectedBranch(branch);
      dispatch(updateSelectedBranchCode(branchCode));
    }
  };

  const handleLogout = () => {
    if (typeof window !== "undefined") {
      localStorage.clear();
      window.location.href = "/";
    }
  };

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

  // Render based on UI style
  // choose menu icon based on mainMenuNo (fallback to generic Menu)
  const renderMenuIcon = (group: MainMenuGroup, iconSize = 20) => {
    switch (group.mainMenuNo) {
      case 1:
        return <ShoppingCart size={iconSize} />; // sales
      case 2:
        return <Truck size={iconSize} />; // transport/logistics
      case 3:
        return <Box size={iconSize} />; // inventory/stock
      case 4:
        return <FileText size={iconSize} />; // documents/orders
      case 5:
        return <Users size={iconSize} />; // user management
      case 6:
        return <Settings size={iconSize} />; // configuration
      case 7:
        return <BarChart size={iconSize} />; // reports/analytics
      case 8:
        return <CreditCard size={iconSize} />; // billing/finance
      case 9:
        return <Briefcase size={iconSize} />; // management
      case 11:
        return <MapPin size={iconSize} />; // traffic
      case 12:
        return <Package size={iconSize} />; // packaging
      case 13:
        return <Globe size={iconSize} />; // ALIPL
      case 14:
        return <ClipboardCheck size={iconSize} />; // KYB
      case 15:
        return <BookOpen size={iconSize} />; // HR/training
      default:
        return <Menu size={iconSize} />;
    }
  };

  const getStyleClasses = () => {
    return {
      container: "bg-white border-r border-gray-200 shadow-lg",
      header: "bg-[#dc3545] text-white px-4 py-4",
      menuItem: "text-gray-700 hover:bg-blue-50 hover:text-blue-600",
      activeMenu: "bg-blue-100 text-blue-600",
      submenu: "text-gray-600 hover:text-blue-600",
    };
  };

  const styles = getStyleClasses();

  // openMode controls whether clicks open a modal or expand stacked accordions

  return (
    <>
      {/* Mobile Toggle Button */}
      <style>{`
        /* hide scrollbar but keep scroll functionality */
        .custom-scrollbar::-webkit-scrollbar { width: 0; height: 0; }
        .custom-scrollbar { scrollbar-width: none; -ms-overflow-style: none; }
        .custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
        .custom-scrollbar::-webkit-scrollbar-thumb { background: transparent; }
      `}</style>

      <div className="lg:hidden fixed top-4 left-4 z-30">
        <button
          onClick={() => setIsOpen(!isOpen)}
          className="p-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
        >
          {isOpen ? <X size={20} /> : <Menu size={20} />}
        </button>
      </div>

      {/* Sidebar */}
      <nav
        className={`${styles.container} custom-scrollbar scrollbar-none fixed left-0 top-0 h-screen flex flex-col transition-all duration-300 ease-in-out z-20 ${
          !isOpen ? "-translate-x-full" : ""
        } lg:translate-x-0 ${collapsed ? "w-20" : "w-80"}`}
      >
        {/* menu scroll area */}
        <div className="flex-1 overflow-y-auto relative custom-scrollbar pb-16">
          <div className=" sticky top-0 z-10 bg-white border-b border-gray-200">
            {/* Header Section - two variants depending on collapsed state */}
            {!collapsed ? (
              <>
                <div className={`${styles.header} px-4 py-3`}>
                  <div className="flex items-center justify-between gap-3">
                    {/* User Info + branch dropdown (expanded) */}
                    <div className="flex-shrink-0 flex flex-col">
                      <span className="text-sm font-bold truncate">
                        {userDetail?.userName || "ERP"}
                      </span>
                      <div className="relative mt-1 w-40">
                        <select
                          className="block w-full appearance-none bg-white border border-gray-300 text-xs text-gray-800 py-1 px-2 pr-6 rounded focus:outline-none focus:ring-2 focus:ring-blue-300"
                          value={selectedBranch?.branchCode ?? ""}
                          onChange={(e) => handleBranchChange(e.target.value)}
                        >
                          {branches.map((b) => (
                            <option key={b.branchCode} value={b.branchCode}>
                              {b.branchDisplay}
                            </option>
                          ))}
                        </select>
                        <ChevronDown className="absolute right-2 top-1/2 transform -translate-y-1/2 pointer-events-none text-gray-500 w-4 h-4" />
                      </div>
                    </div>
                  </div>
                  <br />
                  <div className="flex items-center justify-between gap-3">
                    {/* Stacked/Modal Toggle on Left */}
                    <div className="flex items-center rounded bg-white/10 p-1">
                      <button
                        onClick={() => setOpenMode("stacked")}
                        className={`px-2 py-1 text-xs rounded font-medium transition-colors ${
                          openMode === "stacked"
                            ? "bg-white/30 text-white"
                            : "bg-transparent text-white/70 hover:text-white"
                        }`}
                      >
                        Stacked
                      </button>
                      <button
                        onClick={() => setOpenMode("modal")}
                        className={`px-2 py-1 text-xs rounded font-medium transition-colors ${
                          openMode === "modal"
                            ? "bg-white/30 text-white"
                            : "bg-transparent text-white/70 hover:text-white"
                        }`}
                      >
                        Modal
                      </button>
                    </div>

                    {/* Action Buttons on Right */}
                    <div className="flex items-center gap-1">
                      <button
                        title="Notifications"
                        className="p-1.5 hover:bg-white/20 rounded transition-colors"
                      >
                        <Bell size={16} />
                      </button>
                      <button
                        title="Change Password"
                        className="p-1.5 hover:bg-white/20 rounded transition-colors"
                      >
                        <Key size={16} />
                      </button>
                      <button
                        onClick={handleLogout}
                        title="Logout"
                        className="p-1.5 hover:bg-white/20 rounded transition-colors"
                      >
                        <LogOut size={16} />
                      </button>
                      <button
                        onClick={() => setIsOpen(false)}
                        className="lg:hidden p-1.5 hover:bg-white/20 rounded ml-1"
                      >
                        <X size={16} />
                      </button>
                    </div>
                  </div>
                </div>
              </>
            ) : (
              <div className={`${styles.header} px-4 py-3`}>
                <div className="flex items-center justify-center gap-2">
                  {/* user initials avatar (collapsed) */}
                  <div className="w-8 h-8 bg-white text-red-600 font-bold rounded-full flex items-center justify-center">
                    {userInitials}
                  </div>
                </div>
              </div>
            )}
          </div>

          {/* search area – same placement as expanded mode */}
          <div className="px-4 py-3 border-b border-gray-200" ref={searchRef}>
            <div
              className="relative"
              onClick={() => {
                if (collapsed) setShowSearch(true);
              }}
            >
              <Search
                size={16}
                className="absolute left-3 top-3 text-gray-400"
              />
              <input
                ref={searchInputRef}
                type="text"
                placeholder="Search menu..."
                value={searchTerm}
                readOnly={collapsed}
                onClick={() => {
                  if (collapsed) setShowSearch(true);
                }}
                onChange={(e) => doSearch(e.target.value)}
                className="w-full pl-9 pr-3 py-2 border border-gray-300 rounded-md text-sm focus:ring-2 focus:ring-blue-500 outline-none cursor-pointer"
              />
              {searchResults.length > 0 && !collapsed && (
                <div className="absolute top-full left-0 right-0 mt-1 bg-white border border-gray-300 rounded-md shadow-lg z-50 max-h-64 overflow-y-auto">
                  {searchResults.map((r, idx) => (
                    <Link
                      key={idx}
                      href={
                        r.reactUrl && r.reactUrl.trim()
                          ? r.reactUrl
                          : (r.formUrl ?? "#")
                      }
                      className="block px-4 py-2 text-sm text-gray-700 hover:bg-blue-50 hover:text-blue-600 border-b border-gray-100 last:border-b-0"
                      onClick={() => {
                        setSearchResults([]);
                        setSearchTerm("");
                      }}
                    >
                      {r.text.trim()}
                    </Link>
                  ))}
                </div>
              )}
            </div>
          </div>

          {/* Menu Items */}
          <div className="py-4">
            {menuGroups.map((group) => (
              <div key={group.mainMenuNo} className="mb-2">
                <div
                  className={`w-full px-4 py-3 transition-colors duration-200 ${styles.menuItem}`}
                >
                  <div className="flex items-center justify-between">
                    <button
                      onClick={() => {
                        if (collapsed) {
                          openGroupModal(group);
                        } else if (openMode === "modal") {
                          openGroupModal(group);
                        } else {
                          toggleMenu(group.mainMenuNo);
                        }
                      }}
                      title={group.mainTitle}
                      className={`w-full font-medium text-sm flex items-center gap-3 ${collapsed ? "justify-center" : "text-left"}`}
                    >
                      {collapsed ? (
                        renderMenuIcon(group, 24)
                      ) : (
                        <div className="flex items-center gap-2">
                          {renderMenuIcon(group)}
                          <span>{group.mainTitle}</span>
                        </div>
                      )}
                    </button>
                    {!collapsed && (
                      <div className="flex items-center gap-2">
                        <button
                          onClick={() => toggleMenu(group.mainMenuNo)}
                          className="p-1 rounded hover:bg-gray-100"
                          aria-label="Toggle"
                        >
                          <ChevronDown
                            size={18}
                            className={`transition-transform duration-200 ${
                              expandedMenus.has(group.mainMenuNo)
                                ? "rotate-180"
                                : ""
                            }`}
                          />
                        </button>
                      </div>
                    )}
                  </div>
                </div>

                {expandedMenus.has(group.mainMenuNo) && (
                  <div className="bg-gray-50">
                    {group.columns.map((column, idx) => {
                      const colOpen =
                        expandedColumns.get(group.mainMenuNo)?.has(idx) ??
                        false;
                      return (
                        <div
                          key={idx}
                          className={`${collapsed ? "px-2" : "px-4"}`}
                        >
                          <div className="flex items-center justify-between gap-2">
                            <button
                              onClick={() => {
                                if (collapsed) {
                                  openGroupModal({
                                    ...group,
                                    columns: [column],
                                  });
                                } else if (openMode === "modal") {
                                  openGroupModal({
                                    ...group,
                                    columns: [column],
                                  });
                                } else {
                                  toggleColumn(group.mainMenuNo, idx);
                                }
                              }}
                              className="w-full text-left px-3 py-2 rounded flex items-center justify-between hover:bg-gray-100"
                            >
                              <span
                                className={`text-sm font-medium text-gray-700 ${collapsed ? "truncate" : ""}`}
                              >
                                {column.title || ""}
                              </span>
                              <ChevronDown
                                className={`${colOpen ? "rotate-180" : ""}`}
                                size={16}
                              />
                            </button>
                          </div>
                          {colOpen && (
                            <div className="mt-1">
                              {column.items.map((item, itemIdx) => (
                                <button
                                  key={itemIdx}
                                  onClick={() => {
                                    const link = getCleanLink(item);
                                    if (collapsed) {
                                      openItemModal(item.label, link);
                                    } else if (openMode === "modal") {
                                      openItemModal(item.label, link);
                                    } else {
                                      if (link && link !== "#") {
                                        window.location.href = link;
                                      }
                                      setIsOpen(false);
                                    }
                                  }}
                                  className="w-full text-left pl-6 pr-3 py-2 text-sm text-gray-700 hover:bg-blue-50"
                                >
                                  {item.label}
                                </button>
                              ))}
                            </div>
                          )}
                        </div>
                      );
                    })}
                  </div>
                )}
              </div>
            ))}
          </div>
        </div>
        {/* collapse toggle fixed below scroll area */}
        <div className="flex-shrink-0 flex justify-center items-center pb-3 pt-3 bg-[#dc3545] border-t border-red-600">
          <button
            onClick={() => setCollapsed((c) => !c)}
            title={collapsed ? "Expand sidebar" : "Collapse sidebar"}
            className="p-2 rounded-lg text-white hover:bg-red-700 transition-all duration-200 focus:outline-none focus:ring-2 focus:ring-white/30"
          >
            {collapsed ? (
              <ChevronDown size={20} className="-rotate-90" />
            ) : (
              <ChevronDown size={20} className="rotate-90" />
            )}
          </button>
        </div>
      </nav>

      {/* search modal overlay - shown when collapsed and triggered */}
      {showSearch && collapsed && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
          <div
            className="fixed inset-0 bg-black/40"
            onClick={() => setShowSearch(false)}
          />
          <div
            ref={searchRef}
            className="relative z-60 w-[min(600px,90%)] max-h-[80vh] overflow-y-auto bg-white rounded shadow-lg custom-scrollbar"
          >
            {/* header */}
            <div className="flex items-center justify-between p-4 bg-[#dc3545] text-white rounded-t">
              <div className="flex items-center gap-2">
                <Search size={20} />
                <h3 className="text-lg font-semibold">Search Menu</h3>
              </div>
              <button
                onClick={() => setShowSearch(false)}
                className="p-1.5 rounded-lg border border-white/30 text-white hover:bg-white/20 hover:border-white/50 transition-all focus:outline-none"
                title="Close search"
              >
                <X size={18} />
              </button>
            </div>
            {/* body */}
            <div className="p-6">
              <div className="relative mb-6">
                <Search
                  size={20}
                  className="absolute left-4 top-1/2 transform -translate-y-1/2 text-gray-400"
                />
                <input
                  ref={searchInputRef}
                  type="text"
                  placeholder="Type to search menu items..."
                  value={searchTerm}
                  onChange={(e) => doSearch(e.target.value)}
                  className="w-full pl-12 pr-4 py-3 border-2 border-gray-300 rounded-lg text-sm focus:outline-none focus:border-[#dc3545] focus:ring-2 focus:ring-[#dc3545]/20 transition-all"
                />
              </div>
              {searchResults.length > 0 && (
                <div className="space-y-1">
                  <p className="text-xs text-gray-500 px-2 mb-3 font-medium">
                    Results ({searchResults.length})
                  </p>
                  <div className="max-h-64 overflow-y-auto rounded-lg border border-gray-200">
                    {searchResults.map((r, idx) => (
                      <Link
                        key={idx}
                        href={
                          r.reactUrl && r.reactUrl.trim()
                            ? r.reactUrl
                            : (r.formUrl ?? "#")
                        }
                        className="flex items-center px-4 py-3 text-sm text-gray-700 hover:bg-[#dc3545]/10 hover:text-[#dc3545] border-b border-gray-100 last:border-b-0 transition-colors group"
                        onClick={() => {
                          setSearchResults([]);
                          setSearchTerm("");
                          setShowSearch(false);
                        }}
                      >
                        {/* <span className="w-1 h-1 rounded-full bg-[#dc3545] mr-3 group-hover:w-2 group-hover:h-2 transition-all"></span> */}
                        <span className="flex-1 truncate">{r.text.trim()}</span>
                        {/* <ChevronDown
                          size={14}
                          className="text-gray-300 group-hover:text-[#dc3545] ml-2 transform rotate-180 transition-colors"
                        /> */}
                      </Link>
                    ))}
                  </div>
                </div>
              )}
              {searchTerm.length > 0 && searchResults.length === 0 && (
                <div className="text-center py-8">
                  <Search size={32} className="mx-auto text-gray-300 mb-2" />
                  <p className="text-gray-500 text-sm">
                    No results found for "
                    <span className="font-semibold text-gray-700">
                      {searchTerm}
                    </span>
                    "
                  </p>
                </div>
              )}
            </div>
          </div>
        </div>
      )}

      {/* Open All modal removed — replaced by Open Mode toggle */}

      {/* Single group/item modal */}
      {singleModalOpen && singlePayload && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
          <div
            className="fixed inset-0 bg-black/40"
            onClick={() => setSingleModalOpen(false)}
          />
          <div className="relative z-60 w-[min(1100px,96%)] max-h-[90vh] overflow-y-auto bg-white rounded shadow-xl custom-scrollbar">
            {/* header with red background */}
            <div className="flex items-center justify-between p-4 bg-[#dc3545] text-white rounded-t">
              <div className="flex items-center gap-3">
                <Layers size={20} />
                <h3 className="text-lg font-semibold truncate">
                  {singlePayload.type === "group"
                    ? singlePayload.group?.mainTitle || "Menu"
                    : singlePayload.item?.label}
                </h3>
              </div>
              <button
                onClick={() => setSingleModalOpen(false)}
                className="p-1.5 rounded-lg border border-white/30 text-white hover:bg-white/20 hover:border-white/50 transition-all focus:outline-none"
                title="Close"
              >
                <X size={18} />
              </button>
            </div>

            <div className="p-6">
              {singlePayload.type === "group" && singlePayload.group && (
                <div className="space-y-6">
                  {singlePayload.group.columns.map((col, ci) => (
                    <div key={ci} className="relative">
                      {col.title && (
                        <div className="mb-2">
                          <div className="bg-[#dc3545] text-white text-sm px-2 py-1 rounded-md">
                            {col.title}
                          </div>
                        </div>
                      )}
                      <div className="grid grid-cols-3 gap-3">
                        {col.items.map((it, ii) => (
                          <a
                            key={ii}
                            href={getCleanLink(it)}
                            className="flex items-center px-4 py-3 text-sm text-gray-700 hover:bg-[#dc3545]/10 hover:text-[#dc3545] border-b border-gray-100 last:border-b-0 transition-colors group"
                          >
                            {/* <span className="w-1.5 h-1.5 rounded-full bg-gray-300 group-hover:bg-[#dc3545] transition-colors"></span> */}
                            <span className="flex-1 truncate">{it.label}</span>
                            {/* <ChevronDown
                              size={14}
                              className="text-gray-300 group-hover:text-[#dc3545] transform rotate-180 transition-colors"
                            /> */}
                          </a>
                        ))}
                      </div>
                    </div>
                  ))}
                </div>
              )}

              {singlePayload.type === "item" && singlePayload.item && (
                <div className="flex flex-col items-center justify-center py-12 text-center">
                  <div className="w-16 h-16 bg-[#dc3545]/10 rounded-full flex items-center justify-center mb-4">
                    <FileText size={32} className="text-[#dc3545]" />
                  </div>
                  <h4 className="text-lg font-semibold text-gray-800 mb-6 max-w-xs">
                    {singlePayload.item.label}
                  </h4>
                  <div className="flex gap-3">
                    <button
                      onClick={() => setSingleModalOpen(false)}
                      className="px-6 py-2.5 border-2 border-gray-300 text-gray-700 rounded-lg font-medium hover:border-gray-400 hover:bg-gray-50 transition-all"
                    >
                      Cancel
                    </button>
                    <a
                      href={singlePayload.item.link}
                      className="px-6 py-2.5 bg-[#dc3545] text-white rounded-lg font-medium hover:bg-[#bb2d3b] transition-all shadow-md hover:shadow-lg"
                    >
                      Open Item
                    </a>
                  </div>
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </>
  );
}
