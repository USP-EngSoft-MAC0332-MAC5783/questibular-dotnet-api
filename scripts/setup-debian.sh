!/usr/bin/env bash

set -euo pipefail

# 1. Dependências básicas e webhook
apt-get update
apt-get install -y curl jq tar ca-certificates libicu-dev libssl3 webhook

# 2. Instalação do ASP.NET Core 10 Runtime (glibc padrão Linux)
mkdir -p /usr/share/dotnet
curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
chmod +x /tmp/dotnet-install.sh
/tmp/dotnet-install.sh --channel 10.0 --runtime aspnetcore --install-dir /usr/share/dotnet
ln -sf /usr/share/dotnet/dotnet /usr/bin/dotnet
rm -f /tmp/dotnet-install.sh

# 3. Usuário dedicado e diretórios
id -u questibular &>/dev/null || useradd --system --no-create-home --shell /usr/sbin/nologin questibular
mkdir -p /opt/questibular/app /opt/questibular/certs /etc/questibular
chown -R questibular:questibular /opt/questibular

# 4. Arquivo de ambiente
cat << 'ENVEOF' > /etc/questibular/questibular.env
DOTNET_CLI_TELEMETRY_OPTOUT=1
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:5000
HTTPS_CERTIFICATE_PEM_PATH=/opt/questibular/certs/cert.pem
HTTPS_CERTIFICATE_KEY_PATH=/opt/questibular/certs/key.pem
AWS_DEFAULT_REGION=us-east-1
Jwt__Secret=TROCAR_PELO_SEGREDO
Jwt__Issuer=questibular-api
Jwt__Audience=questibular-client
Smtp__Host=smtp.resend.com
Smtp__Port=587
Smtp__Username=resend
Smtp__Password=TROCAR_PELA_API_KEY
Smtp__FromEmail=noreply@seudominio.com.br
Smtp__FromName=Questibular
Smtp__EnableSsl=true
ENVEOF
chmod 600 /etc/questibular/questibular.env
chown questibular:questibular /etc/questibular/questibular.env

# 5. Serviço systemd (equivalente ao restart: unless-stopped)
cat << 'SVCEOF' > /etc/systemd/system/questibular-api.service
[Unit]
Description=Questibular .NET 10 API
After=network.target

[Service]
Type=simple
User=questibular
Group=questibular
WorkingDirectory=/opt/questibular/app
EnvironmentFile=/etc/questibular/questibular.env
ExecStart=/usr/bin/dotnet /opt/questibular/app/Portfolio.Api.dll
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
SVCEOF

systemctl daemon-reload
systemctl enable questibular-api