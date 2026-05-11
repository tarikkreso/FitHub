import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MediaRoutingModule } from './media-routing-module';
import { GalleryComponent } from './gallery/gallery.component';
import { UploadComponent } from './upload/upload.component';
import { QrGeneratorComponent } from './qr-generator/qr-generator.component';
import { SharedModule } from '../../shared/shared-module';

@NgModule({
  declarations: [
    GalleryComponent,
    UploadComponent,
    QrGeneratorComponent
  ],
  imports: [
    CommonModule,
    MediaRoutingModule,
    SharedModule
  ]
})
export class MediaModule { }
