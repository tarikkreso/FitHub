import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import { AdminOrdersComponent } from './orders/admin-orders.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
      },

      {
        path: 'orders',
        component: AdminOrdersComponent,
      },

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

      {
        path: 'settings',
        component: AdminSettingsComponent,
      },


      // default admin route → /admin/products
      {
        path: '',
        redirectTo: 'products',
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
