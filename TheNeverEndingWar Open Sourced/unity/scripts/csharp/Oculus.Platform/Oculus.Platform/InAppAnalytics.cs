using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000B3")]
public static class InAppAnalytics
{
	[Token(Token = "0x6000269")]
	[Address(RVA = "0x2F7AE2C", Offset = "0x2F76E2C", Length = "0x24C")]
	public static Request QueueSegmentEvent(SegmentEventInput @event)
	{
		return null;
	}

	[Token(Token = "0x600026A")]
	[Address(RVA = "0x2F7B078", Offset = "0x2F77078", Length = "0x260")]
	public static Request<SegmentEvent> OpenSegment(string segName)
	{
		return null;
	}

	[Token(Token = "0x600026B")]
	[Address(RVA = "0x2F7B2D8", Offset = "0x2F772D8", Length = "0x260")]
	public static Request<SegmentEvent> CloseSegment(string segName)
	{
		return null;
	}

	[Token(Token = "0x600026C")]
	[Address(RVA = "0x2F7B538", Offset = "0x2F77538", Length = "0x21C")]
	public static Request<SegmentEvent[]> CloseAllOpenSegments()
	{
		return null;
	}

	[Token(Token = "0x600026D")]
	[Address(RVA = "0x2F7B754", Offset = "0x2F77754", Length = "0x21C")]
	public static Request<SegmentEvent[]> GetAllSegments()
	{
		return null;
	}

	[Token(Token = "0x600026E")]
	[Address(RVA = "0x2F7B970", Offset = "0x2F77970", Length = "0x2A0")]
	public static Request SendEvent(string metricName, float value)
	{
		return null;
	}

	[Token(Token = "0x600026F")]
	[Address(RVA = "0x2F7BC10", Offset = "0x2F77C10", Length = "0x24C")]
	public static Request QueueMetricEvent(MetricEventInput @event)
	{
		return null;
	}

	[Token(Token = "0x6000270")]
	[Address(RVA = "0x2F7BE5C", Offset = "0x2F77E5C", Length = "0x2B8")]
	public static Request<MetricEvent> CreateEventCounter(string counterName, bool? manualFlush = null)
	{
		return null;
	}

	[Token(Token = "0x6000271")]
	[Address(RVA = "0x2F7C114", Offset = "0x2F78114", Length = "0x2AC")]
	public static Request<MetricEvent> IncrementEventCounter(string counterName, float amount)
	{
		return null;
	}

	[Token(Token = "0x6000272")]
	[Address(RVA = "0x2F7C3C0", Offset = "0x2F783C0", Length = "0x260")]
	public static Request<MetricEvent> SendEventCounter(string counterName)
	{
		return null;
	}

	[Token(Token = "0x6000273")]
	[Address(RVA = "0x2F7C620", Offset = "0x2F78620", Length = "0x260")]
	public static Request<MetricEvent> GetEventCounter(string counterName)
	{
		return null;
	}

	[Token(Token = "0x6000274")]
	[Address(RVA = "0x2F7C880", Offset = "0x2F78880", Length = "0x21C")]
	public static Request<EventCounterNames> GetAllEventCounterNames()
	{
		return null;
	}
}
