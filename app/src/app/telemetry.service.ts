import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { BehaviorSubject, Observable, repeat, retry, share, timer } from 'rxjs';
import { webSocket } from 'rxjs/webSocket';
import { Telemetry } from './models';

const dev = location.port === '4200';
const httpBase = dev ? 'http://localhost:5000' : '';
const wsUrl = dev
  ? 'ws://localhost:5000/ws/telemetry'
  : `${location.protocol === 'https:' ? 'wss' : 'ws'}://${location.host}/ws/telemetry`;

@Injectable({ providedIn: 'root' })
export class TelemetryService {
  private readonly http = inject(HttpClient);

  readonly connected$ = new BehaviorSubject<boolean>(false);

  readonly telemetry$: Observable<Telemetry> = webSocket<Telemetry>({
    url: wsUrl,
    openObserver: { next: () => this.connected$.next(true) },
    closeObserver: { next: () => this.connected$.next(false) },
  }).pipe(
    retry({ delay: (_error, attempt) => timer(Math.min(1000 * 2 ** attempt, 10_000)) }),
    repeat({ delay: 1000 }),
    share(),
  );

  setAngle(id: string, angle: number) {
    return this.http.put(`${httpBase}/cabinets/${id}/angle`, { angle });
  }
}
