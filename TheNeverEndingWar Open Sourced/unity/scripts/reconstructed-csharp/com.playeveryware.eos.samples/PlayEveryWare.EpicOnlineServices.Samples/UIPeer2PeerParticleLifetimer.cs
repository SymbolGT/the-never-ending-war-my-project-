using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BE")]
public class UIPeer2PeerParticleLifetimer : MonoBehaviour
{
	[Token(Token = "0x40003CC")]
	private const float LifeTimeSeconds = 5f;

	[Token(Token = "0x40003CD")]
	[FieldOffset(Offset = "0x20")]
	private float timer;

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x1C4F07C", Offset = "0x1C4B07C", Length = "0xA4")]
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		if (!((double)(timer += deltaTime) < 5.0))
		{
			GameObject obj = gameObject;
			Object.Destroy(obj);
		}
	}

	[Token(Token = "0x6000511")]
	[Address(RVA = "0x1C4F120", Offset = "0x1C4B120", Length = "0x8")]
	public UIPeer2PeerParticleLifetimer()
	{
	}
}
