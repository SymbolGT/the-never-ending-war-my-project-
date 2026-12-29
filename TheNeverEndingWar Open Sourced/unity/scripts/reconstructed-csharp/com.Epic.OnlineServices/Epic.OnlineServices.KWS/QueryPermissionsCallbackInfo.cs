using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053E")]
public struct QueryPermissionsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000E48")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000E49")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000532")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001674")]
		[Address(RVA = "0x1B9AF48", Offset = "0x1B96F48", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001675")]
		[Address(RVA = "0x1B9AF50", Offset = "0x1B96F50", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000533")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001676")]
		[Address(RVA = "0x1B9AF58", Offset = "0x1B96F58", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001677")]
		[Address(RVA = "0x1B9AF60", Offset = "0x1B96F60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000534")]
	[field: Token(Token = "0x4000E4A")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001678")]
		[Address(RVA = "0x1B9AF68", Offset = "0x1B96F68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001679")]
		[Address(RVA = "0x1B9AF70", Offset = "0x1B96F70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000535")]
	[field: Token(Token = "0x4000E4B")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String KWSUserId
	{
		[Token(Token = "0x600167A")]
		[Address(RVA = "0x1B9AF78", Offset = "0x1B96F78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600167B")]
		[Address(RVA = "0x1B9AF80", Offset = "0x1B96F80", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000536")]
	[field: Token(Token = "0x4000E4C")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String DateOfBirth
	{
		[Token(Token = "0x600167C")]
		[Address(RVA = "0x1B9AF88", Offset = "0x1B96F88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600167D")]
		[Address(RVA = "0x1B9AF90", Offset = "0x1B96F90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000537")]
	[field: Token(Token = "0x4000E4D")]
	[field: FieldOffset(Offset = "0x28")]
	public bool IsMinor
	{
		[Token(Token = "0x600167E")]
		[Address(RVA = "0x1B9AF98", Offset = "0x1B96F98", Length = "0x8")]
		get;
		[Token(Token = "0x600167F")]
		[Address(RVA = "0x1B9AFA0", Offset = "0x1B96FA0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000538")]
	[field: Token(Token = "0x4000E4E")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String ParentEmail
	{
		[Token(Token = "0x6001680")]
		[Address(RVA = "0x1B9AFA8", Offset = "0x1B96FA8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001681")]
		[Address(RVA = "0x1B9AFB0", Offset = "0x1B96FB0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001682")]
	[Address(RVA = "0x1B9AFB8", Offset = "0x1B96FB8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001683")]
	[Address(RVA = "0x1B9AFC0", Offset = "0x1B96FC0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
