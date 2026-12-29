using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001B9")]
public class Jumpscare : MonoBehaviour
{
	[Token(Token = "0x40012D4")]
	public const byte _0024NHxANv = 59;

	[Token(Token = "0x40012D5")]
	private const float _0024ghyaHj = 20f;

	[Token(Token = "0x40012D6")]
	private const float _0024zyxqko = 0.2f;

	[Token(Token = "0x40012D7")]
	private const float _0024fFEigE = 3f;

	[Token(Token = "0x40012D8")]
	private const float _0024WStGof = 1.2f;

	[Token(Token = "0x40012D9")]
	private const float _0024VNvpob = 3.4f;

	[Token(Token = "0x40012DA")]
	private const float _0024oBrIbk = 0.95f;

	[Token(Token = "0x40012DB")]
	private const float _0024tYomgm = 0.2f;

	[Token(Token = "0x40012DC")]
	private const float _0024ZiZuwC = 2.9f;

	[Token(Token = "0x40012DD")]
	private const float _0024RQhaET = 1.7f;

	[Token(Token = "0x40012DE")]
	private const float _0024fnJUed = 0.85f;

	[Token(Token = "0x40012DF")]
	private static readonly int _0024jvNWPG;

	[Token(Token = "0x40012E0")]
	private static readonly Dictionary<string, float> _0024SwvzDP;

	[Token(Token = "0x40012E1")]
	private static Jumpscare _0024rHrNcD;

	[Token(Token = "0x40012E2")]
	private static float _0024oaxvUx;

	[Token(Token = "0x40012E3")]
	[FieldOffset(Offset = "0x20")]
	private Transform _0024hckvQp;

	[Token(Token = "0x40012E4")]
	[FieldOffset(Offset = "0x28")]
	private Material _0024KwHKLH;

	[Token(Token = "0x40012E5")]
	[FieldOffset(Offset = "0x30")]
	private Material _0024YTTqcM;

	[Token(Token = "0x40012E6")]
	[FieldOffset(Offset = "0x38")]
	private AudioSource _0024bFHVph;

