import { Component, inject, signal } from "@angular/core";
import { RouterLink, ActivatedRoute } from "@angular/router";
import { DatePipe } from "@angular/common";
import {
  StudentService,
  InstructorService,
  CourseService,
} from "../core/services";
import { Student, Instructor, Course } from "../core/models";
import { Page, State, StudentCard } from "../shared/ui";

@Component({
  imports: [RouterLink, DatePipe, State, StudentCard],
  template: ` <div class="heading">
      <h1>{{ kind }}</h1>
      @if (auth.session()) {
        <a class="button" [routerLink]="['/', kind, 'new']"
          >+ Add {{ kind.slice(0, -1) }}</a
        >
      }
    </div>
    @if (kind === "students") {
      <form
        class="tools"
        (submit)="$event.preventDefault(); load(name.value, major.value)"
      >
        <label>Student name<input #name placeholder="Search by name" /></label>
        <label>Major<input #major placeholder="All majors" /></label>
        <button [disabled]="busy()">Search</button
        ><button
          type="button"
          class="quiet"
          [disabled]="busy()"
          (click)="name.value = ''; major.value = ''; load()"
        >
          Reset
        </button>
      </form>
    }
    <app-state
      [busy]="busy()"
      [error]="error()"
      [empty]="rows().length ? '' : 'No ' + kind + ' found.'"
    />
    <div class="grid">
      @for (row of rows(); track row.id) {
        <article>
          @if (isStudent(row)) {
            <student-card [student]="row" />
          } @else if (isCourse(row)) {
            <span class="tag">Capacity {{ row.capacity }}</span>
            <h2>{{ row.title }}</h2>
            <p>
              {{ row.instructorName || "Not Assigned" }}<br />{{
                row.startDate | date
              }}
              – {{ row.endDate | date }}
            </p>
          } @else {
            <span class="tag">{{ row.specialization }}</span>
            <h2>{{ row.name }}</h2>
            <p>{{ row.email }}</p>
          }
          <div class="actions">
            @if (kind !== "instructors") {
              <a [routerLink]="['/', kind, row.id]">Details →</a>
            }
            @if (auth.session()) {
              <a [routerLink]="['/', kind, row.id, 'edit']">Edit</a>
              <button class="danger" [disabled]="busy()" (click)="remove(row)">
                Delete
              </button>
            }
          </div>
        </article>
      }
    </div>`,
})
export class ListPage extends Page {
  kind: string = inject(ActivatedRoute).snapshot.data["kind"];
  students = inject(StudentService);
  courses = inject(CourseService);
  instructors = inject(InstructorService);
  rows = signal<(Student | Course | Instructor)[]>([]);
  filters = { name: "", major: "" };
  isStudent(x: Student | Course | Instructor): x is Student {
    return "major" in x;
  }
  isCourse(x: Student | Course | Instructor): x is Course {
    return "title" in x;
  }
  constructor() {
    super();
    this.load();
  }
  load(name = "", major = "") {
    this.filters = { name, major };
    const query =
      this.kind === "students"
        ? this.students.list(this.filters)
        : this.kind === "courses"
          ? this.courses.list()
          : this.instructors.list();
    this.run<(Student | Course | Instructor)[]>(query, (rows) =>
      this.rows.set(rows),
    );
  }
  remove(row: Student | Course | Instructor) {
    if (!confirm("Delete " + ("title" in row ? row.title : row.name) + "?"))
      return;
    const service =
      this.kind === "students"
        ? this.students
        : this.kind === "courses"
          ? this.courses
          : this.instructors;
    this.run(service.remove(row.id), () =>
      this.load(this.filters.name, this.filters.major),
    );
  }
}
