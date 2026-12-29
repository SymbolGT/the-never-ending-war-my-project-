using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003CC")]
public sealed class MetricsInterface : Handle
{
	[Token(Token = "0x4000AD5")]
	public const int BEGINPLAYERSESSION_API_LATEST = 1;

	[Token(Token = "0x4000AD6")]
	public const int ENDPLAYERSESSION_API_LATEST = 1;

	[Token(Token = "0x6001136")]
	[Address(RVA = "0x1B83694", Offset = "0x1B7F694", Length = "0x8")]
	public MetricsInterface()
	{
	}

	[Token(Token = "0x6001137")]
	[Address(RVA = "0x1B8369C", Offset = "0x1B7F69C", Length = "0x8")]
	public MetricsInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001138")]
	[Address(RVA = "0x1B836A4", Offset = "0x1B7F6A4", Length = "0xA4")]
	public Result BeginPlayerSession(ref BeginPlayerSessionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6001139")]
	[Address(RVA = "0x1B83748", Offset = "0x1B7F748", Length = "0x9C")]
	public Result EndPlayerSession(ref EndPlayerSessionOptions options)
	{
		return Result.Success;
	}
}
