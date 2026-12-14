namespace MYAcademy_AirbnbProject.Enums
{
    public static class ReviewStatusRules
    {
        private static readonly Dictionary<ReviewStatus, ReviewStatus[]> Transitions = new()
        {
            [ReviewStatus.Pending] = new[] { ReviewStatus.Approved, ReviewStatus.Hidden },
            [ReviewStatus.Approved] = new[] { ReviewStatus.Hidden },
            [ReviewStatus.Hidden] = new[] { ReviewStatus.Approved }
        };

        public static IReadOnlyList<ReviewStatus> NextStatuses(ReviewStatus current) => Transitions[current];

        public static bool CanChange(ReviewStatus from, ReviewStatus to) => Transitions[from].Contains(to);
    }
}
