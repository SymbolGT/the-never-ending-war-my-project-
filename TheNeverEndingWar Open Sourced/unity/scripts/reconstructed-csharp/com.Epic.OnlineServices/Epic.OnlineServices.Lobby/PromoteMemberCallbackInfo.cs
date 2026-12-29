using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CB")]
public struct PromoteMemberCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D2E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000D2F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004B6")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60014CA")]
		[Address(RVA = "0x1B94864", Offset = "0x1B90864", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014CB")]
		[Address(RVA = "0x1B9486C", Offset = "0x1B9086C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004B7")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60014CC")]
		[Address(RVA = "0x1B94874", Offset = "0x1B90874", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014CD")]
		[Address(RVA = "0x1B9487C", Offset = "0x1B9087C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004B8")]
	[field: Token(Token = "0x4000D30")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x60014CE")]
		[Address(RVA = "0x1B94884", Offset = "0x1B90884", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014CF")]
		[Address(RVA = "0x1B9488C", Offset = "0x1B9088C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60014D0")]
	[Address(RVA = "0x1B94894", Offset = "0x1B90894", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60014D1")]
	[Address(RVA = "0x1B9489C", Offset = "0x1B9089C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
