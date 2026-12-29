using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041C")]
public struct KickMemberCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BD0")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000BD1")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000433")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600124D")]
		[Address(RVA = "0x1B86380", Offset = "0x1B82380", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600124E")]
		[Address(RVA = "0x1B86388", Offset = "0x1B82388", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000434")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600124F")]
		[Address(RVA = "0x1B86390", Offset = "0x1B82390", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001250")]
		[Address(RVA = "0x1B86398", Offset = "0x1B82398", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000435")]
	[field: Token(Token = "0x4000BD2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x1B863A0", Offset = "0x1B823A0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x1B863A8", Offset = "0x1B823A8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001253")]
	[Address(RVA = "0x1B863B0", Offset = "0x1B823B0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0x1B863B8", Offset = "0x1B823B8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
