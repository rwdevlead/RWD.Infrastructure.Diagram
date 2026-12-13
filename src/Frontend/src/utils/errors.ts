/**
 * Extracts a human-readable message from an unknown caught error.
 */
export const getErrorMessage = (err: unknown, fallback: string): string =>
  err instanceof Error && err.message ? err.message : fallback;
