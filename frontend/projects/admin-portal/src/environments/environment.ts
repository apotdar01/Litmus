export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',
  entraConfig: {
    clientId: '<YOUR_SPA_CLIENT_ID>',
    authority: 'https://login.microsoftonline.com/<YOUR_TENANT_ID>',
    redirectUri: 'http://localhost:4200',
    apiScope: 'api://<YOUR_API_CLIENT_ID>/access_as_user'
  }
};
