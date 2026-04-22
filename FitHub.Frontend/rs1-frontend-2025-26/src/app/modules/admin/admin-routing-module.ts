import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';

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

      // default admin route → /admin/blog-posts
      {
        path: '',
        redirectTo: 'blog-posts',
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
