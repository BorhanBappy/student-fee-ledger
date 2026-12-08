import react from '@vitejs/plugin-react';
import { defineConfig } from 'vitest/config';

// Run the tests in a time zone far from Dhaka, so a date shown in the
// browser's own zone instead of Asia/Dhaka makes a test fail.
process.env.TZ = 'America/New_York';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
  },
});
