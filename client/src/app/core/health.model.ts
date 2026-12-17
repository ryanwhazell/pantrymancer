// TypeScript shapes matching the JSON returned by GET /api/health.
// Keep these in sync with Pantrymancer.Api/Contracts/HealthResponse.cs.

export interface TableCounts {
  cuisines: number;
  ingredients: number;
  dishes: number;
  dishComponents: number;
  pantryItems: number;
}

export interface DatabaseHealth {
  canConnect: boolean;
  provider: string;
  appliedMigrations: string[];
  counts: TableCounts | null;
  error: string | null;
}

export interface HealthResponse {
  status: string;
  serverTimeUtc: string;
  dotnetVersion: string;
  environment: string;
  database: DatabaseHealth;
}
