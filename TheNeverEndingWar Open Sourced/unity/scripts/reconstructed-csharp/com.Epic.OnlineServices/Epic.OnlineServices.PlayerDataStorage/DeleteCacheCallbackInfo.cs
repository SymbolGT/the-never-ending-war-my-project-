using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000357")]
public struct DeleteCacheCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40009AA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40009AB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700034B")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F52")]
		[Address(RVA = "0x1B7ACD8", Offset = "0x1B76CD8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F53")]
		[Address(RVA = "0x1B7ACE0", Offset = "0x1B76CE0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700034C")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F54")]
		[Address(RVA = "0x1B7ACE8", Offset = "0x1B76CE8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F55")]
		[Address(RVA = "0x1B7ACF0", Offset = "0x1B76CF0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700034D")]
	[field: Token(Token = "0x40009AC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000F56")]
		[Address(RVA = "0x1B7ACF8", Offset = "0x1B76CF8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F57")]
		[Address(RVA = "0x1B7AD00", Offset = "0x1B76D00", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000F58")]
	[Address(RVA = "0x1B7AD08", Offset = "0x1B76D08", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F59")]
	[Address(RVA = "0x1B7AD10", Offset = "0x1B76D10", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
