using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000778")]
public struct OnMessageToServerCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400147E")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000796")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001EF4")]
		[Address(RVA = "0x1BBE560", Offset = "0x1BBA560", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001EF5")]
		[Address(RVA = "0x1BBE568", Offset = "0x1BBA568", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000797")]
	[field: Token(Token = "0x400147F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ArraySegment<byte> MessageData
	{
		[Token(Token = "0x6001EF6")]
		[Address(RVA = "0x1BBE570", Offset = "0x1BBA570", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001EF7")]
		[Address(RVA = "0x1BBE57C", Offset = "0x1BBA57C", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001EF8")]
	[Address(RVA = "0x1BBE588", Offset = "0x1BBA588", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001EF9")]
	[Address(RVA = "0x1BBE590", Offset = "0x1BBA590", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
