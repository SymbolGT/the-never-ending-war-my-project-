using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000641")]
public struct OnCustomInviteAcceptedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001124")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000654")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001A5E")]
		[Address(RVA = "0x1BAB878", Offset = "0x1BA7878", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001A5F")]
		[Address(RVA = "0x1BAB880", Offset = "0x1BA7880", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000655")]
	[field: Token(Token = "0x4001125")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A60")]
		[Address(RVA = "0x1BAB888", Offset = "0x1BA7888", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A61")]
		[Address(RVA = "0x1BAB890", Offset = "0x1BA7890", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000656")]
	[field: Token(Token = "0x4001126")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A62")]
		[Address(RVA = "0x1BAB898", Offset = "0x1BA7898", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A63")]
		[Address(RVA = "0x1BAB8A0", Offset = "0x1BA78A0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000657")]
	[field: Token(Token = "0x4001127")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String CustomInviteId
	{
		[Token(Token = "0x6001A64")]
		[Address(RVA = "0x1BAB8A8", Offset = "0x1BA78A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A65")]
		[Address(RVA = "0x1BAB8B0", Offset = "0x1BA78B0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000658")]
	[field: Token(Token = "0x4001128")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String Payload
	{
		[Token(Token = "0x6001A66")]
		[Address(RVA = "0x1BAB8B8", Offset = "0x1BA78B8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A67")]
		[Address(RVA = "0x1BAB8C0", Offset = "0x1BA78C0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001A68")]
	[Address(RVA = "0x1BAB8C8", Offset = "0x1BA78C8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001A69")]
	[Address(RVA = "0x1BAB8D0", Offset = "0x1BA78D0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
