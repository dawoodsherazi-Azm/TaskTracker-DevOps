import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { environment } from '../environments/environment';
import { TaskService } from './task.service';

describe('TaskService', () => {
  let service: TaskService;
  let http: HttpTestingController;
  const url = `${environment.apiUrl}/tasks`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(TaskService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('getAll() GETs the tasks list', () => {
    const data = [{ id: 1, title: 'a', isDone: false }];
    let result: unknown;
    service.getAll().subscribe((r) => (result = r));

    const req = http.expectOne(url);
    expect(req.request.method).toBe('GET');
    req.flush(data);
    expect(result).toEqual(data);
  });

  it('add() POSTs the title', () => {
    service.add('new task').subscribe();

    const req = http.expectOne(url);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ title: 'new task' });
    req.flush({ id: 2, title: 'new task', isDone: false });
  });

  it('toggle() PUTs to /{id}/toggle', () => {
    service.toggle(3).subscribe();

    const req = http.expectOne(`${url}/3/toggle`);
    expect(req.request.method).toBe('PUT');
    req.flush({ id: 3, title: 'x', isDone: true });
  });
});
