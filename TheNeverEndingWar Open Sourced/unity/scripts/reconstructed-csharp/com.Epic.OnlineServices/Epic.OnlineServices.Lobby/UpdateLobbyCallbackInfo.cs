using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004DF")]
public struct UpdateLobbyCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D72")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000D73")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004DC")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600152A")]
		[Address(RVA = "0x1B95250", Offset = "0x1B91250", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600152B")]
		[Address(RVA = "0x1B95258", Offset = "0x1B91258", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004DD")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600152C")]
		[Address(RVA = "0x1B95260", Offset = "0x1B91260", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600152D")]
		[Address(RVA = "0x1B95268", Offset = "0x1B91268", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004DE")]
	[field: Token(Token = "0x4000D74")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x600152E")]
		[Address(RVA = "0x1B95270", Offset = "0x1B91270", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600152F")]
		[Address(RVA = "0x1B95278", Offset = "0x1B91278", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001530")]
	[Address(RVA = "0x1B95280", Offset = "0x1B91280", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001531")]
	[Address(RVA = "0x1B95288", Offset = "0x1B91288", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
