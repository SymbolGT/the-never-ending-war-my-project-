using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000D7")]
public struct ReadFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000385")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000386")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170000BE")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x1B51D6C", Offset = "0x1B4DD6C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x1B51D74", Offset = "0x1B4DD74", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170000BF")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x1B51D7C", Offset = "0x1B4DD7C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x1B51D84", Offset = "0x1B4DD84", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000C0")]
	[field: Token(Token = "0x4000387")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x1B51D8C", Offset = "0x1B4DD8C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x1B51D94", Offset = "0x1B4DD94", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000C1")]
	[field: Token(Token = "0x4000388")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x1B51D9C", Offset = "0x1B4DD9C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x1B51DA4", Offset = "0x1B4DDA4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x1B51DAC", Offset = "0x1B4DDAC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1B51DB4", Offset = "0x1B4DDB4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
