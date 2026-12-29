using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CD")]
public struct CreatePlayerSanctionAppealCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40005C9")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40005CA")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700019F")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000956")]
		[Address(RVA = "0x1B612A4", Offset = "0x1B5D2A4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x1B612AC", Offset = "0x1B5D2AC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170001A0")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x1B612B4", Offset = "0x1B5D2B4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x1B612BC", Offset = "0x1B5D2BC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001A1")]
	[field: Token(Token = "0x40005CB")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ReferenceId
	{
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x1B612C4", Offset = "0x1B5D2C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x1B612CC", Offset = "0x1B5D2CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600095C")]
	[Address(RVA = "0x1B612D4", Offset = "0x1B5D2D4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600095D")]
	[Address(RVA = "0x1B612DC", Offset = "0x1B5D2DC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
