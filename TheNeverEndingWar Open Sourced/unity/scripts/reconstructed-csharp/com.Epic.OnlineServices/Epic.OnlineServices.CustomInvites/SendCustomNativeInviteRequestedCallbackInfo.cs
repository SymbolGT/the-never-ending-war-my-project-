using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000674")]
public struct SendCustomNativeInviteRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400117B")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000689")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B2C")]
		[Address(RVA = "0x1BAEAB0", Offset = "0x1BAAAB0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B2D")]
		[Address(RVA = "0x1BAEAB8", Offset = "0x1BAAAB8", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700068A")]
	[field: Token(Token = "0x400117C")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong UiEventId
	{
		[Token(Token = "0x6001B2E")]
		[Address(RVA = "0x1BAEAC0", Offset = "0x1BAAAC0", Length = "0x8")]
		get;
		[Token(Token = "0x6001B2F")]
		[Address(RVA = "0x1BAEAC8", Offset = "0x1BAAAC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700068B")]
	[field: Token(Token = "0x400117D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B30")]
		[Address(RVA = "0x1BAEAD0", Offset = "0x1BAAAD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B31")]
		[Address(RVA = "0x1BAEAD8", Offset = "0x1BAAAD8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700068C")]
	[field: Token(Token = "0x400117E")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TargetNativeAccountType
	{
		[Token(Token = "0x6001B32")]
		[Address(RVA = "0x1BAEAE0", Offset = "0x1BAAAE0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B33")]
		[Address(RVA = "0x1BAEAE8", Offset = "0x1BAAAE8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700068D")]
	[field: Token(Token = "0x400117F")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String TargetUserNativeAccountId
	{
		[Token(Token = "0x6001B34")]
		[Address(RVA = "0x1BAEAF0", Offset = "0x1BAAAF0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B35")]
		[Address(RVA = "0x1BAEAF8", Offset = "0x1BAAAF8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700068E")]
	[field: Token(Token = "0x4001180")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x6001B36")]
		[Address(RVA = "0x1BAEB00", Offset = "0x1BAAB00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B37")]
		[Address(RVA = "0x1BAEB08", Offset = "0x1BAAB08", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001B38")]
	[Address(RVA = "0x1BAEB10", Offset = "0x1BAAB10", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B39")]
	[Address(RVA = "0x1BAEB18", Offset = "0x1BAAB18", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
