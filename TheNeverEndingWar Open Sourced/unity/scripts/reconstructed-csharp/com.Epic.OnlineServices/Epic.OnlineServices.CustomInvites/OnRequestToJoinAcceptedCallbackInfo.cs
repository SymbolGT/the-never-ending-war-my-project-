using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000651")]
public struct OnRequestToJoinAcceptedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400113C")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000664")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001AA2")]
		[Address(RVA = "0x1BACAF4", Offset = "0x1BA8AF4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001AA3")]
		[Address(RVA = "0x1BACAFC", Offset = "0x1BA8AFC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000665")]
	[field: Token(Token = "0x400113D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001AA4")]
		[Address(RVA = "0x1BACB04", Offset = "0x1BA8B04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AA5")]
		[Address(RVA = "0x1BACB0C", Offset = "0x1BA8B0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000666")]
	[field: Token(Token = "0x400113E")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AA6")]
		[Address(RVA = "0x1BACB14", Offset = "0x1BA8B14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AA7")]
		[Address(RVA = "0x1BACB1C", Offset = "0x1BA8B1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001AA8")]
	[Address(RVA = "0x1BACB24", Offset = "0x1BA8B24", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001AA9")]
	[Address(RVA = "0x1BACB2C", Offset = "0x1BA8B2C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
