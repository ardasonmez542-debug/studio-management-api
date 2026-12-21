#!/usr/bin/env python3
"""PowerShell gerektirmeden API'yi uçtan uca kontrol eder (yalnızca Python 3 ve .NET SDK).

Önce `dotnet build`, sonra `python3 scripts/verify_mac.py`.
Kendi geçici Memory sunucularını açar ve kapatır; 5050'deki API'ye ve veritabanına dokunmaz.
"""
import json
import os
import subprocess
import sys
import time
import urllib.error
import urllib.request
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime
from pathlib import Path
from zoneinfo import ZoneInfo

ROOT = Path(__file__).resolve().parent.parent
DLL = ROOT / "bin/Debug/net10.0/StudioManagement.dll"
ORIGIN = "http://localhost:5173"
passed, failed = 0, []


def check(condition, message):
    global passed
    if condition:
        passed += 1
        print(f"PASS: {message}")
    else:
        failed.append(message)
        print(f"FAIL: {message}")


class Api:
    """Geçici bir API süreci başlatır ve ona istek gönderir."""

    def __init__(self, port, environment, public):
        self.base = f"http://127.0.0.1:{port}"
        env = {k: v for k, v in os.environ.items()
               if k not in ("RENDER", "DOTNET_RUNNING_IN_CONTAINER")}
        env.update(ASPNETCORE_ENVIRONMENT=environment, DOTNET_ENVIRONMENT=environment,
                   Demo__Public=public, Storage__Provider="Memory", PORT=str(port),
                   Cors__AllowedOrigins__0=ORIGIN)
        self.process = subprocess.Popen(["dotnet", str(DLL)], cwd=ROOT, env=env,
                                        stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)

    def wait(self):
        for _ in range(80):
            if self.process.poll() is not None:
                raise SystemExit("API açılamadı; port kullanımda olabilir.")
            try:
                if self.send("GET", "/api/dashboard/getDashboardSummary")[0] == 200:
                    return
            except OSError:
                time.sleep(0.25)
        raise SystemExit("API zamanında hazır olmadı.")

    def send(self, method, path, body=None, headers=None):
        data = None if body is None else json.dumps(body).encode()
        request = urllib.request.Request(self.base + path, data=data, method=method, headers=headers or {})
        if data is not None:
            request.add_header("Content-Type", "application/json")
        try:
            response = urllib.request.urlopen(request, timeout=10)
        except urllib.error.HTTPError as error:
            response = error
        with response:
            raw = response.read()
            is_json = "json" in response.headers.get("Content-Type", "")
            return response.status, json.loads(raw) if raw and is_json else raw, response.headers

    def expect(self, method, path, status, body=None):
        actual, data, headers = self.send(method, path, body)
        check(actual == status, f"{method} {path} -> {status}" + ("" if actual == status else f" (gelen {actual})"))
        return data, headers

    def stop(self):
        self.process.terminate()
        try:
            self.process.wait(10)
        except subprocess.TimeoutExpired:
            self.process.kill()


