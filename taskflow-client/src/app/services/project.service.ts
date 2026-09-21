import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response.model';
import { CreateProjectRequest, Project, UpdateProjectRequest } from '../models/project.model';
import { ApiService } from './api.service';


@Injectable({ providedIn: 'root' })
export class ProjectService extends ApiService {
  constructor(http: HttpClient) { super(http); }

  getAll(): Observable<Project[]> {
    return this.unwrap(this.http.get<ApiResponse<Project[]>>(`${this.base}/projects`));
  }
  
  create(request: CreateProjectRequest): Observable<Project> {
    return this.unwrap(this.http.post<ApiResponse<Project>>(`${this.base}/projects`, request));
  }

  update(id: number, request: UpdateProjectRequest): Observable<void> {
    return this.check(this.http.put<ApiResponse<null>>(`${this.base}/projects/${id}`, request));
  }

  delete(id: number): Observable<void> {
    return this.check(this.http.delete<ApiResponse<null>>(`${this.base}/projects/${id}`));
  }
}


