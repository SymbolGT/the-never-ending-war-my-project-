using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000147")]
public class NetSyncVoipAttenuationValueList : DeserializableList<NetSyncVoipAttenuationValue>
{
	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x2F96D34", Offset = "0x2F92D34", Length = "0x48")]
	public NetSyncVoipAttenuationValueList()
	{
		// not recovered: Unmanaged memory load: [3CFBA10]
		object obj = 0;
		// not recovered: Method not found @257F388
	}
}
