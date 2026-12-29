using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000859")]
public struct AcceptConnectionOptions
{
	[Token(Token = "0x170008B9")]
	[field: Token(Token = "0x4001772")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022D9")]
		[Address(RVA = "0x1BCFA04", Offset = "0x1BCBA04", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022DA")]
		[Address(RVA = "0x1BCFA0C", Offset = "0x1BCBA0C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008BA")]
	[field: Token(Token = "0x4001773")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId RemoteUserId
	{
		[Token(Token = "0x60022DB")]
		[Address(RVA = "0x1BCFA14", Offset = "0x1BCBA14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022DC")]
		[Address(RVA = "0x1BCFA1C", Offset = "0x1BCBA1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008BB")]
	[field: Token(Token = "0x4001774")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022DD")]
		[Address(RVA = "0x1BCFA24", Offset = "0x1BCBA24", Length = "0x14")]
		readonly get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AcceptConnectionOptions)+30]
			_ = 0;
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AcceptConnectionOptions)+20]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60022DE")]
		[Address(RVA = "0x1BCFA38", Offset = "0x1BCBA38", Length = "0x24")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}
}
