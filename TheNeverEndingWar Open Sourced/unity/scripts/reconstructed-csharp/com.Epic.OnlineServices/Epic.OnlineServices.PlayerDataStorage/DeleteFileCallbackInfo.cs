using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200035B")]
public struct DeleteFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40009B3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40009B4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000350")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F60")]
		[Address(RVA = "0x1B7AEF0", Offset = "0x1B76EF0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F61")]
		[Address(RVA = "0x1B7AEF8", Offset = "0x1B76EF8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000351")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F62")]
		[Address(RVA = "0x1B7AF00", Offset = "0x1B76F00", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x1B7AF08", Offset = "0x1B76F08", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000352")]
	[field: Token(Token = "0x40009B5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x1B7AF10", Offset = "0x1B76F10", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F65")]
		[Address(RVA = "0x1B7AF18", Offset = "0x1B76F18", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000F66")]
	[Address(RVA = "0x1B7AF20", Offset = "0x1B76F20", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F67")]
	[Address(RVA = "0x1B7AF28", Offset = "0x1B76F28", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
