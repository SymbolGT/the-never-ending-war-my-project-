using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087A")]
public struct OnIncomingConnectionRequestInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40017BF")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170008CD")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002323")]
		[Address(RVA = "0x1BD03C8", Offset = "0x1BCC3C8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002324")]
		[Address(RVA = "0x1BD03D0", Offset = "0x1BCC3D0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008CE")]
	[field: Token(Token = "0x40017C0")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6002325")]
		[Address(RVA = "0x1BD03D8", Offset = "0x1BCC3D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002326")]
		[Address(RVA = "0x1BD03E0", Offset = "0x1BCC3E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008CF")]
	[field: Token(Token = "0x40017C1")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002327")]
		[Address(RVA = "0x1BD03E8", Offset = "0x1BCC3E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002328")]
		[Address(RVA = "0x1BD03F0", Offset = "0x1BCC3F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008D0")]
	[field: Token(Token = "0x40017C2")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x6002329")]
		[Address(RVA = "0x1BD03F8", Offset = "0x1BCC3F8", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.OnIncomingConnectionRequestInfo)+38]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600232A")]
		[Address(RVA = "0x1BD0410", Offset = "0x1BCC410", Length = "0x28")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600232B")]
	[Address(RVA = "0x1BD0438", Offset = "0x1BCC438", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600232C")]
	[Address(RVA = "0x1BD0440", Offset = "0x1BCC440", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
