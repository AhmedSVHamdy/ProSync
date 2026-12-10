import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE = 'http://localhost:8080';

export const options = {
    stages: [
        { duration: '20s', target: 10 },   // تسخين
        { duration: '40s', target: 30 },   // حمل متوسط
        { duration: '20s', target: 0 },    // نزول
    ],
    thresholds: {
        http_req_failed: ['rate<0.05'],
        http_req_duration: ['p(95)<500'],
    },
};

// بيتنفذ مرة واحدة: Login واحد بس عشان الـ Rate Limiter بتاع الـ Auth
export function setup() {
    const res = http.post(
        `${BASE}/api/auth/login`,
        JSON.stringify({ email: 'loadtest@test.com', password: 'Test@12345' }),
        { headers: { 'Content-Type': 'application/json' } }
    );
    check(res, { 'login ok': (r) => r.status === 200 });
    return { token: res.json('accessToken') };
}

export default function (data) {
    const res = http.get(`${BASE}/api/projects`, {
        headers: { Authorization: `Bearer ${data.token}` },
    });
    check(res, { 'status is 200': (r) => r.status === 200 });
    sleep(1);
}