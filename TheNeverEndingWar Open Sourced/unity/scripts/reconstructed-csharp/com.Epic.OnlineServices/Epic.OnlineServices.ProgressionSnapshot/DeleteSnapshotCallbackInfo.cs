using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000302")]
public struct DeleteSnapshotCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40008DD")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40008DF")]
	[FieldOffset(Offset = "0x10")]
	private object ClientData__BackingField;

	[Token(Token = "0x170002FF")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E2B")]
		[Address(RVA = "0x1B75CC0", Offset = "0x1B71CC0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0x1B75CC8", Offset = "0x1B71CC8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000300")]
	[field: Token(Token = "0x40008DE")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E2D")]
		[Address(RVA = "0x1B75CD0", Offset = "0x1B71CD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0x1B75CD8", Offset = "0x1B71CD8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000301")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E2F")]
		[Address(RVA = "0x1B75CE0", Offset = "0x1B71CE0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E30")]
		[Address(RVA = "0x1B75CE8", Offset = "0x1B71CE8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000E31")]
	[Address(RVA = "0x1B75CF0", Offset = "0x1B71CF0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000E32")]
	[Address(RVA = "0x1B75CF8", Offset = "0x1B71CF8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
