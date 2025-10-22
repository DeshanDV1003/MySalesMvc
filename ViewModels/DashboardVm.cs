namespace MySalesMvc.Web.ViewModels
{
    public class DashboardVm
    {
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int TotalItems { get; set; }
        public int ActiveItems { get; set; }
        public int[] Last15DaysViews { get; set; } = Array.Empty<int>();
    }
}
