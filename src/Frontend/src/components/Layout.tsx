import React from 'react';
import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar';
import Header from './Header';

const Layout: React.FC = () => {
  return (
    <div className="app-layout">
      <Sidebar />
      <main className="app-content">
        <Header />
        <div className="page-body" style={{ marginTop: '1rem' }}>
          <Outlet />
        </div>
      </main>
    </div>
  );
};

export default Layout;
