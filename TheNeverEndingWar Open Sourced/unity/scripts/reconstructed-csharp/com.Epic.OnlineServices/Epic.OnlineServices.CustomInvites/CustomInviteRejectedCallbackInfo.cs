using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000634")]
public struct CustomInviteRejectedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40010FE")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000648")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001A17")]
		[Address(RVA = "0x1BA8B50", Offset = "0x1BA4B50", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001A18")]
		[Address(RVA = "0x1BA8B58", Offset = "0x1BA4B58", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000649")]
	[field: Token(Token = "0x40010FF")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A19")]
		[Address(RVA = "0x1BA8B60", Offset = "0x1BA4B60", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A1A")]
		[Address(RVA = "0x1BA8B68", Offset = "0x1BA4B68", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700064A")]
	[field: Token(Token = "0x4001100")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A1B")]
		[Address(RVA = "0x1BA8B70", Offset = "0x1BA4B70", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A1C")]
		[Address(RVA = "0x1BA8B78", Offset = "0x1BA4B78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700064B")]
	[field: Token(Token = "0x4001101")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String CustomInviteId
	{
		[Token(Token = "0x6001A1D")]
		[Address(RVA = "0x1BA8B80", Offset = "0x1BA4B80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A1E")]
		[Address(RVA = "0x1BA8B88", Offset = "0x1BA4B88", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700064C")]
	[field: Token(Token = "0x4001102")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Payload
	{
		[Token(Token = "0x6001A1F")]
		[Address(RVA = "0x1BA8B90", Offset = "0x1BA4B90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A20")]
		[Address(RVA = "0x1BA8B98", Offset = "0x1BA4B98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001A21")]
	[Address(RVA = "0x1BA8BA0", Offset = "0x1BA4BA0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001A22")]
	[Address(RVA = "0x1BA8BA8", Offset = "0x1BA4BA8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
