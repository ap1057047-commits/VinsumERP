import { createSlice, PayloadAction } from "@reduxjs/toolkit";

export interface User {
  id: string;
  username: string;
  email: string;
  role: string;
  branches: Branch[];
  branchType: string;
  profileImage?: string;
}

export interface Branch {
  id: string;
  name: string;
  code: string;
  menuCategories: MenuCategory[];
}

export interface MenuCategory {
  id: string;
  name: string;
  description?: string;
  icon?: string;
  displayOrder: number;
  menus: Menu[];
}

export interface Menu {
  id: string;
  name: string;
  path: string;
  icon?: string;
  displayOrder: number;
  authorization: Authorization;
}

export interface Authorization {
  canCreate: boolean;
  canRead: boolean;
  canUpdate: boolean;
  canDelete: boolean;
}

interface AuthState {
  user: User | null;
  accessToken: string | null;
  refreshToken: string | null;
  isAuthenticated: boolean;
  selectedBranch: string | null;
  userDetail: any;
  selectedBranchCode: string | null;
}

const initialState: AuthState = {
  user: null,
  accessToken: null,
  refreshToken: null,
  isAuthenticated: false,
  selectedBranch: null,
  userDetail: null,
  selectedBranchCode: null,
};

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {
    setAuth: (
      state,
      action: PayloadAction<{
        user: User;
        accessToken: string;
        refreshToken: string;
        userDetail: any;
      }>
    ) => {
      state.user = action.payload.user;
      state.accessToken = action.payload.accessToken;
      state.refreshToken = action.payload.refreshToken;
      state.isAuthenticated = true;
      state.selectedBranchCode = action.payload.userDetail.branch;
      state.userDetail = { ...action.payload.userDetail, erpType: 1 };
      // Set the first branch as selected by default
      state.selectedBranch = action.payload.user.branches[0]?.id || null;
    },
    logout: (state) => {
      state.user = null;
      state.accessToken = null;
      state.refreshToken = null;
      state.isAuthenticated = false;
      state.selectedBranch = null;
    },
    updateUser: (state, action: PayloadAction<User>) => {
      state.user = action.payload;
    },
    setSelectedBranch: (state, action: PayloadAction<string>) => {
      state.selectedBranch = action.payload;
    },
    updateSelectedBranchCode: (state, action: PayloadAction<string>) => {
      state.selectedBranchCode = action.payload;
    },
  },
});

export const {
  setAuth,
  logout,
  updateUser,
  setSelectedBranch,
  updateSelectedBranchCode,
} = authSlice.actions;
export default authSlice.reducer;
