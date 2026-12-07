import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

export interface TaskItem {
  id: number;
  title: string;
  isDone: boolean;
}

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/tasks`;

  getAll(): Observable<TaskItem[]> {
    return this.http.get<TaskItem[]>(this.url);
  }

  add(title: string): Observable<TaskItem> {
    return this.http.post<TaskItem>(this.url, { title });
  }

  update(id: number, title: string): Observable<TaskItem> {
    return this.http.put<TaskItem>(`${this.url}/${id}`, { title });
  }

  toggle(id: number): Observable<TaskItem> {
    return this.http.put<TaskItem>(`${this.url}/${id}/toggle`, {});
  }
}
