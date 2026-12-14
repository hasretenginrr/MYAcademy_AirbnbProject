namespace MYAcademy_AirbnbProject.Enums
{
    public enum CustomerSegment
    {
        New,
        Regular,
        Vip
    }

    public static class CustomerSegmentRules
    {
        public const decimal VipMinTotalSpend = 15000m;
        public const int VipMinCompletedStays = 3;

        public static CustomerSegment Of(int reservationCount, int completedStayCount, decimal totalSpend)
        {
            if (totalSpend >= VipMinTotalSpend || completedStayCount >= VipMinCompletedStays)
                return CustomerSegment.Vip;

            return reservationCount > 0 ? CustomerSegment.Regular : CustomerSegment.New;
        }
    }
}
