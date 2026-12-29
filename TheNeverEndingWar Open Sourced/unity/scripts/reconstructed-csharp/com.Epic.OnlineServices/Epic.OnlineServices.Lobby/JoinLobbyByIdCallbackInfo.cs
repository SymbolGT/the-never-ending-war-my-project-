using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000410")]
public struct JoinLobbyByIdCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000B9D")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000B9E")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000418")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600120B")]
		[Address(RVA = "0x1B85AE4", Offset = "0x1B81AE4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600120C")]
		[Address(RVA = "0x1B85AEC", Offset = "0x1B81AEC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000419")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600120D")]
		[Address(RVA = "0x1B85AF4", Offset = "0x1B81AF4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600120E")]
		[Address(RVA = "0x1B85AFC", Offset = "0x1B81AFC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700041A")]
	[field: Token(Token = "0x4000B9F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600120F")]
		[Address(RVA = "0x1B85B04", Offset = "0x1B81B04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001210")]
		[Address(RVA = "0x1B85B0C", Offset = "0x1B81B0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001211")]
	[Address(RVA = "0x1B85B14", Offset = "0x1B81B14", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001212")]
	[Address(RVA = "0x1B85B1C", Offset = "0x1B81B1C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
