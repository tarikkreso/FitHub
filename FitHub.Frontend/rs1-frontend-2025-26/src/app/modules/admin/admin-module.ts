import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { SharedModule } from '../shared/shared-module';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';

@NgModule({
  declarations: [
    AdminLayoutComponent,
    AdminBlogPostsComponent,
    BlogPostsAddComponent,
    BlogPostsEditComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
  ]
})
export class AdminModule { }
