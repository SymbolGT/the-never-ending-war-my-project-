using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200010C")]
public class RoomSight : MonoBehaviour
{
	[Token(Token = "0x400091A")]
	[FieldOffset(Offset = "0x20")]
	public Renderer[] things;

	[Token(Token = "0x400091B")]
	[FieldOffset(Offset = "0x28")]
	public TextAsset sight;

	[Token(Token = "0x400091C")]
	[FieldOffset(Offset = "0x30")]
	public MapVisibility map;

	[Token(Token = "0x400091D")]
	[FieldOffset(Offset = "0x38")]
	private byte[] _0024ZKHIiM;

	[Token(Token = "0x400091E")]
	[FieldOffset(Offset = "0x40")]
	private Vector2 _0024dRVEBr;

	[Token(Token = "0x400091F")]
	[FieldOffset(Offset = "0x48")]
	private float _0024AJGGWq;

	[Token(Token = "0x4000920")]
	[FieldOffset(Offset = "0x4C")]
	private int _0024GTwJdK;

	[Token(Token = "0x4000921")]
	[FieldOffset(Offset = "0x50")]
	private int _0024nkFrFH;

	[Token(Token = "0x4000922")]
	[FieldOffset(Offset = "0x54")]
	private int _0024IEcbQo;

	[Token(Token = "0x4000923")]
	[FieldOffset(Offset = "0x58")]
	private int _0024jWKMbC;

	[Token(Token = "0x4000924")]
	private const int _0024vLOAfE = 20;

	[Token(Token = "0x6000768")]
	[Address(RVA = "0x1AF002C", Offset = "0x1AEC02C", Length = "0x128")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000769")]
	[Address(RVA = "0x1AF0154", Offset = "0x1AEC154", Length = "0x8")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600076A")]
	[Address(RVA = "0x1AF02C4", Offset = "0x1AEC2C4", Length = "0xE4")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600076B")]
	[Address(RVA = "0x1AF03A8", Offset = "0x1AEC3A8", Length = "0x138")]
	private int _0024eUJaqJ(Vector3 _1)
	{
		return 0;
	}

	[Token(Token = "0x600076C")]
	[Address(RVA = "0x1AF015C", Offset = "0x1AEC15C", Length = "0x168")]
	private void _0024yzwmjp(int _1)
	{
	}

	[Token(Token = "0x600076D")]
	[Address(RVA = "0x1AF04E0", Offset = "0x1AEC4E0", Length = "0x10")]
	public RoomSight()
	{
	}
}
