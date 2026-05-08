import React from 'react'

export const MainLoginPage = () => {
  return (
    <div> <div className="bg-white rounded-lg shadow-sm border border-gray-200 p-6">
          <div className="text-center">
            <h1 className="text-2xl font-bold text-gray-900 mb-4">
              Vinsum Axpress ERP System
            </h1>
            <p className="text-gray-600 mb-6">
              Welcome to the comprehensive ERP solution for managing your business operations
            </p>
            
            {/* Login Section */}
            <div className="max-w-md mx-auto bg-gray-50 p-6 rounded-lg">
              <h3 className="text-lg font-semibold text-gray-900 mb-4">Login to Access System</h3>
              <div className="space-y-4">
                <div className="text-left">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Username</label>
                  <input
                    type="text"
                    placeholder="admin@erp.com"
                    className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-red-500"
                    readOnly
                  />
                </div>
                <div className="text-left">
                  <label className="block text-sm font-medium text-gray-700 mb-1">Password</label>
                  <input
                    type="password"
                    placeholder="Admin@123"
                    className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-red-500"
                    readOnly
                  />
                </div>
                <button
                  onClick={() => router.push('/login')}
                  className="w-full bg-red-600 text-white py-2 px-4 rounded-md hover:bg-red-700 transition-colors"
                >
                  Login to System
                </button>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mt-8">
              <div className="bg-blue-50 p-4 rounded-lg">
                <h3 className="font-semibold text-blue-900 mb-2">Marketing</h3>
                <p className="text-blue-700 text-sm">Manage marketing campaigns and customer relationships</p>
              </div>
              <div className="bg-green-50 p-4 rounded-lg">
                <h3 className="font-semibold text-green-900 mb-2">Operations</h3>
                <p className="text-green-700 text-sm">Streamline day-to-day business operations</p>
              </div>
              <div className="bg-purple-50 p-4 rounded-lg">
                <h3 className="font-semibold text-purple-900 mb-2">Billing</h3>
                <p className="text-purple-700 text-sm">Handle invoicing and payment processing</p>
              </div>
            </div>
          </div>
        </div></div>
  )
}
