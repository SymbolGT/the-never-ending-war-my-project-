using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004ED")]
public struct CopyLeaderboardUserScoreByIndexOptions
{
	[Token(Token = "0x170004E7")]
	[field: Token(Token = "0x4000D8C")]
	[field: FieldOffset(Offset = "0x0")]
	public uint LeaderboardUserScoreIndex
	{
		[Token(Token = "0x600154E")]
		[Address(RVA = "0x1B95674", Offset = "0x1B91674", Length = "0x8")]
		get;
		[Token(Token = "0x600154F")]
		[Address(RVA = "0x1B9567C", Offset = "0x1B9167C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004E8")]
	[field: Token(Token = "0x4000D8D")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String StatName
	{
		[Token(Token = "0x6001550")]
		[Address(RVA = "0x1B95684", Offset = "0x1B91684", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001551")]
		[Address(RVA = "0x1B9568C", Offset = "0x1B9168C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
