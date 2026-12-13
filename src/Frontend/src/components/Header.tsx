import React, { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiService } from '../api/client';
import { InventorySearchResult } from '../api/types';

const Header: React.FC = () => {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<InventorySearchResult[]>([]);
  const [loading, setLoading] = useState(false);
  const [showDropdown, setShowDropdown] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);
  const navigate = useNavigate();

  useEffect(() => {
    const handleOutsideClick = (e: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target as Node)) {
        setShowDropdown(false);
      }
    };
    document.addEventListener('mousedown', handleOutsideClick);
    return () => document.removeEventListener('mousedown', handleOutsideClick);
  }, []);

  useEffect(() => {
    if (query.trim().length < 2) {
      return;
    }

    const timer = setTimeout(async () => {
      setLoading(true);
      try {
        const searchResults = await apiService.searchInventory(query);
        setResults(searchResults);
        setShowDropdown(true);
      } catch (err) {
        console.error('Search failed:', err);
      } finally {
        setLoading(false);
      }
    }, 300);

    return () => clearTimeout(timer);
  }, [query]);

  const handleResultClick = (type: string) => {
    setShowDropdown(false);
    setQuery('');
    setResults([]);
    setLoading(false);
    
    // Map backend type names to route names
    let route: string;
    switch (type.toLowerCase()) {
      case 'hardware':
        route = '/hardware';
        break;
      case 'vm':
      case 'virtualmachine':
        route = '/vms';
        break;
      case 'app':
        route = '/apps';
        break;
      case 'storage':
      case 'storagepool':
        route = '/storage';
        break;
      case 'network':
        route = '/networks';
        break;
      case 'document':
        route = '/documents';
        break;
      default:
        route = '/';
    }

    navigate(route);
  };

  const getBadgeClass = (type: string) => {
    switch (type.toLowerCase()) {
      case 'hardware': return 'badge-hardware';
      case 'vm':
      case 'virtualmachine': return 'badge-vm';
      case 'app': return 'badge-app';
      case 'storage': return 'badge-storage';
      case 'network': return 'badge-network';
      case 'document': return 'badge-document';
      default: return '';
    }
  };

  const getEntityIcon = (type: string) => {
    switch (type.toLowerCase()) {
      case 'hardware':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <rect width="20" height="6" x="2" y="3" rx="1" />
            <rect width="20" height="6" x="2" y="15" rx="1" />
            <circle cx="6" cy="6" r="1" />
            <circle cx="6" cy="18" r="1" />
          </svg>
        );
      case 'vm':
      case 'virtualmachine':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <path d="M21 7.5V18a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V7.5m18 0L12 3L3 7.5m18 0l-9 4.5m-9-4.5l9 4.5m0 0V20" />
          </svg>
        );
      case 'app':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <circle cx="12" cy="12" r="10" />
            <path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20M2 12h20" />
          </svg>
        );
      case 'storage':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <path d="M20.25 6.375c0 2.278-3.694 4.125-8.25 4.125S3.75 8.653 3.75 6.375m16.5 0c0-2.278-3.694-4.125-8.25-4.125S3.75 4.097 3.75 6.375m16.5 0v11.25c0 2.278-3.694 4.125-8.25 4.125s-8.25-1.847-8.25-4.125V6.375m16.5 0v3.75m-16.5-3.75v3.75m16.5 0v3.75C20.25 16.153 16.556 18 12 18s-8.25-1.847-8.25-4.125v-3.75" />
          </svg>
        );
      case 'network':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <rect width="6" height="6" x="9" y="2" rx="1" />
            <rect width="6" height="6" x="2" y="16" rx="1" />
            <rect width="6" height="6" x="16" y="16" rx="1" />
            <path d="M12 8v5M5 16v-3h14v3" />
          </svg>
        );
      case 'document':
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <path d="M19.5 14.25v-2.625a3.375 3.375 0 0 0-3.375-3.375h-1.5A1.125 1.125 0 0 1 13.5 7.125v-1.5a3.375 3.375 0 0 0-3.375-3.375H8.25m2.25 0H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 0 0-9-9z" />
          </svg>
        );
      default:
        return (
          <svg className="result-icon" width="16" height="16" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <circle cx="12" cy="12" r="10" />
            <path d="M12 16v-4M12 8h.01" />
          </svg>
        );
    }
  };

  return (
    <header className="global-header">
      <div className="search-bar-wrapper" ref={dropdownRef}>
        <div className="global-search-container">
          <svg className="global-search-icon" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="2" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" d="m21 21-5.197-5.197m0 0A7.5 7.5 0 1 0 5.196 5.196a7.5 7.5 0 0 0 10.608 10.608Z" />
          </svg>
          <input
            type="text"
            placeholder="Search homelab inventory..."
            className="global-search-input"
            value={query}
            onChange={(e) => {
              const nextQuery = e.target.value;
              setQuery(nextQuery);
              if (nextQuery.trim().length < 2) {
                setResults([]);
                setLoading(false);
              }
            }}
            onFocus={() => setShowDropdown(true)}
          />
          {loading && <div className="spinner" />}
        </div>

        {showDropdown && query.trim().length >= 2 && (
          <div className="search-results-dropdown">
            {results.length === 0 ? (
              <div className="no-results">No matches found for "{query}"</div>
            ) : (
              results.map((result) => (
                <div
                  key={`${result.entityType}-${result.id}`}
                  className="search-result-item"
                  onClick={() => handleResultClick(result.entityType)}
                >
                  <div className="result-info">
                    {getEntityIcon(result.entityType)}
                    <span className="result-name">{result.name}</span>
                    {result.hostname && <span className="result-detail">({result.hostname})</span>}
                    {result.ipOrSubnet && <span className="result-detail">— {result.ipOrSubnet}</span>}
                  </div>
                  <span className={`badge ${getBadgeClass(result.entityType)}`}>
                    {result.entityType.toUpperCase()}
                  </span>
                </div>
              ))
            )}
          </div>
        )}
      </div>
    </header>
  );
};

export default Header;
