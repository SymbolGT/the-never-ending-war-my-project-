using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000741")]
public struct OnMessageToClientCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40013F7")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000772")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001E4C")]
		[Address(RVA = "0x1BBB3C8", Offset = "0x1BB73C8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001E4D")]
		[Address(RVA = "0x1BBB3D0", Offset = "0x1BB73D0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000773")]
	[field: Token(Token = "0x40013F8")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ClientHandle
	{
		[Token(Token = "0x6001E4E")]
		[Address(RVA = "0x1BBB3D8", Offset = "0x1BB73D8", Length = "0x8")]
		get;
		[Token(Token = "0x6001E4F")]
		[Address(RVA = "0x1BBB3E0", Offset = "0x1BB73E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000774")]
	[field: Token(Token = "0x40013F9")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ArraySegment<byte> MessageData
	{
		[Token(Token = "0x6001E50")]
		[Address(RVA = "0x1BBB3E8", Offset = "0x1BB73E8", Length = "0xC")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001E51")]
		[Address(RVA = "0x1BBB3F4", Offset = "0x1BB73F4", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001E52")]
	[Address(RVA = "0x1BBB400", Offset = "0x1BB7400", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001E53")]
	[Address(RVA = "0x1BBB408", Offset = "0x1BB7408", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
