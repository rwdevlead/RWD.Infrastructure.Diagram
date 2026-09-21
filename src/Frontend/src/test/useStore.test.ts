import { renderHook, act } from '@testing-library/react';
import { useStore } from '../store/useStore';

describe('useStore State Management', () => {
  beforeEach(() => {
    useStore.setState({
      hardware: [],
      vms: [],
      apps: [],
      storage: [],
      shares: [],
      networks: [],
      networkMembers: [],
      documents: [],
      loading: {},
      errors: {}
    });
  });

  it('updates loading state correctly via setLoading', () => {
    const { result } = renderHook(() => useStore());

    expect(result.current.loading['hardware']).toBeFalsy();

    act(() => {
      result.current.setLoading('hardware', true);
    });

    expect(result.current.loading['hardware']).toBe(true);

    act(() => {
      result.current.setLoading('hardware', false);
    });

    expect(result.current.loading['hardware']).toBe(false);
  });

  it('updates error state correctly via setError', () => {
    const { result } = renderHook(() => useStore());

    expect(result.current.errors['network']).toBeFalsy();

    act(() => {
      result.current.setError('network', 'Failed to fetch network');
    });

    expect(result.current.errors['network']).toBe('Failed to fetch network');

    act(() => {
      result.current.setError('network', null);
    });

    expect(result.current.errors['network']).toBeNull();
  });
});
