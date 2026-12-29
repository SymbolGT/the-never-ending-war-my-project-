using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F2")]
public struct OnQueryStatsCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40003DD")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40003DE")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170000E0")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600065C")]
		[Address(RVA = "0x1B53C58", Offset = "0x1B4FC58", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600065D")]
		[Address(RVA = "0x1B53C60", Offset = "0x1B4FC60", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170000E1")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600065E")]
		[Address(RVA = "0x1B53C68", Offset = "0x1B4FC68", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600065F")]
		[Address(RVA = "0x1B53C70", Offset = "0x1B4FC70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000E2")]
	[field: Token(Token = "0x40003DF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000660")]
		[Address(RVA = "0x1B53C78", Offset = "0x1B4FC78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000661")]
		[Address(RVA = "0x1B53C80", Offset = "0x1B4FC80", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000E3")]
	[field: Token(Token = "0x40003E0")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6000662")]
		[Address(RVA = "0x1B53C88", Offset = "0x1B4FC88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000663")]
		[Address(RVA = "0x1B53C90", Offset = "0x1B4FC90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000664")]
	[Address(RVA = "0x1B53C98", Offset = "0x1B4FC98", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000665")]
	[Address(RVA = "0x1B53CA0", Offset = "0x1B4FCA0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
