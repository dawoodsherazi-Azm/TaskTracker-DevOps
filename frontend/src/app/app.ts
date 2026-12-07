import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TaskItem, TaskService } from './task.service';

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly api = inject(TaskService);

  protected readonly tasks = signal<TaskItem[]>([]);
  protected readonly error = signal('');
  protected readonly editingId = signal<number | null>(null);
  protected newTitle = '';
  protected editTitle = '';

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.api.getAll().subscribe({
      next: (t) => { this.tasks.set(t); this.error.set(''); },
      error: () => this.error.set('Could not reach the API.'),
    });
  }

  protected add(): void {
    const title = this.newTitle.trim();
    if (!title) return;
    this.api.add(title).subscribe({
      next: () => { this.newTitle = ''; this.load(); },
      error: () => this.error.set('Could not add task.'),
    });
  }

  protected toggle(task: TaskItem): void {
    this.api.toggle(task.id).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not update task status.'),
    });
  }

  protected edit(task: TaskItem): void {
    this.editingId.set(task.id);
    this.editTitle = task.title;
    this.error.set('');
  }

  protected saveEdit(task: TaskItem): void {
    const title = this.editTitle.trim();
    if (!title) {
      this.error.set('Task title is required.');
      return;
    }

    this.api.update(task.id, title).subscribe({
      next: () => {
        this.editingId.set(null);
        this.editTitle = '';
        this.load();
      },
      error: () => this.error.set('Could not update task.'),
    });
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.editTitle = '';
    this.error.set('');
  }
}
