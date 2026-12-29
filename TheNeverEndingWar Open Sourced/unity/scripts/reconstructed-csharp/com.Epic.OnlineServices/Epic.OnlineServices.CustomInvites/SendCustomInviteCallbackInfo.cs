using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000670")]
public struct SendCustomInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400116C")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400116D")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000682")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B1A")]
		[Address(RVA = "0x1BAE8B0", Offset = "0x1BAA8B0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B1B")]
		[Address(RVA = "0x1BAE8B8", Offset = "0x1BAA8B8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000683")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B1C")]
		[Address(RVA = "0x1BAE8C0", Offset = "0x1BAA8C0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B1D")]
		[Address(RVA = "0x1BAE8C8", Offset = "0x1BAA8C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000684")]
	[field: Token(Token = "0x400116E")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B1E")]
		[Address(RVA = "0x1BAE8D0", Offset = "0x1BAA8D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B1F")]
		[Address(RVA = "0x1BAE8D8", Offset = "0x1BAA8D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000685")]
	[field: Token(Token = "0x400116F")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId[] TargetUserIds
	{
		[Token(Token = "0x6001B20")]
		[Address(RVA = "0x1BAE8E0", Offset = "0x1BAA8E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B21")]
		[Address(RVA = "0x1BAE8E8", Offset = "0x1BAA8E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001B22")]
	[Address(RVA = "0x1BAE8F0", Offset = "0x1BAA8F0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B23")]
	[Address(RVA = "0x1BAE8F8", Offset = "0x1BAA8F8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
