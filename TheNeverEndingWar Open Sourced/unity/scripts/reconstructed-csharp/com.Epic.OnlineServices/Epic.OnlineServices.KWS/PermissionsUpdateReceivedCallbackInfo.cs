using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000538")]
public struct PermissionsUpdateReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000E33")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000526")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001656")]
		[Address(RVA = "0x1B9AC34", Offset = "0x1B96C34", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001657")]
		[Address(RVA = "0x1B9AC3C", Offset = "0x1B96C3C", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000527")]
	[field: Token(Token = "0x4000E34")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001658")]
		[Address(RVA = "0x1B9AC44", Offset = "0x1B96C44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001659")]
		[Address(RVA = "0x1B9AC4C", Offset = "0x1B96C4C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000528")]
	[field: Token(Token = "0x4000E35")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String KWSUserId
	{
		[Token(Token = "0x600165A")]
		[Address(RVA = "0x1B9AC54", Offset = "0x1B96C54", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600165B")]
		[Address(RVA = "0x1B9AC5C", Offset = "0x1B96C5C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000529")]
	[field: Token(Token = "0x4000E36")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String DateOfBirth
	{
		[Token(Token = "0x600165C")]
		[Address(RVA = "0x1B9AC64", Offset = "0x1B96C64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600165D")]
		[Address(RVA = "0x1B9AC6C", Offset = "0x1B96C6C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700052A")]
	[field: Token(Token = "0x4000E37")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsMinor
	{
		[Token(Token = "0x600165E")]
		[Address(RVA = "0x1B9AC74", Offset = "0x1B96C74", Length = "0x8")]
		get;
		[Token(Token = "0x600165F")]
		[Address(RVA = "0x1B9AC7C", Offset = "0x1B96C7C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700052B")]
	[field: Token(Token = "0x4000E38")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String ParentEmail
	{
		[Token(Token = "0x6001660")]
		[Address(RVA = "0x1B9AC84", Offset = "0x1B96C84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001661")]
		[Address(RVA = "0x1B9AC8C", Offset = "0x1B96C8C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001662")]
	[Address(RVA = "0x1B9AC94", Offset = "0x1B96C94", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001663")]
	[Address(RVA = "0x1B9AC9C", Offset = "0x1B96C9C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
