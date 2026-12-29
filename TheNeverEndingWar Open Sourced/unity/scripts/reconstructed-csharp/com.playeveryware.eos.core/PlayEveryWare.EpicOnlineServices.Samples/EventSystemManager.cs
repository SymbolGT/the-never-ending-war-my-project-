using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200008B")]
public class EventSystemManager : MonoBehaviour
{
	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0x20")]
	public GameObject inputSystemPrefab;

	[Token(Token = "0x400015C")]
	[FieldOffset(Offset = "0x28")]
	public GameObject inputManagerPrefab;

	[Token(Token = "0x6000291")]
	[Address(RVA = "0x1BE9B94", Offset = "0x1BE5B94", Length = "0x90")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5EF8]
		object obj = 0;
		Transform transform = base.transform;
		// not recovered: Method not found @1F3AE00
	}

	[Token(Token = "0x6000292")]
	[Address(RVA = "0x1BE9C24", Offset = "0x1BE5C24", Length = "0x8")]
	public EventSystemManager()
	{
	}
}
