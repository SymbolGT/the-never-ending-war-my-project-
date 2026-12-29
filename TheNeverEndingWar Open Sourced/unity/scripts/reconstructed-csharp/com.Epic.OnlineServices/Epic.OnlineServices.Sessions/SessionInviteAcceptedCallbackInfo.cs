using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018A")]
public struct SessionInviteAcceptedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000503")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000163")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000859")]
		[Address(RVA = "0x1B5BEE0", Offset = "0x1B57EE0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600085A")]
		[Address(RVA = "0x1B5BEE8", Offset = "0x1B57EE8", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000164")]
	[field: Token(Token = "0x4000504")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String SessionId
	{
		[Token(Token = "0x600085B")]
		[Address(RVA = "0x1B5BEF0", Offset = "0x1B57EF0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600085C")]
		[Address(RVA = "0x1B5BEF8", Offset = "0x1B57EF8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000165")]
	[field: Token(Token = "0x4000505")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600085D")]
		[Address(RVA = "0x1B5BF00", Offset = "0x1B57F00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600085E")]
		[Address(RVA = "0x1B5BF08", Offset = "0x1B57F08", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000166")]
	[field: Token(Token = "0x4000506")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x600085F")]
		[Address(RVA = "0x1B5BF10", Offset = "0x1B57F10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000860")]
		[Address(RVA = "0x1B5BF18", Offset = "0x1B57F18", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000167")]
	[field: Token(Token = "0x4000507")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x6000861")]
		[Address(RVA = "0x1B5BF20", Offset = "0x1B57F20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000862")]
		[Address(RVA = "0x1B5BF28", Offset = "0x1B57F28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000863")]
	[Address(RVA = "0x1B5BF30", Offset = "0x1B57F30", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000864")]
	[Address(RVA = "0x1B5BF38", Offset = "0x1B57F38", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
