using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000418")]
public struct JoinRTCRoomCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BC3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000BC4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700042C")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600123B")]
		[Address(RVA = "0x1B860DC", Offset = "0x1B820DC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600123C")]
		[Address(RVA = "0x1B860E4", Offset = "0x1B820E4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700042D")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x1B860EC", Offset = "0x1B820EC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x1B860F4", Offset = "0x1B820F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700042E")]
	[field: Token(Token = "0x4000BC5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600123F")]
		[Address(RVA = "0x1B860FC", Offset = "0x1B820FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001240")]
		[Address(RVA = "0x1B86104", Offset = "0x1B82104", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001241")]
	[Address(RVA = "0x1B8610C", Offset = "0x1B8210C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001242")]
	[Address(RVA = "0x1B86114", Offset = "0x1B82114", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
