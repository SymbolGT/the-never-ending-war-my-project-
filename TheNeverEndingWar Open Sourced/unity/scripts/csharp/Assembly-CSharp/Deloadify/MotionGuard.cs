using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200027D")]
public class MotionGuard : MonoBehaviour
{
	[Token(Token = "0x40018BE")]
	private const float Step = 0.1f;

	[Token(Token = "0x40018BF")]
	private const int ClipSize = 60;

	[Header("Speed")]
	[Token(Token = "0x40018C0")]
	[FieldOffset(Offset = "0x20")]
	public Transform tracked;

	[Token(Token = "0x40018C1")]
	[FieldOffset(Offset = "0x28")]
	public float maxSpeed;

	[Token(Token = "0x40018C2")]
	[FieldOffset(Offset = "0x2C")]
	public int hitsToReport;

	[Token(Token = "0x40018C3")]
	[FieldOffset(Offset = "0x30")]
	public float hitSeconds;

	[Header("Teleport")]
	[Token(Token = "0x40018C4")]
	[FieldOffset(Offset = "0x34")]
	public float maxJump;

	[Token(Token = "0x40018C5")]
	[FieldOffset(Offset = "0x38")]
	public int jumpsToReport;

	[Token(Token = "0x40018C6")]
	[FieldOffset(Offset = "0x3C")]
	public float jumpSeconds;

	[Token(Token = "0x40018C7")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] respawns;

	[Token(Token = "0x40018C8")]
	[FieldOffset(Offset = "0x48")]
	public float respawnRadius;

	[Header("Long arms (0 is off)")]
	[Token(Token = "0x40018C9")]
	[FieldOffset(Offset = "0x50")]
	public Transform head;

	[Token(Token = "0x40018CA")]
	[FieldOffset(Offset = "0x58")]
	public Transform leftHand;

	[Token(Token = "0x40018CB")]
	[FieldOffset(Offset = "0x60")]
	public Transform rightHand;

	[Token(Token = "0x40018CC")]
	[FieldOffset(Offset = "0x68")]
	public float maxReach;

	[Header("Fly and noclip (needs layers)")]
	[Token(Token = "0x40018CD")]
	[FieldOffset(Offset = "0x6C")]
	public LayerMask ground;

	[Token(Token = "0x40018CE")]
	[FieldOffset(Offset = "0x70")]
	public float maxHeight;

	[Token(Token = "0x40018CF")]
	[FieldOffset(Offset = "0x74")]
	public float maxAirSeconds;

	[Token(Token = "0x40018D0")]
	[FieldOffset(Offset = "0x78")]
	public LayerMask walls;

	[Token(Token = "0x40018D1")]
	private static readonly Dictionary<string, MotionGuard> players;

	[Token(Token = "0x40018D2")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<Vector4> path;

	[Token(Token = "0x40018D3")]
	[FieldOffset(Offset = "0x88")]
	private readonly Tally speeding;

	[Token(Token = "0x40018D4")]
	[FieldOffset(Offset = "0x90")]
	private readonly Tally jumping;

	[Token(Token = "0x40018D5")]
	[FieldOffset(Offset = "0x98")]
	private readonly Tally reaching;

	[Token(Token = "0x40018D6")]
	[FieldOffset(Offset = "0xA0")]
	private readonly Tally flying;

	[Token(Token = "0x40018D7")]
	[FieldOffset(Offset = "0xA8")]
	private readonly Tally clipping;

	[Token(Token = "0x40018D8")]
	[FieldOffset(Offset = "0xB0")]
	private string playerId;

	[Token(Token = "0x40018D9")]
	[FieldOffset(Offset = "0xB8")]
	private Vector3 last;

	[Token(Token = "0x40018DA")]
	[FieldOffset(Offset = "0xC4")]
	private float lastTime;

	[Token(Token = "0x40018DB")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 secondStart;

	[Token(Token = "0x40018DC")]
	[FieldOffset(Offset = "0xD4")]
	private float secondTime;

	[Token(Token = "0x40018DD")]
	[FieldOffset(Offset = "0xD8")]
	private float moved;

	[Token(Token = "0x40018DE")]
	[FieldOffset(Offset = "0xDC")]
	private float airTime;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600137A")]
	[Address(RVA = "0x1A7D6B8", Offset = "0x1A796B8", Length = "0x64")]
	private static void Clear()
	{
	}

	[Token(Token = "0x600137B")]
	[Address(RVA = "0x1A7D71C", Offset = "0x1A7971C", Length = "0xF0")]
	internal static Transform Find(string _1)
	{
		return null;
	}

	[Token(Token = "0x600137C")]
	[Address(RVA = "0x1A7D80C", Offset = "0x1A7980C", Length = "0xD0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600137D")]
	[Address(RVA = "0x1A7D8DC", Offset = "0x1A798DC", Length = "0x120")]
	public void Watch(string _1)
	{
	}

	[Token(Token = "0x600137E")]
	[Address(RVA = "0x1A7D9FC", Offset = "0x1A799FC", Length = "0x104")]
	private void Forget()
	{
	}

	[Token(Token = "0x600137F")]
	[Address(RVA = "0x1A7DB48", Offset = "0x1A79B48", Length = "0x4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001380")]
	[Address(RVA = "0x1A7DB00", Offset = "0x1A79B00", Length = "0x48")]
	private void Restart()
	{
	}

	[Token(Token = "0x6001381")]
	[Address(RVA = "0x1A7DB4C", Offset = "0x1A79B4C", Length = "0x390")]
	private void Update()
	{
	}

	[Token(Token = "0x6001382")]
	[Address(RVA = "0x1A7DEDC", Offset = "0x1A79EDC", Length = "0x188")]
	private bool IsRespawn(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6001383")]
	[Address(RVA = "0x1A7E59C", Offset = "0x1A7A59C", Length = "0x214")]
	private void CheckSpeed(Vector3 _1)
	{
	}

	[Token(Token = "0x6001384")]
	[Address(RVA = "0x1A7E474", Offset = "0x1A7A474", Length = "0x128")]
	private void CheckReach()
	{
	}

	[Token(Token = "0x6001385")]
	[Address(RVA = "0x1A7E7B0", Offset = "0x1A7A7B0", Length = "0x134")]
	private bool IsLong(Transform _1)
	{
		return false;
	}

	[Token(Token = "0x6001386")]
	[Address(RVA = "0x1A7E2C0", Offset = "0x1A7A2C0", Length = "0x1B4")]
	private void CheckAir(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x6001387")]
	[Address(RVA = "0x1A7E16C", Offset = "0x1A7A16C", Length = "0x154")]
	private void CheckWalls(Vector3 _1)
	{
	}

	[Token(Token = "0x6001388")]
	[Address(RVA = "0x1A7E0BC", Offset = "0x1A7A0BC", Length = "0xB0")]
	private void Report(string _1)
	{
	}

	[Token(Token = "0x6001389")]
	[Address(RVA = "0x1A7E8E4", Offset = "0x1A7A8E4", Length = "0x1C4")]
	private float[] GetClip()
	{
		return null;
	}

	[Token(Token = "0x600138A")]
	[Address(RVA = "0x1A7EAA8", Offset = "0x1A7AAA8", Length = "0xA8")]
	private static float Round(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x600138B")]
	[Address(RVA = "0x1A7EB50", Offset = "0x1A7AB50", Length = "0x21C")]
	public MotionGuard()
	{
	}
}
