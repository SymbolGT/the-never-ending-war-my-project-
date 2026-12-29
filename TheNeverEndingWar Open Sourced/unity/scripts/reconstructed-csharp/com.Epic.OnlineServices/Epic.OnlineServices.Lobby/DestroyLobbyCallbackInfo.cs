using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003FC")]
public struct DestroyLobbyCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003FC")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60011BF")]
		[Address(RVA = "0x1B84FC4", Offset = "0x1B80FC4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011C0")]
		[Address(RVA = "0x1B84FCC", Offset = "0x1B80FCC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003FD")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60011C1")]
		[Address(RVA = "0x1B84FD4", Offset = "0x1B80FD4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011C2")]
		[Address(RVA = "0x1B84FDC", Offset = "0x1B80FDC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003FE")]
	[field: Token(Token = "0x4000B66")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x60011C3")]
		[Address(RVA = "0x1B84FE4", Offset = "0x1B80FE4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60011C4")]
		[Address(RVA = "0x1B84FEC", Offset = "0x1B80FEC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60011C5")]
	[Address(RVA = "0x1B84FF4", Offset = "0x1B80FF4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60011C6")]
	[Address(RVA = "0x1B84FFC", Offset = "0x1B80FFC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
