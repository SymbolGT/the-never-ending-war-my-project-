using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200046A")]
public struct LobbySearchFindCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000CE8")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000CE9")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000489")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001392")]
		[Address(RVA = "0x1B8E2E8", Offset = "0x1B8A2E8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001393")]
		[Address(RVA = "0x1B8E2F0", Offset = "0x1B8A2F0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700048A")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001394")]
		[Address(RVA = "0x1B8E2F8", Offset = "0x1B8A2F8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001395")]
		[Address(RVA = "0x1B8E300", Offset = "0x1B8A300", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001396")]
	[Address(RVA = "0x1B8E308", Offset = "0x1B8A308", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001397")]
	[Address(RVA = "0x1B8E310", Offset = "0x1B8A310", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
