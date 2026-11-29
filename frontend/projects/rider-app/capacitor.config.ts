import type { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'com.tiffin.rider',
  appName: 'Tiffin Rider',
  webDir: '../../dist/rider-app/browser',
  server: {
    androidScheme: 'https'
  },
  plugins: {
    Camera: {
      presentationStyle: 'fullscreen'
    },
    Geolocation: {
      enableHighAccuracy: true
    }
  }
};

export default config;
