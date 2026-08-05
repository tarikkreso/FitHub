import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { jsPDF } from 'jspdf';
import autoTable from 'jspdf-autotable';
import { AdminReportsApiService, AdminReportDto } from '../../../../api-services/admin/admin-reports-api.service';

@Component({
  selector: 'app-pdf-report',
  templateUrl: './pdf-report.component.html',
  styleUrls: ['./pdf-report.component.scss'],
  standalone: false
})
export class PdfReportComponent {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private reportsApi = inject(AdminReportsApiService);

  reportForm: FormGroup;
  isGenerating = false;

  constructor() {
    this.reportForm = this.fb.group({
      reportType: ['sales', Validators.required],
      startDate: [null, Validators.required],
      endDate: [null, Validators.required],
      specificId: ['']
    });
  }

  generateReport() {
    if (this.reportForm.invalid) return;

    this.isGenerating = true;
    const { reportType, startDate, endDate, specificId } = this.reportForm.value;

    this.reportsApi.get({
      reportType,
      startDate,
      endDate,
      userId: (reportType === 'sales' || reportType === 'users')
        ? specificId ? Number(specificId) : null
        : null,
      fitnessPlanId: reportType === 'plans' && specificId ? Number(specificId) : null,
    }).subscribe({
      next: (report) => this.buildPdf(report),
      error: () => {
        this.isGenerating = false;
        this.snackBar.open('Failed to fetch report data', 'OK', { duration: 3000 });
      }
    });
  }

  private buildPdf(report: AdminReportDto) {
    const doc = new jsPDF();
    const { specificId } = this.reportForm.value;

    doc.setFontSize(20);
    doc.setTextColor(255, 130, 53);
    doc.text('FitHub', 14, 20);

    doc.setFontSize(14);
    doc.setTextColor(35, 35, 35);
    doc.text(report.title, 14, 30);

    doc.setFontSize(10);
    doc.setTextColor(150);
    const start = report.startDate ? new Date(report.startDate).toLocaleDateString('en-GB') : 'N/A';
    const end = report.endDate ? new Date(report.endDate).toLocaleDateString('en-GB') : 'N/A';
    doc.text(`Period: ${start} - ${end}`, 14, 38);
    if (specificId) doc.text(`Filter ID: ${specificId}`, 14, 44);
    doc.text(`Records: ${report.recordsCount}`, 14, specificId ? 50 : 44);
    if (report.summaryLabel && report.summaryValue) {
      doc.text(`${report.summaryLabel}: ${report.summaryValue}`, 90, specificId ? 50 : 44);
    }

    autoTable(doc, {
      startY: specificId ? 56 : 50,
      head: [report.headers],
      body: report.rows.length > 0 ? report.rows : [['No records found for this period']],
      theme: 'grid',
      headStyles: { fillColor: [255, 130, 53], textColor: [255, 255, 255], fontStyle: 'bold' },
      bodyStyles: { textColor: [60, 60, 60] },
      alternateRowStyles: { fillColor: [245, 245, 245] }
    });

    const pageCount = (doc as any).internal.getNumberOfPages();
    for (let i = 1; i <= pageCount; i++) {
      doc.setPage(i);
      doc.setFontSize(8);
      doc.setTextColor(150);
      doc.text(`Generated: ${new Date().toLocaleString('en-GB')}`, 14, doc.internal.pageSize.height - 10);
      doc.text(`Page ${i}/${pageCount}`, doc.internal.pageSize.width - 30, doc.internal.pageSize.height - 10);
    }

    doc.save(`fithub_report_${new Date().getTime()}.pdf`);
    this.isGenerating = false;
    this.snackBar.open('PDF generated successfully!', 'OK', { duration: 3000 });
  }
}
