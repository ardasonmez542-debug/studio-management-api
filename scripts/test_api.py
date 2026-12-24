#!/usr/bin/env python3
"""API'yi geçici bir portta örnek veriyle açar, bütün iş kurallarını HTTP üzerinden dener ve kapatır.

5050'deki API'ye ve Supabase'e dokunmaz. Önce: dotnet build
"""
import datetime as dt
import http.cookiejar
import json
import os
import subprocess
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
BASE = "http://localhost:5073"
jar = http.cookiejar.CookieJar()
opener = urllib.request.build_opener(urllib.request.HTTPCookieProcessor(jar))
passed, failed = 0, []


def call(method, path, body=None, client=None, headers=None):
    data = None if body is None else json.dumps(body).encode()
    request = urllib.request.Request(BASE + path, data, {"Content-Type": "application/json", **(headers or {})}, method=method)
    try:
        with (client or opener).open(request, timeout=20) as response:
            raw = response.read()
            return response.status, json.loads(raw) if raw else None, response.headers
    except urllib.error.HTTPError as error:
        raw = error.read()
        try:
            return error.code, json.loads(raw) if raw else None, error.headers
        except ValueError:
            return error.code, raw.decode(errors="replace"), error.headers


def check(name, condition, info=""):
    global passed
    if condition:
        passed += 1
    else:
        failed.append(name)
        print(f"BAŞARISIZ: {name} {info}")


def expect(name, status, method, path, body=None):
    got, data, _ = call(method, path, body)
    check(name, got == status, f"beklenen {status}, gelen {got}: {str(data)[:200]}")
    return data


