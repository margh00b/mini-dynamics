import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { BehaviorSubject, Observable, repeat, retry, share, timer } from 'rxjs';
import { webSocket } from 'rxjs/webSocket';
import { Telemetry } from './models';
@Injectable({ providedIn: 'root' })
export class TelemetryService {
  private readonly http = inject(HttpClient);
  private readonly api = 'http://localhost:5000';
  readonly connected$ = new BehaviorSubject<boolean>(false);

  readonly telemetry$: Observable<Telemetry> = webSocket<Telemetry>({
    url: 'ws://localhost:5000/ws/telemetry',
    openObserver: { next: () => this.connected$.next(true) },
    closeObserver: { next: () => this.connected$.next(false) },
  }).pipe(
    retry({ delay: (_error, attempt) => timer(Math.min(1000 * 2 ** attempt, 10_000)) }),
    repeat({ delay: 1000 }),
    share(),
  );

  setAngle(id: string, angle: number) {
    return this.http.put(`${this.api}/cabinets/${id}/angle`, { angle });
  }
}
