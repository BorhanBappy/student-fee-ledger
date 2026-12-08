import { useCallback, useRef } from 'react';

/**
 * Runs one task at a time and ignores calls while one is running. A disabled button is not
 * enough: two fast clicks can both fire before React renders the button as disabled.
 */
export function useSingleFlight() {
  const running = useRef(false);

  return useCallback(async <T>(task: () => Promise<T>): Promise<T | undefined> => {
    if (running.current) {
      return undefined;
    }

    running.current = true;
    try {
      return await task();
    } finally {
      running.current = false;
    }
  }, []);
}
