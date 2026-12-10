import http from 'k6/http';
import { check } from 'k6';

const BASE = 'http://localhost:8080';

export const options = {
  stages: [
    { duration: '20s', target: 10 },    // عادي
    { duration: '10s', target: 200 },   // قفزة مفاجئة
    { duration: '30s', target: 200 },   // استمرار
    { duration: '10s', target: 10 },    // رجوع
    { duration: '20s', target: 10 },    // تعافي
  ],
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<800'],
  },
};

export function setup() {
  const res = http.post(
    `${BASE}/api/auth/login`,
    JSON.stringify({ email: 'loadtest@test.com', password: 'Test@12345' }),
    { headers: { 'Content-Type': 'application/json' } }
  );
  return { token: res.json('accessToken') };
}

export default function (data) {
  const res = http.get(`${BASE}/api/projects`, {
    headers: { Authorization: `Bearer ${data.token}` },
  });
  check(res, { 'status 200': (r) => r.status === 200 });
}