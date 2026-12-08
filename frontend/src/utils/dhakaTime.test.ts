import { describe, expect, it } from 'vitest';
import { dhakaLocalToIso, formatDhakaDateTime, nowInDhakaLocal, todayInDhaka } from './dhakaTime';

describe('dhakaTime', () => {
  it('runs in a time zone other than Dhaka', () => {
    // Guards the setup in vite.config.ts. Dhaka is UTC+6, so its offset would be -360.
    expect(new Date('2026-12-08T00:00:00Z').getTimezoneOffset()).not.toBe(-360);
  });

  it('shows a UTC time in Dhaka time', () => {
    expect(formatDhakaDateTime('2026-12-08T09:30:00Z')).toBe('08 Dec 2026, 3:30 pm');
  });

  it('moves a time late in the UTC evening to the next Dhaka day', () => {
    expect(formatDhakaDateTime('2026-12-08T18:30:00.123456+00:00')).toBe('09 Dec 2026, 12:30 am');
  });

  it('sends an entered time with the Dhaka offset', () => {
    expect(dhakaLocalToIso('2026-12-08T15:30')).toBe('2026-12-08T15:30:00+06:00');
  });

  it('gives the current time as a Dhaka datetime-local value', () => {
    expect(nowInDhakaLocal(new Date('2026-12-08T20:15:00Z'))).toBe('2026-12-09T02:15');
  });

  it('starts the Dhaka day six hours before the UTC day', () => {
    expect(todayInDhaka(new Date('2026-12-08T17:59:59Z'))).toBe('2026-12-08');
    expect(todayInDhaka(new Date('2026-12-08T18:00:00Z'))).toBe('2026-12-09');
  });
});
