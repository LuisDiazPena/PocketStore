#!/bin/sh
# Creates the SQL Server TLS certificate once. Clients pin this exact certificate
# (ServerCertificate=...), so no TrustServerCertificate is needed outside dev (§6).
set -eu
dir=/certs
if [ -s "$dir/mssql.pem" ] && [ -s "$dir/mssql.key" ]; then
  echo "SQL Server certificate already present."
  exit 0
fi
openssl req -x509 -nodes -newkey rsa:2048 -days 825 \
  -subj "/CN=sqlserver" \
  -addext "subjectAltName=DNS:sqlserver" \
  -addext "extendedKeyUsage=serverAuth" \
  -keyout "$dir/mssql.key" -out "$dir/mssql.pem"
# The key is readable only by the SQL Server user (uid 10001); the public certificate by everyone.
chown 10001:10001 "$dir/mssql.key" "$dir/mssql.pem"
chmod 600 "$dir/mssql.key"
chmod 644 "$dir/mssql.pem"
echo "SQL Server certificate created."
