using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000085")]
public class ForceAspectRatio : MonoBehaviour
{
	[Tooltip("Aspect ratio to force window to")]
	[Token(Token = "0x4000249")]
	[FieldOffset(Offset = "0x20")]
	public float TargetAspectRatio;

	[Tooltip("Delay between window resize and aspect ratio adjustment, in seconds")]
	[Token(Token = "0x400024A")]
	[FieldOffset(Offset = "0x24")]
	public float AdjustmentDelay;

	[Token(Token = "0x400024B")]
	[FieldOffset(Offset = "0x28")]
	private int lastScreenWidth;

	[Token(Token = "0x400024C")]
	[FieldOffset(Offset = "0x2C")]
	private int lastScreenHeight;

	[Token(Token = "0x400024D")]
	[FieldOffset(Offset = "0x30")]
	private int lastCorrectedScreenWidth;

	[Token(Token = "0x400024E")]
	[FieldOffset(Offset = "0x34")]
	private int lastCorrectedScreenHeight;

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1C33058", Offset = "0x1C2F058", Length = "0x28")]
	private void Start()
	{
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x1C33080", Offset = "0x1C2F080", Length = "0xA4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x1C33124", Offset = "0x1C2F124", Length = "0x18C")]
	private void AdjustResolution()
	{
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x1C332B0", Offset = "0x1C2F2B0", Length = "0x14")]
	public ForceAspectRatio()
	{
	}
}
