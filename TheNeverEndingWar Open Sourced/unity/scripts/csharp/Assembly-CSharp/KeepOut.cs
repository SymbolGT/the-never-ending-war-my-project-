using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001BA")]
public class KeepOut : MonoBehaviour
{
	[Token(Token = "0x40012E8")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x40012E9")]
	[FieldOffset(Offset = "0x24")]
	public Vector3 size;

	[Token(Token = "0x40012EA")]
	[FieldOffset(Offset = "0x30")]
	public float behind;

	[Token(Token = "0x40012EB")]
	private static readonly List<KeepOut> _0024bCwwFl;

	[Token(Token = "0x6000EC8")]
	[Address(RVA = "0x19E6FD0", Offset = "0x19E2FD0", Length = "0xDC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000EC9")]
	[Address(RVA = "0x19E70AC", Offset = "0x19E30AC", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000ECA")]
	[Address(RVA = "0x19E712C", Offset = "0x19E312C", Length = "0x250")]
	public static bool _0024lyJEQS(int _1, Vector3 _2, out Vector3 _3)
	{
		_3 = default;
		return false;
	}

	[Token(Token = "0x6000ECB")]
	[Address(RVA = "0x19E737C", Offset = "0x19E337C", Length = "0x394")]
	public static bool _0024GpYhQV(Vector3 _1, Quaternion _2, Bounds _3, out Vector3 _4)
	{
		_4 = default;
		return false;
	}

	[Token(Token = "0x6000ECC")]
	[Address(RVA = "0x19E7710", Offset = "0x19E3710", Length = "0xD0")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000ECD")]
	[Address(RVA = "0x19E77E0", Offset = "0x19E37E0", Length = "0x14")]
	public KeepOut()
	{
	}
}
