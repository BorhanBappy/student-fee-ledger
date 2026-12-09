// Every time is shown and entered in Dhaka time, whatever the time zone of the browser.
// Asia/Dhaka has no daylight saving time, so its offset is always +06:00.

const DHAKA_OFFSET = '+06:00';
const DHAKA_OFFSET_MS = 6 * 60 * 60 * 1000;

const dateTimeFormat = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'Asia/Dhaka',
  day: '2-digit',
  month: 'short',
  year: 'numeric',
  hour: 'numeric',
  minute: '2-digit',
  hour12: true,
});

/** Formats an ISO time in Dhaka time, for example "08 Dec 2026, 3:30 pm". */
export function formatDhakaDateTime(iso: string): string {
  return dateTimeFormat.format(new Date(iso));
}

/**
 * Turns the value of a datetime-local input ("2026-12-08T15:30"), read as Dhaka time,
 * into an ISO time with the Dhaka offset ("2026-12-08T15:30:00+06:00").
 */
export function dhakaLocalToIso(local: string): string {
  const withSeconds = local.length === 16 ? `${local}:00` : local;
  return `${withSeconds}${DHAKA_OFFSET}`;
}

/** The current Dhaka time in the format of a datetime-local input, for example "2026-12-08T15:30". */
export function nowInDhakaLocal(now: Date = new Date()): string {
  return new Date(now.getTime() + DHAKA_OFFSET_MS).toISOString().slice(0, 16);
}

/** The current Dhaka time with seconds, for a clock: "2026-12-08T15:30:45". */
export function nowInDhakaLocalWithSeconds(now: Date = new Date()): string {
  return new Date(now.getTime() + DHAKA_OFFSET_MS).toISOString().slice(0, 19);
}

/** Today's date in Dhaka, for example "2026-12-08". */
export function todayInDhaka(now: Date = new Date()): string {
  return nowInDhakaLocal(now).slice(0, 10);
}
