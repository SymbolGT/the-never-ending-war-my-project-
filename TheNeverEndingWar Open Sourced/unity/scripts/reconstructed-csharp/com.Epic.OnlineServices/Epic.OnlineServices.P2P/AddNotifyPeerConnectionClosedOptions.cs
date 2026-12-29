using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200085D")]
public struct AddNotifyPeerConnectionClosedOptions
{
	[Token(Token = "0x170008BC")]
	[field: Token(Token = "0x400177A")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60022E3")]
		[Address(RVA = "0x1BCFAD0", Offset = "0x1BCBAD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60022E4")]
		[Address(RVA = "0x1BCFAD8", Offset = "0x1BCBAD8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008BD")]
	[field: Token(Token = "0x400177B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe SocketId? SocketId
	{
		[CompilerGenerated]
		[Token(Token = "0x60022E5")]
		[Address(RVA = "0x1BCFAE0", Offset = "0x1BCBAE0", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionClosedOptions)+18]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.P2P.AddNotifyPeerConnectionClosedOptions)+28]
			_ = 0;
			return (SocketId?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60022E6")]
		[Address(RVA = "0x1BCFAF8", Offset = "0x1BCBAF8", Length = "0x28")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.P2P.SocketId>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
