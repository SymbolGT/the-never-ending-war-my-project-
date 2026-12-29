using System;
using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200008E")]
public class UIScreenRotationEventController : MonoBehaviour
{
	[Token(Token = "0x4000274")]
	private static UIScreenRotationEventController Instance;

	[Token(Token = "0x4000275")]
	public static Action<DeviceOrientation> OnScreenRotatated;

	[Token(Token = "0x4000276")]
	[FieldOffset(Offset = "0x20")]
	private DeviceOrientation orientation;

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x1C34A80", Offset = "0x1C30A80", Length = "0x94")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x1C34B14", Offset = "0x1C30B14", Length = "0xD4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x1C34BE8", Offset = "0x1C30BE8", Length = "0x8")]
	public UIScreenRotationEventController()
	{
	}
}
