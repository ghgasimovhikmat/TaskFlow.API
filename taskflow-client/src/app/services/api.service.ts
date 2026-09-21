import { HttpClient } from "@angular/common/http";
import { environment } from "../../environments/environment";
import { ApiResponse } from "../models/api-response.model";
import { map, Observable } from "rxjs";


export abstract class ApiService{

  protected base = environment.apiUrl;

  constructor(protected http: HttpClient) {}

  protected unwrap<T>(obs: Observable<ApiResponse<T>>): Observable<T> {
    return obs.pipe(
      map(res => {
        if (!res.success || res.data === null) throw new Error(res.message);
        return res.data;
      })
    );
  }

  // For endpoints that return the envelope with no payload (PUT/DELETE)
  protected check(obs: Observable<ApiResponse<null>>): Observable<void> {
    return obs.pipe(
      map(res => { if (!res.success) throw new Error(res.message); })
    );
  }

}
