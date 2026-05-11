import { Component, OnInit } from '@angular/core';
import * as QRCode from 'qrcode';

@Component({
  selector: 'app-qr-generator',
  templateUrl: './qr-generator.component.html',
  styleUrls: ['./qr-generator.component.scss'],
  standalone: false
})
export class QrGeneratorComponent implements OnInit {

  inputUrl = 'https://fithub.ba/plans/premium';
  qrCodeDataUrl: string | null = null;
  isGenerating = false;

  constructor() { }

  ngOnInit(): void {
    this.generateQR();
  }

  async generateQR() {
    if (!this.inputUrl) return;

    this.isGenerating = true;
    try {
      this.qrCodeDataUrl = await QRCode.toDataURL(this.inputUrl, {
        width: 300,
        margin: 2,
        color: {
          dark: '#365a8f',
          light: '#ffffff'
        }
      });
    } catch (err) {
      console.error(err);
    } finally {
      this.isGenerating = false;
    }
  }

  downloadQR() {
    if (!this.qrCodeDataUrl) return;
    const link = document.createElement('a');
    link.download = 'fithub-qr.png';
    link.href = this.qrCodeDataUrl;
    link.click();
  }
}
