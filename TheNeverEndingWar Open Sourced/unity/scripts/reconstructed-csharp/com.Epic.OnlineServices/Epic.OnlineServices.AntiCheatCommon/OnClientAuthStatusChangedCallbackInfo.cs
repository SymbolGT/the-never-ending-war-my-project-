using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200073F")]
public struct OnClientAuthStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40013F1")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700076E")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E42")]
		[Address(RVA = "0x1BBB2E4", Offset = "0x1BB72E4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E43")]
		[Address(RVA = "0x1BBB2EC", Offset = "0x1BB72EC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700076F")]
	[field: Token(Token = "0x40013F2")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001E44")]
		[Address(RVA = "0x1BBB2F4", Offset = "0x1BB72F4", Length = "0x8")]
		get;
		[Token(Token = "0x6001E45")]
		[Address(RVA = "0x1BBB2FC", Offset = "0x1BB72FC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000770")]
	[field: Token(Token = "0x40013F3")]
	[field: FieldOffset(Offset = "0x10")]
	public AntiCheatCommonClientAuthStatus ClientAuthStatus
	{
		[Token(Token = "0x6001E46")]
		[Address(RVA = "0x1BBB304", Offset = "0x1BB7304", Length = "0x8")]
		get;
		[Token(Token = "0x6001E47")]
		[Address(RVA = "0x1BBB30C", Offset = "0x1BB730C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001E48")]
	[Address(RVA = "0x1BBB314", Offset = "0x1BB7314", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001E49")]
	[Address(RVA = "0x1BBB31C", Offset = "0x1BB731C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
