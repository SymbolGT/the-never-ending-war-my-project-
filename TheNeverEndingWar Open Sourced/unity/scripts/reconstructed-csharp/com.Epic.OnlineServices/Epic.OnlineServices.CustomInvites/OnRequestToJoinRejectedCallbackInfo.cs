using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000659")]
public struct OnRequestToJoinRejectedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001144")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700066A")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001AC0")]
		[Address(RVA = "0x1BAD3D0", Offset = "0x1BA93D0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001AC1")]
		[Address(RVA = "0x1BAD3D8", Offset = "0x1BA93D8", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700066B")]
	[field: Token(Token = "0x4001145")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001AC2")]
		[Address(RVA = "0x1BAD3E0", Offset = "0x1BA93E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AC3")]
		[Address(RVA = "0x1BAD3E8", Offset = "0x1BA93E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700066C")]
	[field: Token(Token = "0x4001146")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AC4")]
		[Address(RVA = "0x1BAD3F0", Offset = "0x1BA93F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AC5")]
		[Address(RVA = "0x1BAD3F8", Offset = "0x1BA93F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001AC6")]
	[Address(RVA = "0x1BAD400", Offset = "0x1BA9400", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001AC7")]
	[Address(RVA = "0x1BAD408", Offset = "0x1BA9408", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
