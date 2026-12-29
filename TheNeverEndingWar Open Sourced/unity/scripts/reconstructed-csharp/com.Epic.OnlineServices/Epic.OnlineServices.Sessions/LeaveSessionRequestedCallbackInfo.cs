using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000134")]
public struct LeaveSessionRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400047A")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000120")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1B561D8", Offset = "0x1B521D8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1B561E0", Offset = "0x1B521E0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000121")]
	[field: Token(Token = "0x400047B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1B561E8", Offset = "0x1B521E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000730")]
		[Address(RVA = "0x1B561F0", Offset = "0x1B521F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000122")]
	[field: Token(Token = "0x400047C")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String SessionName
	{
		[Token(Token = "0x6000731")]
		[Address(RVA = "0x1B561F8", Offset = "0x1B521F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000732")]
		[Address(RVA = "0x1B56200", Offset = "0x1B52200", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000733")]
	[Address(RVA = "0x1B56208", Offset = "0x1B52208", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000734")]
	[Address(RVA = "0x1B56210", Offset = "0x1B52210", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
