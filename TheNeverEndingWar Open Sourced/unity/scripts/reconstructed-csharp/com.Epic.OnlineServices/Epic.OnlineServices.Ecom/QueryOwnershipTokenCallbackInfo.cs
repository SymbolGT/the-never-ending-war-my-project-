using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000610")]
public struct QueryOwnershipTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40010BA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40010BB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700062D")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60019BA")]
		[Address(RVA = "0x1BA80EC", Offset = "0x1BA40EC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019BB")]
		[Address(RVA = "0x1BA80F4", Offset = "0x1BA40F4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700062E")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60019BC")]
		[Address(RVA = "0x1BA80FC", Offset = "0x1BA40FC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019BD")]
		[Address(RVA = "0x1BA8104", Offset = "0x1BA4104", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700062F")]
	[field: Token(Token = "0x40010BC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019BE")]
		[Address(RVA = "0x1BA810C", Offset = "0x1BA410C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019BF")]
		[Address(RVA = "0x1BA8114", Offset = "0x1BA4114", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000630")]
	[field: Token(Token = "0x40010BD")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String OwnershipToken
	{
		[Token(Token = "0x60019C0")]
		[Address(RVA = "0x1BA811C", Offset = "0x1BA411C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019C1")]
		[Address(RVA = "0x1BA8124", Offset = "0x1BA4124", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60019C2")]
	[Address(RVA = "0x1BA812C", Offset = "0x1BA412C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60019C3")]
	[Address(RVA = "0x1BA8134", Offset = "0x1BA4134", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
