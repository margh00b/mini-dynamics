import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { TelemetryService } from './telemetry.service';
describe('TelemetryService', () => {
  it('sends a PUT with the angle in the body', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const service = TestBed.inject(TelemetryService);
    const http = TestBed.inject(HttpTestingController);
    service.setAngle('cab1', 4.5).subscribe();
    const req = http.expectOne('http://localhost:5000/cabinets/cab1/angle');
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual({ angle: 4.5 });
    http.verify();
  });
});
