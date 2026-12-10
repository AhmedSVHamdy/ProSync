import http from 'k6/http';
import { check } from 'k6';

const BASE = 'http://localhost:8080';

export const options = {
  scenarios: {
    reads: {
      executor: 'ramping-vus',
      exec: 'readProjects',
      startVUs: 0,
      stages: [
        { duration: '30s', target: 50 },
        { duration: '60s', target: 100 },
        { duration: '30s', target: 0 },
      ],
    },
    writes: {
      executor: 'constant-vus',
      exec: 'createProject',
      vus: 10,
      duration: '2m',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    'http_req_duration{scenario:reads}': ['p(95)<300'],
    'http_req_duration{scenario:writes}': ['p(95)<800'],
  },
};

export function setup() {
  const res = http.post(
    `${BASE}/api/auth/login`,
    JSON.stringify({ email: 'loadtest@test.com', password: 'Test@12345' }),
    { headers: { 'Content-Type': 'application/json' } }
  );
  check(res, { 'login ok': (r) => r.status === 200 });
  return { token: res.json('accessToken') };
}

function authHeaders(token) {
  return { headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' } };
}

export function readProjects(data) {
  const res = http.get(`${BASE}/api/projects`, authHeaders(data.token));
  check(res, { 'read 200': (r) => r.status === 200 });
}

export function createProject(data) {
  const body = JSON.stringify({ name: `Load ${__VU}-${__ITER}` });
  const res = http.post(`${BASE}/api/projects`, body, authHeaders(data.token));
  check(res, { 'create ok': (r) => r.status === 200 || r.status === 201 });
}