using System;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

[DefaultExecutionOrder(-200)]
[Token(Token = "0x200013F")]
public class Turning : MonoBehaviour
{
	[Token(Token = "0x2000140")]
	public enum Mode
	{
		[Token(Token = "0x4000AB0")]
		Snap,
		[Token(Token = "0x4000AB1")]
		Smooth,
		[Token(Token = "0x4000AB2")]
		Off
	}

	[Token(Token = "0x4000AA0")]
	private const string _0024MQsgpe = "turn_mode";

	[Token(Token = "0x4000AA1")]
	private const string _0024iXTgrA = "turn_rate";

	[Token(Token = "0x4000AA2")]
	public const float _0024AFHhvX = 45f;

	[Token(Token = "0x4000AA3")]
	public const float _0024YFuqXG = 210f;

	[Token(Token = "0x4000AA4")]
	[FieldOffset(Offset = "0x20")]
	public float flickOn;

	[Token(Token = "0x4000AA5")]
	[FieldOffset(Offset = "0x24")]
	public float flickOff;

	[Token(Token = "0x4000AA6")]
	[FieldOffset(Offset = "0x28")]
	public float deadzone;

	[Token(Token = "0x4000AA7")]
	[FieldOffset(Offset = "0x2C")]
	public float maxVertical;

	[Token(Token = "0x4000AA8")]
	[FieldOffset(Offset = "0x30")]
	public float snapCooldown = 0.12f;

	[Token(Token = "0x4000AA9")]
	[FieldOffset(Offset = "0x34")]
	private bool _0024RACJsp;

	[Token(Token = "0x4000AAA")]
	[FieldOffset(Offset = "0x38")]
	private float _0024EhZFTf;

	[Token(Token = "0x4000AAB")]
	[FieldOffset(Offset = "0x3C")]
	private Mode _0024vyBVrE;

	[Token(Token = "0x4000AAC")]
	[FieldOffset(Offset = "0x40")]
	private float _0024PRQVSc;

	[Token(Token = "0x4000AAD")]
	[FieldOffset(Offset = "0x44")]
	private float _0024oSFSZA;

	[Token(Token = "0x4000AAE")]
	[FieldOffset(Offset = "0x48")]
	private InputDevice _0024PPFnpZ;

