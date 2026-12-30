// Servislerin doğru adres, yöntem ve gövdeyle istek gönderdiğini ve tarih yardımcılarını kontrol eder.
import test from 'node:test';
import assert from 'node:assert/strict';
import { get } from '../src/api.js';
import { addDays, lastMonths, money, searchKey, weekStart } from '../src/format.js';
import * as members from '../src/services/member.service.js';
import * as sessions from '../src/services/session.service.js';
import * as catalog from '../src/services/catalog.service.js';
import { login } from '../src/services/auth.service.js';

globalThis.window = new EventTarget();
let sent;
// Gerçek API yerine geçer: isteği saklar ve istenen yanıtı döndürür.
function reply(status, body) {
  globalThis.fetch = async (url, options) => {
    sent = { url, ...options };
    return new Response(body === undefined ? null : JSON.stringify(body), { status });
  };
}

const cases = [
  ['giriş', () => login({ username: 'a', password: 'b' }), 'POST', '/api/auth/login', { username: 'a', password: 'b' }],
  ['üyeler', () => members.getMembers(), 'GET', '/api/members/getMembers'],
  ['paket satışı', () => members.sellMembership(3, { planId: 1 }), 'POST', '/api/members/sellMembership/3', { planId: 1 }],
  ['arşiv', () => members.setMemberActive(3, false), 'PUT', '/api/members/setMemberActive/3', { isActive: false }],
  ['ödeme', () => members.addPayment(9, { amount: 5 }), 'POST', '/api/memberships/addPayment/9', { amount: 5 }],
  ['ödemeler', () => members.getPayments('2026-12'), 'GET', '/api/memberships/getPayments?month=2026-12'],
  ['giriş kaydı', () => members.createCheckIn(4), 'POST', '/api/check-ins/createCheckIn', { memberId: 4 }],
  ['program', () => sessions.getSessions('2026-12-21', '2026-12-27'), 'GET', '/api/sessions/getSessions?from=2026-12-21&to=2026-12-27'],
  ['rezervasyon', () => sessions.bookMember(2, 4), 'POST', '/api/sessions/bookMember/2', { memberId: 4 }],
  ['rezervasyon iptali', () => sessions.cancelBooking(2, 4), 'DELETE', '/api/sessions/cancelBooking/2/4'],
  ['ders türü', () => catalog.classTypes.create({ name: 'Boks' }), 'POST', '/api/class-types/createClassType', { name: 'Boks' }],
  ['paket durumu', () => catalog.setPlanActive(1, true), 'PUT', '/api/plans/setPlanActive/1', { isActive: true }],
];
for (const [name, call, method, path, body] of cases) test(name, async () => {
  reply(200, {});
  await call();
  assert.equal(sent.url, `http://localhost:5050${path}`);
  assert.equal(sent.method, method);
  assert.equal(sent.credentials, 'include');
  assert.deepEqual(sent.body && JSON.parse(sent.body), body);
});
test('204 yanıtı hata değildir', async () => { reply(204); assert.equal(await catalog.rooms.remove(1), null); });
test('409 mesajı kullanıcıya aktarılır', async () => { reply(409, { detail: 'Ders dolu.' }); await assert.rejects(sessions.bookMember(1, 1), { status: 409, message: 'Ders dolu.' }); });
test('oturum bitince giriş ekranı istenir', async () => {
  let signedOut = false;
  window.addEventListener('gym:signed-out', () => { signedOut = true; }, { once: true });
  reply(401, {});
  await assert.rejects(get('/api/members/getMembers'), { status: 401 });
  assert.equal(signedOut, true);
});
test('tarih ve arama yardımcıları', () => {
  assert.equal(addDays('2026-12-31', 1), '2027-01-01');
  assert.equal(weekStart('2026-12-27'), '2026-12-21');
  assert.equal(weekStart('2026-12-21'), '2026-12-21');
  assert.equal(searchKey('IŞIL Çağ'), searchKey('ışıl çağ'));
  assert.equal(searchKey('İrem'), 'irem');
  assert.match(money(1500), /1\.500/);
  assert.equal(lastMonths(12).length, 12);
});
