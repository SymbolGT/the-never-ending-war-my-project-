using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform.BuildingBlocks;

[Token(Token = "0x2000162")]
public class EntitlementCheck : MonoBehaviour
{
	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0x20")]
	public bool quitAppOnNotEntitled;

	[CompilerGenerated]
	[Token(Token = "0x4000415")]
	[FieldOffset(Offset = "0x28")]
	private Action m_UserFailedEntitlementCheck;

	[CompilerGenerated]
	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x30")]
	private Action m_UserPassedEntitlementCheck;

	[Token(Token = "0x14000001")]
	public event Action UserFailedEntitlementCheck
	{
		[CompilerGenerated]
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x2F97B18", Offset = "0x2F93B18", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x2F97BC8", Offset = "0x2F93BC8", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x14000002")]
	public event Action UserPassedEntitlementCheck
	{
		[CompilerGenerated]
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x2F97C78", Offset = "0x2F93C78", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x2F97D28", Offset = "0x2F93D28", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x2F97DD8", Offset = "0x2F93DD8", Length = "0x88")]
	private void Start()
	{
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x2F97E60", Offset = "0x2F93E60", Length = "0x208")]
	public void PerformUserEntitlementCheck()
	{
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x2F98068", Offset = "0x2F94068", Length = "0x264")]
	public void PlatformInitializeCallback(Message<PlatformInitialize> msg)
	{
	}

	[Token(Token = "0x60006AE")]
	[Address(RVA = "0x2F982CC", Offset = "0x2F942CC", Length = "0xE0")]
	private void EntitlementCheckCallback(Message msg)
	{
	}

	[Token(Token = "0x60006AF")]
	[Address(RVA = "0x2F983AC", Offset = "0x2F943AC", Length = "0x94")]
	private void QuitAppOnFailure()
	{
	}

	[Token(Token = "0x60006B0")]
	[Address(RVA = "0x2F98440", Offset = "0x2F94440", Length = "0x8")]
	public EntitlementCheck()
	{
	}
}
