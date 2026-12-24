-- Spor salonu tabloları. Supabase > SQL Editor içine yapıştırıp bir kez çalıştırın.
-- Mevcut tablolarınıza dokunmaz: her şey ayrı "gym" şemasında kurulur.
-- Şema zaten varsa hata verir ve hiçbir şeyi değiştirmez.
BEGIN;
CREATE SCHEMA gym;

CREATE TABLE gym.members (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL CHECK (length(btrim(name)) BETWEEN 2 AND 100),
    phone text NOT NULL DEFAULT '',
    email text NOT NULL DEFAULT '',
    joined_on date NOT NULL,
    notes text NOT NULL DEFAULT '' CHECK (length(notes) <= 500),
    is_active boolean NOT NULL DEFAULT true
);
CREATE TABLE gym.plans (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL CHECK (length(btrim(name)) BETWEEN 2 AND 60),
    months integer NOT NULL CHECK (months BETWEEN 1 AND 36),
    price numeric(10,2) NOT NULL CHECK (price > 0),
    is_active boolean NOT NULL DEFAULT true
);
CREATE TABLE gym.rooms (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL CHECK (length(btrim(name)) BETWEEN 2 AND 60),
    capacity integer NOT NULL CHECK (capacity BETWEEN 1 AND 500)
);
CREATE TABLE gym.trainers (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL CHECK (length(btrim(name)) BETWEEN 2 AND 100),
    specialty text NOT NULL DEFAULT '',
    phone text NOT NULL DEFAULT ''
);
CREATE TABLE gym.class_types (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL CHECK (length(btrim(name)) BETWEEN 2 AND 60)
);
CREATE TABLE gym.memberships (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_id integer NOT NULL REFERENCES gym.members(id),
    plan_id integer NOT NULL REFERENCES gym.plans(id),
    starts_on date NOT NULL,
    ends_on date NOT NULL,
    price numeric(10,2) NOT NULL CHECK (price > 0),
    cancelled_on date,
    CHECK (ends_on >= starts_on)
);
CREATE INDEX memberships_member_idx ON gym.memberships(member_id);
CREATE TABLE gym.payments (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    membership_id integer NOT NULL REFERENCES gym.memberships(id),
    amount numeric(10,2) NOT NULL CHECK (amount > 0),
    paid_on date NOT NULL,
    method text NOT NULL CHECK (method IN ('Nakit', 'Kart', 'Havale'))
);
CREATE INDEX payments_membership_idx ON gym.payments(membership_id);
CREATE TABLE gym.check_ins (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    member_id integer NOT NULL REFERENCES gym.members(id),
    checked_in_at timestamptz NOT NULL
);
CREATE INDEX check_ins_time_idx ON gym.check_ins(checked_in_at);
CREATE INDEX check_ins_member_idx ON gym.check_ins(member_id);
CREATE TABLE gym.sessions (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    session_date date NOT NULL,
    starts_at time NOT NULL,
    duration_minutes integer NOT NULL CHECK (duration_minutes BETWEEN 15 AND 240),
    class_type_id integer NOT NULL REFERENCES gym.class_types(id),
    room_id integer NOT NULL REFERENCES gym.rooms(id),
    trainer_id integer NOT NULL REFERENCES gym.trainers(id),
    capacity integer NOT NULL CHECK (capacity BETWEEN 1 AND 500)
);
CREATE INDEX sessions_date_idx ON gym.sessions(session_date);
CREATE TABLE gym.bookings (
    session_id integer NOT NULL REFERENCES gym.sessions(id) ON DELETE CASCADE,
    member_id integer NOT NULL REFERENCES gym.members(id),
    created_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (session_id, member_id)
);
CREATE INDEX bookings_member_idx ON gym.bookings(member_id);

-- API bu sınırlı kullanıcıyla bağlanır; yalnızca gym şemasını görür. Şifresi ayrı atanır.
CREATE ROLE gym_backend LOGIN NOINHERIT;
GRANT USAGE ON SCHEMA gym TO gym_backend;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA gym TO gym_backend;

-- RLS açık: yalnızca gym_backend için izin var, Supabase'in herkese açık anahtarı bu tabloları okuyamaz.
DO $$
DECLARE t text;
BEGIN
    FOR t IN SELECT tablename FROM pg_tables WHERE schemaname = 'gym' LOOP
        EXECUTE format('ALTER TABLE gym.%I ENABLE ROW LEVEL SECURITY', t);
        EXECUTE format('CREATE POLICY backend_access ON gym.%I FOR ALL TO gym_backend USING (true) WITH CHECK (true)', t);
    END LOOP;
END $$;
COMMIT;
