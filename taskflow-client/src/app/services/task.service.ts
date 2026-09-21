import { HttpClient } from "@angular/common/http";
import { Injectable } from '@angular/core';
import { ApiService } from "./api.service";
import { Observable } from "rxjs";
import { CreateTaskRequest, TaskItem, UpdateTaskRequest } from '../models/task.model';
import { ApiResponse } from "../models/api-response.model";



@Injectable({ providedIn: 'root' })
export class TaskService extends ApiService {
  constructor(http: HttpClient) { super(http); }


  getForProject(projectId: number): Observable<TaskItem[]> {
    return this.unwrap(this.http.get<ApiResponse<TaskItem[]>>(`${this.base}/projects/${projectId}/tasks`));
  }

  create(projectId:number,request:CreateTaskRequest):Observable<TaskItem>{
  return this.unwrap(this.http.post<ApiResponse<TaskItem>>(`${this.base}/projects/${projectId}/tasks`,request))
  }


  // Takes the whole task because the route needs both projectId and taskId,
  // and the task already knows its project.
  update(task: TaskItem): Observable<void> {
    const body: UpdateTaskRequest = {
      title: task.title, description: task.description, status: task.status,
      priority: task.priority, dueDate: task.dueDate, assigneeId: task.assigneeId
    };
    return this.check(this.http.put<ApiResponse<null>>(
      `${this.base}/projects/${task.projectId}/tasks/${task.id}`, body));
  }

  delete(task: TaskItem): Observable<void> {
    return this.check(this.http.delete<ApiResponse<null>>(
      `${this.base}/projects/${task.projectId}/tasks/${task.id}`));
  }


}
