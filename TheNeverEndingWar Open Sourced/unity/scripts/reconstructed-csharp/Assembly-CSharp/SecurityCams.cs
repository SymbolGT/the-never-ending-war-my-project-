using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(720)]
[Token(Token = "0x20001F2")]
public class SecurityCams : MonoBehaviour
{
	[Token(Token = "0x40014D4")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] spots;

	[Token(Token = "0x40014D5")]
	[FieldOffset(Offset = "0x28")]
	public string[] places;

	[Token(Token = "0x40014D6")]
	[FieldOffset(Offset = "0x30")]
	public GameObject bodies;

	[Token(Token = "0x40014D7")]
	[FieldOffset(Offset = "0x38")]
	public Renderer[] lamps;

	[Token(Token = "0x40014D8")]
	[FieldOffset(Offset = "0x40")]
	public MapVisibility map;

	[Token(Token = "0x40014D9")]
	[FieldOffset(Offset = "0x48")]
	public GameObject screen;

	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0x50")]
	public Renderer picture;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro title;

	[Token(Token = "0x40014DC")]
	[FieldOffset(Offset = "0x60")]
	public int width;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0x64")]
	public int height;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0x68")]
	public float framesPerSecond;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0x6C")]
	public float holdTime;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0x70")]
	public float staticTime;

	[Token(Token = "0x40014E1")]
	[FieldOffset(Offset = "0x74")]
	public float seeWithin;

	[Token(Token = "0x40014E2")]
	[FieldOffset(Offset = "0x78")]
	public float farClip = 45f;

	[Token(Token = "0x40014E3")]
	[FieldOffset(Offset = "0x80")]
	private Camera _0024lCzrNy;

	[Token(Token = "0x40014E4")]
	[FieldOffset(Offset = "0x88")]
	private RenderTexture _0024eGnjmD;

	[Token(Token = "0x40014E5")]
	[FieldOffset(Offset = "0x90")]
	private MaterialPropertyBlock _0024pjhGAq;

	[Token(Token = "0x40014E6")]
	[FieldOffset(Offset = "0x98")]
	private Transform _0024nDwVPE;

	[Token(Token = "0x40014E7")]
	[FieldOffset(Offset = "0xA0")]
	private int _0024bkJeKm;

