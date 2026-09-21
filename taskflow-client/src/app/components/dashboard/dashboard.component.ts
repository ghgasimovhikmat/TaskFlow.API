import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { Project } from '../../models/project.model';
import { ProjectService } from '../../services/project.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent {
  user = this.auth.currentUser;
  projects:Project[]=[];
  loading=true;
  error='';

  // form state (create + edit share one form)
  showForm = false;
  editingId: number | null = null;
  name = '';
  description = '';


  constructor(private auth: AuthService, private projectsApi: ProjectService, private router: Router) {}




  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.projectsApi.getAll().subscribe({
      next: projects => { this.projects = projects; this.loading = false; },
      error: () => { this.error = 'Failed to load projects.'; this.loading = false; }
    });
  }


  openForm(project?: Project): void {
    this.showForm = true;
    this.error = '';
    if (project) {
      this.editingId = project.id;
      this.name = project.name;
      this.description = project.description ?? '';
    } else {
      this.editingId = null;
      this.name = '';
      this.description = '';
    }
  }

  cancelForm(): void {
    this.showForm = false;
  }
  submit(): void {
    const body = { name: this.name, description: this.description || null };

    const op: Observable<unknown> = this.editingId === null
    ? this.projectsApi.create(body)
    : this.projectsApi.update(this.editingId, body);  // Observable<void>

    op.subscribe({
      next: () => { this.showForm = false; this.load(); },
      error: (err: { message: string; }) => { this.error = err?.message ?? 'Save failed.'; }
    });
  }

  remove(project:Project):void{
   if(!confirm(`Delete "${project.name}"? its tasks will be deleted too`))
    return;
this.projectsApi.delete(project.id).subscribe({
   next:()=>this.load(),
   error:()=>{this.error='Delete failed'}
})
  }

  logout(): void {
    this.auth.logout();
   this.router.navigate(['/login'])

  }



}
