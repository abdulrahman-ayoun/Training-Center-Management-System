import { inject, Injectable, signal } from "@angular/core";
import {
  HttpClient,
  HttpErrorResponse,
  HttpInterceptorFn,
} from "@angular/common/http";
import { Observable, tap } from "rxjs";
import {
  Student,
  Instructor,
  Course,
  Details,
  StudentCourse,
  CourseStudent,
  Session,
  Credentials,
  Enrollment,
} from "./models";

const api = "http://localhost:5000/api/";
export function explain(e: unknown): string {
  if (!(e instanceof HttpErrorResponse)) return "Please try again.";
  const messages: Record<number, string> = {
    0: "Cannot reach the API. Check that it is running.",
    400: "Check the form fields.",
    401: "Please sign in again.",
    404: "Record not found.",
    409: "This record is linked to other data.",
  };
  if (e.status >= 500) return "Server error. Please try again.";
  return (
    e.error?.message ||
    (e.error?.errors && Object.values(e.error.errors).flat().join(" ")) ||
    messages[e.status] ||
    "Request failed."
  );
}
@Injectable({ providedIn: "root" })
export class AuthService {
  private http = inject(HttpClient);
  session = signal<Session | null>(null);
  private timer?: number;
  constructor() {
    const saved = sessionStorage.getItem("session");
    if (saved) this.store(JSON.parse(saved));
  }
  private store(s: Session) {
    const ms = Date.parse(s.expiration) - Date.now();
    if (!(ms > 0)) {
      this.logout();
      return;
    }
    window.clearTimeout(this.timer);
    this.session.set(s);
    sessionStorage.setItem("session", JSON.stringify(s));
    this.timer = window.setTimeout(() => this.logout(), ms);
  }
  login(body: Credentials) {
    return this.http
      .post<Session>(api + "auth/login", body)
      .pipe(tap((s) => this.store(s)));
  }
  register(body: Credentials) {
    return this.http.post<{ message: string }>(api + "auth/register", body);
  }
  logout() {
    window.clearTimeout(this.timer);
    this.session.set(null);
    sessionStorage.removeItem("session");
  }
}
export const bearer: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  if (
    !req.url.startsWith(api) ||
    req.url.startsWith(api + "auth/") ||
    req.method === "GET"
  )
    return next(req);
  const token = auth.session()?.token;
  return next(
    token
      ? req.clone({ setHeaders: { Authorization: "Bearer " + token } })
      : req,
  ).pipe(
    tap({
      error: (e) => {
        if (e.status === 401) auth.logout();
      },
    }),
  );
};
export class Resource<T> {
  protected http = inject(HttpClient);
  constructor(protected url: string) {}
  list(params: Record<string, string> = {}): Observable<T[]> {
    return this.http.get<T[]>(this.url, { params });
  }
  get(id: number) {
    return this.http.get<T>(this.url + "/" + id);
  }
  save(id: number, body: object): Observable<unknown> {
    return id
      ? this.http.put(this.url + "/" + id, body)
      : this.http.post(this.url, body);
  }
  remove(id: number) {
    return this.http.delete(this.url + "/" + id);
  }
}
@Injectable({ providedIn: "root" })
export class StudentService extends Resource<Student> {
  constructor() {
    super(api + "students");
  }
  courses(id: number) {
    return this.http.get<StudentCourse[]>(this.url + "/" + id + "/courses");
  }
}
@Injectable({ providedIn: "root" })
export class InstructorService extends Resource<Instructor> {
  constructor() {
    super(api + "instructors");
  }
}
@Injectable({ providedIn: "root" })
export class CourseService extends Resource<Course> {
  constructor() {
    super(api + "courses");
  }
  details(id: number) {
    return this.http.get<Details>(this.url + "/" + id);
  }
  students(id: number) {
    return this.http.get<CourseStudent[]>(this.url + "/" + id + "/students");
  }
  assign(id: number, instructorId: number) {
    return this.http.put(this.url + "/" + id + "/instructor", { instructorId });
  }
}
@Injectable({ providedIn: "root" })
export class EnrollmentService {
  private http = inject(HttpClient);
  enroll(studentId: number, courseId: number) {
    return this.http.post<Enrollment>(api + "enrollments", {
      studentId,
      courseId,
    });
  }
  cancel(id: number) {
    return this.http.put(api + "enrollments/" + id + "/cancel", {});
  }
}
