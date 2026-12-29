using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000865")]
public struct ClearPacketQueueOptions
{
	[Token(Token = "0x170008C4")]
	[field: Token(Token = "0x400178E")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022FB")]
		[Address(RVA = "0x1BCFDA0", Offset = "0x1BCBDA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022FC")]
		[Address(RVA = "0x1BCFDA8", Offset = "0x1BCBDA8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008C5")]
	[field: Token(Token = "0x400178F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId RemoteUserId
	{
		[Token(Token = "0x60022FD")]
		[Address(RVA = "0x1BCFDB0", Offset = "0x1BCBDB0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022FE")]
		[Address(RVA = "0x1BCFDB8", Offset = "0x1BCBDB8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008C6")]
	[field: Token(Token = "0x4001790")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022FF")]
		[Address(RVA = "0x1BCFDC0", Offset = "0x1BCBDC0", Length = "0x14")]
		readonly get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.ClearPacketQueueOptions)+30]
			_ = 0;
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.ClearPacketQueueOptions)+20]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002300")]
		[Address(RVA = "0x1BCFDD4", Offset = "0x1BCBDD4", Length = "0x24")]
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
