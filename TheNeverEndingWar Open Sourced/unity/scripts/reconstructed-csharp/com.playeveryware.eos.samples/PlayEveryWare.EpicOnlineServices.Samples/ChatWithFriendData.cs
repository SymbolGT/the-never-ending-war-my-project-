using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000032")]
public struct ChatWithFriendData
{
	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x0")]
	public Queue<ChatEntry> ChatLines;

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x8")]
	public ProductUserId FriendId;

	[Token(Token = "0x600016D")]
	[Address(RVA = "0x1C0CE6C", Offset = "0x1C08E6C", Length = "0x90")]
	public unsafe ChatWithFriendData(ProductUserId FriendId)
	{
		// not recovered: Unmanaged memory load: [3CE3120]
		object obj = 0;
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		obj2 = FriendId;
		// not recovered: Method not found @1833880
		Queue<ChatEntry> chatLines = new Queue<ChatEntry>();
		ChatLines = chatLines;
		// not recovered: Method not found @1833880
	}
}
