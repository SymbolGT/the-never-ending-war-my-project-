using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200006F")]
public struct MemoryMonitorCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000056")]
	[field: Token(Token = "0x400029A")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x1B4ACB8", Offset = "0x1B46CB8", Length = "0x8")]
		get;
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x1B4ACC0", Offset = "0x1B46CC0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000057")]
	[field: Token(Token = "0x400029B")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr SystemMemoryMonitorReport
	{
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x1B4ACC8", Offset = "0x1B46CC8", Length = "0x8")]
		get;
		[Token(Token = "0x6000454")]
		[Address(RVA = "0x1B4ACD0", Offset = "0x1B46CD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x1B4ACD8", Offset = "0x1B46CD8", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1B4ACE0", Offset = "0x1B46CE0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
