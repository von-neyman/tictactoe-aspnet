FROM postgres:18-alpine

HEALTHCHECK --interval=10s --timeout=3s --retries=3 \
  --start-period=5s --start-interval=1s \
  CMD pg_isready -h localhost -U tictactoe || exit 1