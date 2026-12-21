# syntax=docker/dockerfile:1
# Build context: frontend/. Serves the SPA and proxies /api to the API (same-site cookie, §6).

FROM node:24.24.0-alpine AS build
WORKDIR /src
COPY package.json package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY . .
RUN npm run build

FROM nginxinc/nginx-unprivileged:1.31.7-alpine AS web
# Defaults for a stand-alone run; compose and other hosts override them.
ENV API_UPSTREAM=api:8080 \
    TRUSTED_PROXY_CIDR=127.0.0.1/32
COPY nginx/security-headers.conf /etc/nginx/snippets/security-headers.conf
COPY nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /src/dist /usr/share/nginx/html
EXPOSE 8080
