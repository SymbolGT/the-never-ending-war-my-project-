using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000680")]
public struct AuthExpirationCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400119B")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000699")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B58")]
		[Address(RVA = "0x1BAEEF0", Offset = "0x1BAAEF0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B59")]
		[Address(RVA = "0x1BAEEF8", Offset = "0x1BAAEF8", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700069A")]
	[field: Token(Token = "0x400119C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B5A")]
		[Address(RVA = "0x1BAEF00", Offset = "0x1BAAF00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B5B")]
		[Address(RVA = "0x1BAEF08", Offset = "0x1BAAF08", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001B5C")]
	[Address(RVA = "0x1BAEF10", Offset = "0x1BAAF10", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B5D")]
	[Address(RVA = "0x1BAEF18", Offset = "0x1BAAF18", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