	[Token(Token = "0x40012E7")]
	[FieldOffset(Offset = "0x40")]
	private float _0024LeFXlX;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000EBD")]
	[Address(RVA = "0x19E5C18", Offset = "0x19E1C18", Length = "0x90")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD6E18]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v5+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v47 @ X8_v5+98]
		object obj6 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v7+98]
		object obj8 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000EBE")]
	[Address(RVA = "0x19E5CA8", Offset = "0x19E1CA8", Length = "0x380")]
	public static string _0024CnGSKj(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		if (!flag2)
		{
			if (obj3 == null)
			{
				goto IL_03fb;
			}
			RemotePlayer remotePlayer = ((PlayerNetwork)obj3)._0024AynqvE(_1);
			obj4 = remotePlayer;
		}
		string text2;
		string text3;
		if (_0024RcjOSv._0024RNniif)
		{
			if (!obj4)
			{
				goto IL_01ca;
			}
			if ((object)obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v109 @ X22_v6 (UnityEngine.Object)+B8]
				if ((nint)0 == 0)
				{
					goto IL_01ca;
				}
				Badge _3 = _0024bBlagq._0024YSajSS(_1);
				Badge _4 = _0024bBlagq._0024ZMneaX;
				if (_0024bBlagq._0024qmAVTv(_3, _4))
				{
					Badge _5 = _0024bBlagq._0024YSajSS(_1);
					string text = _0024bBlagq._0024pBjitE(_5);
					// not recovered: Unmanaged memory load: [3CD6E30]
					object obj5 = 0;
					return _2 + (string)obj5 + text;
				}
				// not recovered: Unmanaged memory load: [3CD6E18]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v359 @ X0_v30+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v181 @ X8_v22+8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD5110]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v181 @ X8_v22+8]
					if (((Dictionary<System.__Canon, float>)0).TryGetValue((System.__Canon)(object)_1, out var value))
					{
						float time = Time.time;
						float num = time - value;
						if ((double)num < 20.0)
						{
							// not recovered: Unmanaged memory load: [3CD6E48]
							object obj10 = 0;
							text2 = (string)obj10;
							text3 = _2;
							goto IL_0463;
						}
					}
					object obj11 = obj6;
					// not recovered: Unmanaged memory load: [v383 @ X8_v26+98]
					object obj12 = 0;
					float time2 = Time.time;
					// not recovered: Unmanaged memory load: [v178 @ X8_v27+8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD5128]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v178 @ X8_v27+8]
						((Dictionary<System.__Canon, float>)0)[(System.__Canon)(object)_1] = time2;
						_0024bBlagq._0024lUeiTJ(_1);
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj14 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						byte[] array = default;
						if (array != null)
						{
							if (array.Length == 0)
							{
								goto IL_0409;
							}
							array[0] = 59;
							if (obj3 != null)
							{
								((PlayerNetwork)obj3)._0024QVlDOa(_1, array, 1, true);
								// not recovered: Unmanaged memory load: [3CD6E40]
								object obj15 = 0;
								text3 = (string)obj15;
								text2 = _2;
								goto IL_0463;
							}
						}
					}
				}
			}
			goto IL_03fb;
		}
		// not recovered: Unmanaged memory load: [3CD6E38]
		return (string)0;
		IL_0463:
		return text3 + text2;
		IL_0409:
		return (string)(object)new IndexOutOfRangeException();
		IL_01ca:
		// not recovered: Unmanaged memory load: [3CD6E28]
		object obj16 = 0;
		return _2 + (string)obj16;
		IL_03fb:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0409;
	}

	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0x19E6028", Offset = "0x19E2028", Length = "0x174")]
	public static void _0024DCsqaw(string _1)
	{
		_0024wpUROy._0024VBvPCo(_1);
		Badge _2 = _0024bBlagq._0024YSajSS(_1);
		if (!_0024RcjOSv._0024ZQSKBR(_2))
		{
			return;
		}
		Badge _3 = _0024bBlagq._0024ZMneaX;
		Badge _4 = _0024bBlagq._0024YSajSS(_1);
		bool flag = _0024bBlagq._0024qmAVTv(_3, _4);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			float time = Time.time;
			// not recovered: Unmanaged memory load: [3CD6E18]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v121 @ X0_v21+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v127 @ X8_v8+18]
			if (!(time < 0f))
			{
				float time2 = Time.time;
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v184 @ X8_v9+98]
				object obj6 = 0;
				float num = time2 + 20f;
				float num2 = num + -2f;
				_0024ZQzLCc();
			}
		}
	}

	[Token(Token = "0x6000EC0")]
	[Address(RVA = "0x19E619C", Offset = "0x19E219C", Length = "0x164")]
	public static void _0024ZQzLCc()
	{
		// not recovered: Unmanaged memory load: [3CD6E18]
		object obj = 0;
		Camera main = Camera.main;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+10]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null && (bool)main)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			object obj6 = default;
			GameObject gameObject = new GameObject((string)obj6);
			// not recovered: Unmanaged memory load: [3CD6E60]
			obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD6E58]
			object obj7 = 0;
			// not recovered: Method not found @1E8AC94
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v137 @ X8_v13+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v137 @ X8_v13+98]
			object obj10 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v139 @ X8_v15+98]
			object obj12 = 0;
			Transform _ = main.transform;
			// not recovered: Unmanaged memory load: [v109 @ X8_v16+10]
			((Jumpscare)0)._0024vwdDFB(_);
		}
	}

	[Token(Token = "0x6000EC1")]
	[Address(RVA = "0x19E6300", Offset = "0x19E2300", Length = "0x3D0")]
	private void _0024vwdDFB(Transform _1)
	{
		Transform transform = base.transform;
		// not recovered: Unmanaged memory load: [3CD6E70]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD63B8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj3 = 0;
		transform.SetParent(_1, worldPositionStays: false);
		// not recovered: Method not found @1FC30BC
		Material material2 = default;
		Material material = new Material(material2);
		object obj4 = this + 40;
		obj4 = material;
		// not recovered: Method not found @1833880
		Material material3 = new Material(material2);
		material3.color = (Color)0;
		int renderQueue = material2.renderQueue;
		int renderQueue2 = renderQueue - 1;
		material3.renderQueue = renderQueue2;
		object obj5 = this + 48;
		obj5 = material3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6E68]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD6E80]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD4960]
		object _3 = 0;
		((Material)obj5).SetFloat((string)obj6, 10f);
		Material _4 = _0024YTTqcM;
		// not recovered: Unmanaged memory load: [A1D960]
		Transform transform2 = _0024CHgiDf((string)_2, _4, (Vector3)0, (Vector3)0);
		Material _5 = _0024KwHKLH;
		// not recovered: Unmanaged memory load: [A1DE28]
		Transform transform3 = _0024CHgiDf((string)_3, _5, (Vector3)0, (Vector3)0);
		object obj7 = this + 32;
		obj7 = transform3;
		// not recovered: Method not found @1833880
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD6E78]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CD65E0]
		object obj10 = 0;
		// not recovered: Method not found @1E8AC94
		object obj11 = this + 56;
		object obj12 = default;
		obj11 = obj12;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1FC30BC
		AudioClip clip = default;
		((AudioSource)obj11).clip = clip;
		((AudioSource)obj11).playOnAwake = false;
		((AudioSource)obj11).spatialBlend = 0f;
		((AudioSource)obj11).bypassListenerEffects = true;
		((AudioSource)obj11).bypassReverbZones = true;
		((AudioSource)obj11).priority = 0;
		object obj13 = obj11;
		// not recovered: Unmanaged memory load: [A1D990]
		((AudioSource)obj13).volume = 0f;
		AudioClip clip2 = ((AudioSource)obj11).clip;
		if ((bool)clip2)
		{
			((AudioSource)obj11).Play();
		}
		// not recovered: Unmanaged memory load: [A1DC98]
		GunHands._0024HuNPDX(0, 1f, 0f);
		// not recovered: Unmanaged memory load: [A1DC98]
		GunHands._0024HuNPDX(1, 1f, 0f);
		_0024XbAEnF();
	}

	[Token(Token = "0x6000EC2")]
	[Address(RVA = "0x19E66D0", Offset = "0x19E26D0", Length = "0x1E4")]
	private Transform _0024CHgiDf(string _1, Material _2, Vector3 _3, Vector3 _4)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj2 = default;
			UnityEngine.Object.DestroyImmediate(obj2);
			gameObject.name = _1;
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					transform.SetParent(parent, worldPositionStays: false);
					Transform transform2 = gameObject.transform;
					if ((object)transform2 != null)
					{
						transform2.localPosition = _3;
						Transform transform3 = gameObject.transform;
						if ((object)transform3 != null)
						{
							// not recovered: Unmanaged memory load: [3CD6E88]
							object obj3 = 0;
							transform3.localScale = _4;
							// not recovered: Method not found @1E8AD04
							Renderer renderer = default;
							if ((object)renderer != null)
							{
								renderer.sharedMaterial = _2;
								renderer.shadowCastingMode = ShadowCastingMode.Off;
								renderer.receiveShadows = false;
								renderer.lightProbeUsage = LightProbeUsage.Off;
								renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
								return gameObject.transform;
							}
						}
					}
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000EC3")]
	[Address(RVA = "0x19E6D6C", Offset = "0x19E2D6C", Length = "0xD0")]
	private void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num = (_0024LeFXlX += deltaTime);
		// not recovered: Unmanaged memory load: [A1DFE4]
		if (num < 0f || _0024bFHVph.isPlaying)
		{
			_0024XbAEnF();
			return;
		}
		GameObject obj = gameObject;
		UnityEngine.Object.Destroy(obj);
	}

	[Token(Token = "0x6000EC4")]
	[Address(RVA = "0x19E68B4", Offset = "0x19E28B4", Length = "0x4B8")]
	private unsafe void _0024XbAEnF()
	{
		double num = (double)_0024LeFXlX + -3.0;
		// not recovered: Unmanaged memory load: [A1D994]
		double num2 = 0.0;
		double num3 = num;
		// not recovered: Unmanaged memory load: [A1D994]
		double num4 = num3 / 0.0;
		bool flag = num4 < 0.0;
		double num5 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num4 > 1.0);
			num5 = num4;
			num2 = 1.0;
			if (!flag2)
			{
				num5 = 1.0;
				num2 = 1.0;
			}
		}
		bool flag3 = (object)_0024hckvQp == null;
		IntPtr intPtr = default;
		int num6 = (int)(nint)intPtr;
		double num15;
		int num18;
		object obj12 = default;
		object obj21 = default;
		object obj33;
		OutOfMemoryException ex3;
		double num14;
		NullReferenceException ex5;
		object obj39;
		object obj40;
		if (!flag3)
		{
			GameObject gameObject = _0024hckvQp.gameObject;
			bool flag4 = (object)gameObject == null;
			num6 = 0;
			if (!flag4)
			{
				double num7 = num5 + num5;
				double num8 = num5 * 3.0;
				double num9 = num5 * num7;
				double num10 = num5 * num8;
				double num11 = num5 * num9;
				double num12 = num10 - num11;
				double num13 = 1.0 - num12;
				num14 = num13 * 0.0;
				num4 = num12 + num14;
				num15 = 1.0 - num4;
				double num16 = num15;
				// not recovered: Unmanaged memory load: [A1DFD4]
				double num17 = num16 - 0.0;
				bool flag5 = num17 < 0.0;
				bool flag6 = num17 == 0.0;
				// not recovered: Unmanaged memory load: [A1DFD4]
				object obj = num15 ^ 0;
				object obj2 = num15 ^ num17;
				object obj3 = obj & obj2;
				bool flag7 = (nint)obj3 < 0;
				bool flag8 = flag5 == flag7;
				object obj4 = !flag6;
				object obj5 = flag8 & obj4;
				bool activeSelf = gameObject.activeSelf;
				bool flag9 = (nint)obj5 == (activeSelf ? 1 : 0);
				num18 = 0;
				if (flag9)
				{
					goto IL_084e;
				}
				Transform transform = base.transform;
				bool flag10 = (object)transform == null;
				num6 = 0;
				num2 = 1.0;
				if (!flag10)
				{
					IEnumerator enumerator = transform.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4D10]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					object obj7 = 0;
					bool flag11 = false;
					Component component = default;
					object obj24 = default;
					object obj25 = default;
					object obj32 = default;
					object obj41 = default;
					while (true)
					{
						if (enumerator == null)
						{
							goto IL_05d3;
						}
						nint num19 = (nint)enumerator;
						// not recovered: Unmanaged memory load: [v604 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v604 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_0311;
						}
						// not recovered: Unmanaged memory load: [v604 @ X8_v37 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj9 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v721 @ X10_v30-8]
							if (0 == (nint)obj6)
							{
								break;
							}
							obj8--;
							obj9 += 16;
							if ((nint)obj8 != 1)
							{
								continue;
							}
							goto IL_0311;
						}
						object obj10 = num19 + obj9;
						object obj11 = obj10 + 304;
						goto IL_0b86;
						IL_03fa:
						// not recovered: Method not found @186D9C8
						obj12 = 1;
						goto IL_0bfd;
						IL_0bfd:
						// not recovered: Unmanaged memory load: [v978 @ X0_v57+8]
						num6 = 0;
						// not recovered: Indirect call: [v978 @ X0_v57] (should have been resolved before IL gen)
						if ((object)component != null)
						{
							flag11 = (byte)(int)obj7 != 0;
							nint num20 = (nint)component;
							// not recovered: Unmanaged memory load: [v1002 @ X8_v43 (Il2CppClass<UnityEngine.Component>)+128]
							nint num21 = 0;
							// not recovered: Unmanaged memory load: [v749 @ X1_v21 (System.Boolean)+128]
							bool flag12 = num21 < 0;
							object obj13 = !flag12;
							object obj14 = ~obj13;
							if (obj14 == null)
							{
								// not recovered: Unmanaged memory load: [v1002 @ X8_v43 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num22 = 0;
								// not recovered: Unmanaged memory load: [v749 @ X1_v21 (System.Boolean)+128]
								object obj15 = num22 + 0;
								// not recovered: Unmanaged memory load: [v1021 @ X8_v46-8]
								if ((nint)0 == (flag11 ? 1 : 0))
								{
									GameObject gameObject2 = component.gameObject;
									bool flag13 = (object)gameObject2 == null;
									flag11 = false;
									if (!flag13)
									{
										double num23 = num15;
										// not recovered: Unmanaged memory load: [A1DFD4]
										double num24 = num23 - 0.0;
										bool flag14 = num24 < 0.0;
										bool flag15 = num24 == 0.0;
										// not recovered: Unmanaged memory load: [A1DFD4]
										object obj16 = num15 ^ 0;
										object obj17 = num15 ^ num24;
										object obj18 = obj16 & obj17;
										bool flag16 = (nint)obj18 < 0;
										bool flag17 = flag14 == flag16;
										object obj19 = !flag15;
										bool flag18 = (byte)((flag17 & obj19) ? 1 : 0) != 0;
										gameObject2.SetActive(flag18);
										obj12 = 0;
										flag11 = flag18;
										continue;
									}
									goto IL_05e1;
								}
							}
							InvalidCastException ex = new InvalidCastException();
							goto IL_05d3;
						}
						goto IL_0605;
						IL_05ef:
						NullReferenceException ex2 = new NullReferenceException();
						num6 = (flag11 ? 1 : 0);
						goto IL_0605;
						IL_06ce:
						object obj20 = (object)(&obj21);
						// not recovered: Unmanaged memory load: [3CD4D08]
						object obj22 = 0;
						num6 = (int)obj22;
						// not recovered: Method not found @1833984
						object obj23 = (object)(&obj24);
						obj23 = obj25;
						if (obj25 == null)
						{
							goto IL_0c74;
						}
						object obj26 = obj25;
						// not recovered: Unmanaged memory load: [v893 @ X8_v27+126]
						object obj27 = 0;
						// not recovered: Unmanaged memory load: [v893 @ X8_v27+126]
						if ((nint)0 == 0)
						{
							goto IL_07b9;
						}
						// not recovered: Unmanaged memory load: [v893 @ X8_v27+90]
						object obj28 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v982 @ X10_v13-8]
							if (0 == (nint)obj22)
							{
								break;
							}
							obj27--;
							obj28 += 16;
							if ((nint)obj27 != 1)
							{
								continue;
							}
							goto IL_07b9;
						}
						object obj29 = obj26 + obj28;
						object obj30 = obj29 + 304;
						goto IL_0cd5;
						IL_0311:
						// not recovered: Method not found @186D9C8
						obj12 = 0;
						goto IL_0b86;
						IL_0b86:
						// not recovered: Unmanaged memory load: [v785 @ X0_v54+8]
						flag11 = false;
						// not recovered: Indirect call: [v785 @ X0_v54] (should have been resolved before IL gen)
						object obj31 = obj32 & 1;
						bool flag19 = obj31 == null;
						obj33 = 0;
						ex3 = null;
						if (flag19)
						{
							goto IL_06ce;
						}
						if (enumerator == null)
						{
							goto IL_05ef;
						}
						nint num25 = (nint)enumerator;
						// not recovered: Unmanaged memory load: [v857 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj34 = 0;
						// not recovered: Unmanaged memory load: [v857 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_03fa;
						}
						// not recovered: Unmanaged memory load: [v857 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj35 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v921 @ X10_v25-8]
							if (0 == (nint)obj6)
							{
								break;
							}
							obj34--;
							obj35 += 16;
							if ((nint)obj34 != 1)
							{
								continue;
							}
							goto IL_03fa;
						}
						object obj36 = obj35 + 1;
						object obj37 = num25 + obj36;
						object obj38 = obj37 + 304;
						goto IL_0bfd;
						IL_07b9:
						// not recovered: Method not found @186D9C8
						obj12 = 0;
						goto IL_0cd5;
						IL_0cd5:
						// not recovered: Unmanaged memory load: [v1017 @ X0_v34+8]
						num6 = 0;
						// not recovered: Indirect call: [v1017 @ X0_v34] (should have been resolved before IL gen)
						goto IL_0c74;
						IL_0605:
						NullReferenceException ex4 = new NullReferenceException();
						if (num6 == 2)
						{
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							obj33 = 1;
							ex3 = null;
						}
						else
						{
							bool flag20 = num6 != 1;
							obj39 = obj12;
							obj40 = (object)(&obj21);
							num2 = 1.0;
							ex5 = ex4;
							if (flag20)
							{
								break;
							}
							// not recovered: Method not found @3AE3D70
							// not recovered: Method not found @3AE3D80
							obj33 = 0;
							ex3 = (OutOfMemoryException)obj41;
						}
						goto IL_06ce;
						IL_05d3:
						NullReferenceException ex6 = new NullReferenceException();
						goto IL_05e1;
						IL_05e1:
						NullReferenceException ex7 = new NullReferenceException();
						goto IL_05ef;
					}
					goto IL_0c51;
				}
			}
		}
		goto IL_0a95;
		IL_084e:
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (!(num15 > 0.0))
		{
			return;
		}
		float num26 = _0024LeFXlX;
		// not recovered: Unmanaged memory load: [A1DB10]
		float num27 = num26 / 0f;
		bool flag21 = num27 < 0f;
		double num28 = 0.0;
		if (!flag21)
		{
			bool flag22 = !((double)num27 > 1.0);
			num28 = num27;
			if (!flag22)
			{
				num28 = 1.0;
			}
		}
		// not recovered: Unmanaged memory load: [A1DA9C]
		num2 = 0.0;
		double num29 = _0024LeFXlX;
		// not recovered: Unmanaged memory load: [A1DA9C]
		double num30 = num29 + 0.0;
		double num31 = num30 / 3.0;
		num14 = num28 * num28;
		double num32 = num14 - 1.0;
		bool flag23 = num32 < 0.0;
		bool flag24 = num32 == 0.0;
		object obj42 = num14 ^ 1.0;
		object obj43 = num14 ^ num32;
		object obj44 = obj42 & obj43;
		bool flag25 = (nint)obj44 < 0;
		bool flag26 = flag23 == flag25;
		object obj45 = !flag24;
		object obj46 = flag26 & obj45;
		object obj47 = ~obj46;
		if (obj47 == null)
		{
			num14 = 1.0;
		}
		bool flag27 = num31 < 0.0;
		num4 = 0.0;
		if (!flag27)
		{
			bool flag28 = !(num31 > 1.0);
			num4 = num31;
			if (!flag28)
			{
				num4 = 1.0;
			}
		}
		bool flag29 = (object)_0024hckvQp == null;
		double num33 = 1.0;
		num6 = num18;
		if (!flag29)
		{
			double num34 = num4 * num2;
			double num35 = num14;
			// not recovered: Unmanaged memory load: [A1DA5C]
			double num36 = num35 * 0.0;
			// not recovered: Unmanaged memory load: [A1DA58]
			num33 = 0.0;
			// not recovered: Unmanaged memory load: [A1DE18]
			num2 = 0.0;
			double num37 = num36;
			// not recovered: Unmanaged memory load: [A1DA58]
			double num38 = num37 + 0.0;
			num14 = num38 + num34;
			_0024hckvQp.localPosition = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD6E18]
			object obj48 = 0;
			bool flag30 = (object)_0024KwHKLH == null;
			num4 = 0.0;
			num6 = 0;
			if (!flag30)
			{
				object obj49 = obj48;
				// not recovered: Unmanaged memory load: [v138 @ X9_v7+98]
				object obj50 = 0;
				float num39 = (float)num15;
				// not recovered: Unmanaged memory load: [A1D98C]
				float num40 = num39 * 0f;
				num6 = (int)obj50;
				_0024KwHKLH.SetFloat((int)obj50, num40);
				bool flag31 = (object)_0024YTTqcM == null;
				obj12 = 0;
				num4 = num40;
				if (!flag31)
				{
					_0024YTTqcM.color = (Color)0;
					return;
				}
			}
		}
		goto IL_0a95;
		IL_0ab9:
		// not recovered: Method not found @186C100
		NullReferenceException ex8 = default;
		ex5 = ex8;
		goto IL_0c51;
		IL_0c51:
		// not recovered: Method not found @15D4910
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0aa3:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		obj39 = obj12;
		goto IL_0ab9;
		IL_0a95:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0aa3;
		IL_0c74:
		bool flag32 = ex3 == null;
		object obj51 = !flag32;
		obj40 = (object)(&obj21);
		num2 = 1.0;
		if (obj51 != null)
		{
			goto IL_0aa3;
		}
		bool flag33 = obj33 == null;
		object obj52 = !flag33;
		obj40 = (object)(&obj21);
		num18 = num6;
		obj39 = obj12;
		obj40 = (object)(&obj21);
		num2 = 1.0;
		ex9 = ex3;
		if (obj52 == null)
		{
			goto IL_084e;
		}
		goto IL_0ab9;
	}

	[Token(Token = "0x6000EC5")]
	[Address(RVA = "0x19E6E3C", Offset = "0x19E2E3C", Length = "0xC8")]
	private void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD6E18]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+10]
		if ((UnityEngine.Object)0 == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v65 @ X8_v6+98]
			object obj5 = 0;
			_ = 0;
			// not recovered: Unmanaged memory load: [v65 @ X8_v6+98]
			object obj6 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
		}
		UnityEngine.Object.Destroy(_0024KwHKLH);
		UnityEngine.Object.Destroy(_0024YTTqcM);
	}

	[Token(Token = "0x6000EC6")]
	[Address(RVA = "0x19E6F04", Offset = "0x19E2F04", Length = "0x8")]
	public Jumpscare()
	{
	}

	[Token(Token = "0x6000EC7")]
	[Address(RVA = "0x19E6F0C", Offset = "0x19E2F0C", Length = "0xC4")]
	static Jumpscare()
	{
		// not recovered: Unmanaged memory load: [3CD6E90]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6E18]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj3 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v3+98]
		object obj5 = 0;
		obj5 = num;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj8 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
