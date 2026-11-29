export const environment = {
  production: true,
  apiUrl: 'https://tiffin-api.azurewebsites.net/api',
  entraConfig: {
    clientId: 'a1b2c3d4-e5f6-4789-abcd-1234567890ef',
    authority: 'https://login.microsoftonline.com/f0e1d2c3-b4a5-4678-90ab-cdef12345678',
    redirectUri: 'https://tiffin-admin.azurestaticapps.net',
    apiScope: 'api://0a1b2c3d-4e5f-4678-9abc-def012345678/access_as_user'
  }
};
