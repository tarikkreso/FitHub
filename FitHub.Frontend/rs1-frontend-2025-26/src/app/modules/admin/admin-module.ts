import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import {
  ProductCategoryUpsertComponent
} from './catalogs/product-categories/product-category-upsert/product-category-upsert.component';
import { AdminOrdersComponent } from './orders/admin-orders.component';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';
import { SharedModule } from '../shared/shared-module';
import { OrderDetailsDialogComponent } from './orders/admin-orders-details-dialog/order-details-dialog.component';
import { ChangeStatusDialogComponent } from './orders/change-status-dialog/change-status-dialog.component';
import { AdminBlogPostsComponent } from './blog/blog-posts/blog-posts.component';
import { BlogPostsAddComponent } from './blog/blog-posts-add/blog-posts-add.component';
import { BlogPostsEditComponent } from './blog/blog-posts-edit/blog-posts-edit.component';


@NgModule({
  declarations: [
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    AdminLayoutComponent,
    ProductCategoriesComponent,
    ProductCategoryUpsertComponent,
    AdminOrdersComponent,
    AdminSettingsComponent,
    OrderDetailsDialogComponent,
    ChangeStatusDialogComponent,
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
