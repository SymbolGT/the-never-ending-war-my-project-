using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000081")]
public struct OnScreenKeyboardRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000061")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x1B4C088", Offset = "0x1B48088", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600048C")]
		[Address(RVA = "0x1B4C090", Offset = "0x1B48090", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000062")]
	[field: Token(Token = "0x40002B2")]
	[field: FieldOffset(Offset = "0x8")]
	public OnScreenKeyboardType Type
	{
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x1B4C098", Offset = "0x1B48098", Length = "0x8")]
		get;
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x1B4C0A0", Offset = "0x1B480A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600048F")]
	[Address(RVA = "0x1B4C0A8", Offset = "0x1B480A8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000490")]
	[Address(RVA = "0x1B4C0B0", Offset = "0x1B480B0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
