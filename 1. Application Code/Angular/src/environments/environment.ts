// This file can be replaced during build by using the `fileReplacements` array.
// `ng build` replaces `environment.ts` with `environment.prod.ts`.
// The list of file replacements can be found in `angular.json`.

export const environment = {
  production: false,
  // API_URL: 'https://dspltracking.uatdomain.xyz/Api/api/', // UAT Testing API URL
  // ASSETS_URL:'https://dspltracking.uatdomain.xyz/Api',
  // FRONT_URL:'http://localhost:4300',
  // LOGIN_URL:'http://111.93.61.251:8087/api/v1/auth/fetch-permissions',
  // LOGUT_URL:'http://localhost:4300'
  
  API_URL: 'https://ilnerpqas.lge.com:100/api/api/', // Testing API URL
  ASSETS_URL: 'https://ilnerpqas.lge.com:100/api',
  FRONT_URL: 'https://ilnerpqas.lge.com:100',
  LOGIN_URL: 'https://ilnerpqas.lge.com:8087/api/v1/auth/fetch-permissions',
  LOGUT_URL: 'https://ilnerpqas.lge.com:8087/api/v1/login/login'
};

/*
 * For easier debugging in development mode, you can import the following file
 * to ignore zone related error stack frames such as `zone.run`, `zoneDelegate.invokeTask`.
 *
 * This import should be commented out in production mode because it will have a negative impact
 * on performance if an error is thrown.
 */
// import 'zone.js/plugins/zone-error';  // Included with Angular CLI.
