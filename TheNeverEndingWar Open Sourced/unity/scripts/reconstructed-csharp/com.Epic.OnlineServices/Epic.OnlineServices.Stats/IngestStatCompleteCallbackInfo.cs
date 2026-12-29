using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000E8")]
public struct IngestStatCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40003CB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40003CC")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170000D6")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000634")]
		[Address(RVA = "0x1B530AC", Offset = "0x1B4F0AC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000635")]
		[Address(RVA = "0x1B530B4", Offset = "0x1B4F0B4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170000D7")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000636")]
		[Address(RVA = "0x1B530BC", Offset = "0x1B4F0BC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000637")]
		[Address(RVA = "0x1B530C4", Offset = "0x1B4F0C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D8")]
	[field: Token(Token = "0x40003CD")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000638")]
		[Address(RVA = "0x1B530CC", Offset = "0x1B4F0CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000639")]
		[Address(RVA = "0x1B530D4", Offset = "0x1B4F0D4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000D9")]
	[field: Token(Token = "0x40003CE")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x600063A")]
		[Address(RVA = "0x1B530DC", Offset = "0x1B4F0DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600063B")]
		[Address(RVA = "0x1B530E4", Offset = "0x1B4F0E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600063C")]
	[Address(RVA = "0x1B530EC", Offset = "0x1B4F0EC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600063D")]
	[Address(RVA = "0x1B530F4", Offset = "0x1B4F0F4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
