// The period choices of the collection report, turned into the first and last Dhaka day to ask for.

export type PeriodMode = 'day' | 'month' | 'year';

/** Each period is a first and a last one: two dates, two months or two years. They may be the same. */
export interface PeriodInput {
  mode: PeriodMode;
  /** YYYY-MM-DD. */
  fromDate: string;
  toDate: string;
  /** YYYY-MM. */
  fromMonth: string;
  toMonth: string;
  /** A string while the field is empty or half typed. */
  fromYear: number | string;
  toYear: number | string;
}

export interface DayRange {
  from: string;
  to: string;
}

const isDate = (value: string) => /^\d{4}-\d{2}-\d{2}$/.test(value);
const isMonth = (value: string) => /^\d{4}-(0[1-9]|1[0-2])$/.test(value);

/** The last day of a month, for example "2026-02" gives 28. */
function daysInMonth(month: string): number {
  const [year, number] = month.split('-').map(Number);
  return new Date(Date.UTC(year, number, 0)).getUTCDate();
}

const firstDay = (month: string) => `${month}-01`;
const lastDay = (month: string) => `${month}-${String(daysInMonth(month)).padStart(2, '0')}`;

const asYear = (value: number | string): number | null => {
  const year = Number(value);
  return value !== '' && Number.isInteger(year) && year >= 2000 && year <= 9999 ? year : null;
};

/** The days to ask for, or null while the choice is not complete or not valid. */
export function periodRange(input: PeriodInput): DayRange | null {
  switch (input.mode) {
    case 'day':
      return isDate(input.fromDate) && isDate(input.toDate) && input.fromDate <= input.toDate
        ? { from: input.fromDate, to: input.toDate }
        : null;
    case 'month':
      return isMonth(input.fromMonth) && isMonth(input.toMonth) && input.fromMonth <= input.toMonth
        ? { from: firstDay(input.fromMonth), to: lastDay(input.toMonth) }
        : null;
    case 'year': {
      const from = asYear(input.fromYear);
      const to = asYear(input.toYear);
      return from !== null && to !== null && from <= to ? { from: `${from}-01-01`, to: `${to}-12-31` } : null;
    }
  }
}

const monthName = new Intl.DateTimeFormat('en-GB', { month: 'long', year: 'numeric', timeZone: 'UTC' });

/** "2026-12" as "December 2026". */
export function formatMonth(month: string): string {
  const [year, number] = month.split('-').map(Number);
  return monthName.format(new Date(Date.UTC(year, number - 1, 1)));
}
