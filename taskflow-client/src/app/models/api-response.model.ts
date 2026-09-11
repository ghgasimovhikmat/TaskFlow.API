// Mirror of the backend's ApiResponse<T> envelope.
// Every endpoint returns this shape, so services can unwrap it uniformly.

export interface ApiResponse <T>{

success: boolean;
statusCode:number;
message:string;
data:T | null;
errors: unknown;
timestamp: string;
}
