export interface Telemetry {
  id: string;
  angle: number;
  temp: number;
  seq: number;
}
export interface CabinetView extends Telemetry {
  stale: boolean;
}
