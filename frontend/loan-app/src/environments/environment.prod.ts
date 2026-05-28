export const environment = {
  production: true,
  // Same-origin in Docker: nginx proxies /api/* to the API container (see nginx.conf)
  apiUrl: '/api'
};