	[Token(Token = "0x1700011E")]
	public static Mode _0024ZMneaX
	{
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x1B0AA44", Offset = "0x1B06A44", Length = "0x5C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB700]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 0);
			object obj = num - 2;
			bool flag = (nint)obj < 0;
			int num2 = num ^ 2;
			int num3 = num ^ obj;
			int num4 = num2 & num3;
			bool flag2 = num4 < 0;
			bool flag3 = flag == flag2;
			object obj2 = !flag3;
			object obj3 = ~obj2;
			int num5 = ((obj3 != null) ? 2 : num);
			int num6 = ~num5;
			return (Mode)(num5 & num6);
		}
		[Token(Token = "0x60008B1")]
		[Address(RVA = "0x1B0AAA0", Offset = "0x1B06AA0", Length = "0x54")]
		set
		{
			// not recovered: Unmanaged memory load: [3CDB700]
			object key = 0;
			PlayerPrefs.SetInt((string)key, (int)value);
			PlayerPrefs.Save();
		}
	}

	[Token(Token = "0x1700011F")]
	public static float _0024TuhcKq
	{
		[Token(Token = "0x60008B2")]
		[Address(RVA = "0x1B0AAF4", Offset = "0x1B06AF4", Length = "0x4C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB708]
			object key = 0;
			return PlayerPrefs.GetFloat((string)key, 210f);
		}
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0x1B0AB40", Offset = "0x1B06B40", Length = "0x70")]
		set
		{
			// not recovered: Unmanaged memory load: [3CDB708]
			object key = 0;
			bool flag = value < 1.1190927E+09f;
			float value2 = 1.1190927E+09f;
			if (!flag)
			{
				float num = value - 1.13587E+09f;
				bool flag2 = num < 0f;
				bool flag3 = num == 0f;
				object obj = value ^ 0x43B40000;
				object obj2 = value ^ num;
				object obj3 = obj & obj2;
				bool flag4 = (nint)obj3 < 0;
				bool flag5 = flag2 == flag4;
				object obj4 = !flag5;
				object obj5 = obj4 | flag3;
				object obj6 = ~obj5;
				value2 = ((obj6 != null) ? 1.13587E+09f : value);
			}
			PlayerPrefs.SetFloat((string)key, value2);
			PlayerPrefs.Save();
		}
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x1B0ABB0", Offset = "0x1B06BB0", Length = "0x20C")]
	public static string _0024TENVPB()
	{
		Mode mode = _0024ZMneaX;
		int num2 = default;
		string text;
		object obj3;
		object obj4;
		if (mode != Mode.Smooth)
		{
			bool flag = mode == Mode.Snap;
			object obj = !flag;
			if (obj == null)
			{
				// not recovered: Method not found @3AE3D50
				// not recovered: Unmanaged memory load: [A1C820]
				if (0.0 == 0.5)
				{
					int num = num2 & 1;
					bool flag2 = num == 0;
					object obj2 = !flag2;
					if (obj2 != null)
					{
					}
				}
				text = num2.ToString();
				// not recovered: Unmanaged memory load: [3CDB710]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [3CDB718]
				obj4 = 0;
				goto IL_01e0;
			}
			// not recovered: Unmanaged memory load: [3CD4C40]
			return (string)0;
		}
		float num3 = _0024TuhcKq;
		// not recovered: Method not found @3AE3D50
		int num4;
		if (num3 < 0f)
		{
			if ((double)num3 == -0.5)
			{
				num4 = num2;
				goto IL_01ff;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num3 == 0.5)
			{
				num4 = num2;
				goto IL_01ff;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_023a;
		IL_01ff:
		int num5 = num4 & 1;
		bool flag3 = num5 == 0;
		object obj5 = !flag3;
		if (obj5 != null)
		{
		}
		goto IL_023a;
		IL_023a:
		text = num2.ToString();
		// not recovered: Unmanaged memory load: [3CDB728]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB720]
		obj4 = 0;
		goto IL_01e0;
		IL_01e0:
		return (string)obj3 + text + (string)obj4;
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x1B0ADBC", Offset = "0x1B06DBC", Length = "0x4")]
	private void OnEnable()
	{
		_0024nuqtXv();
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x1B0ADC0", Offset = "0x1B06DC0", Length = "0x34")]
	private void _0024nuqtXv()
	{
		Mode mode = _0024ZMneaX;
		_0024vyBVrE = mode;
		float num = _0024TuhcKq;
		_0024PRQVSc = num;
		float unscaledTime = Time.unscaledTime;
		float num2 = unscaledTime + 0.5f;
		_0024oSFSZA = num2;
	}

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x1B0ADF4", Offset = "0x1B06DF4", Length = "0x2BC")]
	private unsafe void Update()
	{
		float unscaledTime = Time.unscaledTime;
		if (!(unscaledTime < _0024oSFSZA))
		{
			_0024nuqtXv();
		}
		if (_0024vyBVrE != Mode.Off)
		{
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v89 @ X8_v11+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			if ((bool)(UnityEngine.Object)obj3)
			{
				// not recovered: Unmanaged memory load: [v93 @ X20_v6 (UnityEngine.Object)+102]
				bool flag = (nint)0 == 0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v93 @ X20_v6 (UnityEngine.Object)+103]
					bool flag2 = (nint)0 == 0;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						bool flag3 = TeleportFade._0024ZMneaX;
						bool flag4 = !flag3;
						object obj7 = !flag4;
						if (obj7 == null)
						{
							InputDevice inputDevice = (InputDevice)(this + 72);
							bool isValid = ((InputDevice*)inputDevice)->isValid;
							bool flag5 = !isValid;
							object obj8 = !flag5;
							if (obj8 == null)
							{
								InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
								_0024PPFnpZ = deviceAtXRNode;
								_ = 0;
							}
							InputDevice inputDevice2 = (InputDevice)(this + 72);
							if (((InputDevice*)inputDevice2)->isValid)
							{
								// not recovered: Unmanaged memory load: [3CD4B50]
								object obj9 = 0;
								object obj10 = obj9;
								// not recovered: Unmanaged memory load: [v342 @ X0_v20+98]
								object obj11 = 0;
								InputDevice inputDevice3 = (InputDevice)(this + 72);
								// not recovered: Unmanaged memory load: [v149 @ X8_v17+88]
								if (((InputDevice*)inputDevice3)->TryGetFeatureValue((InputFeatureUsage<Vector2>)0, out var value))
								{
									// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
									double num7;
									if (_0024vyBVrE != Mode.Snap)
									{
										_0024RACJsp = true;
										if (unscaledTime < deadzone)
										{
											return;
										}
										float num = unscaledTime - deadzone;
										double num2 = 1.0 - (double)deadzone;
										float num3 = num / (float)num2;
										bool flag6 = num3 < 0f;
										double num4 = 0.0;
										if (!flag6)
										{
											bool flag7 = !((double)num3 > 1.0);
											num4 = num3;
											if (!flag7)
											{
												num4 = 1.0;
											}
										}
										float deltaTime = Time.deltaTime;
										double num5 = 0.0 - num4;
										bool flag8 = value < (object)0;
										object obj12 = value ^ value;
										object obj13 = value & obj12;
										bool flag9 = (nint)obj13 < 0;
										bool flag10 = flag8 == flag9;
										object obj14 = !flag10;
										object obj15 = ~obj14;
										if (obj15 != null)
										{
											num5 = num4;
										}
										double num6 = num5 * (double)_0024PRQVSc;
										num7 = num6 * (double)deltaTime;
										double num8 = 1.0;
									}
									else
									{
										if (unscaledTime < flickOff)
										{
											goto IL_02ff;
										}
										if (~(_0024RACJsp ? 1u : 0u) != 0 || unscaledTime < flickOn)
										{
											return;
										}
										// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
										object obj16 = default;
										if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)maxVertical))
										{
											return;
										}
										float unscaledTime2 = Time.unscaledTime;
										if (unscaledTime2 < _0024EhZFTf)
										{
											return;
										}
										_0024RACJsp = false;
										float unscaledTime3 = Time.unscaledTime;
										bool flag11 = value < (object)0;
										object obj17 = value ^ value;
										object obj18 = value & obj17;
										bool flag12 = (nint)obj18 < 0;
										float num9 = unscaledTime3 + snapCooldown;
										bool flag13 = flag11 == flag12;
										object obj19 = !flag13;
										object obj20 = ~obj19;
										num7 = ((obj20 != null) ? 1110704128.0 : 3258187776.0);
										_0024EhZFTf = num9;
										double num8 = 3258187776.0;
										double num6 = 1110704128.0;
									}
									((Player)obj3)._0024twLbfk((float)num7);
									// not recovered: Method not found @1963E98
									UnityEngine.Object obj21 = default;
									if ((bool)obj21)
									{
										// not recovered: Method not found @1963E98
										GunHands gunHands = default;
										gunHands._0024YkbEYi((float)num7);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_02ff;
		IL_02ff:
		_0024RACJsp = true;
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x1B0B0B0", Offset = "0x1B070B0", Length = "0x24")]
	public static void _0024BcfdfY(int _1)
	{
		float num = _0024TuhcKq;
		double num2 = (double)_1 * 30.0;
		float _2 = (float)num2 + num;
		_0024TuhcKq = _2;
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x1B0B0D4", Offset = "0x1B070D4", Length = "0x28")]
	public Turning()
	{
		// not recovered: Unmanaged memory load: [A20850]
		flickOn = 0f;
		_0024RACJsp = true;
		base._002Ector();
	}
}
