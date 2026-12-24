import { Component, inject, input, signal } from "@angular/core";
import { RouterLink, RouterLinkActive, Router } from "@angular/router";
import { Observable } from "rxjs";
import { AuthService, explain } from "../core/services";
import { Student } from "../core/models";

@Component({
  selector: "app-nav",
  imports: [RouterLink, RouterLinkActive],
  template: ` <header>
    <nav>
      <a class="brand" routerLink="/students"><b>TC</b> Training Center</a>
      @for (item of ["students", "instructors", "courses"]; track item) {
        <a [routerLink]="['/', item]" routerLinkActive="active">{{ item }}</a>
      }
      @if (auth.session()) {
        <a routerLink="/enrollments/new" routerLinkActive="active">Enroll</a>
        <button class="quiet" (click)="logout()">Logout</button>
      } @else {
        <a routerLink="/login">Login</a
        ><a class="button" routerLink="/register">Register</a>
      }
    </nav>
  </header>`,
})
export class Navbar {
  auth = inject(AuthService);
  router = inject(Router);
  logout() {
    this.auth.logout();
    this.router.navigateByUrl("/students");
  }
}
@Component({
  selector: "app-state",
  template: ` @if (busy()) {
      <p role="status">Working…</p>
    }
    @if (error()) {
      <p role="alert">{{ error() }}</p>
    }
    @if (!busy() && !error() && empty()) {
      <p class="note">{{ empty() }}</p>
    }`,
})
export class State {
  busy = input(false);
  error = input("");
  empty = input("");
}
@Component({
  selector: "student-card",
  template: ` <span class="tag">{{ student().major }}</span>
    <h2>{{ student().name }}</h2>
    <p>
      {{ student().email }}<br />{{ student().phone }} · Age {{ student().age }}
    </p>`,
})
export class StudentCard {
  student = input.required<Student>();
}
export class Page {
  auth = inject(AuthService);
  router = inject(Router);
  busy = signal(false);
  error = signal("");
  notice = signal("");
  run<T>(request: Observable<T>, done: (data: T) => void) {
    this.busy.set(true);
    this.error.set("");
    this.notice.set("");
    request.subscribe({
      next: (data) => {
        this.busy.set(false);
        done(data);
      },
      error: (e) => {
        this.busy.set(false);
        this.error.set(explain(e));
      },
    });
  }
}
