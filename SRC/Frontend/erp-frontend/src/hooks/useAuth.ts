import { useMutation, useQuery } from '@tanstack/react-query';
import { authAPI } from '@/lib/api';
import { useAppDispatch } from '@/store/hooks';
import { setAuth } from '@/store/slices/authSlice';
import { useRouter } from 'next/navigation';

export const useLogin = () => {
  const dispatch = useAppDispatch();
  const router = useRouter();

  return useMutation({
    mutationFn: authAPI.login,
    onSuccess: (data) => {
      const { accessToken, refreshToken, user, branchType } = data.data;
      
      // Permissive: Only block if user is null or explicitly invalid credentials
      if (!user || user.branchType === "INVALID_CREDENTIALS") {
        throw new Error(branchType || "INVALID_CREDENTIALS");
      }

      // Save to Redux store
      dispatch(setAuth({ user, accessToken, refreshToken, userDetail: data.data }));

      // Also save to localStorage for API interceptor and session persistence
      localStorage.setItem('accessToken', accessToken);
      localStorage.setItem('refreshToken', refreshToken);
      localStorage.setItem('userRole', user?.role || 'USER');
      localStorage.setItem('userName', user?.username || 'User');
      localStorage.setItem('userCode', user?.id || '1');
      localStorage.setItem('userBranchType', user?.branchType || '');
      localStorage.setItem('userDepartment', user?.department || '');
      localStorage.setItem('userImage', user?.profileImage || '');

      router.push('/dashboard');
    },
    onError: (error) => {
      console.error('Login failed:', error);
    },
  });
};

export const useCurrentUser = () => {
  return useQuery({
    queryKey: ['currentUser'],
    queryFn: authAPI.getCurrentUser,
    enabled: typeof window !== "undefined" && !!localStorage.getItem("accessToken")
  });
};