	[Token(Token = "0x40014E8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024TaTvSr;

	[Token(Token = "0x40014E9")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024BrxJUT;

	[Token(Token = "0x40014EA")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024kwdCvI = -9f;

	[Token(Token = "0x40014EB")]
	[FieldOffset(Offset = "0xB0")]
	private bool _0024YNBvDX;

	[Token(Token = "0x40014EC")]
	[FieldOffset(Offset = "0xB4")]
	private int _0024kbyPVB;

	[Token(Token = "0x6001055")]
	[Address(RVA = "0x1A09F98", Offset = "0x1A05F98", Length = "0xF0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 144;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v51 @ X21_v4-60]
		if ((bool)(UnityEngine.Object)0)
		{
			bodies.SetActive(value: false);
		}
		if ((bool)screen)
		{
			screen.SetActive(value: false);
		}
	}

	[Token(Token = "0x6001056")]
	[Address(RVA = "0x1A0A088", Offset = "0x1A06088", Length = "0x8C")]
	private void OnDisable()
	{
		_0024mOMXwK();
		if ((bool)bodies)
		{
			bodies.SetActive(value: false);
		}
	}

	[Token(Token = "0x6001057")]
	[Address(RVA = "0x1A0A1C8", Offset = "0x1A061C8", Length = "0x80")]
	private void OnDestroy()
	{
		if ((bool)_0024eGnjmD)
		{
			_0024eGnjmD.Release();
		}
	}

	[Token(Token = "0x6001058")]
	[Address(RVA = "0x1A0A248", Offset = "0x1A06248", Length = "0x3A4")]
	private void LateUpdate()
	{
		bool flag = Traitors._0024RNniif;
		if ((bool)bodies)
		{
			bool activeSelf = bodies.activeSelf;
			if (flag != activeSelf)
			{
				bodies.SetActive(flag);
			}
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		if (flag)
		{
			_0024dpgNgD();
		}
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v318 @ X0_v15+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (Traitors._0024rBVOZE)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v334 @ X0_v24+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v364 @ X8_v16+10]
			object obj8 = 0 & 0x80000000L;
			bool flag2 = obj8 == null;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				if ((bool)(UnityEngine.Object)obj3)
				{
					// not recovered: Unmanaged memory load: [v211 @ X20_v6 (UnityEngine.Object)+E0]
					bool flag3 = (nint)0 == 0;
					object obj10 = !flag3;
					if (obj10 != null)
					{
						goto IL_04e6;
					}
				}
				Transform[] array = spots;
				if (spots != null && array.Length != 0 && (bool)screen && (bool)picture)
				{
					bool flag4 = (byte)(~(_0024YNBvDX ? 1u : 0u)) != 0;
					object obj11 = !flag4;
					if (obj11 == null)
					{
						_0024qVuQYj();
					}
					float time = Time.time;
					if (!(time < _0024TaTvSr))
					{
						_0024QOSAcW();
					}
					_0024dwcrzU();
					object obj12 = this + 152;
					bool flag5 = (UnityEngine.Object)obj12;
					bool flag6 = !flag5;
					object obj13 = !flag6;
					if (obj13 == null)
					{
						Camera main = Camera.main;
						if ((bool)main)
						{
							Camera main2 = Camera.main;
							Transform transform = main2.transform;
							obj12 = transform;
							// not recovered: Method not found @1833880
						}
					}
					if (!(UnityEngine.Object)obj12)
					{
						return;
					}
					float time2 = Time.time;
					if (time2 < _0024BrxJUT)
					{
						return;
					}
					Transform transform2 = picture.transform;
					Vector3 position = transform2.position;
					Vector3 position2 = ((Transform)obj12).position;
					float num = time2 - time2;
					float num2 = _0024BrxJUT - _0024BrxJUT;
					object obj15 = default;
					object obj14 = obj15 - obj15;
					float num3 = num * num;
					float num4 = num2 * num2;
					float num5 = num3 + num4;
					object obj16 = obj14 * obj14;
					float num6 = (float)obj16 + num5;
					float num7 = seeWithin * seeWithin;
					if (!(num6 > num7))
					{
						Vector3 forward = ((Transform)obj12).forward;
						// not recovered: Method not found @198C704
						float num8 = num * num;
						float num9 = num2 * num2;
						float num10 = num8 + num9;
						object obj17 = obj14 * obj14;
						float num11 = (float)obj17 + num10;
						if (!((double)num11 < 0.25))
						{
							float time3 = Time.time;
							double num12 = ((!((double)framesPerSecond < 1.0)) ? ((double)framesPerSecond) : 1.0);
							double num13 = 1.0 / num12;
							float num14 = time3 + (float)num13;
							_0024BrxJUT = num14;
							_0024ytkgLH();
						}
					}
					return;
				}
			}
		}
		goto IL_04e6;
		IL_04e6:
		_0024mOMXwK();
	}

	[Token(Token = "0x6001059")]
	[Address(RVA = "0x1A0A730", Offset = "0x1A06730", Length = "0x2B4")]
	private void _0024qVuQYj()
	{
		object obj = this + 136;
		_ = 1;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5ED8]
			object obj3 = 0;
			RenderTexture renderTexture = new RenderTexture(width, height, 16);
			// not recovered: Unmanaged memory load: [3CD7780]
			object obj4 = 0;
			renderTexture.name = (string)obj4;
			renderTexture.antiAliasing = 1;
			obj = renderTexture;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			object obj6 = default;
			GameObject gameObject = new GameObject((string)obj6);
			// not recovered: Unmanaged memory load: [3CD7788]
			obj6 = 0;
			Transform transform = gameObject.transform;
			Transform parent = base.transform;
			transform.SetParent(parent, worldPositionStays: false);
			// not recovered: Unmanaged memory load: [3CD6070]
			object obj7 = 0;
			// not recovered: Method not found @1E8AC94
			object obj8 = this + 128;
			object obj9 = default;
			obj8 = obj9;
			// not recovered: Method not found @1833880
			((Behaviour)obj8).enabled = false;
			((Camera)obj8).stereoTargetEye = StereoTargetEyeMask.None;
			((Camera)obj8).targetTexture = (RenderTexture)obj;
			((Camera)obj8).fieldOfView = 62f;
			object obj10 = obj8;
			// not recovered: Unmanaged memory load: [A1DBBC]
			((Camera)obj10).nearClipPlane = 0f;
			((Camera)obj8).farClipPlane = farClip;
			_0024lCzrNy.allowHDR = false;
			((Camera)obj8).allowMSAA = false;
			((Camera)obj8).useOcclusionCulling = true;
			((Camera)obj8).cullingMask = -33;
		}
		if ((bool)map)
		{
			map._0024ZMneaX = true;
		}
		screen.SetActive(value: true);
		_0024TaTvSr = 0f;
		_0024BrxJUT = 0f;
	}

	[Token(Token = "0x600105A")]
	[Address(RVA = "0x1A0A114", Offset = "0x1A06114", Length = "0xB4")]
	private void _0024mOMXwK()
	{
		if (~(_0024YNBvDX ? 1u : 0u) == 0)
		{
			_0024YNBvDX = false;
			if ((bool)map)
			{
				map._0024ZMneaX = false;
			}
			if ((bool)screen)
			{
				screen.SetActive(value: false);
			}
		}
	}

	[Token(Token = "0x600105B")]
	[Address(RVA = "0x1A0A9E4", Offset = "0x1A069E4", Length = "0x298")]
	private void _0024QOSAcW()
	{
		float time = Time.time;
		float num = time + holdTime;
		_0024TaTvSr = num;
		float time2 = Time.time;
		Transform[] array = spots;
		_0024kwdCvI = time2;
		_0024BrxJUT = 0f;
		object obj = _0024bkJeKm + array.Length;
		object obj2 = obj + 1;
		object obj3 = obj2 / array.Length;
		object obj4 = obj3 * array.Length;
		int num2 = obj2 - obj4;
		if (array.Length >= 1)
		{
			object obj5 = 1;
			while (true)
			{
				Transform[] array2 = spots;
				object obj6 = array.Length + obj5;
				object obj7 = obj6 + _0024bkJeKm;
				object obj8 = obj7 / array.Length;
				object obj9 = obj8 * array.Length;
				int num3 = obj7 - obj9;
				bool flag = num3 < array2.Length;
				object obj10 = !flag;
				if (obj10 != null)
				{
					break;
				}
				object obj11 = array2 + num3;
				// not recovered: Unmanaged memory load: [v214 @ X8_v37+20]
				bool flag2 = _0024ctYJWJ((Transform)0);
				bool flag3 = !flag2;
				object obj12 = !flag3;
				if (obj12 == null)
				{
					obj5++;
					if ((nint)obj5 <= array.Length)
					{
						continue;
					}
				}
				else
				{
					num2 = num3;
				}
				goto IL_051b;
			}
			goto IL_04b5;
		}
		goto IL_051b;
		IL_04b5:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_051b:
		_0024bkJeKm = num2;
		if (!title)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj13 = 0;
		TextMeshPro textMeshPro = title;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array3 = default;
		if (array3.Length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD7790]
			object obj14 = 0;
			object obj15 = array3 + 32;
			obj15 = obj14;
			// not recovered: Method not found @1833880
			int num4 = default;
			string text = num4.ToString();
			// not recovered: Unmanaged memory load: [v292 @ X22_v6-8]
			object obj16 = 0 & 0xFFFFFFFEL;
			if (obj16 != null)
			{
				object obj17 = array3 + 40;
				obj17 = text;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v98 @ X22_v8-10]
				bool flag4 = (nint)0 < (nint)2;
				object obj18 = !flag4;
				// not recovered: Unmanaged memory load: [v98 @ X22_v8-10]
				object obj19 = -2;
				bool flag5 = obj19 == null;
				object obj20 = ~obj18;
				object obj21 = obj20 | flag5;
				if (obj21 == null)
				{
					// not recovered: Unmanaged memory load: [3CD7798]
					object obj22 = 0;
					object obj23 = array3 + 48;
					obj23 = obj22;
					// not recovered: Method not found @1833880
					string[] array4 = places;
					object obj26;
					if (places != null && _0024bkJeKm < array4.Length)
					{
						bool flag6 = _0024bkJeKm < array4.Length;
						object obj24 = !flag6;
						if (obj24 != null)
						{
							goto IL_04b5;
						}
						object obj25 = places + _0024bkJeKm;
						obj26 = obj25 + 32;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						obj26 = 0;
					}
					object obj27 = array3.Length & 0xFFFFFFFCL;
					if (obj27 != null)
					{
						object obj28 = array3 + 56;
						obj28 = obj26;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v179 @ X19_v6-20]
						bool flag7 = (nint)0 < (nint)4;
						object obj29 = !flag7;
						// not recovered: Unmanaged memory load: [v179 @ X19_v6-20]
						object obj30 = -4;
						bool flag8 = obj30 == null;
						object obj31 = ~obj29;
						object obj32 = obj31 | flag8;
						if (obj32 == null)
						{
							// not recovered: Unmanaged memory load: [3CD7290]
							object obj33 = 0;
							object obj34 = array3 + 64;
							obj34 = obj33;
							// not recovered: Method not found @1833880
							string text2 = string.Concat(array3);
							nint num5 = (nint)textMeshPro;
							// not recovered: Indirect call: [v348 @ X8_v29 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
							return;
						}
					}
				}
			}
		}
		goto IL_04b5;
	}

	[Token(Token = "0x600105C")]
	[Address(RVA = "0x1A0B228", Offset = "0x1A07228", Length = "0x5E0")]
	private unsafe static bool _0024ctYJWJ(Transform _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v100 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag4 = default;
		QueryTriggerInteraction queryTriggerInteraction;
		if ((bool)_1 && (bool)(UnityEngine.Object)obj3)
		{
			bool flag = obj3 == null;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v105 @ X20_v3 (UnityEngine.Object)+50]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v105 @ X20_v3 (UnityEngine.Object)+50]
				bool flag2 = (nint)0 == 0;
				queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
				if (!flag2)
				{
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [3CD5130]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v475 @ X8_v24+126]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v475 @ X8_v24+126]
					if ((nint)0 == 0)
					{
						goto IL_01c4;
					}
					// not recovered: Unmanaged memory load: [v475 @ X8_v24+90]
					object obj9 = (nint)0 + (nint)8;
					bool flag3 = flag4;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v604 @ X10_v40-8]
						double num = 0.0 - (double)obj7;
						bool flag5 = num < 0.0;
						// not recovered: Unmanaged memory load: [v604 @ X10_v40-8]
						if (0 == (nint)obj7)
						{
							break;
						}
						obj8--;
						num = (double)obj8 - 1.0;
						flag5 = num < 0.0;
						bool flag6 = num == 0.0;
						obj7 = obj9 + 16;
						flag4 = (nint)obj8 != 1;
						flag3 = flag4;
						obj9 = obj7;
						if (flag4)
						{
							continue;
						}
						goto IL_01c4;
					}
					object obj10 = obj6 + obj9;
					object obj11 = obj10 + 304;
					flag4 = flag3;
					obj7 = obj9;
					goto IL_0add;
				}
			}
			goto IL_086f;
		}
		bool result = false;
		goto IL_0a3d;
		IL_086f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_087d;
		IL_0e81:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_0e5c:
		object obj13 = default;
		object obj12 = obj13;
		if (obj13 != null)
		{
			object obj14 = obj12;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v977 @ X8_v15+126]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v977 @ X8_v15+126]
			if ((nint)0 == 0)
			{
				goto IL_09d5;
			}
			// not recovered: Unmanaged memory load: [v977 @ X8_v15+90]
			object obj17 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1052 @ X10_v12-8]
				if (0 == (nint)obj15)
				{
					break;
				}
				obj16--;
				obj17 += 16;
				if ((nint)obj16 != 1)
				{
					continue;
				}
				goto IL_09d5;
			}
			object obj18 = obj14 + obj17;
			object obj19 = obj18 + 304;
			goto IL_0ec8;
		}
		goto IL_0f04;
		IL_0f04:
		OutOfMemoryException ex2 = default;
		bool flag7 = ex2 == null;
		object obj20 = !flag7;
		object obj21 = default;
		if (obj20 == null)
		{
			bool flag8 = obj21 == null;
			object obj22 = !flag8;
			OutOfMemoryException ex3 = ex2;
			if (obj22 == null)
			{
				goto IL_0a3d;
			}
		}
		else
		{
			OutOfMemoryException ex3 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		double num3;
		double num2 = num3;
		NullReferenceException ex5 = default;
		NullReferenceException ex4 = ex5;
		goto IL_0e81;
		IL_0ec8:
		// not recovered: Unmanaged memory load: [v1096 @ X0_v27+8]
		queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
		// not recovered: Indirect call: [v1096 @ X0_v27] (should have been resolved before IL gen)
		goto IL_0f04;
		IL_091b:
		num3 = num2;
		result = false;
		goto IL_0e5c;
		IL_09d5:
		// not recovered: Method not found @186D9C8
		object obj23 = 0;
		goto IL_0ec8;
		IL_0a3d:
		return result;
		IL_087d:
		NullReferenceException ex6 = new NullReferenceException();
		if (queryTriggerInteraction == QueryTriggerInteraction.Collide)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = 1;
		}
		else
		{
			bool flag9 = queryTriggerInteraction != QueryTriggerInteraction.Ignore;
			ex4 = ex6;
			if (flag9)
			{
				goto IL_0e81;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj24 = default;
			ex2 = (OutOfMemoryException)obj24;
		}
		goto IL_091b;
		IL_01c4:
		// not recovered: Method not found @186D9C8
		obj23 = 0;
		goto IL_0add;
		IL_0add:
		// not recovered: Unmanaged memory load: [v642 @ X0_v44+8]
		queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
		// not recovered: Indirect call: [v642 @ X0_v44] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj26 = 0;
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [A1DDC8]
		double num4 = 0.0;
		object obj28 = default;
		UnityEngine.Object obj34 = default;
		double num15;
		double num16;
		object obj36 = default;
		double num7 = default;
		Vector3 vector2;
		object obj40 = default;
		double num11;
		double num10;
		Vector3 vector;
		while (true)
		{
			double num;
			bool flag5;
			bool flag6;
			object obj7;
			if (obj28 != null)
			{
				object obj29 = obj28;
				// not recovered: Unmanaged memory load: [v756 @ X8_v35+126]
				object obj30 = 0;
				// not recovered: Unmanaged memory load: [v756 @ X8_v35+126]
				if ((nint)0 == 0)
				{
					goto IL_02fc;
				}
				// not recovered: Unmanaged memory load: [v756 @ X8_v35+90]
				object obj31 = (nint)0 + (nint)8;
				bool flag10 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v895 @ X10_v35-8]
					num = 0.0 - (double)obj25;
					flag5 = num < 0.0;
					// not recovered: Unmanaged memory load: [v895 @ X10_v35-8]
					if (0 == (nint)obj25)
					{
						break;
					}
					obj30--;
					num = (double)obj30 - 1.0;
					flag5 = num < 0.0;
					flag6 = num == 0.0;
					obj7 = obj31 + 16;
					flag4 = (nint)obj30 != 1;
					flag10 = flag4;
					obj31 = obj7;
					if (flag4)
					{
						continue;
					}
					goto IL_02fc;
				}
				object obj32 = obj29 + obj31;
				object obj33 = obj32 + 304;
				flag4 = flag10;
				obj7 = obj31;
				goto IL_0b87;
			}
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0821;
			IL_082f:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_083d;
			IL_083d:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_084b;
			IL_0443:
			// not recovered: Method not found @186D9C8
			obj23 = 0;
			goto IL_0c33;
			IL_0c33:
			// not recovered: Indirect call: [v1124 @ X0_v60] (should have been resolved before IL gen)
			bool flag11 = obj34;
			bool flag12 = !flag11;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag12)
			{
				continue;
			}
			bool flag13 = (object)obj34 == null;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag13)
			{
				goto IL_082f;
			}
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+B8]
			bool flag14 = (nint)0 == 0;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag14)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+38]
			bool flag15 = (UnityEngine.Object)0;
			bool flag16 = !flag15;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag16)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+20]
			bool flag17 = Traitors._0024JcZzpy((string)0);
			bool flag18 = !flag17;
			object obj35 = !flag18;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (obj35 != null)
			{
				continue;
			}
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+38]
			bool flag19 = (nint)0 == 0;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag19)
			{
				goto IL_084b;
			}
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+38]
			Vector3 position = ((Transform)0).position;
			bool flag20 = (object)_1 == null;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag20)
			{
				goto IL_083d;
			}
			Vector3 position2 = _1.position;
			double num5 = num4 - num4;
			double num6 = num7 - num7;
			double num8 = num2 - num2;
			num7 = num8 * num8;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			num = num4 - 18.0;
			flag5 = num < 0.0;
			flag6 = num == 0.0;
			flag4 = num4 > 18.0;
			num4 = 18.0;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag4)
			{
				continue;
			}
			Vector3 forward = _1.forward;
			// not recovered: Unmanaged memory load: [A1DBB4]
			double num9;
			if (18.0 < 0.0)
			{
				// not recovered: Unmanaged memory load: [A1DBB4]
				num9 = 0.0;
			}
			else
			{
				num9 = 18.0;
			}
			num10 = num5 / num9;
			num11 = num6 / num9;
			double num12 = num10 * 18.0;
			vector = (Vector3)(num8 / num9);
			double num13 = num11 * num7;
			double num14 = num12 + num13;
			num15 = (double)vector * num2;
			num16 = num15 + num14;
			double num17 = num16;
			// not recovered: Unmanaged memory load: [A1D960]
			num = num17 - 0.0;
			// not recovered: Unmanaged memory load: [A1D960]
			flag5 = num16 < 0.0;
			flag6 = num == 0.0;
			num7 = num15;
			num4 = num16;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (flag5)
			{
				continue;
			}
			Vector3 position3 = _1.position;
			Vector3 forward2 = _1.forward;
			// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+38]
			bool flag21 = (nint)0 == 0;
			obj13 = (object)(&obj36);
			ex2 = null;
			obj21 = 0;
			num7 = num15;
			num4 = num16;
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			if (!flag21)
			{
				// not recovered: Unmanaged memory load: [v1128 @ X0_v62 (UnityEngine.Object)+38]
				Vector3 position4 = ((Transform)0).position;
				bool flag22 = obj27 == null;
				object obj37 = !flag22;
				if (obj37 == null)
				{
					obj27 = 1;
				}
				double num18 = num16;
				// not recovered: Unmanaged memory load: [A1DDC8]
				double num19 = num18 * 0.0;
				double num20 = num15;
				// not recovered: Unmanaged memory load: [A1DDC8]
				double num21 = num20 * 0.0;
				double num22 = num2;
				// not recovered: Unmanaged memory load: [A1DDC8]
				double num23 = num22 * 0.0;
				vector2 = (Vector3)(num16 + num19);
				num7 = num15 + num21;
				num2 += num23;
				bool flag23 = Physics.Linecast(vector2, (Vector3)num16, 1, QueryTriggerInteraction.Ignore);
				bool flag24 = !flag23;
				object obj38 = !flag24;
				num11 = num2;
				num10 = num15;
				vector = (Vector3)num16;
				num4 = (double)vector2;
				obj23 = 0;
				queryTriggerInteraction = QueryTriggerInteraction.Ignore;
				if (obj38 != null)
				{
					continue;
				}
				goto IL_07b5;
			}
			goto IL_087d;
			IL_02fc:
			// not recovered: Method not found @186D9C8
			obj23 = 0;
			goto IL_0b87;
			IL_0b87:
			// not recovered: Unmanaged memory load: [v950 @ X0_v57+8]
			queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
			// not recovered: Indirect call: [v950 @ X0_v57] (should have been resolved before IL gen)
			object obj39 = obj40 & 1;
			bool flag25 = obj39 == null;
			obj13 = (object)(&obj36);
			ex2 = null;
			obj21 = 0;
			if (flag25)
			{
				break;
			}
			if (obj28 == null)
			{
				goto IL_0821;
			}
			object obj41 = obj28;
			// not recovered: Unmanaged memory load: [v1037 @ X8_v38+126]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v1037 @ X8_v38+126]
			if ((nint)0 == 0)
			{
				goto IL_0443;
			}
			// not recovered: Unmanaged memory load: [v1037 @ X8_v38+90]
			object obj43 = (nint)0 + (nint)8;
			bool flag26 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1110 @ X10_v30-8]
				num = 0.0 - (double)obj26;
				flag5 = num < 0.0;
				// not recovered: Unmanaged memory load: [v1110 @ X10_v30-8]
				if (0 == (nint)obj26)
				{
					break;
				}
				obj42--;
				num = (double)obj42 - 1.0;
				flag5 = num < 0.0;
				flag6 = num == 0.0;
				obj7 = obj43 + 16;
				flag4 = (nint)obj42 != 1;
				flag26 = flag4;
				obj43 = obj7;
				if (flag4)
				{
					continue;
				}
				goto IL_0443;
			}
			object obj44 = obj41 + obj43;
			object obj45 = obj44 + 304;
			flag4 = flag26;
			obj7 = obj43;
			goto IL_0c33;
			IL_084b:
			NullReferenceException ex10 = new NullReferenceException();
			obj13 = (object)(&obj36);
			ex2 = null;
			obj21 = 0;
			goto IL_086f;
			IL_0821:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_082f;
		}
		goto IL_091b;
		IL_07b5:
		num3 = num2;
		num11 = num2;
		num10 = num15;
		obj13 = (object)(&obj36);
		ex2 = null;
		obj21 = 0;
		vector = (Vector3)num16;
		num4 = (double)vector2;
		obj23 = 0;
		queryTriggerInteraction = QueryTriggerInteraction.Ignore;
		result = true;
		goto IL_0e5c;
	}

	[Token(Token = "0x600105D")]
	[Address(RVA = "0x1A0AD74", Offset = "0x1A06D74", Length = "0x4B4")]
	private unsafe void _0024ytkgLH()
	{
		int num = (int)(_0024bkJeKm & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		object obj2;
		Quaternion quaternion2 = default;
		bool flag4 = default;
		UnityEngine.Object obj6;
		object obj3;
		Transform[] array;
		Quaternion quaternion;
		if (obj == null)
		{
			array = spots;
			bool flag2 = spots == null;
			obj2 = 0;
			quaternion = quaternion2;
			if (flag2)
			{
				goto IL_098c;
			}
			obj3 = array.Length;
			object obj4 = _0024bkJeKm - array.Length;
			bool flag3 = obj4 == null;
			flag4 = _0024bkJeKm >= array.Length;
			if (!flag4)
			{
				object obj5 = spots + _0024bkJeKm;
				// not recovered: Unmanaged memory load: [v240 @ X8_v47+20]
				obj6 = (UnityEngine.Object)0;
				goto IL_00c3;
			}
		}
		obj6 = null;
		goto IL_00c3;
		IL_0cf0:
		object obj8 = default;
		object obj7 = obj8;
		if (obj8 == null)
		{
			goto IL_0c62;
		}
		object obj9 = obj7;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v568 @ X8_v8+126]
		array = (Transform[])0;
		// not recovered: Unmanaged memory load: [v568 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_081c;
		}
		// not recovered: Unmanaged memory load: [v568 @ X8_v8+90]
		object obj10 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v637 @ X10_v9-8]
			if (0 == (nint)obj3)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v568 @ X8_v8+126]
			array = (Transform[])(-1);
			obj3 = obj10 + 16;
			bool flag5 = (nint)array != 1;
			obj10 = obj3;
			if (flag5)
			{
				continue;
			}
			goto IL_081c;
		}
		array = (Transform[])obj10;
		object obj11 = obj9 + obj10;
		object obj12 = obj11 + 304;
		obj3 = obj10;
		goto IL_0cae;
		IL_099a:
		OutOfMemoryException ex = new OutOfMemoryException();
		goto IL_09a8;
		IL_09a8:
		// not recovered: Method not found @186C100
		object obj13 = default;
		OutOfMemoryException ex2 = default;
		nint num2 = default;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
		}
		else
		{
			if (num2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj14 = default;
			ex2 = (OutOfMemoryException)obj14;
		}
		object obj15 = 0;
		goto IL_0cf0;
		IL_098c:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_099a;
		IL_00c3:
		if (!obj6 || !_0024lCzrNy)
		{
			return;
		}
		bool flag6 = (object)_0024lCzrNy == null;
		obj2 = 0;
		quaternion = quaternion2;
		num2 = unchecked((nint)null);
		Vector3 vector = default;
		object obj22 = default;
		object obj24 = default;
		object obj20;
		Quaternion quaternion3;
		Quaternion quaternion4;
		object obj21;
		object obj23;
		if (!flag6)
		{
			Transform transform = _0024lCzrNy.transform;
			bool flag7 = (object)obj6 == null;
			obj2 = 0;
			quaternion = quaternion2;
			num2 = unchecked((nint)null);
			if (!flag7)
			{
				Vector3 position = ((Transform)obj6).position;
				Quaternion rotation = ((Transform)obj6).rotation;
				bool flag8 = (object)transform == null;
				obj2 = 0;
				quaternion = quaternion2;
				num2 = unchecked((nint)null);
				if (!flag8)
				{
					transform.SetPositionAndRotation(vector, (Quaternion)vector);
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj16 = 0;
					object obj17 = obj16;
					// not recovered: Unmanaged memory load: [v687 @ X0_v28+98]
					object obj18 = 0;
					UnityEngine.Object obj19 = (UnityEngine.Object)obj18;
					bool flag9 = (UnityEngine.Object)obj18;
					bool flag10 = !flag9;
					obj2 = 0;
					obj20 = 66646016;
					quaternion = (Quaternion)vector;
					quaternion3 = quaternion2;
					quaternion4 = quaternion2;
					obj21 = obj22;
					obj23 = obj24;
					num2 = unchecked((nint)null);
					if (flag10)
					{
						goto IL_08d9;
					}
					bool flag11 = obj18 == null;
					obj2 = 0;
					obj20 = 66646016;
					quaternion = (Quaternion)vector;
					quaternion3 = quaternion2;
					quaternion4 = quaternion2;
					obj21 = obj22;
					obj23 = obj24;
					num2 = unchecked((nint)null);
					if (!flag11)
					{
						// not recovered: Unmanaged memory load: [v160 @ X21_v5 (UnityEngine.Object)+50]
						object obj25 = 0;
						// not recovered: Unmanaged memory load: [v160 @ X21_v5 (UnityEngine.Object)+50]
						bool flag12 = (nint)0 == 0;
						obj2 = 0;
						obj20 = 66646016;
						quaternion = (Quaternion)vector;
						quaternion3 = quaternion2;
						quaternion4 = quaternion2;
						obj21 = obj22;
						obj23 = obj24;
						num2 = unchecked((nint)null);
						if (!flag12)
						{
							object obj26 = obj25;
							// not recovered: Unmanaged memory load: [3CD5130]
							obj3 = 0;
							// not recovered: Unmanaged memory load: [v692 @ X8_v21+126]
							array = (Transform[])0;
							// not recovered: Unmanaged memory load: [v692 @ X8_v21+126]
							if ((nint)0 == 0)
							{
								goto IL_03c5;
							}
							// not recovered: Unmanaged memory load: [v692 @ X8_v21+90]
							object obj27 = (nint)0 + (nint)8;
							bool flag13 = flag4;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v736 @ X10_v34-8]
								object obj4 = 0 - obj3;
								// not recovered: Unmanaged memory load: [v736 @ X10_v34-8]
								if (0 == (nint)obj3)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v692 @ X8_v21+126]
								array = (Transform[])(-1);
								obj4 = array - 1;
								bool flag3 = obj4 == null;
								obj3 = obj27 + 16;
								flag4 = (nint)array != 1;
								flag13 = flag4;
								obj27 = obj3;
								if (flag4)
								{
									continue;
								}
								goto IL_03c5;
							}
							array = (Transform[])obj27;
							object obj28 = obj26 + obj27;
							object obj29 = obj28 + 304;
							flag4 = flag13;
							obj3 = obj27;
							goto IL_0add;
						}
					}
				}
			}
		}
		goto IL_098c;
		IL_0cae:
		// not recovered: Unmanaged memory load: [v659 @ X0_v5+8]
		num2 = 0;
		// not recovered: Indirect call: [v659 @ X0_v5] (should have been resolved before IL gen)
		goto IL_0c62;
		IL_03c5:
		// not recovered: Method not found @186D9C8
		object obj30 = 0;
		goto IL_0add;
		IL_0add:
		// not recovered: Unmanaged memory load: [v764 @ X0_v31+8]
		num2 = 0;
		// not recovered: Indirect call: [v764 @ X0_v31] (should have been resolved before IL gen)
		object obj31 = default;
		bool flag14 = obj31 == null;
		obj20 = 66646016;
		if (flag14)
		{
			goto IL_0711;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		obj20 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj32 = 0;
		object obj33 = obj30;
		object obj34 = obj31;
		object obj35 = obj3;
		UnityEngine.Object obj40 = default;
		object obj43 = default;
		while (true)
		{
			object obj36 = obj34;
			// not recovered: Unmanaged memory load: [v832 @ X8_v28+126]
			array = (Transform[])0;
			// not recovered: Unmanaged memory load: [v832 @ X8_v28+126]
			if ((nint)0 == 0)
			{
				goto IL_04ee;
			}
			// not recovered: Unmanaged memory load: [v832 @ X8_v28+90]
			object obj37 = (nint)0 + (nint)8;
			bool flag15 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v893 @ X10_v29-8]
				object obj4 = 0 - obj20;
				// not recovered: Unmanaged memory load: [v893 @ X10_v29-8]
				if (0 == (nint)obj20)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v832 @ X8_v28+126]
				array = (Transform[])(-1);
				obj4 = array - 1;
				bool flag3 = obj4 == null;
				obj35 = obj37 + 16;
				flag4 = (nint)array != 1;
				flag15 = flag4;
				obj37 = obj35;
				if (flag4)
				{
					continue;
				}
				goto IL_04ee;
			}
			array = (Transform[])obj37;
			object obj38 = obj36 + obj37;
			object obj39 = obj38 + 304;
			obj30 = obj33;
			flag4 = flag15;
			obj35 = obj37;
			goto IL_0b5e;
			IL_063b:
			// not recovered: Method not found @186D9C8
			obj30 = 0;
			goto IL_0bec;
			IL_0938:
			NullReferenceException ex4 = new NullReferenceException();
			obj8 = (object)(&obj2);
			ex2 = null;
			obj13 = 0;
			quaternion = (Quaternion)vector;
			quaternion3 = quaternion2;
			quaternion4 = quaternion2;
			obj21 = obj22;
			obj23 = obj24;
			obj3 = obj35;
			goto IL_098c;
			IL_0bec:
			// not recovered: Indirect call: [v978 @ X0_v44] (should have been resolved before IL gen)
			bool flag16 = obj40;
			bool flag17 = !flag16;
			num2 = unchecked((nint)null);
			if (!flag17)
			{
				Vector3 position2 = ((Transform)obj6).position;
				bool flag18 = (object)obj40 == null;
				num2 = unchecked((nint)null);
				if (flag18)
				{
					goto IL_0938;
				}
				((RemotePlayer)obj40)._0024lypmdo(vector);
				num2 = unchecked((nint)null);
			}
			bool flag19 = obj31 == null;
			object obj41 = !flag19;
			obj3 = obj35;
			obj33 = obj30;
			obj34 = obj31;
			if (obj41 != null)
			{
				continue;
			}
			goto IL_0711;
			IL_04ee:
			// not recovered: Method not found @186D9C8
			obj30 = 0;
			goto IL_0b5e;
			IL_0b5e:
			// not recovered: Unmanaged memory load: [v908 @ X0_v38+8]
			num2 = 0;
			// not recovered: Indirect call: [v908 @ X0_v38] (should have been resolved before IL gen)
			object obj42 = obj43 & 1;
			bool flag20 = obj42 == null;
			obj3 = obj35;
			if (flag20)
			{
				break;
			}
			if (obj31 != null)
			{
				object obj44 = obj31;
				// not recovered: Unmanaged memory load: [v914 @ X8_v32+126]
				array = (Transform[])0;
				// not recovered: Unmanaged memory load: [v914 @ X8_v32+126]
				if ((nint)0 == 0)
				{
					goto IL_063b;
				}
				// not recovered: Unmanaged memory load: [v914 @ X8_v32+90]
				object obj45 = (nint)0 + (nint)8;
				bool flag21 = flag4;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v963 @ X10_v24-8]
					object obj4 = 0 - obj32;
					// not recovered: Unmanaged memory load: [v963 @ X10_v24-8]
					if (0 == (nint)obj32)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v914 @ X8_v32+126]
					array = (Transform[])(-1);
					obj4 = array - 1;
					bool flag3 = obj4 == null;
					obj35 = obj45 + 16;
					flag4 = (nint)array != 1;
					flag21 = flag4;
					obj45 = obj35;
					if (flag4)
					{
						continue;
					}
					goto IL_063b;
				}
				array = (Transform[])obj45;
				object obj46 = obj44 + obj45;
				object obj47 = obj46 + 304;
				flag4 = flag21;
				obj35 = obj45;
				goto IL_0bec;
			}
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0938;
		}
		obj8 = (object)(&obj2);
		ex2 = null;
		obj13 = 0;
		quaternion = (Quaternion)vector;
		quaternion3 = quaternion2;
		quaternion4 = quaternion2;
		obj21 = obj22;
		obj23 = obj24;
		obj15 = 7;
		goto IL_0cf0;
		IL_081c:
		// not recovered: Method not found @186D9C8
		obj30 = 0;
		goto IL_0cae;
		IL_0c62:
		bool flag22 = ex2 == null;
		object obj48 = !flag22;
		if (obj48 != null)
		{
			goto IL_099a;
		}
		bool flag23 = obj13 == null;
		object obj49 = !flag23;
		ex = ex2;
		if (obj49 == null)
		{
			if ((nint)obj15 != 7)
			{
				bool flag24 = obj15 == null;
				object obj50 = !flag24;
				if (obj50 != null)
				{
					return;
				}
			}
			goto IL_08d9;
		}
		goto IL_09a8;
		IL_0711:
		throw new NullReferenceException();
		IL_08d9:
		float shadowDistance = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = 0f;
		if ((object)_0024lCzrNy != null)
		{
			_0024lCzrNy.Render();
			QualitySettings.shadowDistance = shadowDistance;
			return;
		}
		goto IL_098c;
	}

	[Token(Token = "0x600105E")]
	[Address(RVA = "0x1A0AC7C", Offset = "0x1A06C7C", Length = "0xF8")]
	private void _0024dwcrzU()
	{
		picture.GetPropertyBlock(_0024pjhGAq);
		// not recovered: Unmanaged memory load: [3CD5FE8]
		object obj = 0;
		_0024pjhGAq.SetTexture((string)obj, _0024eGnjmD);
		float time = Time.time;
		float num = staticTime;
		float num2 = time - _0024kwdCvI;
		float num3 = staticTime;
		// not recovered: Unmanaged memory load: [A1DBB4]
		if (num3 < 0f)
		{
			// not recovered: Unmanaged memory load: [A1DBB4]
			num = 0f;
		}
		float num4 = num2 / num;
		double num5 = 1.0 - (double)num4;
		bool flag = num5 < 0.0;
		float value = 0f;
		if (!flag)
		{
			bool flag2 = !(num5 > 1.0);
			value = (float)num5;
			if (!flag2)
			{
				value = 1f;
			}
		}
		// not recovered: Unmanaged memory load: [3CD6018]
		object obj2 = 0;
		_0024pjhGAq.SetFloat((string)obj2, value);
		picture.SetPropertyBlock(_0024pjhGAq);
	}

	[Token(Token = "0x600105F")]
	[Address(RVA = "0x1A0A5EC", Offset = "0x1A065EC", Length = "0x144")]
	private void _0024dpgNgD()
	{
		if (lamps == null)
		{
			return;
		}
		float time = Time.time;
		float num = time;
		// not recovered: Unmanaged memory load: [A1DCE0]
		float num2 = num / 0f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num3 = num2;
		// not recovered: Unmanaged memory load: [A1DCE0]
		float num4 = num3 * 0f;
		float num5 = time - num4;
		bool flag = num5 < 0f;
		float num6 = 0f;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [A1DCE0]
			bool flag2 = !(num5 > 0f);
			num6 = num5;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [A1DCE0]
				num6 = 0f;
			}
		}
		float num7 = num6;
		// not recovered: Unmanaged memory load: [A1D960]
		float num8 = num7 - 0f;
		bool flag3 = num8 < 0f;
		if (_0024kbyPVB == (flag3 ? 1 : 0))
		{
			return;
		}
		Renderer[] array = lamps;
		_0024kbyPVB = (flag3 ? 1 : 0);
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag4;
			if (obj5 != null)
			{
				break;
			}
			bool flag5 = obj4 == null;
			object obj6 = !flag5;
			if (obj6 == null)
			{
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [v60 @ X24_v4+v238 @ X21_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				float num9 = num6;
				// not recovered: Unmanaged memory load: [A1D960]
				float num10 = num9 - 0f;
				bool flag6 = num10 < 0f;
				// not recovered: Unmanaged memory load: [v60 @ X24_v4+v238 @ X21_v5*8]
				((Renderer)0).enabled = flag6;
			}
			obj = array.Length;
			obj3++;
			if ((nint)obj3 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001060")]
	[Address(RVA = "0x1A0B808", Offset = "0x1A07808", Length = "0x3C")]
	public SecurityCams()
	{
		// not recovered: Unmanaged memory load: [A1C4D0]
		width = 0;
		_0024bkJeKm = -1;
		_0024kbyPVB = -1;
		// not recovered: Unmanaged memory load: [A20830]
		framesPerSecond = 0f;
		base._002Ector();
	}
}
