#!/usr/bin/env bash
set -euo pipefail

TAG="$1"
VERSION="${TAG#v}"
REPO="USP-EngSoft-MAC0332-MAC5783/questibular-dotnet-api"
APP_DIR="/opt/questibular/app"
TMP_DIR="/tmp/questibular-deploy-$VERSION"
FILE="api-v${VERSION}.tar.gz"
BASE_URL="https://github.com/${REPO}/releases/download/${TAG}"

mkdir -p "$TMP_DIR" "$APP_DIR"
cd "$TMP_DIR"

curl -fsSL -o "$FILE" "${BASE_URL}/${FILE}"
curl -fsSL -o "${FILE}.sha256" "${BASE_URL}/${FILE}.sha256"

sha256sum -c "${FILE}.sha256"

mkdir -p "$TMP_DIR/extracted"
tar -xzf "$FILE" -C "$TMP_DIR/extracted"

systemctl stop questibular-api
rm -rf "${APP_DIR:?}"/*
cp -r "$TMP_DIR/extracted/"* "$APP_DIR/"
chown -R questibular:questibular "$APP_DIR"
systemctl start questibular-api

sleep 2
curl -fsS http://127.0.0.1:5000/health || (systemctl status questibular-api --no-pager && exit 1)

rm -rf "$TMP_DIR"