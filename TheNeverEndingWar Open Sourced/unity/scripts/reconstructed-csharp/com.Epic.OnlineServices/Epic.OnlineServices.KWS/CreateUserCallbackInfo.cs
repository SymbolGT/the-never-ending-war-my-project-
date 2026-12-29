using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051A")]
public struct CreateUserCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000DFF")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000E00")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000512")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60015E9")]
		[Address(RVA = "0x1B97FBC", Offset = "0x1B93FBC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015EA")]
		[Address(RVA = "0x1B97FC4", Offset = "0x1B93FC4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000513")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60015EB")]
		[Address(RVA = "0x1B97FCC", Offset = "0x1B93FCC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60015EC")]
		[Address(RVA = "0x1B97FD4", Offset = "0x1B93FD4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000514")]
	[field: Token(Token = "0x4000E01")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60015ED")]
		[Address(RVA = "0x1B97FDC", Offset = "0x1B93FDC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015EE")]
		[Address(RVA = "0x1B97FE4", Offset = "0x1B93FE4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000515")]
	[field: Token(Token = "0x4000E02")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String KWSUserId
	{
		[Token(Token = "0x60015EF")]
		[Address(RVA = "0x1B97FEC", Offset = "0x1B93FEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60015F0")]
		[Address(RVA = "0x1B97FF4", Offset = "0x1B93FF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000516")]
	[field: Token(Token = "0x4000E03")]
	[field: FieldOffset(Offset = "0x20")]
	public bool IsMinor
	{
		[Token(Token = "0x60015F1")]
		[Address(RVA = "0x1B97FFC", Offset = "0x1B93FFC", Length = "0x8")]
		get;
		[Token(Token = "0x60015F2")]
		[Address(RVA = "0x1B98004", Offset = "0x1B94004", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60015F3")]
	[Address(RVA = "0x1B9800C", Offset = "0x1B9400C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60015F4")]
	[Address(RVA = "0x1B98014", Offset = "0x1B94014", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
