using System;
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
		// not recovered: Unmanaged memory load: [3CE4490]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		DeviceOrientation deviceOrientation = Input.deviceOrientation;
		orientation = deviceOrientation;
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x1C34B14", Offset = "0x1C30B14", Length = "0xD4")]
	private void Update()
	{
		while (true)
		{
			DeviceOrientation deviceOrientation = Input.deviceOrientation;
			bool flag = deviceOrientation < DeviceOrientation.FaceDown;
			object obj = !flag;
			object obj2 = deviceOrientation - 6;
			bool flag2 = obj2 == null;
			object obj3 = !flag2;
			object obj4 = obj & obj3;
			if (obj4 == null)
			{
				object obj5 = 1 << (int)deviceOrientation;
				object obj6 = obj5 & 0x61;
				if (obj6 != null)
				{
					break;
				}
			}
			DeviceOrientation deviceOrientation2 = Input.deviceOrientation;
			if (orientation == deviceOrientation2)
			{
				break;
			}
			DeviceOrientation deviceOrientation3 = Input.deviceOrientation;
			// not recovered: Unmanaged memory load: [3CE4490]
			object obj7 = 0;
			orientation = deviceOrientation3;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v138 @ X8_v7+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v8+8]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v8+8]
			if ((nint)0 == 0)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v101 @ X8_v9+40]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v9+28]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v9+18]
			object obj13 = 0;
			// not recovered: Indirect jump: v109 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x1C34BE8", Offset = "0x1C30BE8", Length = "0x8")]
	public UIScreenRotationEventController()
	{
	}
}
