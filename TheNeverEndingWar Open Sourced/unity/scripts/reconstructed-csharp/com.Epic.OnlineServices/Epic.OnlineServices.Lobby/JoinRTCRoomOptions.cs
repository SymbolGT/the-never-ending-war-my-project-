using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200041A")]
public struct JoinRTCRoomOptions
{
	[Token(Token = "0x17000430")]
	[field: Token(Token = "0x4000BC9")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x6001245")]
		[Address(RVA = "0x1B861FC", Offset = "0x1B821FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001246")]
		[Address(RVA = "0x1B86204", Offset = "0x1B82204", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000431")]
	[field: Token(Token = "0x4000BCA")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001247")]
		[Address(RVA = "0x1B8620C", Offset = "0x1B8220C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001248")]
		[Address(RVA = "0x1B86214", Offset = "0x1B82214", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000432")]
	[field: Token(Token = "0x4000BCB")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe LocalRTCOptions? LocalRTCOptions
	{
		[CompilerGenerated]
		[Token(Token = "0x6001249")]
		[Address(RVA = "0x1B8621C", Offset = "0x1B8221C", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.JoinRTCRoomOptions)+20]
			_ = 0;
			return (LocalRTCOptions?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600124A")]
		[Address(RVA = "0x1B86230", Offset = "0x1B82230", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Lobby.LocalRTCOptions>)+10]
			_ = 0;
			field = value;
		}
	}
}
