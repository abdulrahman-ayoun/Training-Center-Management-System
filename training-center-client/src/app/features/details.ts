import { Component, inject, signal } from "@angular/core";
import { RouterLink, ActivatedRoute } from "@angular/router";
import { DatePipe } from "@angular/common";
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from "@angular/forms";
import { forkJoin, of } from "rxjs";
import {
  StudentService,
  InstructorService,
  CourseService,
  EnrollmentService,
} from "../core/services";
import {
  Details,
  Course,
  Student,
  Instructor,
  StudentCourse,
  CourseStudent,
} from "../core/models";
import { Page, State, StudentCard } from "../shared/ui";

@Component({
  imports: [State, RouterLink, StudentCard, DatePipe],
  template: ` <a [routerLink]="['/', kind]">← All {{ kind }}</a>
    <app-state [busy]="busy()" [error]="error()" />
    @if (student(); as s) {
      <h1>Student details</h1>
      <article><student-card [student]="s" /></article>
      <h2>Active courses</h2>
      @for (item of registered(); track item.enrollmentId) {
        <div class="row">
          <a [routerLink]="['/courses', item.courseId]">{{ item.title }}</a>
          @if (auth.session()) {
            <button
              [disabled]="busy()"
              class="danger"
              (click)="cancel(item.enrollmentId)"
            >
              Cancel enrollment
            </button>
          }
        </div>
      } @empty {
        <p>No active courses.</p>
      }
    }
    @if (course(); as c) {
      <h1>{{ c.title }}</h1>
      <article>
        <span class="tag"
          >{{ c.registeredStudentCount }} / {{ c.capacity }} seats filled</span
        >
        <p>{{ c.description }}</p>
        <p>{{ c.startDate | date }} – {{ c.endDate | date }}</p>
        <h2>{{ c.instructorName || "Not Assigned" }}</h2>
        @if (c.instructorName) {
          <p>{{ c.instructorEmail }} · {{ c.specialization }}</p>
        }
        @if (auth.session()) {
          <div class="tools">
            <label
              >Instructor<select #teacher>
                <option value="">Choose instructor</option>
                @for (i of instructors(); track i.id) {
                  <option [value]="i.id">{{ i.name }}</option>
                }
              </select></label
            >
            <button [disabled]="busy()" (click)="assign(teacher.value)">
              Assign instructor
            </button>
            <a
              class="button"
              routerLink="/enrollments/new"
              [queryParams]="{ course: c.id }"
              >Enroll student</a
            >
          </div>
        }
      </article>
      <h2>Registered students</h2>
      @for (item of roster(); track item.enrollmentId) {
        <div class="row">
          <a [routerLink]="['/students', item.studentId]">{{ item.name }}</a>
          @if (auth.session()) {
            <button
              [disabled]="busy()"
              class="danger"
              (click)="cancel(item.enrollmentId)"
            >
              Cancel enrollment
            </button>
          }
        </div>
      } @empty {
        <p>No registrations yet.</p>
      }
    }`,
})
export class DetailsPage extends Page {
  route = inject(ActivatedRoute).snapshot;
  kind: string = this.route.data["kind"];
  id = Number(this.route.params["id"]);
  ss = inject(StudentService);
  cs = inject(CourseService);
  ins = inject(InstructorService);
  es = inject(EnrollmentService);
  course = signal<Details | null>(null);
  student = signal<Student | null>(null);
  roster = signal<CourseStudent[]>([]);
  registered = signal<StudentCourse[]>([]);
  instructors = signal<Instructor[]>([]);
  constructor() {
    super();
    this.load();
  }
  load() {
    if (this.kind === "courses")
      this.run(
        forkJoin([
          this.cs.details(this.id),
          this.cs.students(this.id),
          this.auth.session() ? this.ins.list() : of([] as Instructor[]),
        ]),
        ([c, r, i]) => {
          this.course.set(c);
          this.roster.set(r);
          this.instructors.set(i);
        },
      );
    else
      this.run(
        forkJoin([this.ss.get(this.id), this.ss.courses(this.id)]),
        ([s, r]) => {
          this.student.set(s);
          this.registered.set(r);
        },
      );
  }
  assign(value: string) {
    if (!value) {
      this.error.set("Choose an instructor.");
      return;
    }
    this.run(this.cs.assign(this.id, Number(value)), () => this.load());
  }
  cancel(id: number) {
    if (confirm("Cancel enrollment?"))
      this.run(this.es.cancel(id), () => this.load());
  }
}

@Component({
  imports: [ReactiveFormsModule, State, RouterLink],
  template: ` <h1>Enroll a student</h1>
    <form class="panel" [formGroup]="form" (ngSubmit)="submit()">
      <label
        >Student<select formControlName="student">
          <option [ngValue]="0">Select student</option>
          @for (s of students(); track s.id) {
            <option [ngValue]="s.id">{{ s.name }} · {{ s.email }}</option>
          }
        </select></label
      >
      <label
        >Course<select formControlName="course">
          <option [ngValue]="0">Select course</option>
          @for (c of courses(); track c.id) {
            <option [ngValue]="c.id">{{ c.title }} (#{{ c.id }})</option>
          }
        </select></label
      >
      @if (form.touched && form.invalid) {
        <small>Choose both a student and a course.</small>
      }
      <app-state
        [busy]="busy()"
        [error]="error()"
        [empty]="
          !students().length || !courses().length
            ? 'Create a student and a course first.'
            : ''
        "
      />
      @if (notice()) {
        <p role="status">
          {{ notice() }} <a [routerLink]="['/courses', saved]">View roster</a>
        </p>
      }
      <button [disabled]="busy()">Enroll</button>
    </form>`,
})
export class EnrollmentPage extends Page {
  es = inject(EnrollmentService);
  saved = 0;
  students = signal<Student[]>([]);
  courses = signal<Course[]>([]);
  form = new FormGroup({
    student: new FormControl(0, {
      nonNullable: true,
      validators: Validators.min(1),
    }),
    course: new FormControl(0, {
      nonNullable: true,
      validators: Validators.min(1),
    }),
  });
  constructor() {
    super();
    const id = Number(inject(ActivatedRoute).snapshot.queryParams["course"]);
    this.run(
      forkJoin([inject(StudentService).list(), inject(CourseService).list()]),
      ([s, c]) => {
        this.students.set(s);
        this.courses.set(c);
        if (c.some((x) => x.id === id)) this.form.controls.course.setValue(id);
      },
    );
  }
  submit() {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) return;
    const v = this.form.getRawValue();
    this.run(this.es.enroll(v.student, v.course), () => {
      this.saved = v.course;
      this.notice.set("Enrollment created successfully.");
      this.form.reset();
    });
  }
}
