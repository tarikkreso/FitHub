import { Component, OnInit, inject } from '@angular/core';
import { Chart, ChartConfiguration, ChartOptions, registerables } from 'chart.js';
Chart.register(...registerables);
import { AdminDashboardApiService } from '../../../../api-services/admin/admin-dashboard-api.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
  standalone: false
})
export class DashboardComponent implements OnInit {

  private dashboardApi = inject(AdminDashboardApiService);

  isLoading = true;

  // Metrics
  totalOrders = 0;
  totalRevenue = 0;
  totalPlans = 0;
  totalBlogPosts = 0;
  totalUsers = 0;
  totalProducts = 0;

  // Revenue Chart
  public lineChartData: ChartConfiguration<'line'>['data'] = {
    labels: [],
    datasets: [{
      data: [],
      label: 'Revenue (BAM)',
      fill: true,
      tension: 0.4,
      borderColor: '#ff8235',
      backgroundColor: 'rgba(255, 130, 53, 0.15)',
      pointBackgroundColor: '#ff8235',
      pointBorderColor: '#ff8235',
      pointHoverBackgroundColor: '#fff',
      pointHoverBorderColor: '#ff8235'
    }]
  };
  public lineChartOptions: ChartOptions<'line'> = {
    responsive: true,
    maintainAspectRatio: false,
    scales: {
      x: { ticks: { color: '#888' }, grid: { color: 'rgba(255,255,255,0.05)' } },
      y: { ticks: { color: '#888' }, grid: { color: 'rgba(255,255,255,0.05)' } }
    },
    plugins: {
      legend: { labels: { color: '#ccc' } }
    }
  };
  public lineChartLegend = true;

  // Plans Pie Chart
  public pieChartOptions: ChartOptions<'pie'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { labels: { color: '#ccc' } }
    }
  };
  public pieChartLabels: string[] = [];
  public pieChartDatasets = [{ data: [] as number[], backgroundColor: ['#ff8235', '#4caf50', '#2196f3', '#e91e63', '#ffc107'] }];
  public pieChartLegend = true;

  ngOnInit(): void {
    this.loadData();
  }

  loadData() {
    this.isLoading = true;
    this.dashboardApi.summary().subscribe({
      next: (res) => {
        this.totalUsers = res.usersCount;
        this.totalOrders = res.ordersCount;
        this.totalRevenue = res.revenueTotal;
        this.totalProducts = res.productsCount;
        this.totalPlans = res.fitnessPlansCount;
        this.totalBlogPosts = res.blogPostsCount;
        this.buildRevenueChart(res.revenueByMonth || []);
        this.buildPlansChart([
          { label: 'Products', value: res.productsCount },
          { label: 'Fitness plans', value: res.fitnessPlansCount },
          { label: 'Blog posts', value: res.blogPostsCount },
        ]);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  private buildRevenueChart(points: { month: string; revenue: number }[]) {
    const sorted = points.slice(-7);
    this.lineChartData = {
      labels: sorted.length > 0 ? sorted.map(x => x.month) : ['No data'],
      datasets: [{
        data: sorted.length > 0 ? sorted.map(x => x.revenue) : [0],
        label: 'Revenue (BAM)',
        fill: true,
        tension: 0.4,
        borderColor: '#ff8235',
        backgroundColor: 'rgba(255, 130, 53, 0.15)',
        pointBackgroundColor: '#ff8235',
        pointBorderColor: '#ff8235',
        pointHoverBackgroundColor: '#fff',
        pointHoverBorderColor: '#ff8235'
      }]
    };
  }

  private buildPlansChart(items: { label: string; value: number }[]) {
    this.pieChartLabels = items.map(x => x.label);
    this.pieChartDatasets = [{
      data: items.map(x => x.value),
      backgroundColor: ['#ff8235', '#4caf50', '#2196f3', '#e91e63', '#ffc107']
    }];
  }
}
