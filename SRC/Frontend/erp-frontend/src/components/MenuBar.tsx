'use client';

import { useState } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useAppDispatch, useAppSelector } from '@/store/hooks';
import { setSelectedBranch } from '@/store/slices/authSlice';
import {
  Menu as MenuIcon,
  X,
  ChevronDown,
  Building,
  LayoutDashboard,
  Users,
  FolderOpen
} from 'lucide-react';

const iconMap: { [key: string]: React.ComponentType<{ className?: string }> } = {
  dashboard: LayoutDashboard,
  users: Users,
  building: Building,
  menu: MenuIcon,
  folder: FolderOpen,
};

export default function MenuBar() {
  const dispatch = useAppDispatch();
  const pathname = usePathname();
  const { user, selectedBranch } = useAppSelector((state) => state.auth);
  const isAuthenticated = !!user;

  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);
  const [showBranchMenu, setShowBranchMenu] = useState(false);
  const [openCategory, setOpenCategory] = useState<string | null>(null);

  if (!isAuthenticated || !user) return null;

  const currentBranch = user.branches.find(b => b.id === selectedBranch);
  const authorizedMenuCategories = currentBranch?.menuCategories
    .map(category => ({
      ...category,
      menus: category.menus.filter(menu => menu.authorization.canRead)
    }))
    .filter(category => category.menus.length > 0) || [];

  // Append static Reports category with Booking Reports
  const reportsCategory = {
    id: 'reports',
    name: 'Reports',
    icon: 'folder',
    menus: [
      {
        id: 'delivery-report',
        name: 'Delivery Report',
        path: '/reports',
        icon: 'menu',
        authorization: { canCreate: false, canRead: true, canUpdate: false, canDelete: false },
      },
      {
        id: 'booking-reports',
        name: 'Booking Reports',
        path: '/BookingReports',
        icon: 'menu',
        authorization: { canCreate: false, canRead: true, canUpdate: false, canDelete: false },
      },
      {
        id: 'drs-reports',
        name: 'DRS',
        path: '/Drs',
        icon: 'menu',
        authorization: { canCreate: false, canRead: true, canUpdate: false, canDelete: false },
      },
      {
        id: 'stock-reports',
        name: 'Stock',
        path: '/stock',
        icon: 'menu',
        authorization: { canCreate: false, canRead: true, canUpdate: false, canDelete: false },
      },
      {
        id: 'placement',
        name: 'Placement',
        path: '/placement',
        icon: 'menu',
        authorization: { canCreate: true, canRead: true, canUpdate: true, canDelete: false },
      },
    ],
  } as const;

  const categoriesToRender = [...authorizedMenuCategories, reportsCategory];

  const toggleCategory = (categoryId: string) => {
    setOpenCategory(openCategory === categoryId ? null : categoryId);
  };

  const handleBranchChange = (branchId: string) => {
    dispatch(setSelectedBranch(branchId));
    setShowBranchMenu(false);
    setOpenCategory(null);
  };

  return (
    <div className="bg-white shadow-sm border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-12">
          {/* Branch Selector */}
          <div className="flex items-center space-x-4">
            <div className="flex items-center space-x-2">
              <Building className="h-4 w-4 text-gray-600" />
              <div className="relative">
                <button
                  onClick={() => setShowBranchMenu(!showBranchMenu)}
                  className="flex items-center space-x-1 text-sm text-gray-700 hover:text-gray-900"
                >
                  <span>{currentBranch?.name || 'Select Branch'}</span>
                  <ChevronDown className="h-4 w-4" />
                </button>

                {showBranchMenu && (
                  <div className="absolute top-full left-0 mt-1 w-48 bg-white rounded-md shadow-lg py-2 z-50 border border-gray-200">
                    {user.branches.map((branch) => (
                      <button
                        key={branch.id}
                        onClick={() => handleBranchChange(branch.id)}
                        className="block w-full text-left px-4 py-2 text-sm text-gray-700 hover:bg-gray-100"
                      >
                        {branch.name}
                      </button>
                    ))}
                  </div>
                )}
              </div>
            </div>
          </div>

          {/* Desktop Navigation Menu */}
          <nav className="hidden md:flex space-x-4">
            {categoriesToRender.map((category, catIdx) => {
              const CategoryIcon = iconMap[(category as any).icon || 'folder'] || FolderOpen;
              const isCategoryActive = (category as any).menus.some((menu: any) => pathname === menu.path);
              const categoryKey = `${(category as any).id || (category as any).name || 'category'}-${catIdx}`;
              
              return (
                <div key={categoryKey} className="relative">
                  <button
                    onClick={() => toggleCategory((category as any).id)}
                    className={`flex items-center space-x-2 px-3 py-2 text-sm font-medium rounded-md transition-colors ${
                      isCategoryActive
                        ? 'bg-red-600 text-white'
                        : 'text-gray-700 hover:text-gray-900 hover:bg-gray-100'
                    }`}
                  >
                    <CategoryIcon className="h-4 w-4" />
                    <span>{(category as any).name}</span>
                    <ChevronDown className={`h-4 w-4 transition-transform ${openCategory === (category as any).id ? 'rotate-180' : ''}`} />
                  </button>

                  {openCategory === (category as any).id && (
                    <div className="absolute top-full left-0 mt-1 w-64 bg-white rounded-md shadow-lg py-2 z-50 border border-gray-200">
                      {(category as any).menus.map((menu: any, menuIdx: number) => {
                        const Icon = iconMap[menu.icon || 'menu'] || MenuIcon;
                        const isActive = pathname === menu.path;
                        const menuKey = `${menu.id || menu.path || menu.name || 'menu'}-${menuIdx}`;
                        
                        return (
                          <Link
                            key={menuKey}
                            href={menu.path}
                            onClick={() => setOpenCategory(null)}
                            className={`flex items-center justify-between px-4 py-2 text-sm transition-colors ${
                              isActive
                                ? 'bg-gray-100 text-gray-900'
                                : 'text-gray-700 hover:bg-gray-50 hover:text-gray-900'
                            }`}
                          >
                            <div className="flex items-center space-x-2">
                              <Icon className="h-4 w-4" />
                              <span>{menu.name}</span>
                            </div>
                            <div className="flex space-x-1">
                              {menu.authorization?.canCreate && (
                                <span className="text-xs bg-green-600 text-white px-1 rounded">C</span>
                              )}
                              {menu.authorization?.canUpdate && (
                                <span className="text-xs bg-blue-600 text-white px-1 rounded">U</span>
                              )}
                              {menu.authorization?.canDelete && (
                                <span className="text-xs bg-red-600 text-white px-1 rounded">D</span>
                              )}
                            </div>
                          </Link>
                        );
                      })}
                    </div>
                  )}
                </div>
              );
            })}
          </nav>

          {/* Mobile menu button */}
          <div className="md:hidden">
            <button
              onClick={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
              className="text-gray-700 hover:text-gray-900"
            >
              {isMobileMenuOpen ? <X className="h-6 w-6" /> : <MenuIcon className="h-6 w-6" />}
            </button>
          </div>
        </div>
      </div>

      {/* Mobile Navigation */}
      {isMobileMenuOpen && (
        <div className="md:hidden border-t border-gray-200">
          <div className="px-2 pt-2 pb-3 space-y-1">
            {/* Branch Selector */}
            <div className="px-3 py-2">
              <div className="flex items-center space-x-2">
                <Building className="h-4 w-4 text-gray-600" />
                <select
                  value={selectedBranch || ''}
                  onChange={(e) => handleBranchChange(e.target.value)}
                  className="text-sm border border-gray-300 rounded px-2 py-1"
                >
                  {user.branches.map((branch) => (
                    <option key={branch.id} value={branch.id}>
                      {branch.name}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            {/* Menu Categories */}
            {categoriesToRender.map((category, catIdx) => {
              const CategoryIcon = iconMap[(category as any).icon || 'folder'] || FolderOpen;
              const categoryKey = `${(category as any).id || (category as any).name || 'category'}-m-${catIdx}`;
              
              return (
                <div key={categoryKey}>
                  <button
                    onClick={() => toggleCategory((category as any).id)}
                    className="flex items-center justify-between w-full px-3 py-2 text-sm font-medium text-gray-700 hover:text-gray-900 hover:bg-gray-100 rounded-md"
                  >
                    <div className="flex items-center space-x-2">
                      <CategoryIcon className="h-4 w-4" />
                      <span>{(category as any).name}</span>
                    </div>
                    <ChevronDown className={`h-4 w-4 transition-transform ${openCategory === (category as any).id ? 'rotate-180' : ''}`} />
                  </button>
                  
                  {openCategory === (category as any).id && (
                    <div className="ml-4 mt-1 space-y-1">
                      {(category as any).menus.map((menu: any, menuIdx: number) => {
                        const Icon = iconMap[menu.icon || 'menu'] || MenuIcon;
                        const isActive = pathname === menu.path;
                        const menuKey = `${menu.id || menu.path || menu.name || 'menu'}-m-${menuIdx}`;
                        
                        return (
                          <Link
                            key={menuKey}
                            href={menu.path}
                            className={`flex items-center justify-between px-3 py-2 text-sm rounded-md transition-colors ${
                              isActive
                                ? 'bg-red-600 text-white'
                                : 'text-gray-700 hover:text-gray-900 hover:bg-gray-100'
                            }`}
                          >
                            <div className="flex items-center space-x-2">
                              <Icon className="h-4 w-4" />
                              <span>{menu.name}</span>
                            </div>
                            <div className="flex space-x-1">
                              {menu.authorization?.canCreate && (
                                <span className="text-xs bg-green-600 text-white px-1 rounded">C</span>
                              )}
                              {menu.authorization?.canUpdate && (
                                <span className="text-xs bg-blue-600 text-white px-1 rounded">U</span>
                              )}
                              {menu.authorization?.canDelete && (
                                <span className="text-xs bg-red-600 text-white px-1 rounded">D</span>
                              )}
                            </div>
                          </Link>
                        );
                      })}
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
}
