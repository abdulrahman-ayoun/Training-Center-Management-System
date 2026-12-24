import { Component, inject } from "@angular/core";
import { bootstrapApplication } from "@angular/platform-browser";
import { provideHttpClient, withInterceptors } from "@angular/common/http";
import {
  Router,
  Routes,
  provideRouter,
  RouterOutlet,
  RouterLink,
} from "@angular/router";
import { AuthService, bearer } from "./app/core/services";
import { Navbar } from "./app/shared/ui";
import { ListPage } from "./app/features/lists";
import { DetailsPage, EnrollmentPage } from "./app/features/details";
import { AuthPage, EditPage } from "./app/features/forms";

@Component({
  imports: [RouterLink],
  template:
    '<h1>Page not found</h1><a routerLink="/students">Back to students</a>',
})
class Missing {}
const signedIn = () =>
  !!inject(AuthService).session() || inject(Router).parseUrl("/login");
const routes: Routes = [
  { path: "", pathMatch: "full", redirectTo: "students" },
  { path: "login", component: AuthPage },
  { path: "register", component: AuthPage },
  {
    path: "enrollments/new",
    component: EnrollmentPage,
    canActivate: [signedIn],
  },
];
for (const kind of ["students", "instructors", "courses"]) {
  routes.push(
    { path: kind, component: ListPage, data: { kind } },
    {
      path: kind + "/new",
      component: EditPage,
      data: { kind },
      canActivate: [signedIn],
    },
    {
      path: kind + "/:id/edit",
      component: EditPage,
      data: { kind },
      canActivate: [signedIn],
    },
  );
  if (kind !== "instructors")
    routes.push({
      path: kind + "/:id",
      component: DetailsPage,
      data: { kind },
    });
}
routes.push({ path: "**", component: Missing });
@Component({
  selector: "app-root",
  imports: [RouterOutlet, Navbar],
  template: "<app-nav/><main><router-outlet/></main>",
})
class App {}
bootstrapApplication(App, {
  providers: [
    provideRouter(routes),
    provideHttpClient(withInterceptors([bearer])),
  ],
});
