#!/usr/bin/env python3
"""API'yi Supabase'e bağlar. Önce database/supabase.sql dosyasını Supabase SQL Editor'da çalıştırın.

Veritabanı şifresini kendisi üretir; şifre ekrana yazılmaz ve proje dosyalarına girmez.
Bağlantı, bu bilgisayardaki .NET user-secrets alanına kaydedilir.
"""
import json
import re
import secrets
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def ask(label, pattern, example):
    while True:
        value = input(f"{label} (örnek: {example}): ").strip()
        if re.fullmatch(pattern, value):
            return value
        print("  Bu değer beklenen biçimde değil, tekrar deneyin.")


def set_secrets(values):
    # Değerler komut satırında görünmesin diye standart girişten verilir.
    subprocess.run(["dotnet", "user-secrets", "set", "--project", str(ROOT)],
                   input=json.dumps(values), text=True, check=True, stdout=subprocess.DEVNULL)


def main():
    if sys.argv[1:] == ["--bellek"]:
        set_secrets({"Storage:Provider": "Memory"})
        print("API artık örnek veriyle (Memory) açılacak.")
        return
    if sys.argv[1:] == ["--supabase"]:
        set_secrets({"Storage:Provider": "Postgres"})
        print("API artık Supabase ile açılacak.")
        return

    print("Supabase > Connect > Session pooler bölümündeki bilgileri girin.\n")
    host = ask("Host", r"[a-z0-9-]+\.pooler\.supabase\.com", "aws-0-eu-central-1.pooler.supabase.com")
    ref = ask("Proje kodu (user alanında postgres. sonrasındaki kısım)", r"[a-z0-9]{15,30}", "abcdefghijklmnopqrst")
    certificate = Path(input("Sertifika dosyası (Database Settings > SSL Configuration'dan indirin, dosyayı buraya sürükleyin): ")
                       .strip().strip("'\"").replace("\\ ", " ")).expanduser()
    if not certificate.is_file() or "BEGIN CERTIFICATE" not in certificate.read_text(errors="ignore"):
        sys.exit("Sertifika dosyası okunamadı. İndirdiğiniz .crt dosyasını seçip yeniden deneyin.")

    password = secrets.token_urlsafe(32)
    connection = (f"Host={host};Port=5432;Database=postgres;Username=gym_backend.{ref};Password={password};"
                  f"SSL Mode=VerifyFull;Root Certificate='{certificate.resolve()}';Timeout=15;Maximum Pool Size=5")
    subprocess.run(["pbcopy"], input=f"ALTER ROLE gym_backend PASSWORD '{password}';", text=True, check=True)
    set_secrets({"ConnectionStrings:GymDatabase": connection, "Storage:Provider": "Postgres"})

    print("\nBağlantı kaydedildi. Son adım: panoya bir SQL komutu kopyaladım.")
    input("Supabase SQL Editor'da yeni bir sorguya yapıştırıp Run'a basın, sonra buraya dönüp Enter'a basın. ")
    subprocess.run(["pbcopy"], input="", text=True, check=True)
    print("Bağlantı deneniyor, boş veritabanına örnek veri ekleniyor...")
    result = subprocess.run(["dotnet", "run", "--project", str(ROOT), "--launch-profile", "http", "--", "--ornek-veri"])
    if result.returncode != 0:
        sys.exit("\nBağlantı kurulamadı. Yukarıdaki hata satırını okuyun. Örnek veriye dönmek için: python3 scripts/supabase_ayarla.py --bellek")
    print("\nHazır. API'yi her zamanki komutla başlatın: dotnet run --launch-profile http")


if __name__ == "__main__":
    main()
