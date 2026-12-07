import { TestScheduler } from 'rxjs/testing';
import { withStale } from './stale';
const reading1 = { id: 'cab1', angle: 1, temp: 40, seq: 1 };
const reading2 = { id: 'cab1', angle: 2, temp: 41, seq: 2 };
describe('withStale', () => {
  let scheduler: TestScheduler;
  beforeEach(() => {
    scheduler = new TestScheduler((actual, expected) => expect(actual).toEqual(expected));
  });
  it('marks a reading stale when nothing newer arrives in time', () => {
    scheduler.run(({ cold, expectObservable }) => {
      const source = cold('a', { a: reading1 });
      expectObservable(withStale(source, 5)).toBe('a 4ms b', {
        a: { ...reading1, stale: false },
        b: { ...reading1, stale: true },
      });
    });
  });
  it('restarts the timer when fresh data arrives', () => {
    scheduler.run(({ cold, expectObservable }) => {
      const source = cold('a 2ms b', { a: reading1, b: reading2 });
      expectObservable(withStale(source, 5)).toBe('a 2ms b 4ms c', {
        a: { ...reading1, stale: false },
        b: { ...reading2, stale: false },
        c: { ...reading2, stale: true },
      });
    });
  });
});
