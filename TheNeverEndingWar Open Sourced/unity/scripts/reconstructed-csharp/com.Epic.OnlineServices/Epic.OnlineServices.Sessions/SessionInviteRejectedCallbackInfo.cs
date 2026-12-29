using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200018E")]
public struct SessionInviteRejectedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000515")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700016E")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000873")]
		[Address(RVA = "0x1B5C1E4", Offset = "0x1B581E4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000874")]
		[Address(RVA = "0x1B5C1EC", Offset = "0x1B581EC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700016F")]
	[field: Token(Token = "0x4000516")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x6000875")]
		[Address(RVA = "0x1B5C1F4", Offset = "0x1B581F4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000876")]
		[Address(RVA = "0x1B5C1FC", Offset = "0x1B581FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000170")]
	[field: Token(Token = "0x4000517")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000877")]
		[Address(RVA = "0x1B5C204", Offset = "0x1B58204", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x1B5C20C", Offset = "0x1B5820C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000171")]
	[field: Token(Token = "0x4000518")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x1B5C214", Offset = "0x1B58214", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x1B5C21C", Offset = "0x1B5821C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000172")]
	[field: Token(Token = "0x4000519")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String SessionId
	{
		[Token(Token = "0x600087B")]
		[Address(RVA = "0x1B5C224", Offset = "0x1B58224", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x1B5C22C", Offset = "0x1B5822C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600087D")]
	[Address(RVA = "0x1B5C234", Offset = "0x1B58234", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600087E")]
	[Address(RVA = "0x1B5C23C", Offset = "0x1B5823C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
