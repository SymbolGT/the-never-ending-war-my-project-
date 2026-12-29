using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000085")]
public static class Analytics
{
	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x2F6B3F4", Offset = "0x2F673F4", Length = "0x24C")]
	public static Request SendMetricEvent(AnalyticsMetricEvent analyticsMetricEvent)
	{
		return null;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x2F6B640", Offset = "0x2F67640", Length = "0x24C")]
	public static Request SendSegmentEvent(AnalyticsSegmentEvent analyticsSegmentEvent)
	{
		return null;
	}
}
