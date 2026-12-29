using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200066B")]
public struct RequestToJoinReceivedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400115B")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000679")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B04")]
		[Address(RVA = "0x1BAE630", Offset = "0x1BAA630", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B05")]
		[Address(RVA = "0x1BAE638", Offset = "0x1BAA638", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700067A")]
	[field: Token(Token = "0x400115C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId FromUserId
	{
		[Token(Token = "0x6001B06")]
		[Address(RVA = "0x1BAE640", Offset = "0x1BAA640", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B07")]
		[Address(RVA = "0x1BAE648", Offset = "0x1BAA648", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700067B")]
	[field: Token(Token = "0x400115D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ToUserId
	{
		[Token(Token = "0x6001B08")]
		[Address(RVA = "0x1BAE650", Offset = "0x1BAA650", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B09")]
		[Address(RVA = "0x1BAE658", Offset = "0x1BAA658", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001B0A")]
	[Address(RVA = "0x1BAE660", Offset = "0x1BAA660", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B0B")]
	[Address(RVA = "0x1BAE668", Offset = "0x1BAA668", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
