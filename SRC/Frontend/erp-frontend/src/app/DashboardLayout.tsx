'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAppSelector } from '@/store/hooks';
import Header from '@/components/Header';
import MenuBar from '@/components/MenuBar';
import LoginForm from './LoginForm/page';

export default function PrivateLayout({ children }: { children: React.ReactNode }) {
  const { user, isAuthenticated } = useAppSelector((state) => state.auth);
  const router = useRouter();

  useEffect(() => {
    if (!isAuthenticated || !user) {
      router.push('/LoginForm');
    }
  }, [isAuthenticated, user, router]);


  return (
    <div className="min-h-screen bg-gray-50">
      <Header />
      <MenuBar />
      {!isAuthenticated || !user&&
       <LoginForm/>}
      <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
        {children}
      </main>
    </div>
  );
}
