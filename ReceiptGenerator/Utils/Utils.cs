public static class Utils
{
    public static decimal RoundToTheNearest(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}

