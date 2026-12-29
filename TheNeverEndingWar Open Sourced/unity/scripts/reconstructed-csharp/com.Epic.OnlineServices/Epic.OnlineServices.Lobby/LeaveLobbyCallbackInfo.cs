using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000420")]
public struct LeaveLobbyCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BDD")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000BDE")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700043A")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600125F")]
		[Address(RVA = "0x1B865DC", Offset = "0x1B825DC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001260")]
		[Address(RVA = "0x1B865E4", Offset = "0x1B825E4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700043B")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001261")]
		[Address(RVA = "0x1B865EC", Offset = "0x1B825EC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001262")]
		[Address(RVA = "0x1B865F4", Offset = "0x1B825F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700043C")]
	[field: Token(Token = "0x4000BDF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001263")]
		[Address(RVA = "0x1B865FC", Offset = "0x1B825FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001264")]
		[Address(RVA = "0x1B86604", Offset = "0x1B82604", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001265")]
	[Address(RVA = "0x1B8660C", Offset = "0x1B8260C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001266")]
	[Address(RVA = "0x1B86614", Offset = "0x1B82614", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
