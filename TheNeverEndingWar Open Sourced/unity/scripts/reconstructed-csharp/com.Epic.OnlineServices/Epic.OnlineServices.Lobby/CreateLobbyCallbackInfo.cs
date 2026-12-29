using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003F6")]
public struct CreateLobbyCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000B3B")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000B3C")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003E8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001191")]
		[Address(RVA = "0x1B84B5C", Offset = "0x1B80B5C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001192")]
		[Address(RVA = "0x1B84B64", Offset = "0x1B80B64", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003E9")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001193")]
		[Address(RVA = "0x1B84B6C", Offset = "0x1B80B6C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001194")]
		[Address(RVA = "0x1B84B74", Offset = "0x1B80B74", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003EA")]
	[field: Token(Token = "0x4000B3D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001195")]
		[Address(RVA = "0x1B84B7C", Offset = "0x1B80B7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001196")]
		[Address(RVA = "0x1B84B84", Offset = "0x1B80B84", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001197")]
	[Address(RVA = "0x1B84B8C", Offset = "0x1B80B8C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001198")]
	[Address(RVA = "0x1B84B94", Offset = "0x1B80B94", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
