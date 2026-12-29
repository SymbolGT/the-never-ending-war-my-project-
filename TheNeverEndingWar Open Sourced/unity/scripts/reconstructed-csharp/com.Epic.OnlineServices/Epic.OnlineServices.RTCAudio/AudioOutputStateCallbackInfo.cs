using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000221")]
public struct AudioOutputStateCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006C0")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700020D")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x1B66068", Offset = "0x1B62068", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x1B66070", Offset = "0x1B62070", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700020E")]
	[field: Token(Token = "0x40006C1")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000AB0")]
		[Address(RVA = "0x1B66078", Offset = "0x1B62078", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AB1")]
		[Address(RVA = "0x1B66080", Offset = "0x1B62080", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700020F")]
	[field: Token(Token = "0x40006C2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000AB2")]
		[Address(RVA = "0x1B66088", Offset = "0x1B62088", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000AB3")]
		[Address(RVA = "0x1B66090", Offset = "0x1B62090", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000210")]
	[field: Token(Token = "0x40006C3")]
	[field: FieldOffset(Offset = "0x18")]
	public RTCAudioOutputStatus Status
	{
		[Token(Token = "0x6000AB4")]
		[Address(RVA = "0x1B66098", Offset = "0x1B62098", Length = "0x8")]
		get;
		[Token(Token = "0x6000AB5")]
		[Address(RVA = "0x1B660A0", Offset = "0x1B620A0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000AB6")]
	[Address(RVA = "0x1B660A8", Offset = "0x1B620A8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0x1B660B0", Offset = "0x1B620B0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
