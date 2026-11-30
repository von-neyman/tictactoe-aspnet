FROM nginx:alpine

RUN apk add --no-cache curl

COPY nginx-proxy/nginx.conf /etc/nginx/conf.d/default.conf

HEALTHCHECK --interval=10s --timeout=3s --retries=3 \
  --start-period=5s --start-interval=1s \
  CMD curl -f http://localhost/ || exit 1

EXPOSE 80