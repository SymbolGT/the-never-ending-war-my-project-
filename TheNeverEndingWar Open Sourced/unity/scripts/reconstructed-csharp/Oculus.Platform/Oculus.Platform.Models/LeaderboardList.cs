using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000135")]
public class LeaderboardList : DeserializableList<Leaderboard>
{
	[Token(Token = "0x6000584")]
	[Address(RVA = "0x2F96248", Offset = "0x2F92248", Length = "0x48")]
	public LeaderboardList()
	{
		// not recovered: Unmanaged memory load: [3CFB9F0]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
