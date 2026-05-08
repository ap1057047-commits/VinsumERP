"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useLogin } from "@/hooks/useAuth";
import Image from "next/image";
import {
  User,
  Lock,
  Eye,
  EyeOff,
  AlertCircle,
  Shield,
  TrendingUp,
  Users,
} from "lucide-react";

/**
 * FINAL SIGNIN PAGE
 * Desktop: Split screen with animated background (signin1)
 * Mobile: Centered card with background overlay (signin2)
 */

export default function SignInPage() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [errors, setErrors] = useState({ username: "", password: "" });
  const { mutate: login, isPending, isError, error } = useLogin();
  const router = useRouter();

  const validate = () => {
    const newErrors = { username: "", password: "" };
    let isValid = true;

    if (!username) {
      newErrors.username = "Username is required";
      isValid = false;
    } else if (username.length < 3) {
      newErrors.username = "Username must be at least 3 characters";
      isValid = false;
    }

    if (!password) {
      newErrors.password = "Password is required";
      isValid = false;
    } else if (password.length < 4) {
      newErrors.password = "Password must be at least 4 characters";
      isValid = false;
    }

    setErrors(newErrors);
    return isValid;
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;
    login(
      { username, password },
      {
        onSuccess: () => router.push("/"),
      },
    );
  };

  return (
    <>
      {/* DESKTOP VERSION - Split Screen */}
      <div className="hidden lg:flex min-h-screen">
        {/* Left Side - Branding with Animated Background */}
        <div className="lg:w-1/2 bg-gradient-to-br from-red-600 via-red-700 to-red-900 relative overflow-hidden">
          {/* Animated Background Elements */}
          <div className="absolute inset-0">
            <div className="absolute top-20 left-20 w-72 h-72 bg-white/10 rounded-full blur-3xl animate-pulse"></div>
            <div
              className="absolute bottom-20 right-20 w-96 h-96 bg-red-800/30 rounded-full blur-3xl animate-pulse"
              style={{ animationDelay: "1s" }}
            ></div>
            <div
              className="absolute top-1/2 left-1/2 w-64 h-64 bg-white/5 rounded-full blur-2xl animate-pulse"
              style={{ animationDelay: "2s" }}
            ></div>
          </div>

          {/* Content */}
          <div className="relative z-10 flex flex-col justify-center items-center w-full h-full px-12 text-white">
            <div className="max-w-lg text-center">
              <div className="mb-8 bg-white rounded-xl p-5 shadow-2xl inline-block transform hover:scale-105 transition-transform duration-300">
                <Image
                  src="/VinsumLogo.png"
                  alt="Vinsum Axpress Logo"
                  width={180}
                  height={80}
                  className="object-contain"
                  priority
                />
              </div>
              <h1 className="text-5xl font-bold mb-4 animate-fade-in">
                Vinsum Axpress
              </h1>
              <p className="text-xl text-red-100 mb-8">
                Enterprise Resource Planning System
              </p>

              {/* Feature Highlights */}
              <div className="space-y-4 text-red-50">
                <div className="flex items-start space-x-4 bg-white/10 backdrop-blur-sm rounded-lg p-4 transform hover:scale-105 transition-transform">
                  <Shield className="w-6 h-6 flex-shrink-0 mt-1" />
                  <div className="text-left">
                    <h3 className="font-semibold mb-1">Secure & Reliable</h3>
                    <p className="text-sm text-red-100">
                      Enterprise-grade security for your logistics operations
                    </p>
                  </div>
                </div>
                <div className="flex items-start space-x-4 bg-white/10 backdrop-blur-sm rounded-lg p-4 transform hover:scale-105 transition-transform">
                  <TrendingUp className="w-6 h-6 flex-shrink-0 mt-1" />
                  <div className="text-left">
                    <h3 className="font-semibold mb-1">Real-Time Analytics</h3>
                    <p className="text-sm text-red-100">
                      Track and optimize your business performance
                    </p>
                  </div>
                </div>
                <div className="flex items-start space-x-4 bg-white/10 backdrop-blur-sm rounded-lg p-4 transform hover:scale-105 transition-transform">
                  <Users className="w-6 h-6 flex-shrink-0 mt-1" />
                  <div className="text-left">
                    <h3 className="font-semibold mb-1">Unified Platform</h3>
                    <p className="text-sm text-red-100">
                      Streamline operations across all departments
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Right Side - Login Form */}
        <div className="flex-1 flex items-center justify-center bg-gray-50 px-8">
          <div className="w-full max-w-md">
            <div className="bg-white rounded-2xl shadow-xl p-8">
              <div className="mb-8">
                <h2 className="text-3xl font-bold text-gray-900 mb-2">
                  Welcome Back
                </h2>
                <p className="text-gray-600">Sign in to access your account</p>
              </div>

              <form onSubmit={handleSubmit} className="space-y-6">
                {isError && (
                  <div className="bg-red-50 border-l-4 border-red-500 p-4 rounded-r-lg">
                    <div className="flex items-start">
                      <AlertCircle className="w-5 h-5 text-red-500 mr-3 flex-shrink-0 mt-0.5" />
                      <div>
                        <h3 className="text-sm font-semibold text-red-800">
                          Authentication Failed
                        </h3>
                        <p className="text-sm text-red-700 mt-1">
                          {error?.message ||
                            "Invalid username or password. Please try again."}
                        </p>
                      </div>
                    </div>
                  </div>
                )}

                <div>
                  <label
                    htmlFor="username"
                    className="block text-sm font-semibold text-gray-700 mb-2"
                  >
                    Username
                  </label>
                  <div className="relative">
                    <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <User className="h-5 w-5 text-gray-400" />
                    </div>
                    <input
                      id="username"
                      type="text"
                      value={username}
                      onChange={(e) => {
                        setUsername(e.target.value);
                        setErrors((prev) => ({ ...prev, username: "" }));
                      }}
                      disabled={isPending}
                      className={`block w-full pl-12 pr-4 py-3.5 border rounded-xl text-gray-900 placeholder-gray-400 focus:outline-none focus:ring-2 transition-all ${
                        errors.username
                          ? "border-red-500 focus:ring-red-500 bg-red-50"
                          : "border-gray-300 focus:ring-red-500 focus:border-transparent"
                      }`}
                      placeholder="Enter your username"
                    />
                  </div>
                  {errors.username && (
                    <div className="mt-1.5 text-sm text-red-600">
                      {errors.username}
                    </div>
                  )}
                </div>

                <div>
                  <label
                    htmlFor="password"
                    className="block text-sm font-semibold text-gray-700 mb-2"
                  >
                    Password
                  </label>
                  <div className="relative">
                    <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <Lock className="h-5 w-5 text-gray-400" />
                    </div>
                    <input
                      id="password"
                      type={showPassword ? "text" : "password"}
                      value={password}
                      onChange={(e) => {
                        setPassword(e.target.value);
                        setErrors((prev) => ({ ...prev, password: "" }));
                      }}
                      disabled={isPending}
                      className={`block w-full pl-12 pr-12 py-3.5 border rounded-xl text-gray-900 placeholder-gray-400 focus:outline-none focus:ring-2 transition-all ${
                        errors.password
                          ? "border-red-500 focus:ring-red-500 bg-red-50"
                          : "border-gray-300 focus:ring-red-500 focus:border-transparent"
                      }`}
                      placeholder="Enter your password"
                    />
                    <button
                      type="button"
                      onClick={() => setShowPassword(!showPassword)}
                      disabled={isPending}
                      className="absolute inset-y-0 right-0 pr-4 flex items-center text-gray-400 hover:text-gray-600 transition-colors"
                    >
                      {showPassword ? (
                        <EyeOff className="h-5 w-5" />
                      ) : (
                        <Eye className="h-5 w-5" />
                      )}
                    </button>
                  </div>
                  {errors.password && (
                    <div className="mt-1.5 text-sm text-red-600">
                      {errors.password}
                    </div>
                  )}
                </div>

                <div className="flex items-center justify-between">
                  <label className="flex items-center cursor-pointer group">
                    <input
                      type="checkbox"
                      disabled={isPending}
                      className="w-4 h-4 text-red-600 bg-gray-100 border-gray-300 rounded focus:ring-red-500"
                    />
                    <span className="ml-2 text-sm text-gray-700 group-hover:text-gray-900">
                      Remember me
                    </span>
                  </label>
                  <a
                    href="#"
                    className="text-sm font-medium text-red-600 hover:text-red-700 transition-colors"
                  >
                    Forgot password?
                  </a>
                </div>

                <button
                  type="submit"
                  disabled={isPending || !username || !password}
                  className={`w-full py-3.5 px-4 rounded-xl font-semibold text-white text-base transition-all duration-200 ${
                    isPending || !username || !password
                      ? "bg-gray-400 cursor-not-allowed"
                      : "bg-gradient-to-r from-red-600 to-red-700 hover:from-red-700 hover:to-red-800 shadow-lg hover:shadow-xl transform hover:-translate-y-0.5"
                  }`}
                >
                  {isPending ? (
                    <div className="flex items-center justify-center">
                      <svg
                        className="animate-spin h-5 w-5 mr-3"
                        fill="none"
                        viewBox="0 0 24 24"
                      >
                        <circle
                          className="opacity-25"
                          cx="12"
                          cy="12"
                          r="10"
                          stroke="currentColor"
                          strokeWidth="4"
                        ></circle>
                        <path
                          className="opacity-75"
                          fill="currentColor"
                          d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
                        ></path>
                      </svg>
                      Signing in...
                    </div>
                  ) : (
                    "Sign In"
                  )}
                </button>
              </form>

              <div className="mt-8 pt-6 border-t border-gray-200">
                <p className="text-xs text-gray-600 text-center mb-3 font-semibold">
                  Need Help?
                </p>
                <div className="grid grid-cols-2 gap-3 text-xs">
                  <div className="bg-gray-50 rounded-lg p-3">
                    <p className="font-semibold text-gray-800 mb-1">
                      IT Support
                    </p>
                    <p className="text-gray-600">
                      it.support@vinsumaxpress.com
                    </p>
                    <p className="text-gray-600">📞 08588890462</p>
                  </div>
                  <div className="bg-gray-50 rounded-lg p-3">
                    <p className="font-semibold text-gray-800 mb-1">
                      Help Desk
                    </p>
                    <p className="text-gray-600">Available 24/7</p>
                  </div>
                </div>
              </div>
            </div>

            <div className="mt-6 text-center">
              <p className="text-xs text-gray-500">
                © {new Date().getFullYear()} Vinsum Axpress India Pvt. Ltd. All
                rights reserved.
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* MOBILE VERSION - Full Screen */}
      <div className="lg:hidden min-h-screen flex flex-col bg-white">
        {/* Mobile Header */}
        <div className="bg-gradient-to-r from-red-600 to-red-700 px-6 py-8 text-center">
          <div className="bg-white rounded-xl p-4 inline-block mb-4 shadow-lg">
            <Image
              src="/VinsumLogo.png"
              alt="Vinsum Axpress Logo"
              width={140}
              height={65}
              className="object-contain"
              priority
            />
          </div>
          <h1 className="text-2xl font-bold text-white mb-2">Vinsum Axpress</h1>
          <p className="text-red-100 text-sm">
            Enterprise Resource Planning System
          </p>
        </div>

        {/* Form Section - Full Screen */}
        <div className="flex-1 px-6 py-8 overflow-y-auto">
          <div className="mb-6">
            <h2 className="text-2xl font-bold text-gray-900 mb-2">
              Welcome Back
            </h2>
            <p className="text-gray-600 text-sm">
              Sign in to access your account
            </p>
          </div>

          <form onSubmit={handleSubmit} className="space-y-5">
            {isError && (
              <div className="bg-red-50 border-l-4 border-red-500 p-4 rounded-r-lg">
                <div className="flex items-start">
                  <AlertCircle className="w-5 h-5 text-red-500 mr-3 flex-shrink-0 mt-0.5" />
                  <div>
                    <h3 className="text-sm font-semibold text-red-800">
                      Authentication Failed
                    </h3>
                    <p className="text-sm text-red-700 mt-1">
                      {error?.message ||
                        "Invalid username or password. Please try again."}
                    </p>
                  </div>
                </div>
              </div>
            )}

            <div>
              <label
                htmlFor="username-mobile"
                className="block text-sm font-semibold text-gray-700 mb-2"
              >
                Username
              </label>
              <div className="relative">
                <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                  <User className="h-5 w-5 text-gray-400" />
                </div>
                <input
                  id="username-mobile"
                  type="text"
                  value={username}
                  onChange={(e) => {
                    setUsername(e.target.value);
                    setErrors((prev) => ({ ...prev, username: "" }));
                  }}
                  disabled={isPending}
                  className={`block w-full pl-12 pr-4 py-3.5 border rounded-xl text-gray-900 placeholder-gray-400 focus:outline-none focus:ring-2 transition-all ${
                    errors.username
                      ? "border-red-500 focus:ring-red-500 bg-red-50"
                      : "border-gray-300 focus:ring-red-500 focus:border-transparent"
                  }`}
                  placeholder="Enter your username"
                />
              </div>
              {errors.username && (
                <div className="mt-1.5 text-sm text-red-600">
                  {errors.username}
                </div>
              )}
            </div>

            <div>
              <label
                htmlFor="password-mobile"
                className="block text-sm font-semibold text-gray-700 mb-2"
              >
                Password
              </label>
              <div className="relative">
                <div className="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                  <Lock className="h-5 w-5 text-gray-400" />
                </div>
                <input
                  id="password-mobile"
                  type={showPassword ? "text" : "password"}
                  value={password}
                  onChange={(e) => {
                    setPassword(e.target.value);
                    setErrors((prev) => ({ ...prev, password: "" }));
                  }}
                  disabled={isPending}
                  className={`block w-full pl-12 pr-12 py-3.5 border rounded-xl text-gray-900 placeholder-gray-400 focus:outline-none focus:ring-2 transition-all ${
                    errors.password
                      ? "border-red-500 focus:ring-red-500 bg-red-50"
                      : "border-gray-300 focus:ring-red-500 focus:border-transparent"
                  }`}
                  placeholder="Enter your password"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword(!showPassword)}
                  disabled={isPending}
                  className="absolute inset-y-0 right-0 pr-4 flex items-center text-gray-400 hover:text-gray-600 transition-colors"
                >
                  {showPassword ? (
                    <EyeOff className="h-5 w-5" />
                  ) : (
                    <Eye className="h-5 w-5" />
                  )}
                </button>
              </div>
              {errors.password && (
                <div className="mt-1.5 text-sm text-red-600">
                  {errors.password}
                </div>
              )}
            </div>

            <div className="flex items-center justify-between">
              <label className="flex items-center cursor-pointer group">
                <input
                  type="checkbox"
                  disabled={isPending}
                  className="w-4 h-4 text-red-600 bg-gray-100 border-gray-300 rounded focus:ring-red-500 focus:ring-2"
                />
                <span className="ml-2 text-sm text-gray-700 group-hover:text-gray-900">
                  Remember me
                </span>
              </label>
              <a
                href="#"
                className="text-sm font-medium text-red-600 hover:text-red-700 transition-colors"
              >
                Forgot password?
              </a>
            </div>

            <button
              type="submit"
              disabled={isPending || !username || !password}
              className={`w-full py-3.5 px-4 rounded-xl font-semibold text-white text-base transition-all duration-200 ${
                isPending || !username || !password
                  ? "bg-gray-400 cursor-not-allowed"
                  : "bg-gradient-to-r from-red-600 to-red-700 hover:from-red-700 hover:to-red-800 shadow-lg hover:shadow-xl transform hover:-translate-y-0.5"
              }`}
            >
              {isPending ? (
                <div className="flex items-center justify-center">
                  <svg
                    className="animate-spin h-5 w-5 mr-3"
                    fill="none"
                    viewBox="0 0 24 24"
                  >
                    <circle
                      className="opacity-25"
                      cx="12"
                      cy="12"
                      r="10"
                      stroke="currentColor"
                      strokeWidth="4"
                    ></circle>
                    <path
                      className="opacity-75"
                      fill="currentColor"
                      d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
                    ></path>
                  </svg>
                  Signing in...
                </div>
              ) : (
                "Sign In"
              )}
            </button>
          </form>

          {/* Support Info */}
          <div className="mt-8 pt-6 border-t border-gray-200">
            <p className="text-xs text-gray-600 text-center mb-3 font-semibold">
              Need Help?
            </p>
            <div className="grid grid-cols-2 gap-3 text-xs">
              <div className="bg-gray-50 rounded-lg p-3">
                <p className="font-semibold text-gray-800 mb-1">IT Support</p>
                <p className="text-gray-600">it.support@vinsumaxpress.com</p>
                <p className="text-gray-600">📞 08588890462</p>
              </div>
              <div className="bg-gray-50 rounded-lg p-3">
                <p className="font-semibold text-gray-800 mb-1">Help Desk</p>
                <p className="text-gray-600">Available 24/7</p>
              </div>
            </div>
          </div>

          {/* Footer */}
          <div className="mt-8 pt-4 border-t border-gray-200 text-center">
            <p className="text-xs text-gray-500">
              © {new Date().getFullYear()} Vinsum Axpress India Pvt. Ltd. All
              rights reserved.
            </p>
            <p className="text-xs text-gray-400 mt-1">
              Secure login • Unauthorized access is prohibited
            </p>
          </div>
        </div>
      </div>
    </>
  );
}
