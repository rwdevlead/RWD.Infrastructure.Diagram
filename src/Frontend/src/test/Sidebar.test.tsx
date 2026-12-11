import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import Sidebar from '../components/Sidebar';

describe('Sidebar Component', () => {
  it('renders brand name correctly', () => {
    render(
      <MemoryRouter>
        <Sidebar />
      </MemoryRouter>
    );

    expect(screen.getByText('InfraDraw')).toBeInTheDocument();
  });

  it('renders primary navigation links', () => {
    render(
      <MemoryRouter>
        <Sidebar />
      </MemoryRouter>
    );

    expect(screen.getByText('Dashboard')).toBeInTheDocument();
    expect(screen.getByText('Hardware Hosts')).toBeInTheDocument();
    expect(screen.getByText('Virtual Machines')).toBeInTheDocument();
    expect(screen.getByText('Services & Apps')).toBeInTheDocument();
    expect(screen.getByText('Storage Pools')).toBeInTheDocument();
    expect(screen.getByText('Network Shares')).toBeInTheDocument();
    expect(screen.getByText('Networks')).toBeInTheDocument();
    expect(screen.getByText('Network Diagram')).toBeInTheDocument();
    expect(screen.getByText('Documentation')).toBeInTheDocument();
    expect(screen.getByText('Settings')).toBeInTheDocument();
    expect(screen.getByText('Help & Guide')).toBeInTheDocument();
  });
});
