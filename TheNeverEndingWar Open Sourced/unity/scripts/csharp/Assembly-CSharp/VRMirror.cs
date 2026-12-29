using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(Renderer))]
[Token(Token = "0x2000141")]
public class VRMirror : MonoBehaviour
{
	[Token(Token = "0x4000AB3")]
	[FieldOffset(Offset = "0x20")]
	public Transform viewer;

	[Token(Token = "0x4000AB4")]
	[FieldOffset(Offset = "0x28")]
	public int resolution;

	[Token(Token = "0x4000AB5")]
	[FieldOffset(Offset = "0x2C")]
	public int antiAliasing;

	[Token(Token = "0x4000AB6")]
	[FieldOffset(Offset = "0x30")]
	public float maxViewDistance;

	[Token(Token = "0x4000AB7")]
	[FieldOffset(Offset = "0x34")]
	public float farClip;

	[Token(Token = "0x4000AB8")]
	[FieldOffset(Offset = "0x38")]
	public bool renderShadows;

	[Token(Token = "0x4000AB9")]
	[FieldOffset(Offset = "0x3C")]
	public LayerMask reflectLayers;

	[Token(Token = "0x4000ABA")]
	[FieldOffset(Offset = "0x40")]
	private Camera _0024fddsvE;

	[Token(Token = "0x4000ABB")]
	[FieldOffset(Offset = "0x48")]
	private RenderTexture _0024MQvUQP;

	[Token(Token = "0x4000ABC")]
	[FieldOffset(Offset = "0x50")]
	private Renderer _0024LMBgMN;

	[Token(Token = "0x4000ABD")]
	[FieldOffset(Offset = "0x58")]
	private Material _0024ntroUS;

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x1B0B0FC", Offset = "0x1B070FC", Length = "0x4D0")]
	private void Start()
	{
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x1B0B5CC", Offset = "0x1B075CC", Length = "0x71C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x1B0BCE8", Offset = "0x1B07CE8", Length = "0xA8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x1B0BD90", Offset = "0x1B07D90", Length = "0x40")]
	public VRMirror()
	{
	}
}
