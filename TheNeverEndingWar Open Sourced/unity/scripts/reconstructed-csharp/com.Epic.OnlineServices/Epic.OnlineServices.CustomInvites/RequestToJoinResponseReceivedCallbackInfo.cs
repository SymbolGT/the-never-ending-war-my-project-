using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066E")]
public struct RequestToJoinResponseReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001164")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700067D")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B0E")]
		[Address(RVA = "0x1BAE764", Offset = "0x1BAA764", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B0F")]
		[Address(RVA = "0x1BAE76C", Offset = "0x1BAA76C", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700067E")]
	[field: Token(Token = "0x4001165")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId FromUserId
	{
		[Token(Token = "0x6001B10")]
		[Address(RVA = "0x1BAE774", Offset = "0x1BAA774", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B11")]
		[Address(RVA = "0x1BAE77C", Offset = "0x1BAA77C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700067F")]
	[field: Token(Token = "0x4001166")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ToUserId
	{
		[Token(Token = "0x6001B12")]
		[Address(RVA = "0x1BAE784", Offset = "0x1BAA784", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B13")]
		[Address(RVA = "0x1BAE78C", Offset = "0x1BAA78C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000680")]
	[field: Token(Token = "0x4001167")]
	[field: FieldOffset(Offset = "0x18")]
	public RequestToJoinResponse Response
	{
		[Token(Token = "0x6001B14")]
		[Address(RVA = "0x1BAE794", Offset = "0x1BAA794", Length = "0x8")]
		get;
		[Token(Token = "0x6001B15")]
		[Address(RVA = "0x1BAE79C", Offset = "0x1BAA79C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001B16")]
	[Address(RVA = "0x1BAE7A4", Offset = "0x1BAA7A4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B17")]
	[Address(RVA = "0x1BAE7AC", Offset = "0x1BAA7AC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
