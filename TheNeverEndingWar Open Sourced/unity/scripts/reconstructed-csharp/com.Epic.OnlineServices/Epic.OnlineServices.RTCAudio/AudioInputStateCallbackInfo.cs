using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200021D")]
public struct AudioInputStateCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006B1")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000205")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x1B65E1C", Offset = "0x1B61E1C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x1B65E24", Offset = "0x1B61E24", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000206")]
	[field: Token(Token = "0x40006B2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x1B65E2C", Offset = "0x1B61E2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x1B65E34", Offset = "0x1B61E34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000207")]
	[field: Token(Token = "0x40006B3")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x1B65E3C", Offset = "0x1B61E3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x1B65E44", Offset = "0x1B61E44", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000208")]
	[field: Token(Token = "0x40006B4")]
	[field: FieldOffset(Offset = "0x18")]
	public RTCAudioInputStatus Status
	{
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x1B65E4C", Offset = "0x1B61E4C", Length = "0x8")]
		get;
		[Token(Token = "0x6000AA2")]
		[Address(RVA = "0x1B65E54", Offset = "0x1B61E54", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0x1B65E5C", Offset = "0x1B61E5C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0x1B65E64", Offset = "0x1B61E64", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
