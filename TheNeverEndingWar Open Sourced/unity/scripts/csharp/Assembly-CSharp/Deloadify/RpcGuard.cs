using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000287")]
public class RpcGuard : MonoBehaviour
{
	[Token(Token = "0x2000288")]
	private class Counter
	{
		[Token(Token = "0x4001900")]
		[FieldOffset(Offset = "0x10")]
		public float start;

		[Token(Token = "0x4001901")]
		[FieldOffset(Offset = "0x14")]
		public int count;

		[Token(Token = "0x60013B4")]
		[Address(RVA = "0x1A80A74", Offset = "0x1A7CA74", Length = "0x8")]
		public Counter()
		{
		}
	}

	[Token(Token = "0x40018FA")]
	[FieldOffset(Offset = "0x20")]
	public int maxEvents;

	[Token(Token = "0x40018FB")]
	private static readonly Dictionary<string, Counter> counters;

	[Token(Token = "0x40018FC")]
	private static readonly Dictionary<string, Tally> tallies;

	[Token(Token = "0x40018FD")]
	private static readonly HashSet<string> hidden;

	[Token(Token = "0x40018FE")]
	private static readonly HashSet<string> allowed;

	[Token(Token = "0x40018FF")]
	private static bool strict;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60013A5")]
	[Address(RVA = "0x1A8012C", Offset = "0x1A7C12C", Length = "0x80")]
	private static void Clear()
	{
	}

	[Token(Token = "0x60013A6")]
	[Address(RVA = "0x1A709F8", Offset = "0x1A6C9F8", Length = "0x8C")]
	internal static void Reset()
	{
	}

	[Token(Token = "0x60013A7")]
	[Address(RVA = "0x1A70884", Offset = "0x1A6C884", Length = "0x60")]
	internal static void Expect()
	{
	}

	[Token(Token = "0x60013A8")]
	[Address(RVA = "0x1A720AC", Offset = "0x1A6E0AC", Length = "0xB0")]
	internal static void Allow(string _1)
	{
	}

	[Token(Token = "0x60013A9")]
	[Address(RVA = "0x1A72B60", Offset = "0x1A6EB60", Length = "0x108")]
	internal static void Sort(string[] _1, string[] _2)
	{
	}

	[Token(Token = "0x60013AA")]
	[Address(RVA = "0x1A71F3C", Offset = "0x1A6DF3C", Length = "0x80")]
	internal static bool IsAllowed(string _1)
	{
		return false;
	}

	[Token(Token = "0x60013AB")]
	[Address(RVA = "0x1A801AC", Offset = "0x1A7C1AC", Length = "0x94")]
	internal static bool IsHidden(string _1)
	{
		return false;
	}

	[Token(Token = "0x60013AC")]
	[Address(RVA = "0x1A80240", Offset = "0x1A7C240", Length = "0x154")]
	public static bool Trusted(string _1)
	{
		return false;
	}

	[Token(Token = "0x60013AD")]
	[Address(RVA = "0x1A80394", Offset = "0x1A7C394", Length = "0x1D8")]
	public static bool Near(string _1, Vector3 _2, float _3)
	{
		return false;
	}

	[Token(Token = "0x60013AE")]
	[Address(RVA = "0x1A805E0", Offset = "0x1A7C5E0", Length = "0x94")]
	public static bool Rate(string _1, string _2, int _3)
	{
		return false;
	}

	[Token(Token = "0x60013AF")]
	[Address(RVA = "0x1A8056C", Offset = "0x1A7C56C", Length = "0x74")]
	public static bool Deny(string _1)
	{
		return false;
	}

	[Token(Token = "0x60013B0")]
	[Address(RVA = "0x1A80674", Offset = "0x1A7C674", Length = "0x194")]
	private static bool Count(string _1, string _2, int _3)
	{
		return false;
	}

	[Token(Token = "0x60013B1")]
	[Address(RVA = "0x1A80808", Offset = "0x1A7C808", Length = "0x26C")]
	private static void Blame(string _1, string _2)
	{
	}

	[Token(Token = "0x60013B2")]
	[Address(RVA = "0x1A80A7C", Offset = "0x1A7CA7C", Length = "0x10")]
	public RpcGuard()
	{
	}
}
