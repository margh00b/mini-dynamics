import { AsyncPipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { asyncScheduler, groupBy, map, mergeMap, scan, throttleTime } from 'rxjs';
import { CabinetView } from './models';
import { withStale } from './stale';
import { TelemetryService } from './telemetry.service';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [AsyncPipe, DecimalPipe, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class AppComponent {
  private readonly telemetry = inject(TelemetryService);
  readonly connected$ = this.telemetry.connected$;
  readonly cabinets$ = this.telemetry.telemetry$.pipe(
    groupBy((t) => t.id),
    mergeMap((group$) =>
      withStale(group$.pipe(throttleTime(250, asyncScheduler, { leading: true, trailing: true }))),
    ),
    scan((all, c) => ({ ...all, [c.id]: c }), {} as Record<string, CabinetView>),
    map((all) => Object.values(all).sort((a, b) => a.id.localeCompare(b.id))),
  );
  inputs: Record<string, number | null> = {};
  errors: Record<string, string> = {};
  setAngle(id: string): void {
    const value = this.inputs[id];
    if (value === undefined || value === null) {
      this.errors[id] = 'Enter an angle first';
      return;
    }
    this.telemetry.setAngle(id, value).subscribe({
      next: () => (this.errors[id] = ''),
      error: (e: HttpErrorResponse) => (this.errors[id] = e.error?.error ?? 'Request failed'),
    });
  }
}