def verify_full(api):
    today = datetime.now(ZoneInfo("Europe/Istanbul")).strftime("%Y-%m-%d")
    period = today[:7]
    get = lambda path: api.expect("GET", path, 200)[0]
    check(get("/api/dashboard/getDashboardSummary") == {"rooms": 3, "members": 12, "trainers": 4}, "Özet 3 / 12 / 4")
    rows = get("/api/sessions/getTodaySessions")
    check(len(rows) == 2 and rows[0] == {"id": 1, "time": "17.00", "lesson": "Reformer", "room": "Salon 1", "trainer": "Ece"},
          "Bugünkü tablo React sözleşmesine uyuyor")
    for path, count in (("rooms/getRooms", 3), ("trainers/getTrainers", 4), ("lesson-types/getLessonTypes", 3), ("members/getMembers", 12)):
        check(len(get("/api/" + path)) == count, f"{path} {count} kayıt")

    session = {"date": today, "time": "09.30", "lessonTypeId": 3, "roomId": 3, "trainerId": 4}
    created, headers = api.expect("POST", "/api/sessions/createSession", 201, session)
    sid = created["id"]
    check(headers["Location"].endswith(f"/api/sessions/getSessionById/{sid}"), "Yeni oturumun Location başlığı")
    session.update(time="11.45", roomId=2, trainerId=1)
    api.expect("PUT", f"/api/sessions/updateSession/{sid}", 200, session)
    found = [x for x in get(f"/api/sessions/getSessions?date={today}&roomId=2") if x["id"] == sid]
    check(len(found) == 1 and found[0]["time"] == "11.45" and found[0]["trainer"] == "Ece", "Tarih + salon filtresi güncel oturumu getiriyor")
    check(get("/api/sessions/getSessions?date=2000-01-01") == [], "Boş gün boş liste")

    member, headers = api.expect("POST", "/api/members/createMember", 201, {"name": "Test Üyesi"})
    mid = member["id"]
    check(headers["Location"].endswith(f"/api/members/getMemberById/{mid}"), "Yeni üyenin Location başlığı")
    api.expect("PUT", f"/api/members/updateMember/{mid}", 200, {"name": "Güncel Üye"})
    check(get(f"/api/members/getMemberById/{mid}")["name"] == "Güncel Üye", "Üye adı güncellendi (Türkçe karakter)")
    api.expect("PUT", f"/api/members/updateMemberLessons/{mid}", 200, {"lessonTypeIds": [1, 3]})
    check([x["name"] for x in get(f"/api/members/getMemberLessons/{mid}")["lessons"]] == ["Reformer", "Yoga"], "Ders seçimleri kaydedildi")
    api.expect("PUT", f"/api/members/updateMemberLessons/{mid}", 200, {"lessonTypeIds": []})
    check(get(f"/api/members/getMemberLessons/{mid}")["lessons"] == [], "Boş dizi dersleri kaldırıyor")
    fee, due = f"/api/members/updateMemberMonthlyFee/{mid}", f"/api/members/updateMemberDue/{mid}/{period}"
    read_due = f"/api/members/getMemberDue/{mid}/{period}"
    api.expect("PUT", fee, 200, {"monthlyFee": 2200})
    row = get(read_due)
    check(row["amount"] == 2200 and not row["isPaid"] and not row["isRecorded"], "Aidat tanımı ödeme kaydı oluşturmuyor")
    api.expect("PUT", due, 200, {"amount": 2200, "isPaid": True})
    api.expect("PUT", fee, 200, {"monthlyFee": 2500})
    row = get(read_due)
    check(row["amount"] == 2200 and row["isPaid"] and row["isRecorded"], "Ücret değişikliği kayıtlı dönemi bozmuyor")
    api.expect("PUT", "/api/trainers/updateTrainerFee/1", 200, {"hourlyFee": 725.50})
    check(get("/api/trainers/getTrainerFee/1")["hourlyFee"] == 725.5, "Eğitmen ücreti güncellendi")
    check(get("/api/dashboard/getDashboardSummary")["members"] == 13, "Özet yeni üyeyi sayıyor")

    for method, path, body in (
        ("POST", "/api/sessions/createSession", {**session, "time": "25.90"}),
        ("POST", "/api/sessions/createSession", {**session, "roomId": 999}),
        ("POST", "/api/sessions/createSession", {}),
        ("POST", "/api/members/createMember", {"name": "   "}),
        ("PUT", fee, {"monthlyFee": -1}),
        ("PUT", fee, {"monthlyFee": 1.001}),
        ("PUT", "/api/trainers/updateTrainerFee/1", {}),
        ("PUT", due, {"amount": 10}),
        ("PUT", f"/api/members/updateMemberLessons/{mid}", {"lessonTypeIds": [999]}),
        ("PUT", f"/api/members/updateMemberLessons/{mid}", {"lessonTypeIds": [1, 1]}),
        ("GET", f"/api/members/getMemberDue/{mid}/2026-13", None),
        ("GET", "/api/sessions/getSessions?date=bad", None),
        ("GET", "/api/sessions/getSessions?roomId=-1", None),
    ):
        api.expect(method, path, 400, body)
    for method, path, body in (
        ("GET", "/api/sessions/getSessionById/999999", None),
        ("GET", "/api/members/getMemberById/999999", None),
        ("GET", "/api/trainers/getTrainerFee/999999", None),
        ("GET", "/api/sessions/getSessions?roomId=999999", None),
        ("PUT", "/api/members/updateMember/999999", {"name": "Olmayan Üye"}),
        ("PUT", "/api/sessions/updateSession/999999", session),
        ("GET", "/api/members", None),
        ("GET", "/api/sessions/today", None),
    ):
        api.expect(method, path, 404, body)
    check(get(f"/api/sessions/getSessionById/{sid}")["time"] == "11.45", "Reddedilen istekler oturumu değiştirmedi")
    check(get(f"/api/members/getMemberMonthlyFee/{mid}")["monthlyFee"] == 2500, "Reddedilen istekler aidatı değiştirmedi")

    with ThreadPoolExecutor(10) as pool:
        ids = list(pool.map(lambda i: api.send("POST", "/api/members/createMember", {"name": f"Eşzamanlı {i}"})[1]["id"], range(50)))
    check(len(set(ids)) == 50, "50 eşzamanlı üye eklemede kimlikler benzersiz")

    check(b"Swagger UI" in get("/swagger/index.html"), "Swagger arayüzü açılıyor")
    paths = get("/swagger/v1/swagger.json")["paths"]
    check(sum(len(x) for x in paths.values()) == 21, "Swagger 21 işlem gösteriyor")
    preflight = {"Access-Control-Request-Method": "PUT", "Access-Control-Request-Headers": "content-type"}
    status, _, headers = api.send("OPTIONS", "/api/members/updateMember/1", headers={"Origin": ORIGIN, **preflight})
    check(status == 204 and headers["Access-Control-Allow-Origin"] == ORIGIN, "CORS: React adresi izinli")
    _, _, headers = api.send("GET", "/api/dashboard/getDashboardSummary", headers={"Origin": "https://untrusted.example"})
    check(headers["Access-Control-Allow-Origin"] is None, "CORS: yabancı adrese izin yok")


def verify_public(api):
    for path in ("/api/dashboard/getDashboardSummary", "/api/sessions/getTodaySessions"):
        api.expect("GET", path, 200)
        api.expect("POST", path, 404, {})
    for path in ("/api/members/getMembers", "/api/members/getMemberDue/1/2026-12", "/api/trainers/getTrainerFee/1",
                 "/api/sessions/getSessions", "/swagger/index.html", "/swagger/v1/swagger.json"):
        api.expect("GET", path, 404)
    api.expect("POST", "/api/members/createMember", 404, {"name": "Sızma Denemesi"})


if __name__ == "__main__":
    if not DLL.exists():
        raise SystemExit("Önce `dotnet build` çalıştırın.")
    servers = []
    try:
        servers.append(Api(5061, "Development", "false"))
        # Production'da Demo__Public=false verilse bile public sınırı korunmalıdır.
        servers.append(Api(5062, "Production", "false"))
        for server in servers:
            server.wait()
        print("--- Tam API (Development / Memory)")
        verify_full(servers[0])
        print("--- Public demo sınırı (Production)")
        verify_public(servers[1])
    finally:
        for server in servers:
            server.stop()
    print(f"\nSONUÇ: {passed} geçti, {len(failed)} kaldı.")
    sys.exit(1 if failed else 0)
