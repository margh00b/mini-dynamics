import { Observable, map, startWith, switchMap, timer } from 'rxjs';
import { CabinetView, Telemetry } from './models';

export function withStale(source$: Observable<Telemetry>, ms = 1000): Observable<CabinetView> {
  return source$.pipe(
    switchMap((reading) => {
      const live: CabinetView = { ...reading, stale: false };
      const stale: CabinetView = { ...reading, stale: true };
      return timer(ms).pipe(
        map(() => stale),
        startWith(live),
      );
    }),
  );
}
