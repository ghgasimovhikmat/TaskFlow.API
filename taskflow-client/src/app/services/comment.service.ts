
import { Injectable } from '@angular/core';
import { HttpClient } from "@angular/common/http";
import { ApiService } from "./api.service";
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response.model';
import { Comment, CreateCommentRequest } from '../models/comment.model';


@Injectable({ providedIn: 'root' })
export class CommentService extends ApiService {
  constructor(http: HttpClient) { super(http); }


  getForTask(taskId: number): Observable<Comment[]> {
    return this.unwrap(this.http.get<ApiResponse<Comment[]>>(`${this.base}/tasks/${taskId}/comments`));
  }

  create(taskId: number, content: string): Observable<Comment> {
    const body: CreateCommentRequest = { content };
    return this.unwrap(this.http.post<ApiResponse<Comment>>(`${this.base}/tasks/${taskId}/comments`, body));
  }

  delete(taskId: number, commentId: number): Observable<void> {
    return this.check(this.http.delete<ApiResponse<null>>(`${this.base}/tasks/${taskId}/comments/${commentId}`));
  }
}
