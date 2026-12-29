using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000889")]
public struct OnPeerConnectionInterruptedInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40017E2")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x170008E3")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600236D")]
		[Address(RVA = "0x1BD1468", Offset = "0x1BCD468", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600236E")]
		[Address(RVA = "0x1BD1470", Offset = "0x1BCD470", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008E4")]
	[field: Token(Token = "0x40017E3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600236F")]
		[Address(RVA = "0x1BD1478", Offset = "0x1BCD478", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002370")]
		[Address(RVA = "0x1BD1480", Offset = "0x1BCD480", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008E5")]
	[field: Token(Token = "0x40017E4")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId RemoteUserId
	{
		[Token(Token = "0x6002371")]
		[Address(RVA = "0x1BD1488", Offset = "0x1BCD488", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002372")]
		[Address(RVA = "0x1BD1490", Offset = "0x1BCD490", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008E6")]
	[field: Token(Token = "0x40017E5")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x6002373")]
		[Address(RVA = "0x1BD1498", Offset = "0x1BCD498", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.OnPeerConnectionInterruptedInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.OnPeerConnectionInterruptedInfo)+38]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002374")]
		[Address(RVA = "0x1BD14B0", Offset = "0x1BCD4B0", Length = "0x28")]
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

	[Token(Token = "0x6002375")]
	[Address(RVA = "0x1BD14D8", Offset = "0x1BCD4D8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002376")]
	[Address(RVA = "0x1BD14E0", Offset = "0x1BCD4E0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
