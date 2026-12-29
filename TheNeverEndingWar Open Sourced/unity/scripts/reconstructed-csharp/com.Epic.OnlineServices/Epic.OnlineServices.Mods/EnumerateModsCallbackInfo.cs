using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A1")]
public struct EnumerateModsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A63")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000A65")]
	[FieldOffset(Offset = "0x10")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003A1")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001087")]
		[Address(RVA = "0x1B80504", Offset = "0x1B7C504", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001088")]
		[Address(RVA = "0x1B8050C", Offset = "0x1B7C50C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003A2")]
	[field: Token(Token = "0x4000A64")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001089")]
		[Address(RVA = "0x1B80514", Offset = "0x1B7C514", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600108A")]
		[Address(RVA = "0x1B8051C", Offset = "0x1B7C51C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003A3")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600108B")]
		[Address(RVA = "0x1B80524", Offset = "0x1B7C524", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600108C")]
		[Address(RVA = "0x1B8052C", Offset = "0x1B7C52C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003A4")]
	[field: Token(Token = "0x4000A66")]
	[field: FieldOffset(Offset = "0x18")]
	public ModEnumerationType Type
	{
		[Token(Token = "0x600108D")]
		[Address(RVA = "0x1B80534", Offset = "0x1B7C534", Length = "0x8")]
		get;
		[Token(Token = "0x600108E")]
		[Address(RVA = "0x1B8053C", Offset = "0x1B7C53C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600108F")]
	[Address(RVA = "0x1B80544", Offset = "0x1B7C544", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001090")]
	[Address(RVA = "0x1B8054C", Offset = "0x1B7C54C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
