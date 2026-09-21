import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { AuthService } from '../../services/auth.service';
import { ProjectService } from '../../services/project.service';
import { TaskService } from '../../services/task.service';
import { CommentService } from '../../services/comment.service';
import { Project } from '../../models/project.model';
import { CreateTaskRequest, TaskItem, TaskPriority, TaskState } from '../../models/task.model';
import { Comment } from '../../models/comment.model';

@Component({
  selector: 'app-board',
  templateUrl: './board.component.html',
  styleUrls: ['./board.component.css']
})
export class BoardComponent implements OnInit {
  project: Project | null = null;
  tasks: TaskItem[] = [];
  loading = true;
  error = '';

  columns: { status: TaskState; title: string }[] = [
    { status: 'Todo', title: 'To Do' },
    { status: 'InProgress', title: 'In Progress' },
    { status: 'Done', title: 'Done' }
  ];
  listIds = this.columns.map(c => 'list-' + c.status);

  // add-task form
  addOpen = false;
  addStatus: TaskState = 'Todo';
  newTitle = '';
  newDescription = '';
  newPriority: TaskPriority = 'Medium';
  newDueDate = '';

  // task detail panel
  selected: TaskItem | null = null;
  comments: Comment[] = [];
  newComment = '';
  editMode = false;
  saving = false;
  editTitle = '';
  editDescription = '';
  editPriority: TaskPriority = 'Medium';
  editDueDate = '';
  editStatus: TaskState = 'Todo';

  private projectId = 0;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private auth: AuthService,
    private projectsApi: ProjectService,
    private tasksApi: TaskService,
    private commentsApi: CommentService
  ) {}

  get currentUserId(): number | null {
    return this.auth.currentUser?.userId ?? null;
  }

  ngOnInit(): void {
    this.projectId = Number(this.route.snapshot.paramMap.get('id'));
    this.projectsApi.getAll().subscribe({
      next: projects => {
        this.project = projects.find(p => p.id === this.projectId) ?? null;
        if (!this.project) { this.error = 'Project not found.'; this.loading = false; }
      },
      error: () => { this.error = 'Failed to load project.'; this.loading = false; }
    });
    this.loadTasks();
  }

  loadTasks(): void {
    this.tasksApi.getForProject(this.projectId).subscribe({
      next: tasks => { this.tasks = tasks; this.loading = false; },
      error: () => { this.error = 'Failed to load tasks.'; this.loading = false; }
    });
  }

  tasksFor(status: TaskState): TaskItem[] {
    return this.tasks.filter(t => t.status === status);
  }

  countFor(status: TaskState): number {
    return this.tasksFor(status).length;
  }

  trackById(_: number, t: TaskItem): number {
    return t.id;
  }

  // Drag between columns: move visually FIRST, persist in the background,
  // roll back if the API says no. The user never waits on the server.
  drop(event: CdkDragDrop<TaskItem[]>): void {
    const task = event.previousContainer.data[event.previousIndex];
    const targetStatus = event.container.id.replace('list-', '') as TaskState;
    if (task.status === targetStatus) return;

    const previous = task.status;
    task.status = targetStatus;
    this.tasksApi.update(task).subscribe({
      error: () => { task.status = previous; this.error = 'Move failed — reverted.'; }
    });
  }

  // ---- add ----
  openAdd(status: TaskState): void {
    this.addOpen = true;
    this.addStatus = status;
    this.newTitle = '';
    this.newDescription = '';
    this.newPriority = 'Medium';
    this.newDueDate = '';
  }

  cancelAdd(): void { this.addOpen = false; }

  addTask(): void {
    const req: CreateTaskRequest = {
      title: this.newTitle,
      description: this.newDescription || null,
      priority: this.newPriority,
      dueDate: this.newDueDate || null,
      assigneeId: null
    };
    this.tasksApi.create(this.projectId, req).subscribe({
      next: t => { this.tasks = [...this.tasks, t]; this.addOpen = false; },
      error: () => { this.error = 'Failed to create task.'; }
    });
  }

  // ---- detail / edit / delete ----
  openTask(t: TaskItem): void {
    this.selected = t;
    this.editMode = false;
    this.newComment = '';
    this.commentsApi.getForTask(t.id).subscribe({ next: c => (this.comments = c) });
  }

  closeTask(): void { this.selected = null; }

  startEdit(): void {
    const t = this.selected!;
    this.editMode = true;
    this.editTitle = t.title;
    this.editDescription = t.description ?? '';
    this.editPriority = t.priority;
    this.editDueDate = t.dueDate ? t.dueDate.slice(0, 10) : '';
    this.editStatus = t.status;
  }

  saveEdit(): void {
    const t = this.selected!;
    t.title = this.editTitle;
    t.description = this.editDescription || null;
    t.priority = this.editPriority;
    t.dueDate = this.editDueDate || null;
    t.status = this.editStatus;

    this.saving = true;
    this.tasksApi.update(t).subscribe({
      next: () => { this.editMode = false; this.saving = false; },
      error: () => { this.error = 'Save failed.'; this.saving = false; }
    });
  }

  deleteTask(): void {
    const t = this.selected!;
    if (!confirm(`Delete "${t.title}"?`)) return;
    this.tasksApi.delete(t).subscribe({
      next: () => {
        this.tasks = this.tasks.filter(x => x.id !== t.id);
        this.selected = null;
      },
      error: () => { this.error = 'Delete failed.'; }
    });
  }

  // ---- comments ----
  addComment(): void {
    if (!this.selected || !this.newComment.trim()) return;
    this.commentsApi.create(this.selected.id, this.newComment).subscribe({
      next: c => { this.comments = [...this.comments, c]; this.newComment = ''; },
      error: () => { this.error = 'Failed to add comment.'; }
    });
  }

  deleteComment(c: Comment): void {
    if (!this.selected) return;
    this.commentsApi.delete(this.selected.id, c.id).subscribe({
      next: () => (this.comments = this.comments.filter(x => x.id !== c.id))
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
  openBoard(p: Project): void {
    this.router.navigate(['/projects', p.id, 'board']);
  }
}
