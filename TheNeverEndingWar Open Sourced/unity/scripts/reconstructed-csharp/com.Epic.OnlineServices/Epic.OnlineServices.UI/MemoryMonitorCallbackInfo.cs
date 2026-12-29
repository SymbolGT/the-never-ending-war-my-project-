using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200006F")]
public struct MemoryMonitorCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400029A")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000056")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x1B4ACB8", Offset = "0x1B46CB8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x1B4ACC0", Offset = "0x1B46CC0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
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
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1B4ACE0", Offset = "0x1B46CE0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
