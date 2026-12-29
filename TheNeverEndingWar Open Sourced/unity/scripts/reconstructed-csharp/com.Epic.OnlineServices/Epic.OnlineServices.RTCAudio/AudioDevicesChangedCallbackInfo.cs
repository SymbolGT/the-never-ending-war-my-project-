using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000219")]
public struct AudioDevicesChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006A8")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000200")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A8E")]
		[Address(RVA = "0x1B65C6C", Offset = "0x1B61C6C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x1B65C74", Offset = "0x1B61C74", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000A90")]
	[Address(RVA = "0x1B65C7C", Offset = "0x1B61C7C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000A91")]
	[Address(RVA = "0x1B65C84", Offset = "0x1B61C84", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
