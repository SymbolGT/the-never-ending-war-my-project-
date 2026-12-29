using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000646")]
public struct OnCustomInviteReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400112F")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700065B")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001A76")]
		[Address(RVA = "0x1BABDE4", Offset = "0x1BA7DE4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001A77")]
		[Address(RVA = "0x1BABDEC", Offset = "0x1BA7DEC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700065C")]
	[field: Token(Token = "0x4001130")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A78")]
		[Address(RVA = "0x1BABDF4", Offset = "0x1BA7DF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A79")]
		[Address(RVA = "0x1BABDFC", Offset = "0x1BA7DFC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700065D")]
	[field: Token(Token = "0x4001131")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A7A")]
		[Address(RVA = "0x1BABE04", Offset = "0x1BA7E04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A7B")]
		[Address(RVA = "0x1BABE0C", Offset = "0x1BA7E0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700065E")]
	[field: Token(Token = "0x4001132")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String CustomInviteId
	{
		[Token(Token = "0x6001A7C")]
		[Address(RVA = "0x1BABE14", Offset = "0x1BA7E14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A7D")]
		[Address(RVA = "0x1BABE1C", Offset = "0x1BA7E1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700065F")]
	[field: Token(Token = "0x4001133")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Payload
	{
		[Token(Token = "0x6001A7E")]
		[Address(RVA = "0x1BABE24", Offset = "0x1BA7E24", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A7F")]
		[Address(RVA = "0x1BABE2C", Offset = "0x1BA7E2C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001A80")]
	[Address(RVA = "0x1BABE34", Offset = "0x1BA7E34", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001A81")]
	[Address(RVA = "0x1BABE3C", Offset = "0x1BA7E3C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
