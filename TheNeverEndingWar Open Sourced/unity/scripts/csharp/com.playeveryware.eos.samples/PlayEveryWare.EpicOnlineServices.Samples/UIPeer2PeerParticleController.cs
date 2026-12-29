using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BD")]
public class UIPeer2PeerParticleController : MonoBehaviour
{
	[Token(Token = "0x40003C9")]
	[FieldOffset(Offset = "0x20")]
	public GameObject clickParticles;

	[Token(Token = "0x40003CA")]
	[FieldOffset(Offset = "0x28")]
	public Canvas rootCanvas;

	[Token(Token = "0x40003CB")]
	[FieldOffset(Offset = "0x30")]
	private RectTransform canvasRect;

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x1C4EE78", Offset = "0x1C4AE78", Length = "0x60")]
	private void Awake()
	{
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x1C4EED8", Offset = "0x1C4AED8", Length = "0x19C")]
	public void SpawnParticles(float xPos, float yPos)
	{
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1C4F074", Offset = "0x1C4B074", Length = "0x8")]
	public UIPeer2PeerParticleController()
	{
	}
}
