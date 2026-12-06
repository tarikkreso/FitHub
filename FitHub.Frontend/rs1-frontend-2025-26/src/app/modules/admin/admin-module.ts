import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { SharedModule } from '../shared/shared-module';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';
import { AdminFitnessCentersComponent } from './fitness-centers/fitness-centers.component';
import { AdminFitnessPlanDialogComponent, AdminFitnessPlansComponent } from './fitness-plans/fitness-plans.component';
import { AdminOrdersComponent } from './orders/orders.component';
import { AdminProductCategoriesComponent } from './product-categories/product-categories.component';
import { AdminProductsComponent } from './products/products.component';
import { AdminUsersComponent } from './users/users.component';
import { AdminUserDetailsDialogComponent } from './users/users.component';
import { AdminFitnessCenterDialogComponent } from './fitness-centers/fitness-centers.component';
import { AdminExerciseDialogComponent, AdminExercisesComponent } from './exercises/exercises.component';
import { AdminWorkoutDialogComponent, AdminWorkoutsComponent } from './workouts/workouts.component';
import { AdminHomeComponent } from './home/admin-home.component';
import { AdminNotificationDialogComponent, AdminNotificationsComponent } from './notifications/notifications.component';

@NgModule({
  declarations: [
    AdminLayoutComponent,
    AdminBlogPostsComponent,
    BlogPostsAddComponent,
    BlogPostsEditComponent,
    AdminUsersComponent,
    AdminOrdersComponent,
    AdminProductsComponent,
    AdminProductCategoriesComponent,
    AdminFitnessPlansComponent,
    AdminFitnessCentersComponent,
    AdminUserDetailsDialogComponent,
    AdminFitnessCenterDialogComponent,
    AdminExercisesComponent,
    AdminExerciseDialogComponent,
    AdminWorkoutsComponent,
    AdminWorkoutDialogComponent,
    AdminFitnessPlanDialogComponent,
    AdminHomeComponent,
    AdminNotificationsComponent,
    AdminNotificationDialogComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
  ]
})
export class AdminModule { }
