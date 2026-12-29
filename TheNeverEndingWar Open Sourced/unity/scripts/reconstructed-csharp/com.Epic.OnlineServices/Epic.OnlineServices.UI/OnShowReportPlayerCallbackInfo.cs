using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000092")]
public struct OnShowReportPlayerCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40002CB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40002CC")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700006D")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x1B4D4C0", Offset = "0x1B494C0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x1B4D4C8", Offset = "0x1B494C8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700006E")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x1B4D4D0", Offset = "0x1B494D0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x1B4D4D8", Offset = "0x1B494D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700006F")]
	[field: Token(Token = "0x40002CD")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x1B4D4E0", Offset = "0x1B494E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x1B4D4E8", Offset = "0x1B494E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000070")]
	[field: Token(Token = "0x40002CE")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x1B4D4F0", Offset = "0x1B494F0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x1B4D4F8", Offset = "0x1B494F8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1B4D500", Offset = "0x1B49500", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1B4D508", Offset = "0x1B49508", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
