using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000566")]
public struct UserPreLogoutCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000EB0")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700055B")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001701")]
		[Address(RVA = "0x1B9CD60", Offset = "0x1B98D60", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001702")]
		[Address(RVA = "0x1B9CD68", Offset = "0x1B98D68", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700055C")]
	[field: Token(Token = "0x4000EB1")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String PlatformType
	{
		[Token(Token = "0x6001703")]
		[Address(RVA = "0x1B9CD70", Offset = "0x1B98D70", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001704")]
		[Address(RVA = "0x1B9CD78", Offset = "0x1B98D78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700055D")]
	[field: Token(Token = "0x4000EB2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LocalPlatformUserId
	{
		[Token(Token = "0x6001705")]
		[Address(RVA = "0x1B9CD80", Offset = "0x1B98D80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001706")]
		[Address(RVA = "0x1B9CD88", Offset = "0x1B98D88", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700055E")]
	[field: Token(Token = "0x4000EB3")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId AccountId
	{
		[Token(Token = "0x6001707")]
		[Address(RVA = "0x1B9CD90", Offset = "0x1B98D90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001708")]
		[Address(RVA = "0x1B9CD98", Offset = "0x1B98D98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700055F")]
	[field: Token(Token = "0x4000EB4")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ProductUserId ProductUserId
	{
		[Token(Token = "0x6001709")]
		[Address(RVA = "0x1B9CDA0", Offset = "0x1B98DA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600170A")]
		[Address(RVA = "0x1B9CDA8", Offset = "0x1B98DA8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600170B")]
	[Address(RVA = "0x1B9CDB0", Offset = "0x1B98DB0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600170C")]
	[Address(RVA = "0x1B9CDB8", Offset = "0x1B98DB8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
