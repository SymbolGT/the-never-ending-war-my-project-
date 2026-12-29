using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D9")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D59")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000D5A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004CE")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001508")]
		[Address(RVA = "0x1B94EDC", Offset = "0x1B90EDC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001509")]
		[Address(RVA = "0x1B94EE4", Offset = "0x1B90EE4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004CF")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600150A")]
		[Address(RVA = "0x1B94EEC", Offset = "0x1B90EEC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600150B")]
		[Address(RVA = "0x1B94EF4", Offset = "0x1B90EF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004D0")]
	[field: Token(Token = "0x4000D5B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600150C")]
		[Address(RVA = "0x1B94EFC", Offset = "0x1B90EFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600150D")]
		[Address(RVA = "0x1B94F04", Offset = "0x1B90F04", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600150E")]
	[Address(RVA = "0x1B94F0C", Offset = "0x1B90F0C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600150F")]
	[Address(RVA = "0x1B94F14", Offset = "0x1B90F14", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
