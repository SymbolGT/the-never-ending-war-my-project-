using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AD")]
public struct LoginStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001226")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006CD")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001C08")]
		[Address(RVA = "0x1BB2358", Offset = "0x1BAE358", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001C09")]
		[Address(RVA = "0x1BB2360", Offset = "0x1BAE360", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006CE")]
	[field: Token(Token = "0x4001227")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001C0A")]
		[Address(RVA = "0x1BB2368", Offset = "0x1BAE368", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001C0B")]
		[Address(RVA = "0x1BB2370", Offset = "0x1BAE370", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006CF")]
	[field: Token(Token = "0x4001228")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginStatus PreviousStatus
	{
		[Token(Token = "0x6001C0C")]
		[Address(RVA = "0x1BB2378", Offset = "0x1BAE378", Length = "0x8")]
		get;
		[Token(Token = "0x6001C0D")]
		[Address(RVA = "0x1BB2380", Offset = "0x1BAE380", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006D0")]
	[field: Token(Token = "0x4001229")]
	[field: FieldOffset(Offset = "0x14")]
	public LoginStatus CurrentStatus
	{
		[Token(Token = "0x6001C0E")]
		[Address(RVA = "0x1BB2388", Offset = "0x1BAE388", Length = "0x8")]
		get;
		[Token(Token = "0x6001C0F")]
		[Address(RVA = "0x1BB2390", Offset = "0x1BAE390", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001C10")]
	[Address(RVA = "0x1BB2398", Offset = "0x1BAE398", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001C11")]
	[Address(RVA = "0x1BB23A0", Offset = "0x1BAE3A0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
