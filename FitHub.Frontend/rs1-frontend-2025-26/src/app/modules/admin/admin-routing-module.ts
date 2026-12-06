import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';
import { AdminFitnessCentersComponent } from './fitness-centers/fitness-centers.component';
import { AdminFitnessPlansComponent } from './fitness-plans/fitness-plans.component';
import { AdminOrdersComponent } from './orders/orders.component';
import { AdminProductCategoriesComponent } from './product-categories/product-categories.component';
import { AdminProductsComponent } from './products/products.component';
import { AdminUsersComponent } from './users/users.component';
import { AdminExercisesComponent } from './exercises/exercises.component';
import { AdminWorkoutsComponent } from './workouts/workouts.component';
import { AdminHomeComponent } from './home/admin-home.component';
import { AdminNotificationsComponent } from './notifications/notifications.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // BLOG POSTS
      {
        path: 'blog-posts',
        component: AdminBlogPostsComponent,
      },
      {
        path: 'blog-posts/add',
        component: BlogPostsAddComponent,
      },
      {
        path: 'blog-posts/:id/edit',
        component: BlogPostsEditComponent,
      },
      { path: 'home', component: AdminHomeComponent },
      { path: 'users', component: AdminUsersComponent },
      { path: 'orders', component: AdminOrdersComponent },
      { path: 'products', component: AdminProductsComponent },
      { path: 'product-categories', component: AdminProductCategoriesComponent },
      { path: 'fitness-plans', component: AdminFitnessPlansComponent },
      { path: 'fitness-centers', component: AdminFitnessCentersComponent },
      { path: 'exercises', component: AdminExercisesComponent },
      { path: 'workouts', component: AdminWorkoutsComponent },
      { path: 'notifications', component: AdminNotificationsComponent },

      // ANALYTICS
      {
        path: 'analytics',
        loadChildren: () => import('./analytics/analytics-module').then(m => m.AnalyticsModule)
      },

      // FITNESS CENTER MANAGEMENT
      {
        path: 'fitness-center',
        loadChildren: () => import('./fitness-center/fitness-center-module').then(m => m.FitnessCenterModule)
      },

      // MEDIA MANAGEMENT
      {
        path: 'media',
        loadChildren: () => import('./media/media-module').then(m => m.MediaModule)
      },

      // SYSTEM PROCESSES
      {
        path: 'system',
        loadChildren: () => import('./system/system-module').then(m => m.SystemModule)
      },

      {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule { }
