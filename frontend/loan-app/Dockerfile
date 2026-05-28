# ── Build stage ───────────────────────────────────────────────────────────────
FROM node:22-alpine AS build
WORKDIR /app

# Install dependencies first for layer caching
COPY package.json package-lock.json ./
RUN npm ci

# Build the Angular app (production configuration by default)
COPY . .
RUN npm run build

# ── Runtime stage ─────────────────────────────────────────────────────────────
FROM nginx:1.27-alpine AS final

# SPA routing + reverse proxy to the API
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Static bundle produced by the @angular-devkit application builder
COPY --from=build /app/dist/loan-app/browser /usr/share/nginx/html

EXPOSE 80
