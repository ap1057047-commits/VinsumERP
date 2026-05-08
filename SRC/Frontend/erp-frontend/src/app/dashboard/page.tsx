'use client';

import DashboardLayout from '@/components/DashboardLayout';
import { useAppSelector } from '@/store/hooks';
import {
  Users,
  Building,
  Menu as MenuIcon,
  Shield,
  CheckCircle,
  XCircle,
  FolderOpen
} from 'lucide-react';

export default function DashboardPage() {
  const { user } = useAppSelector((state) => state.auth);

  if (!user) return null;

  const currentBranch = user.branches[0];
  const authorizedMenuCategories = currentBranch?.menuCategories
    .map(category => ({
      ...category,
      menus: category.menus.filter(menu => menu.authorization.canRead)
    }))
    .filter(category => category.menus.length > 0) || [];

  const totalMenus = authorizedMenuCategories.reduce((total, category) => total + category.menus.length, 0);

  const getPermissionIcon = (hasPermission: boolean) => {
    return hasPermission ? (
      <CheckCircle className="h-4 w-4 text-green-500" />
    ) : (
      <XCircle className="h-4 w-4 text-red-500" />
    );
  };

  const auth = useAppSelector(state => state.auth);

  return (
    <DashboardLayout>
      <div className="space-y-6">
        {/* Welcome Section */}
        <div className="bg-white rounded-lg shadow p-6">
          <h2 className="text-2xl font-bold text-gray-900 mb-2">
            Welcome, {user.username}!
          </h2>
          <p className="text-gray-600">
            You are logged in as a <span className="font-semibold">{user.role}</span>
          </p>
        </div>

        {/* User Information */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          <div className="bg-white rounded-lg shadow p-6">
            <div className="flex items-center">
              <Users className="h-8 w-8 text-blue-500" />
              <h3 className="ml-3 text-lg font-medium text-gray-900">User Info</h3>
            </div>
            <div className="mt-4 space-y-2">
              <p><span className="font-medium">Username:</span> {user.username}</p>
              <p><span className="font-medium">Email:</span> {user.email}</p>
              <p><span className="font-medium">Role:</span> {user.role}</p>
            </div>
          </div>

          <div className="bg-white rounded-lg shadow p-6">
            <div className="flex items-center">
              <Building className="h-8 w-8 text-green-500" />
              <h3 className="ml-3 text-lg font-medium text-gray-900">Current Branch</h3>
            </div>
            <div className="mt-4 space-y-2">
              <p><span className="font-medium">Name:</span> {currentBranch?.name}</p>
              <p><span className="font-medium">Code:</span> {currentBranch?.code}</p>
              <p><span className="font-medium">Menu Categories:</span> {authorizedMenuCategories.length}</p>
              <p><span className="font-medium">Available Menus:</span> {totalMenus}</p>
            </div>
          </div>

          <div className="bg-white rounded-lg shadow p-6">
            <div className="flex items-center">
              <Shield className="h-8 w-8 text-purple-500" />
              <h3 className="ml-3 text-lg font-medium text-gray-900">Permissions</h3>
            </div>
            <div className="mt-4 space-y-2">
              <p className="flex items-center justify-between">
                <span>Create Access:</span>
                {getPermissionIcon(authorizedMenuCategories.some(cat => cat.menus.some(m => m.authorization.canCreate)))}
              </p>
              <p className="flex items-center justify-between">
                <span>Update Access:</span>
                {getPermissionIcon(authorizedMenuCategories.some(cat => cat.menus.some(m => m.authorization.canUpdate)))}
              </p>
              <p className="flex items-center justify-between">
                <span>Delete Access:</span>
                {getPermissionIcon(authorizedMenuCategories.some(cat => cat.menus.some(m => m.authorization.canDelete)))}
              </p>
            </div>
          </div>
        </div>

        {/* Menu Categories and Menus */}
        <div className="bg-white rounded-lg shadow">
          <div className="px-6 py-4 border-b border-gray-200">
            <h3 className="text-lg font-medium text-gray-900">Available Menu Categories</h3>
          </div>
          <div className="p-6">
            <div className="space-y-6">
              {authorizedMenuCategories.map((category) => (
                <div key={category.id} className="border border-gray-200 rounded-lg p-4">
                  <div className="flex items-center mb-4">
                    <FolderOpen className="h-5 w-5 text-gray-500 mr-2" />
                    <h4 className="font-medium text-gray-900">{category.name}</h4>
                    {category.description && (
                      <span className="ml-2 text-sm text-gray-500">({category.description})</span>
                    )}
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
                    {category.menus.map((menu) => (
                      <div key={menu.id} className="border border-gray-200 rounded-lg p-3 bg-gray-50">
                        <div className="flex items-center mb-2">
                          <MenuIcon className="h-4 w-4 text-gray-500 mr-2" />
                          <h5 className="font-medium text-gray-900 text-sm">{menu.name}</h5>
                        </div>
                        <p className="text-xs text-gray-600 mb-2">Path: {menu.path}</p>
                        <div className="flex space-x-1">
                          {menu.authorization.canCreate && (
                            <span className="inline-flex items-center px-1.5 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-800">
                              C
                            </span>
                          )}
                          {menu.authorization.canUpdate && (
                            <span className="inline-flex items-center px-1.5 py-0.5 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                              U
                            </span>
                          )}
                          {menu.authorization.canDelete && (
                            <span className="inline-flex items-center px-1.5 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-800">
                              D
                            </span>
                          )}
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}
