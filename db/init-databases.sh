#!/bin/sh
# Obraz postgres uruchamia ten skrypt tylko przy pierwszym starcie na pustym wolumenie.
# Każdy serwis dostaje własną bazę i własnego użytkownika bez uprawnień superusera:
# jest właścicielem swojej bazy (migracje mogą tworzyć tabele), do cudzej nie może się połączyć.
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres \
    -v auth_password="$AUTH_DB_PASSWORD" \
    -v reviews_password="$REVIEWS_DB_PASSWORD" <<'EOSQL'
CREATE ROLE reviewit_auth LOGIN PASSWORD :'auth_password';
CREATE DATABASE reviewit_auth OWNER reviewit_auth;
REVOKE ALL ON DATABASE reviewit_auth FROM PUBLIC;

CREATE ROLE reviewit_reviews LOGIN PASSWORD :'reviews_password';
CREATE DATABASE reviewit_reviews OWNER reviewit_reviews;
REVOKE ALL ON DATABASE reviewit_reviews FROM PUBLIC;
EOSQL