def run():
    admin = json.loads((ROOT / "appsettings.Development.json").read_text())["Admin"]
    login = {"username": admin["Username"], "password": admin["Password"]}

    # Giriş
    for path in ["/api/members/getMembers", "/api/dashboard/getDashboard", "/api/memberships/getPayments", "/api/auth/getCurrentAdmin"]:
        expect(f"girişsiz 401 {path}", 401, "GET", path)
    expect("girişsiz yazma 401", 401, "POST", "/api/members/createMember", {"name": "Izinsiz Kisi"})
    expect("yanlış şifre", 401, "POST", "/api/auth/login", {**login, "password": "yanlis"})
    expect("boş giriş", 400, "POST", "/api/auth/login", {"username": "", "password": ""})
    status, _, headers = call("POST", "/api/auth/login", login)
    cookie = (headers["Set-Cookie"] or "").lower()
    check("giriş", status == 200)
    check("çerez korumalı", "httponly" in cookie and "samesite=strict" in cookie, cookie[:0])
    expect("oturum", 200, "GET", "/api/auth/getCurrentAdmin")
    _, _, headers = call("GET", "/api/members/getMembers", headers={"Origin": "http://localhost:5173"})
    check("CORS arayüze açık", headers["Access-Control-Allow-Origin"] == "http://localhost:5173")
    _, _, headers = call("GET", "/api/members/getMembers", headers={"Origin": "http://evil.example"})
    check("CORS başkasına kapalı", headers["Access-Control-Allow-Origin"] is None)

    # Genel Bakış, ham kayıtlarla tutarlı mı?
    board = expect("genel bakış", 200, "GET", "/api/dashboard/getDashboard")
    today = dt.date.fromisoformat(board["today"])
    day = lambda n: (today + dt.timedelta(days=n)).isoformat()
    members = expect("üyeler", 200, "GET", "/api/members/getMembers")
    check("aktif üye sayısı", board["activeMembers"] == sum(m["status"] == "active" for m in members) > 10)
    payments = expect("ödemeler", 200, "GET", "/api/memberships/getPayments")
    check("aylık gelir", board["revenueThisMonth"] == payments["total"] == sum(p["amount"] for p in payments["payments"]))
    check("açık borç", board["outstanding"] == sum(m["balance"] for m in members) == sum(m["balance"] for m in payments["debtors"]) > 0)
    checkins = expect("girişler", 200, "GET", "/api/check-ins/getCheckIns")
    check("bugünkü giriş", board["checkInsToday"] == len(checkins) == board["checkIns"][-1]["count"])
    check("6 ay ve 7 gün", len(board["revenue"]) == 6 and len(board["checkIns"]) == 7)

    # Üye
    expect("boş ad", 400, "POST", "/api/members/createMember", {"name": " "})
    expect("yalnız boşluk ad", 400, "POST", "/api/members/createMember", {"name": "    "})
    expect("hatalı e-posta", 400, "POST", "/api/members/createMember", {"name": "Test Kişi", "email": "abc"})
    member = expect("üye ekle", 201, "POST", "/api/members/createMember", {"name": "  Test Kişi ", "phone": "0555 111 22 33", "email": "test@example.com"})
    mid = member["id"]
    check("ad kırpıldı, üyelik yok", member["name"] == "Test Kişi" and member["status"] == "none")
    expect("aynı telefon", 409, "POST", "/api/members/createMember", {"name": "Başka Kişi", "phone": "05551112233"})
    updated = expect("üye güncelle", 200, "PUT", f"/api/members/updateMember/{mid}", {"name": "Test Üye", "phone": "0555 111 22 33", "notes": "Diz sakatlığı"})
    check("güncel alanlar", updated["name"] == "Test Üye" and updated["notes"] == "Diz sakatlığı")
    expect("olmayan üye", 404, "GET", "/api/members/getMemberById/999999")
    expect("olmayan üye güncelle", 404, "PUT", "/api/members/updateMember/999999", {"name": "Yok Kişi"})

    # Üyelik ve ödeme
    expect("üyeliksiz giriş", 409, "POST", "/api/check-ins/createCheckIn", {"memberId": mid})
    plans = expect("paketler", 200, "GET", "/api/plans/getPlans")
    monthly = plans[0]
    sale = {"planId": monthly["id"], "startsOn": day(0), "paidNow": 500, "method": "Kart"}
    expect("fazla tahsilat", 400, "POST", f"/api/members/sellMembership/{mid}", {**sale, "paidNow": monthly["price"] + 1})
    expect("hatalı yöntem", 400, "POST", f"/api/members/sellMembership/{mid}", {**sale, "method": "Çek"})
    expect("eksik tarih", 400, "POST", f"/api/members/sellMembership/{mid}", {**sale, "startsOn": None})
    sold = expect("paket sat", 200, "POST", f"/api/members/sellMembership/{mid}", sale)
    check("aktif ve borçlu", sold["status"] == "active" and sold["balance"] == monthly["price"] - 500)
    expect("çakışan üyelik", 409, "POST", f"/api/members/sellMembership/{mid}", sale)
    msid = sold["membership"]["id"]
    expect("borçtan fazla ödeme", 409, "POST", f"/api/memberships/addPayment/{msid}", {"amount": monthly["price"], "method": "Nakit"})
    expect("sıfır ödeme", 400, "POST", f"/api/memberships/addPayment/{msid}", {"amount": 0, "method": "Nakit"})
    paid = expect("kalanı öde", 200, "POST", f"/api/memberships/addPayment/{msid}", {"amount": sold["balance"], "method": "Nakit"})
    check("borç kapandı", paid["balance"] == 0)
    after = expect("gelir", 200, "GET", "/api/dashboard/getDashboard")
    check("gelir arttı", after["revenueThisMonth"] == board["revenueThisMonth"] + monthly["price"])
    following = (dt.date.fromisoformat(sold["membership"]["endsOn"]) + dt.timedelta(days=1)).isoformat()
    renewed = expect("yenileme", 200, "POST", f"/api/members/sellMembership/{mid}", {**sale, "startsOn": following, "paidNow": 0})
    check("yenileme borcu, süre sürüyor", renewed["status"] == "active" and renewed["balance"] == monthly["price"])

    # Giriş kaydı
    entries = expect("giriş kaydı", 200, "POST", "/api/check-ins/createCheckIn", {"memberId": mid})
    check("giriş listede", entries[0]["memberId"] == mid)
    expect("aynı gün ikinci giriş", 409, "POST", "/api/check-ins/createCheckIn", {"memberId": mid})
    expect("girişi geri al", 204, "DELETE", f"/api/check-ins/deleteCheckIn/{entries[0]['id']}")
    expect("geri alınan giriş", 404, "DELETE", f"/api/check-ins/deleteCheckIn/{entries[0]['id']}")

    # Tanımlar
    room = expect("salon ekle", 200, "POST", "/api/rooms/createRoom", {"name": "Test Salonu", "capacity": 2})
    trainer = expect("eğitmen ekle", 200, "POST", "/api/trainers/createTrainer", {"name": "Test Eğitmen"})
    kind = expect("ders türü ekle", 200, "POST", "/api/class-types/createClassType", {"name": "Boks"})
    trainer2 = expect("ikinci eğitmen", 200, "POST", "/api/trainers/createTrainer", {"name": "Test Eğitmen 2"})
    expect("sıfır kapasite", 400, "POST", "/api/rooms/createRoom", {"name": "Yok", "capacity": 0})
    expect("olmayan salonu güncelle", 404, "PUT", "/api/rooms/updateRoom/999999", {"name": "Yok", "capacity": 5})

    # Ders ve rezervasyon
    lesson = {"date": day(1), "time": "10:00", "durationMinutes": 60, "classTypeId": kind["id"], "roomId": room["id"], "trainerId": trainer["id"], "capacity": 2}
    expect("salondan büyük kontenjan", 400, "POST", "/api/sessions/createSession", {**lesson, "capacity": 3})
    expect("hatalı saat", 400, "POST", "/api/sessions/createSession", {**lesson, "time": "25:00"})
    expect("gece yarısını aşan ders", 400, "POST", "/api/sessions/createSession", {**lesson, "time": "23:30"})
    session = expect("ders ekle", 201, "POST", "/api/sessions/createSession", lesson)
    sid = session["id"]
    check("bitiş saati", session["endTime"] == "11:00" and session["booked"] == 0)
    expect("salon çakışması", 409, "POST", "/api/sessions/createSession", {**lesson, "time": "10:30", "trainerId": trainer2["id"]})
    other_room = expect("salonlar", 200, "GET", "/api/rooms/getRooms")[0]
    expect("eğitmen çakışması", 409, "POST", "/api/sessions/createSession", {**lesson, "time": "10:59", "roomId": other_room["id"]})
    expect("arka arkaya ders", 201, "POST", "/api/sessions/createSession", {**lesson, "time": "11:00"})
    expect("dersi kendi saatinde güncelle", 200, "PUT", f"/api/sessions/updateSession/{sid}", {**lesson, "durationMinutes": 45})
    longest = sorted((m for m in members if m["status"] == "active" and m["membership"]["endsOn"] > day(2)), key=lambda m: m["id"])
    booked = expect("rezervasyon", 200, "POST", f"/api/sessions/bookMember/{sid}", {"memberId": mid})
    check("katılımcı listede", booked == [{"id": mid, "name": "Test Üye"}])
    expect("çift rezervasyon", 409, "POST", f"/api/sessions/bookMember/{sid}", {"memberId": mid})
    expect("ikinci kişi", 200, "POST", f"/api/sessions/bookMember/{sid}", {"memberId": longest[0]["id"]})
    full = expect("ders dolu", 409, "POST", f"/api/sessions/bookMember/{sid}", {"memberId": longest[1]["id"]})
    check("dolu mesajı", full["detail"] == "Ders dolu.")
    expect("kontenjan rezervasyonun altına inemez", 409, "PUT", f"/api/sessions/updateSession/{sid}", {**lesson, "capacity": 1})
    expired = next(m for m in members if m["status"] == "expired")
    expect("süresi dolan üye", 409, "POST", f"/api/sessions/bookMember/{sid}", {"memberId": expired["id"]})
    old = next(s for s in expect("geçmiş dersler", 200, "GET", f"/api/sessions/getSessions?from={day(-5)}&to={day(-1)}"))
    expect("geçmiş derse rezervasyon", 409, "POST", f"/api/sessions/bookMember/{old['id']}", {"memberId": mid})
    detail = expect("üye detayı", 200, "GET", f"/api/members/getMemberById/{mid}")
    check("detay dolu", len(detail["memberships"]) == 2 and len(detail["payments"]) == 2 and [b["id"] for b in detail["bookings"]] == [sid])
    expect("kullanılan salon silinmez", 409, "DELETE", f"/api/rooms/deleteRoom/{room['id']}")
    expect("rezervasyon iptal", 200, "DELETE", f"/api/sessions/cancelBooking/{sid}/{mid}")
    expect("ders sil", 204, "DELETE", f"/api/sessions/deleteSession/{sid}")
    expect("silinen ders", 404, "GET", f"/api/sessions/getSessionById/{sid}")
    expect("boş eğitmen sil", 204, "DELETE", f"/api/trainers/deleteTrainer/{trainer2['id']}")
    expect("çok geniş aralık", 400, "GET", f"/api/sessions/getSessions?from={day(0)}&to={day(200)}")

    # Paket ve üyelik iptali, arşiv
    expect("paketi kapat", 200, "PUT", f"/api/plans/setPlanActive/{monthly['id']}", {"isActive": False})
    expect("kapalı paket satılmaz", 409, "POST", f"/api/members/sellMembership/{expired['id']}", {**sale, "paidNow": 0})
    expect("üyelik iptal", 200, "POST", f"/api/memberships/cancelMembership/{msid}")
    expect("iki kez iptal", 409, "POST", f"/api/memberships/cancelMembership/{msid}")
    expect("iptalden sonra giriş yok", 409, "POST", "/api/check-ins/createCheckIn", {"memberId": mid})
    archived = expect("arşivle", 200, "PUT", f"/api/members/setMemberActive/{mid}", {"isActive": False})
    check("arşivde", archived["isActive"] is False)
    expect("arşivdekine satış yok", 409, "POST", f"/api/members/sellMembership/{mid}", {**sale, "planId": plans[1]["id"]})

    # Çıkış ve deneme sınırı
    expect("çıkış", 204, "POST", "/api/auth/logout")
    expect("çıkış sonrası 401", 401, "GET", "/api/members/getMembers")
    codes = [call("POST", "/api/auth/login", {**login, "password": "x"})[0] for _ in range(12)]
    check("şifre deneme sınırı", 429 in codes, codes)


def main():
    dll = ROOT / "bin/Debug/net10.0/StudioManagement.dll"
    if not dll.exists():
        sys.exit("Önce dotnet build çalıştırın.")
    env = {**os.environ, "ASPNETCORE_ENVIRONMENT": "Development", "ASPNETCORE_URLS": BASE, "Storage__Provider": "Memory"}
    env.pop("PORT", None)
    # Kullanıcının kendi yönetici ayarı testi etkilemesin.
    admin = json.loads((ROOT / "appsettings.Development.json").read_text())["Admin"]
    env.update(Admin__Username=admin["Username"], Admin__Password=admin["Password"])
    server = subprocess.Popen(["dotnet", str(dll)], cwd=ROOT, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        for _ in range(60):
            try:
                urllib.request.urlopen(BASE + "/swagger/v1/swagger.json", timeout=2).read()
                break
            except (urllib.error.URLError, OSError):
                if server.poll() is not None:
                    sys.exit("API açılamadı.")
                time.sleep(0.5)
        else:
            sys.exit("API zamanında yanıt vermedi.")
        run()
    finally:
        server.terminate()
        server.wait(10)
    print(f"\n{passed} kontrol geçti, {len(failed)} başarısız.")
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
