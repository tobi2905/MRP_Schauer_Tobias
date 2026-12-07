namespace MRP_Schauer.BusinessLogic;

internal static class RatingCalculator
{
    // null when there are no ratings yet
    public static double? Average(IReadOnlyCollection<int> scores)
    {
        if (scores.Count == 0)
        {
            return null;
        }

        return Math.Round(scores.Average(), 2);
    }
}