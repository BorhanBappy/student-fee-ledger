// Load test: hundreds of payments a minute on one branch, then a check of the ledger.
//
//   k6 run load-test/payments.js
//
// Settings (environment variables):
//   BASE_URLS  comma-separated API addresses; requests alternate between them (default http://localhost:8080)
//   RATE       payment attempts per minute (default 600)
//   DURATION   how long to send them (default 1m)
//   STUDENTS   number of students (default 50)
//
// Each student owes 1,000 taka and every payment is 100 taka, so only 10 payments per student fit.
// More attempts than that are sent on purpose: the extra ones must get 422, and nobody may pay more
// than the payable. At the end the test reads every student back and checks that the receipt numbers
// of the branch run from 1 with no gap and no duplicate.

import http from 'k6/http';
import { check } from 'k6';
import exec from 'k6/execution';
import { Counter } from 'k6/metrics';

const BASE_URLS = (__ENV.BASE_URLS || 'http://localhost:8080').split(',').map((u) => u.trim());
const RATE = Number(__ENV.RATE || 600);
const DURATION = __ENV.DURATION || '1m';
const STUDENTS = Number(__ENV.STUDENTS || 50);
const FEE = 1000;
const AMOUNT = 100;

const accepted = new Counter('payments_accepted');
const refused = new Counter('payments_refused_due');
const unexpected = new Counter('unexpected_responses');

export const options = {
  scenarios: {
    payments: {
      executor: 'constant-arrival-rate',
      rate: RATE,
      timeUnit: '1m',
      duration: DURATION,
      preAllocatedVUs: 20,
      maxVUs: 200,
    },
  },
  thresholds: {
    unexpected_responses: ['count==0'],
    checks: ['rate==1'],
    'http_req_duration{name:payment}': ['p(95)<1000'],
  },
};

const json = { headers: { 'Content-Type': 'application/json' } };

function post(url, body, params = json) {
  const response = http.post(`${BASE_URLS[0]}${url}`, JSON.stringify(body), params);
  if (response.status !== 201) {
    throw new Error(`POST ${url} returned ${response.status}: ${response.body}`);
  }
  return response.json();
}

export function setup() {
  const unique = `${Date.now()}`;
  const branch = post('/branches', { name: `Load test ${unique}` });
  const program = post('/programs', {
    name: `Load test ${unique}`,
    courses: [{ name: 'Course', fee: FEE }],
  });

  const studentIds = [];
  for (let i = 0; i < STUDENTS; i++) {
    const student = post('/students', {
      name: `Load student ${i + 1}`,
      mobile: `0170${String(i).padStart(7, '0')}`,
      branchId: branch.id,
      programId: program.id,
      courseIds: [program.courses[0].id],
    });
    studentIds.push(student.id);
  }

  return { branchId: branch.id, branchCode: branch.code, studentIds };
}

export default function (data) {
  const iteration = exec.scenario.iterationInTest;
  const baseUrl = BASE_URLS[iteration % BASE_URLS.length];
  const studentId = data.studentIds[Math.floor(Math.random() * data.studentIds.length)];

  const response = http.post(
    `${baseUrl}/students/${studentId}/payments`,
    JSON.stringify({ branchId: data.branchId, amount: AMOUNT }),
    {
      headers: { 'Content-Type': 'application/json', 'Idempotency-Key': `load-${data.branchId}-${iteration}` },
      tags: { name: 'payment' },
    },
  );

  if (response.status === 201) {
    accepted.add(1);
  } else if (response.status === 422) {
    refused.add(1);
  } else {
    unexpected.add(1);
    console.error(`Unexpected ${response.status}: ${response.body}`);
  }
}

export function teardown(data) {
  const receipts = [];
  let overpaid = 0;
  let totalPaid = 0;

  for (const id of data.studentIds) {
    const student = http.get(`${BASE_URLS[0]}/students/${id}`).json();
    if (student.totalPaid > student.totalPayable) {
      overpaid++;
    }
    totalPaid += student.totalPaid;
    for (const payment of student.payments) {
      receipts.push(payment.receiptNo);
    }
  }

  const serials = receipts.map((r) => Number(r.slice(3))).sort((a, b) => a - b);
  const gapless = serials.every((serial, index) => serial === index + 1);

  console.log(
    `Payments saved: ${receipts.length}, total ${totalPaid} taka, ` +
      `receipts ${receipts.length ? `${data.branchCode}0000001 to ${data.branchCode}${String(serials[serials.length - 1]).padStart(7, '0')}` : 'none'}`,
  );

  check(null, {
    'no student paid more than the payable': () => overpaid === 0,
    'receipt numbers run from 1 without gap or duplicate': () => gapless,
    'every receipt carries the branch code': () => receipts.every((r) => r.startsWith(data.branchCode) && r.length === 10),
  });
}
