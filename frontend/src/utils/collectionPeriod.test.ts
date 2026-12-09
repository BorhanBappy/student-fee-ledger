import { describe, expect, it } from 'vitest';
import { formatMonth, periodRange, type PeriodInput } from './collectionPeriod';

const input: PeriodInput = {
  mode: 'day',
  fromDate: '2026-12-08',
  toDate: '2026-12-08',
  fromMonth: '2026-12',
  toMonth: '2026-12',
  fromYear: 2026,
  toYear: 2026,
};

describe('periodRange', () => {
  it('uses the dates for "day", one day when both are the same', () => {
    expect(periodRange(input)).toEqual({ from: '2026-12-08', to: '2026-12-08' });
    expect(periodRange({ ...input, toDate: '2026-12-20' })).toEqual({ from: '2026-12-08', to: '2026-12-20' });
  });

  it('covers whole months, also February of a leap year', () => {
    expect(periodRange({ ...input, mode: 'month' })).toEqual({ from: '2026-12-01', to: '2026-12-31' });
    expect(periodRange({ ...input, mode: 'month', fromMonth: '2026-01', toMonth: '2026-03' })).toEqual({
      from: '2026-01-01',
      to: '2026-03-31',
    });
    expect(periodRange({ ...input, mode: 'month', fromMonth: '2028-02', toMonth: '2028-02' })).toEqual({
      from: '2028-02-01',
      to: '2028-02-29',
    });
    expect(periodRange({ ...input, mode: 'month', fromMonth: '2026-02', toMonth: '2026-02' })).toEqual({
      from: '2026-02-01',
      to: '2026-02-28',
    });
  });

  it('covers whole years', () => {
    expect(periodRange({ ...input, mode: 'year' })).toEqual({ from: '2026-01-01', to: '2026-12-31' });
    expect(periodRange({ ...input, mode: 'year', fromYear: 2025 })).toEqual({ from: '2025-01-01', to: '2026-12-31' });
  });

  it('gives nothing while the choice is incomplete or backwards', () => {
    expect(periodRange({ ...input, fromDate: '' })).toBeNull();
    expect(periodRange({ ...input, fromDate: '2026-12-09', toDate: '2026-12-08' })).toBeNull();
    expect(periodRange({ ...input, mode: 'month', toMonth: '' })).toBeNull();
    expect(periodRange({ ...input, mode: 'month', fromMonth: '2026-05', toMonth: '2026-03' })).toBeNull();
    expect(periodRange({ ...input, mode: 'year', fromYear: '' })).toBeNull();
    expect(periodRange({ ...input, mode: 'year', toYear: 20 })).toBeNull();
    expect(periodRange({ ...input, mode: 'year', fromYear: 2027, toYear: 2026 })).toBeNull();
  });
});

describe('formatMonth', () => {
  it('names the month', () => {
    expect(formatMonth('2026-12')).toBe('December 2026');
  });
});
