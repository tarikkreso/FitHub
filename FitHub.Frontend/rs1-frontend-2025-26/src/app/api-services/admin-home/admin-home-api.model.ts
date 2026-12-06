export interface RecentOrderDto {
  orderID: number;
  customer: string;
  totalAmount: number;
  status: string;
  createdAt: string;
}

export interface RecentPlanDto {
  planID: number;
  title: string;
  price: number;
  createdAtUtc: string;
}

export interface AdminHomeSummaryDto {
  userName: string;
  centerName?: string | null;
  activePlans: number;
  members: number;
  staff: number;
  ordersToday: number;
  revenueThisMonth: number;
  pendingOrders: number;
  newReviews: number;
  recentOrders: RecentOrderDto[];
  recentPlans: RecentPlanDto[];
}
