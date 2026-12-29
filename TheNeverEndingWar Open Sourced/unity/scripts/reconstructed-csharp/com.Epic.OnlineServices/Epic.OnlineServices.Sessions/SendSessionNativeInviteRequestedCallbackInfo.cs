using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000178")]
public struct SendSessionNativeInviteRequestedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40004CA")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700014B")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000815")]
		[Address(RVA = "0x1B5B404", Offset = "0x1B57404", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000816")]
		[Address(RVA = "0x1B5B40C", Offset = "0x1B5740C", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700014C")]
	[field: Token(Token = "0x40004CB")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong UiEventId
	{
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x1B5B414", Offset = "0x1B57414", Length = "0x8")]
		get;
		[Token(Token = "0x6000818")]
		[Address(RVA = "0x1B5B41C", Offset = "0x1B5741C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700014D")]
	[field: Token(Token = "0x40004CC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x1B5B424", Offset = "0x1B57424", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x1B5B42C", Offset = "0x1B5742C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700014E")]
	[field: Token(Token = "0x40004CD")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String TargetNativeAccountType
	{
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x1B5B434", Offset = "0x1B57434", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600081C")]
		[Address(RVA = "0x1B5B43C", Offset = "0x1B5743C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700014F")]
	[field: Token(Token = "0x40004CE")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String TargetUserNativeAccountId
	{
		[Token(Token = "0x600081D")]
		[Address(RVA = "0x1B5B444", Offset = "0x1B57444", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x1B5B44C", Offset = "0x1B5744C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000150")]
	[field: Token(Token = "0x40004CF")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String SessionId
	{
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x1B5B454", Offset = "0x1B57454", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x1B5B45C", Offset = "0x1B5745C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000821")]
	[Address(RVA = "0x1B5B464", Offset = "0x1B57464", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000822")]
	[Address(RVA = "0x1B5B46C", Offset = "0x1B5746C", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
