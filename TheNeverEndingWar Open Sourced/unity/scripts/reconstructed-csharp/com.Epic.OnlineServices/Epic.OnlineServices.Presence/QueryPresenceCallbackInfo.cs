using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000347")]
public struct QueryPresenceCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400097F")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000980")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000338")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x1B7A340", Offset = "0x1B76340", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x1B7A348", Offset = "0x1B76348", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000339")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x1B7A350", Offset = "0x1B76350", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x1B7A358", Offset = "0x1B76358", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700033A")]
	[field: Token(Token = "0x4000981")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F1C")]
		[Address(RVA = "0x1B7A360", Offset = "0x1B76360", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F1D")]
		[Address(RVA = "0x1B7A368", Offset = "0x1B76368", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700033B")]
	[field: Token(Token = "0x4000982")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x1B7A370", Offset = "0x1B76370", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x1B7A378", Offset = "0x1B76378", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000F20")]
	[Address(RVA = "0x1B7A380", Offset = "0x1B76380", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F21")]
	[Address(RVA = "0x1B7A388", Offset = "0x1B76388", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
