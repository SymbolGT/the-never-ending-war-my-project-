using System.Collections;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006E")]
public interface IEOSCoroutineOwner
{
	[Token(Token = "0x600021F")]
	void StartCoroutine(IEnumerator routine);
}
