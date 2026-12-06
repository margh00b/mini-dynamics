public static class AngleValidator
{
    public static bool IsValid(decimal angle) =>
        angle >= 0m  && angle <= 10m && angle * 10m == decimal.Truncate(angle * 10m);
}
