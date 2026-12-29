using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x20002A2")]
public struct UpdateSendingVolumeCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40007D3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40007D4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000285")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C94")]
		[Address(RVA = "0x1B6F474", Offset = "0x1B6B474", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C95")]
		[Address(RVA = "0x1B6F47C", Offset = "0x1B6B47C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000286")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C96")]
		[Address(RVA = "0x1B6F484", Offset = "0x1B6B484", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C97")]
		[Address(RVA = "0x1B6F48C", Offset = "0x1B6B48C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000287")]
	[field: Token(Token = "0x40007D5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000C98")]
		[Address(RVA = "0x1B6F494", Offset = "0x1B6B494", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C99")]
		[Address(RVA = "0x1B6F49C", Offset = "0x1B6B49C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000288")]
	[field: Token(Token = "0x40007D6")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000C9A")]
		[Address(RVA = "0x1B6F4A4", Offset = "0x1B6B4A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000C9B")]
		[Address(RVA = "0x1B6F4AC", Offset = "0x1B6B4AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000289")]
	[field: Token(Token = "0x40007D7")]
	[field: FieldOffset(Offset = "0x20")]
	public float Volume
	{
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x1B6F4B4", Offset = "0x1B6B4B4", Length = "0x8")]
		get;
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x1B6F4BC", Offset = "0x1B6B4BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000C9E")]
	[Address(RVA = "0x1B6F4C4", Offset = "0x1B6B4C4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000C9F")]
	[Address(RVA = "0x1B6F4CC", Offset = "0x1B6B4CC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
