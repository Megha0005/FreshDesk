
# Stage 1: Build Angular
FROM node:22-alpine AS build

WORKDIR /src

COPY package.json package-lock.json ./

RUN npm ci

COPY . .

RUN npx ng build --configuration production

# Stage 2: Serve Angular
FROM nginx:alpine

COPY nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=build /src/dist/freshdesk-ui/browser /usr/share/nginx/html

EXPOSE 80
