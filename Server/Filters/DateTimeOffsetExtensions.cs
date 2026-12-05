namespace Server.Filters;

internal static class DateTimeOffsetExtensions
{
    public static DateTimeOffset TruncateToSecond(this DateTimeOffset value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond));
}
