using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002CA")]
public struct BlockParticipantCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000839")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400083A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170002B4")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x1B71858", Offset = "0x1B6D858", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0x1B71860", Offset = "0x1B6D860", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170002B5")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0x1B71868", Offset = "0x1B6D868", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D31")]
		[Address(RVA = "0x1B71870", Offset = "0x1B6D870", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B6")]
	[field: Token(Token = "0x400083B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x1B71878", Offset = "0x1B6D878", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D33")]
		[Address(RVA = "0x1B71880", Offset = "0x1B6D880", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B7")]
	[field: Token(Token = "0x400083C")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String RoomName
	{
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0x1B71888", Offset = "0x1B6D888", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D35")]
		[Address(RVA = "0x1B71890", Offset = "0x1B6D890", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B8")]
	[field: Token(Token = "0x400083D")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ProductUserId ParticipantId
	{
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x1B71898", Offset = "0x1B6D898", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0x1B718A0", Offset = "0x1B6D8A0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170002B9")]
	[field: Token(Token = "0x400083E")]
	[field: FieldOffset(Offset = "0x28")]
	public bool Blocked
	{
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x1B718A8", Offset = "0x1B6D8A8", Length = "0x8")]
		get;
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0x1B718B0", Offset = "0x1B6D8B0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000D3A")]
	[Address(RVA = "0x1B718B8", Offset = "0x1B6D8B8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000D3B")]
	[Address(RVA = "0x1B718C0", Offset = "0x1B6D8C0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
