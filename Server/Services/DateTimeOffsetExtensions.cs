namespace Server.Services;

internal static class DateTimeOffsetExtensions
{
    public static DateTimeOffset TruncateToSecond(this DateTimeOffset value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond));
}
