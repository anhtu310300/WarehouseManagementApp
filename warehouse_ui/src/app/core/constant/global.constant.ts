export const GLOBAL_CONSTANT = {
  API_METHODS: {
    LOGIN: 'auth/login',
    REFRESH: 'auth/refresh',
    REVOKE: 'auth/revoke',
    CUSTOMERS: 'customers',
    WAREHOUSES: 'warehouses',
    EMPLOYEES: 'employees',
    SPACES: 'spaces',
    BOOKINGS: 'bookings',
    PAYMENTS: 'payments',
    DASHBOARDS: 'dashboards',
  },
  LOCAL_LOGIN_KEY: 'warehouseUser',
  LOCAL_TOKEN_KEY: 'warehouseAccessToken',
} as const;
