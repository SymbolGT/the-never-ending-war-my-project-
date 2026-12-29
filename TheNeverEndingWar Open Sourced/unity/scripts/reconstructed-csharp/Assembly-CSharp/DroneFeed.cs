using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000182")]
public class DroneFeed : MonoBehaviour
{
	[Token(Token = "0x4000EE6")]
	[FieldOffset(Offset = "0x20")]
	public Material screenMaterial;

	[Token(Token = "0x4000EE7")]
	[FieldOffset(Offset = "0x28")]
	public TMP_FontAsset font;

	[Token(Token = "0x4000EE8")]
	[FieldOffset(Offset = "0x30")]
	public int width;

	[Token(Token = "0x4000EE9")]
	[FieldOffset(Offset = "0x34")]
	public int height;

	[Token(Token = "0x4000EEA")]
	[FieldOffset(Offset = "0x38")]
	public float lens;

	[Token(Token = "0x4000EEB")]
	[FieldOffset(Offset = "0x3C")]
	public float distance;

	[Token(Token = "0x4000EEC")]
	[FieldOffset(Offset = "0x40")]
	public float screenHeight;

	[Token(Token = "0x4000EED")]
	[FieldOffset(Offset = "0x44")]
	public Vector2 textReach;

	[Token(Token = "0x4000EEE")]
	[FieldOffset(Offset = "0x4C")]
	public Vector3 noseOffset;

	[Token(Token = "0x4000EEF")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 noseTilt;

	[Token(Token = "0x4000EF0")]
	[FieldOffset(Offset = "0x64")]
	public float fullPack;

	[Token(Token = "0x4000EF1")]
	[FieldOffset(Offset = "0x68")]
	public float drainPerMinute;

	[Token(Token = "0x4000EF2")]
	[FieldOffset(Offset = "0x6C")]
	public float sagAtFull;

	[Token(Token = "0x4000EF3")]
	private const int _0024xhpKpn = 12;

	[Token(Token = "0x4000EF4")]
	private const string _0024mUsgcC = "N..|..|..|..E..|..|..|..S..|..|..|..W..|..|..|..";

	[Token(Token = "0x4000EF5")]
	private static readonly int _0024oJorvO;

	[Token(Token = "0x4000EF6")]
	[FieldOffset(Offset = "0x70")]
	private Camera _0024zvWuTf;

	[Token(Token = "0x4000EF7")]
	[FieldOffset(Offset = "0x78")]
	private Camera _0024cEkPnQ;

	[Token(Token = "0x4000EF8")]
	[FieldOffset(Offset = "0x80")]
	private RenderTexture _0024Thtetg;

	[Token(Token = "0x4000EF9")]
	[FieldOffset(Offset = "0x88")]
	private Transform _0024dAcJdH;

	[Token(Token = "0x4000EFA")]
	[FieldOffset(Offset = "0x90")]
	private MeshRenderer _0024wHNUAG;

	[Token(Token = "0x4000EFB")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024sfFbBL;

	[Token(Token = "0x4000EFC")]
	[FieldOffset(Offset = "0xA0")]
	private TextMeshPro _0024Ivculs;

	[Token(Token = "0x4000EFD")]
	[FieldOffset(Offset = "0xA8")]
	private TextMeshPro _0024UaddDy;

	[Token(Token = "0x4000EFE")]
	[FieldOffset(Offset = "0xB0")]
	private TextMeshPro _0024bLEmNG;

	[Token(Token = "0x4000EFF")]
	[FieldOffset(Offset = "0xB8")]
	private TextMeshPro _0024tynqdt;

	[Token(Token = "0x4000F00")]
	[FieldOffset(Offset = "0xC0")]
	private TextMeshPro _0024jjIrUt;

	[Token(Token = "0x4000F01")]
	[FieldOffset(Offset = "0xC8")]
	private Transform[] _0024vwHEps;

	[Token(Token = "0x4000F02")]
	[FieldOffset(Offset = "0xD0")]
	private int _0024HBTQUV;

	[Token(Token = "0x4000F03")]
	[FieldOffset(Offset = "0xD4")]
	private CameraClearFlags _0024odnYlF;

	[Token(Token = "0x4000F04")]
	[FieldOffset(Offset = "0xD8")]
	private Color _0024TbAKCg;

	[Token(Token = "0x4000F05")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024PZqEsS;

	[Token(Token = "0x4000F06")]
	[FieldOffset(Offset = "0xEC")]
	private float _0024ziPGKz;

	[Token(Token = "0x4000F07")]
	[FieldOffset(Offset = "0xF0")]
	private float _0024gjeomE;

	[Token(Token = "0x4000F08")]
	[FieldOffset(Offset = "0xF4")]
	private float _0024oqdURf;

	[CompilerGenerated]
	[Token(Token = "0x4000F09")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024GBlPyj;

	[Token(Token = "0x1700017C")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000BEA")]
		[Address(RVA = "0x19927E0", Offset = "0x198E7E0", Length = "0x8")]
		get
		{
			return _0024GBlPyj;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000BEB")]
		[Address(RVA = "0x19927E8", Offset = "0x198E7E8", Length = "0x8")]
		private set
		{
			_0024GBlPyj = value;
		}
	}

	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x19927F0", Offset = "0x198E7F0", Length = "0x518")]
	public void _0024Ddqhbp(Camera _1, Camera _2, GameObject _3)
	{
		object obj = this + 120;
		obj = _1;
		// not recovered: Method not found @1833880
		object obj2 = this + 112;
		obj2 = _2;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v64 @ X20_v3+18]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 == null)
		{
			_0024uaMXXr(_3);
		}
		int cullingMask = ((Camera)obj).cullingMask;
		_0024HBTQUV = cullingMask;
		CameraClearFlags clearFlags = _0024cEkPnQ.clearFlags;
		_0024odnYlF = clearFlags;
		Color backgroundColor = _0024cEkPnQ.backgroundColor;
		Color color = default;
		_0024TbAKCg = color;
		_0024cEkPnQ.cullingMask = 4096;
		((Camera)obj).clearFlags = CameraClearFlags.Color;
		((Camera)obj).backgroundColor = (Color)0;
		object obj4 = this + 128;
		bool flag3 = (UnityEngine.Object)obj4;
		bool flag4 = !flag3;
		object obj5 = !flag4;
		if (obj5 != null)
		{
			goto IL_03e8;
		}
		bool flag5 = HeadsetSettings._0024TuhcKq;
		bool flag6 = !flag5;
		object obj6 = !flag6;
		object obj7 = ~obj6;
		double num = ((obj7 != null) ? 1.0 : 0.75);
		double num2 = num * (double)width;
		// not recovered: Method not found @3AE3D50
		double num3;
		double num4;
		double num5 = default;
		double num6;
		double num7;
		if (num2 < 0.0)
		{
			if (num2 == -0.5)
			{
				num3 = -1.0;
				num4 = num5;
				goto IL_0638;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num6 = num2;
			num7 = -0.5;
		}
		else
		{
			if (num2 == 0.5)
			{
				num3 = 1.0;
				num4 = num5;
				goto IL_0638;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num6 = num2;
			num7 = 0.5;
		}
		goto IL_0682;
		IL_0638:
		num7 = num4 + num3;
		object obj8 = num4 & 1;
		bool flag7 = obj8 == null;
		object obj9 = !flag7;
		num6 = ((obj9 != null) ? num7 : num4);
		goto IL_0682;
		IL_0682:
		double num8 = num * (double)height;
		// not recovered: Method not found @3AE3D50
		double num9;
		double num10;
		double num11;
		if (num8 < 0.0)
		{
			if (num8 == -0.5)
			{
				num9 = -1.0;
				num10 = num5;
				goto IL_0698;
			}
			num10 = num8 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num11 = -0.5;
		}
		else
		{
			if (num8 == 0.5)
			{
				num9 = 1.0;
				num10 = num5;
				goto IL_0698;
			}
			num10 = num8 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num11 = 0.5;
		}
		goto IL_06e2;
		IL_0698:
		num11 = num10 + num9;
		object obj10 = num10 & 1;
		bool flag8 = obj10 == null;
		object obj11 = !flag8;
		if (obj11 != null)
		{
			num10 = num11;
		}
		goto IL_06e2;
		IL_06e2:
		// not recovered: Unmanaged memory load: [3CD5ED8]
		object obj12 = 0;
		RenderTexture renderTexture = new RenderTexture((int)num6, (int)num10, 24, RenderTextureFormat.Default);
		obj4 = renderTexture;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD5EE0]
		object obj13 = 0;
		((UnityEngine.Object)obj4).name = (string)obj13;
		((RenderTexture)obj4).antiAliasing = 2;
		goto IL_03e8;
		IL_03e8:
		((Camera)obj2).stereoTargetEye = StereoTargetEyeMask.None;
		((Camera)obj2).targetTexture = (RenderTexture)obj4;
		((Camera)obj2).ResetProjectionMatrix();
		((Camera)obj2).ResetWorldToCameraMatrix();
		((Camera)obj2).ResetAspect();
		((Camera)obj2).fieldOfView = lens;
		_0024zvWuTf.allowMSAA = true;
		((Camera)obj2).allowHDR = false;
		((Camera)obj2).cullingMask = -4385;
		((Behaviour)obj2).enabled = true;
		Transform parent = _0024cEkPnQ.transform;
		_0024dAcJdH.SetParent(parent, worldPositionStays: false);
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj14 = 0;
		object obj15 = obj14;
		// not recovered: Unmanaged memory load: [v558 @ X8_v10+98]
		object obj16 = 0;
		float num12 = distance;
		// not recovered: Unmanaged memory load: [v276 @ X8_v11+48]
		Vector3 localPosition = (Vector3)(num12 * 0);
		_0024dAcJdH.localPosition = localPosition;
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v562 @ X8_v14+98]
		object obj19 = 0;
		_0024dAcJdH.localRotation = (Quaternion)obj19;
		GameObject gameObject = _0024dAcJdH.gameObject;
		gameObject.SetActive(value: true);
		float time = Time.time;
		_0024PZqEsS = time;
		_0024oqdURf = 0f;
		// not recovered: Unmanaged memory load: [A1C6B8]
		_0024ziPGKz = 0f;
		GameObject gameObject2 = _0024jjIrUt.gameObject;
		gameObject2.SetActive(value: true);
		_0024GBlPyj = true;
	}

	[Token(Token = "0x6000BED")]
	[Address(RVA = "0x1993618", Offset = "0x198F618", Length = "0x910")]
	public unsafe void _0024tWsJkc(Vector3 _1, Vector3 _2, float _3, float _4)
	{
		float deltaTime = Time.deltaTime;
		float time = Time.time;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num = drainPerMinute / 1.1146363E+09f;
		float num2 = _4;
		// not recovered: Unmanaged memory load: [A1DA04]
		float num3 = num2 + 0f;
		double num5 = default;
		double num4 = num5;
		// not recovered: Unmanaged memory load: [A1D90C]
		double num6 = num4 + 0.0;
		float num7 = num3;
		// not recovered: Unmanaged memory load: [A1DC60]
		float num8 = num7 / 0f;
		float num9 = time - _0024PZqEsS;
		float num10 = (float)num6 * num;
		float num11 = deltaTime * num10;
		float num12 = _0024oqdURf + num11;
		bool flag = num8 < 0f;
		_0024oqdURf = num12;
		double num13 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)num8 > 1.0);
			num13 = num8;
			if (!flag2)
			{
				num13 = 1.0;
			}
		}
		double num14 = num13;
		// not recovered: Unmanaged memory load: [A1DB70]
		double num15 = num14 * 0.0;
		double num16 = 1.0 - (double)num9;
		if ((double)num9 < 0.5)
		{
			num15 = num16;
		}
		float num17 = deltaTime * 3f;
		float num18 = deltaTime * 3f;
		float num19 = 0f - num18;
		double num20 = num15 - (double)_0024gjeomE;
		bool flag3 = num20 < 0.0;
		object obj = num20 ^ num20;
		object obj2 = num20 & obj;
		bool flag4 = (nint)obj2 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag5 = flag3 == flag4;
		object obj3 = !flag5;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num19 = num17;
		}
		bool flag6 = num20 < (double)num17;
		object obj5 = !flag6;
		double num21 = num20 - (double)num17;
		bool flag7 = num21 < 0.0;
		bool flag8 = num21 == 0.0;
		object obj6 = num20 ^ (double)num17;
		object obj7 = num20 ^ num21;
		object obj8 = obj6 & obj7;
		bool flag9 = (nint)obj8 < 0;
		float num22 = _0024gjeomE + num19;
		object obj9 = !flag8;
		float num23 = (_0024gjeomE = (((obj5 & obj9) == 0) ? ((float)num15) : num22));
		_0024iLVZeN(num23);
		Transform[] array = _0024vwHEps;
		bool flag10 = _0024vwHEps == null;
		float num24 = 0f;
		int num25 = 0;
		int num26 = 0;
		IntPtr intPtr = default;
		Space space = (Space)(nint)intPtr;
		float num27 = 10604544f;
		DroneFeed droneFeed = this;
		Vector3 vector = _2;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		char[] array2 = (char[])66646016;
		float num28 = _4;
		if (!flag10)
		{
			string text = (string)(10600448 + 1728);
			string text3 = default;
			string text2 = text3;
			Space space2 = (Space)(nint)intPtr;
			float num29 = num19;
			float num30 = num22;
			float num31 = num23;
			Transform[] array3 = _0024vwHEps;
			char[] array4 = null;
			float num39 = default;
			char[] array5 = default;
			int num44 = default;
			float num59 = default;
			string[] array6 = default;
			float num62 = default;
			float num60 = default;
			float num55 = default;
			while (true)
			{
				num27 = array3.Length;
				bool flag11 = (nint)array4 < array3.Length;
				obj5 = !flag11;
				num21 = (double)array4 - (double)array3.Length;
				flag7 = num21 < 0.0;
				flag8 = num21 == 0.0;
				obj6 = array4 ^ array3.Length;
				obj7 = array4 ^ num21;
				obj8 = obj6 & obj7;
				flag9 = (nint)obj8 < 0;
				bool flag12 = (nint)array4 >= array3.Length;
				num24 = 0f;
				num25 = 0;
				num26 = 0;
				text3 = text2;
				space = space2;
				num19 = num29;
				num22 = num30;
				num23 = num31;
				droneFeed = this;
				array = array3;
				vector = _2;
				vector2 = vector3;
				array2 = array4;
				num28 = _4;
				if (!flag12)
				{
					bool flag13 = (nint)array4 < array3.Length;
					obj5 = !flag13;
					num21 = (double)array4 - (double)array3.Length;
					flag7 = num21 < 0.0;
					flag8 = num21 == 0.0;
					obj6 = array4 ^ array3.Length;
					obj7 = array4 ^ num21;
					obj8 = obj6 & obj7;
					flag9 = (nint)obj8 < 0;
					if (obj5 == null)
					{
						array = (Transform[])(object)((object)array3 + (object)array4);
						bool flag14 = (object)array[0] == null;
						num24 = 0f;
						num25 = 0;
						num26 = 0;
						text3 = text2;
						space = space2;
						num19 = num29;
						num22 = num30;
						num23 = num31;
						droneFeed = this;
						vector = _2;
						vector2 = vector3;
						array2 = array4;
						num28 = _4;
						if (flag14)
						{
							break;
						}
						object obj10 = array4 & 1;
						flag7 = (nint)obj10 < 0;
						flag8 = obj10 == null;
						float num32 = deltaTime;
						// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)+v407 @ Z_v7 (System.Boolean)*4]
						num22 = num32 * 0f;
						array[0].Rotate(0f, num22, 0f, Space.Self);
						array = _0024vwHEps;
						array2 = (char[])(array4 + 1);
						bool flag15 = _0024vwHEps == null;
						object obj11 = !flag15;
						num24 = 0f;
						num25 = 0;
						num26 = 0;
						text3 = null;
						space = Space.Self;
						flag9 = false;
						obj5 = 0;
						num19 = 0f;
						num23 = 0f;
						droneFeed = this;
						vector = _2;
						vector2 = vector3;
						num28 = _4;
						text2 = null;
						space2 = Space.Self;
						num29 = 0f;
						num30 = num22;
						num31 = 0f;
						array3 = _0024vwHEps;
						array4 = array2;
						if (obj11 == null)
						{
							break;
						}
						continue;
					}
					goto IL_16f0;
				}
				if ((object)droneFeed._0024jjIrUt == null)
				{
					break;
				}
				GameObject gameObject = droneFeed._0024jjIrUt.gameObject;
				bool flag16 = (object)gameObject == null;
				space = Space.World;
				if (flag16)
				{
					break;
				}
				bool activeSelf = gameObject.activeSelf;
				bool flag17 = (double)num9 < 6.0;
				obj5 = !flag17;
				num21 = (double)num9 - 6.0;
				flag7 = num21 < 0.0;
				flag8 = num21 == 0.0;
				obj6 = (double)num9 ^ 6.0;
				obj7 = (double)num9 ^ num21;
				obj8 = obj6 & obj7;
				flag9 = (nint)obj8 < 0;
				flag12 = !((double)num9 > 6.0);
				space = Space.World;
				if (!flag12)
				{
					bool flag18 = !activeSelf;
					space = Space.World;
					if (!flag18)
					{
						bool flag19 = (object)droneFeed._0024jjIrUt == null;
						space = Space.World;
						num23 = 6f;
						if (flag19)
						{
							break;
						}
						GameObject gameObject2 = droneFeed._0024jjIrUt.gameObject;
						bool flag20 = (object)gameObject2 == null;
						space = Space.World;
						num23 = 6f;
						if (flag20)
						{
							break;
						}
						gameObject2.SetActive(value: false);
						text3 = null;
						space = Space.World;
					}
				}
				float time2 = Time.time;
				if (time2 < droneFeed._0024ziPGKz)
				{
					return;
				}
				float time3 = Time.time;
				float num33 = time3;
				// not recovered: Unmanaged memory load: [A1DAC0]
				float num34 = num33 + 0f;
				droneFeed._0024ziPGKz = num34;
				// not recovered: Method not found @3AE3E50
				Vector3 vector4 = vector;
				// not recovered: Unmanaged memory load: [A1DB54]
				object obj12 = vector4 * 0;
				num19 = (float)obj12 / 1.13587E+09f;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				float num35 = num19 * 1.13587E+09f;
				num22 = (float)obj12 - num35;
				bool flag21 = num22 < 0f;
				obj5 = !flag21;
				flag7 = num22 < 0f;
				flag8 = num22 == 0f;
				obj7 = num22 ^ num22;
				obj8 = num22 & obj7;
				flag9 = (nint)obj8 < 0;
				obj6 = num22;
				num21 = num22;
				num23 = 0f;
				if (!flag7)
				{
					bool flag22 = num22 < 1.13587E+09f;
					obj5 = !flag22;
					float num36 = num22 - 1.13587E+09f;
					flag7 = num36 < 0f;
					flag8 = num36 == 0f;
					obj6 = num22 ^ 0x43B40000;
					obj7 = num22 ^ num36;
					obj8 = obj6 & obj7;
					flag9 = (nint)obj8 < 0;
					flag12 = !(num22 > 1.13587E+09f);
					num21 = num36;
					num23 = num22;
					if (!flag12)
					{
						num21 = num36;
						num23 = 1.13587E+09f;
					}
				}
				// not recovered: Unmanaged memory load: [3CD5FB8]
				text = (string)0;
				array = (Transform[])(object)text;
				if (text == null)
				{
					break;
				}
				float num37 = num23 / 1.13587E+09f;
				// not recovered: Unmanaged memory load: [v532 @ X8_v9 (UnityEngine.Transform[])+10]
				vector = (Vector3)(num37 * 0);
				// not recovered: Method not found @3AE3D50
				double num38;
				if (vector < (object)0)
				{
					bool flag23 = vector < (object)(-0.5);
					obj5 = !flag23;
					num21 = (double)vector - -0.5;
					flag7 = num21 < 0.0;
					flag8 = num21 == 0.0;
					obj6 = vector ^ -0.5;
					obj7 = vector ^ num21;
					obj8 = obj6 & obj7;
					flag9 = (nint)obj8 < 0;
					if (vector == (Vector3)(object)(-0.5))
					{
						num38 = -1.0;
						num23 = num39;
						goto IL_1b89;
					}
					double num40 = (double)vector + -0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					num22 = -0.5f;
					num23 = (float)num40;
					vector2 = vector;
				}
				else
				{
					bool flag24 = vector < (object)0.5;
					obj5 = !flag24;
					num21 = (double)vector - 0.5;
					flag7 = num21 < 0.0;
					flag8 = num21 == 0.0;
					obj6 = vector ^ 0.5;
					obj7 = vector ^ num21;
					obj8 = obj6 & obj7;
					flag9 = (nint)obj8 < 0;
					if (vector == (Vector3)(object)0.5)
					{
						num38 = 1.0;
						num23 = num39;
						goto IL_1b89;
					}
					double num41 = (double)vector + 0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					num22 = 0.5f;
					num23 = (float)num41;
					vector2 = vector;
				}
				goto IL_1bfc;
				IL_1bfc:
				// not recovered: Unmanaged memory load: [3CD5F70]
				array = (Transform[])0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool flag25 = array5 == null;
				object obj13 = 66646016;
				space = (Space)17;
				num27 = 1.13587E+09f;
				if (flag25)
				{
					break;
				}
				bool flag26 = array5.Length < 1;
				object obj14 = !flag26;
				double num42 = (double)array5.Length - 1.0;
				bool flag27 = num42 < 0.0;
				bool flag28 = num42 == 0.0;
				object obj15 = array5.Length ^ 1;
				object obj16 = array5.Length ^ num42;
				object obj17 = obj15 & obj16;
				bool flag29 = (nint)obj17 < 0;
				bool flag30 = array5.Length < 1;
				float num46;
				if (!flag30)
				{
					object obj18 = array5 + 32;
					object obj19 = vector2 - 8;
					int num43 = num44;
					float num45 = 0f;
					space = (Space)17;
					flag12 = flag30;
					flag9 = flag29;
					obj8 = obj17;
					obj7 = obj16;
					obj6 = obj15;
					flag8 = flag28;
					flag7 = flag27;
					num21 = num42;
					obj5 = obj14;
					num27 = 1.13587E+09f;
					Vector3 vector5 = vector2;
					while (true)
					{
						string text4 = text;
						bool flag31 = text == null;
						num44 = num43;
						num46 = num45;
						obj13 = 66646016;
						array = (Transform[])vector5;
						array2 = array5;
						if (flag31)
						{
							break;
						}
						float num47 = (float)obj19 + num45;
						num27 = num47 + (float)text4._stringLength;
						num44 = (int)(num27 / text4._stringLength);
						object obj20 = num44 * text4._stringLength;
						int num48 = (int)(num27 - obj20);
						char c = text[num48];
						bool flag32 = num45 < (float)array5.Length;
						object obj21 = !flag32;
						if (obj21 == null)
						{
							vector5 = (Vector3)array5.Length;
							num46 = num45 + 1f;
							bool flag33 = num46 < (float)array5.Length;
							obj14 = !flag33;
							num42 = (double)num46 - (double)array5.Length;
							flag27 = num42 < 0.0;
							flag28 = num42 == 0.0;
							obj15 = num46 ^ array5.Length;
							obj16 = (double)num46 ^ num42;
							obj17 = obj15 & obj16;
							flag29 = (nint)obj17 < 0;
							flag30 = num46 < (float)array5.Length;
							num43 = num44;
							num45 = num46;
							text3 = null;
							space = (Space)num48;
							flag12 = flag30;
							flag9 = flag29;
							obj8 = obj17;
							obj7 = obj16;
							obj6 = obj15;
							flag8 = flag28;
							flag7 = flag27;
							num21 = num42;
							obj5 = obj14;
							if (flag30)
							{
								continue;
							}
							goto IL_0cb3;
						}
						goto IL_16f0;
					}
					break;
				}
				goto IL_0cb3;
				IL_1b89:
				double num49 = (double)num23 + num38;
				object obj22 = num23 & 1;
				flag7 = (nint)obj22 < 0;
				vector2 = ((obj22 != null) ? ((Vector3)num49) : ((Vector3)num23));
				flag9 = false;
				obj5 = 0;
				num22 = (float)num49;
				goto IL_1bfc;
				IL_1d60:
				float num51;
				double num52;
				double num50 = (double)num51 + num52;
				object obj23 = num51 & 1;
				bool flag34 = obj23 == null;
				object obj24 = !flag34;
				if (obj24 != null)
				{
					num51 = (float)num50;
				}
				num22 = (float)num50;
				goto IL_1db2;
				IL_1db2:
				// not recovered: Unmanaged memory load: [3CD5F78]
				int num53 = 0;
				// not recovered: Unmanaged memory load: [3CD5FB0]
				num44 = 0;
				array2 = (char[])(object)droneFeed._0024tynqdt;
				float num54 = num51 - 33f;
				bool flag35 = num54 < 0f;
				bool flag36 = num54 == 0f;
				object obj25 = num51 ^ 0x21;
				object obj26 = num51 ^ num54;
				object obj27 = obj25 & obj26;
				bool flag37 = (nint)obj27 < 0;
				bool flag38 = flag35 == flag37;
				object obj28 = !flag36;
				object obj29 = flag38 & obj28;
				object obj30 = ~obj29;
				if (obj30 != null)
				{
					// not recovered: Unmanaged memory load: [3CD5FB0]
					num53 = 0;
				}
				bool flag39 = num51 < 66f;
				obj5 = !flag39;
				num21 = (double)num51 - 66.0;
				flag7 = num21 < 0.0;
				flag8 = num21 == 0.0;
				obj6 = num51 ^ 0x42;
				obj7 = (double)num51 ^ num21;
				obj8 = obj6 & obj7;
				flag9 = (nint)obj8 < 0;
				bool flag40 = flag7 == flag9;
				object obj31 = !flag8;
				if (((flag40 & obj31) ? 1 : 0) != 0)
				{
					// not recovered: Unmanaged memory load: [3CD5FA8]
					array = (Transform[])0;
				}
				else
				{
					array = (Transform[])num53;
				}
				text = (string)(object)array;
				string text5 = num25.ToString();
				string text6 = (string)(object)array + text5;
				bool flag41 = array2 == null;
				float num56;
				num55 = num56;
				float num57;
				num24 = num57;
				object obj32 = 0;
				obj13 = 66646016;
				text3 = null;
				space = (Space)text5;
				num27 = num53;
				num23 = num51;
				num28 = (float)num5;
				if (flag41)
				{
					break;
				}
				nint num58 = (nint)array2;
				// not recovered: Indirect call: [v1211 @ X8_v41 (Il2CppClass<System.Char[]>)+530] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj33 = 0;
				// not recovered: Unmanaged memory load: [3CD48D8]
				object obj34 = 0;
				object obj35 = obj33;
				object obj36 = obj34;
				// not recovered: Unmanaged memory load: [v1221 @ X8_v44+98]
				object obj37 = 0;
				// not recovered: Unmanaged memory load: [v1222 @ X0_v49+DC]
				num27 = 0f;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v45+24]
				num28 = 0f;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v45+2C]
				vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v45+24]
				bool flag42 = Physics.Raycast(_1, (Vector3)0, out var _, 200f, 1, QueryTriggerInteraction.Ignore);
				flag7 = (flag42 ? 1 : 0) < (false ? 1 : 0);
				num23 = ((!flag42) ? 0f : num59);
				// not recovered: Unmanaged memory load: [3CD4B68]
				array = (Transform[])0;
				droneFeed = (DroneFeed)(object)droneFeed._0024bLEmNG;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string text7 = num60.ToString((string)((float*)(nint)num46)->m_value);
				bool flag43 = array6 == null;
				num60 = num23;
				num55 = num56;
				num24 = num57;
				num25 = (int)num51;
				float num61 = 1.128792E+09f;
				vector3 = vector;
				obj32 = 0;
				string text8 = null;
				obj13 = 66646016;
				text3 = null;
				space = (Space)((float*)(nint)num46)->m_value;
				text = (string)66646016;
				flag9 = false;
				obj5 = 0;
				num20 = num28;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v45+28]
				num17 = 0f;
				num19 = num62;
				num22 = num59;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v45+28]
				vector2 = (Vector3)0;
				array2 = (char[])(object)array6;
				if (flag43)
				{
					break;
				}
				object obj38 = array6 + 32;
				obj38 = text7;
				// not recovered: Method not found @1833880
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				// not recovered: Unmanaged memory load: [3CD5FD8]
				object obj39 = 0;
				object obj40 = array6 + 40;
				obj40 = obj39;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD5FC8]
				obj13 = 0;
				float num63 = num23 * 2.2906493E+09f;
				object obj41 = num63 >> 32;
				float num64 = (float)obj41 + num23;
				num27 = num64 >> 5;
				num46 = num27 + num64;
				string text9 = num26.ToString((string)obj13);
				// not recovered: Unmanaged memory load: [v629 @ X21_v14-10]
				bool flag44 = (nint)0 < (nint)2;
				object obj42 = !flag44;
				// not recovered: Unmanaged memory load: [v629 @ X21_v14-10]
				object obj43 = -2;
				bool flag45 = obj43 == null;
				object obj44 = ~obj42;
				object obj45 = obj44 | flag45;
				if (obj45 == null)
				{
					object obj46 = array6 + 48;
					obj46 = text9;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD5F98]
					object obj47 = 0;
					text = (string)(array6 + 56);
					text = (string)obj47;
					// not recovered: Method not found @1833880
					float num65 = num46 * 60f;
					float num66 = num23 - num65;
					string text10 = num26.ToString((string)obj13);
					// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)-20]
					array = (Transform[])0;
					// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)-20]
					bool flag46 = (nint)0 < (nint)4;
					obj5 = !flag46;
					// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)-20]
					num21 = 0.0 - 4.0;
					flag7 = num21 < 0.0;
					flag8 = num21 == 0.0;
					// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)-20]
					obj6 = (nint)0 ^ (nint)4;
					// not recovered: Unmanaged memory load: [v340 @ X21_v2 (System.String)-20]
					obj7 = 0 ^ num21;
					obj8 = obj6 & obj7;
					flag9 = (nint)obj8 < 0;
					object obj48 = ~obj5;
					if (((obj48 | flag8) ? 1 : 0) == 0)
					{
						object obj49 = array6 + 64;
						obj49 = text10;
						// not recovered: Method not found @1833880
						string text11 = string.Concat(array6);
						bool flag47 = (object)droneFeed._0024bLEmNG == null;
						num60 = num23;
						num55 = num56;
						num24 = num57;
						num25 = (int)num51;
						num26 = (int)num66;
						num61 = 1.128792E+09f;
						vector3 = vector;
						obj32 = 0;
						text8 = null;
						text3 = null;
						space = Space.World;
						num20 = num28;
						// not recovered: Unmanaged memory load: [v1223 @ X8_v45+28]
						num17 = 0f;
						num19 = num62;
						num22 = num59;
						// not recovered: Unmanaged memory load: [v1223 @ X8_v45+28]
						vector2 = (Vector3)0;
						array2 = (char[])(object)array6;
						if (flag47)
						{
							break;
						}
						nint num67 = (nint)droneFeed;
						// not recovered: Indirect call: [v840 @ X8_v67 (Il2CppClass<DroneFeed>)+530] (should have been resolved before IL gen)
						return;
					}
				}
				goto IL_16f0;
				IL_0cb3:
				text = (string)(object)droneFeed._0024Ivculs;
				string text12 = ((string)null).CreateString(array5);
				// not recovered: Unmanaged memory load: [3CD5FD0]
				object obj50 = 0;
				// not recovered: Unmanaged memory load: [3CD5F80]
				num27 = 0f;
				text3 = (string)((float*)(nint)num27)->m_value;
				string text13 = (string)obj50 + text12 + (string)((float*)(nint)num27)->m_value;
				bool flag48 = (object)droneFeed._0024Ivculs == null;
				text8 = null;
				obj13 = 66646016;
				space = (Space)text12;
				flag12 = flag30;
				flag9 = flag29;
				obj8 = obj17;
				obj7 = obj16;
				obj6 = obj15;
				flag8 = flag28;
				flag7 = flag27;
				num21 = num42;
				obj5 = obj14;
				array = (Transform[])obj50;
				array2 = array5;
				if (flag48)
				{
					break;
				}
				nint num68 = (nint)text;
				// not recovered: Indirect call: [v1014 @ X8_v26 (Il2CppClass<System.String>)+530] (should have been resolved before IL gen)
				num19 = droneFeed.sagAtFull;
				float num69 = droneFeed.fullPack - droneFeed._0024oqdURf;
				float num70 = (float)num5 * droneFeed.sagAtFull;
				num56 = num69 - num70;
				// not recovered: Unmanaged memory load: [3CD5F90]
				object obj51 = 0;
				array2 = (char[])(object)droneFeed._0024UaddDy;
				float num71 = num56;
				// not recovered: Unmanaged memory load: [A1DD90]
				bool flag49 = num71 < 0f;
				obj5 = !flag49;
				double num72 = num56;
				// not recovered: Unmanaged memory load: [A1DD90]
				num21 = num72 - 0.0;
				flag7 = num21 < 0.0;
				flag8 = num21 == 0.0;
				float num73 = num56;
				// not recovered: Unmanaged memory load: [A1DD90]
				obj6 = num73 ^ 0;
				obj7 = (double)num56 ^ num21;
				obj8 = obj6 & obj7;
				flag9 = (nint)obj8 < 0;
				float num74 = num56;
				// not recovered: Unmanaged memory load: [A1DD90]
				if (num74 < 0f)
				{
					// not recovered: Unmanaged memory load: [A1DD90]
					num56 = 0f;
				}
				num57 = num56 / 6f;
				string text14 = num24.ToString((string)obj51);
				// not recovered: Unmanaged memory load: [3CD5FC0]
				num46 = 0f;
				string text15 = num55.ToString((string)((float*)(nint)num46)->m_value);
				// not recovered: Unmanaged memory load: [3CD5F88]
				array = (Transform[])0;
				// not recovered: Unmanaged memory load: [3CD5FA0]
				num27 = 0f;
				text8 = (string)((float*)(nint)num27)->m_value;
				string text16 = text14 + (string)(object)array + text15 + (string)((float*)(nint)num27)->m_value;
				bool flag50 = array2 == null;
				num55 = num56;
				num24 = num57;
				obj32 = 0;
				obj13 = 66646016;
				text3 = text15;
				space = (Space)array;
				text = text14;
				flag12 = flag30;
				num22 = num57;
				num23 = num56;
				if (flag50)
				{
					break;
				}
				nint num75 = (nint)array2;
				// not recovered: Indirect call: [v1047 @ X8_v32 (Il2CppClass<System.Char[]>)+530] (should have been resolved before IL gen)
				bool flag51 = num28 < 0f;
				double num76 = 0.0;
				if (!flag51)
				{
					bool flag52 = !((double)num28 > 1.0);
					num76 = num28;
					if (!flag52)
					{
						num76 = 1.0;
					}
				}
				double num77 = num76 * 3266183168.0;
				num5 = num77 + 1120272384.0;
				// not recovered: Method not found @3AE3D50
				if (num5 < 0.0)
				{
					if (num5 == -0.5)
					{
						num52 = -1.0;
						num51 = num39;
						goto IL_1d60;
					}
					num51 = (float)num5 + -0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					num22 = -0.5f;
				}
				else
				{
					if (num5 == 0.5)
					{
						num52 = 1.0;
						num51 = num39;
						goto IL_1d60;
					}
					num51 = (float)num5 + 0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					num22 = 0.5f;
				}
				goto IL_1db2;
				IL_16f0:
				throw new IndexOutOfRangeException();
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x1993FE8", Offset = "0x198FFE8", Length = "0x60")]
	public void _0024Irktnf()
	{
		if (~(_0024GBlPyj ? 1u : 0u) == 0)
		{
			_0024zvWuTf.enabled = false;
			GameObject gameObject = _0024jjIrUt.gameObject;
			gameObject.SetActive(value: false);
			_0024iLVZeN(2f);
		}
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x1994048", Offset = "0x1990048", Length = "0x14C")]
	public void _0024sZunbj()
	{
		if (~(_0024GBlPyj ? 1u : 0u) == 0)
		{
			_0024GBlPyj = false;
			if ((bool)_0024zvWuTf)
			{
				_0024zvWuTf.enabled = false;
				_0024zvWuTf.targetTexture = null;
			}
			if ((bool)_0024dAcJdH)
			{
				GameObject gameObject = _0024dAcJdH.gameObject;
				gameObject.SetActive(value: false);
				Transform parent = transform;
				_0024dAcJdH.SetParent(parent, worldPositionStays: false);
			}
			if ((bool)_0024cEkPnQ)
			{
				_0024cEkPnQ.cullingMask = _0024HBTQUV;
				_0024cEkPnQ.clearFlags = _0024odnYlF;
				_0024cEkPnQ.backgroundColor = _0024TbAKCg;
			}
		}
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x1994194", Offset = "0x1990194", Length = "0x80")]
	private void OnDestroy()
	{
		if ((bool)_0024Thtetg)
		{
			_0024Thtetg.Release();
		}
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x1993F28", Offset = "0x198FF28", Length = "0xC0")]
	private void _0024iLVZeN(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD5FE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5FE0]
		object obj2 = 0;
		_0024sfFbBL.SetTexture((string)obj, _0024Thtetg);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v94 @ X8_v7+98]
		object obj4 = 0;
		_0024sfFbBL.SetFloat((int)obj4, _1);
		_0024wHNUAG.SetPropertyBlock(_0024sfFbBL);
	}

	[Token(Token = "0x6000BF2")]
	[Address(RVA = "0x1992D08", Offset = "0x198ED08", Length = "0x910")]
	private void _0024uaMXXr(GameObject _1)
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5EE8]
		object obj3 = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj4 = this + 152;
		obj4 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		GameObject gameObject = new GameObject((string)obj3);
		string text = (string)obj3;
		bool flag = (object)gameObject == null;
		TextAlignmentOptions textAlignmentOptions = (TextAlignmentOptions)0;
		Quaternion quaternion;
		List<System.__Canon> list;
		float num5;
		if (!flag)
		{
			Transform transform = gameObject.transform;
			object obj5 = this + 136;
			obj5 = transform;
			// not recovered: Method not found @1833880
			bool flag2 = obj5 == null;
			textAlignmentOptions = (TextAlignmentOptions)0;
			text = (string)(object)transform;
			if (!flag2)
			{
				GameObject gameObject2 = ((Component)obj5).gameObject;
				bool flag3 = (object)gameObject2 == null;
				textAlignmentOptions = (TextAlignmentOptions)0;
				text = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD4B38]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [3CD4930]
					object obj7 = 0;
					gameObject2.layer = 12;
					Mesh mesh = new Mesh();
					// not recovered: Unknown call target operand: "SzArrayNew"
					Vector3[] array = default;
					bool flag4 = array == null;
					textAlignmentOptions = (TextAlignmentOptions)0;
					text = (string)4;
					if (!flag4)
					{
						bool flag5 = array.Length == 0;
						textAlignmentOptions = (TextAlignmentOptions)0;
						text = (string)(object)array;
						if (!flag5)
						{
							bool flag6 = array.Length == 1;
							_ = 0;
							float num = screenHeight * 0.5f;
							double num2 = (double)screenHeight * 0.5;
							float num3 = (float)(0.0 - num2);
							float num4 = num * (float)width;
							num5 = num4 / (float)height;
							object obj8 = 0f - num5;
							textAlignmentOptions = (TextAlignmentOptions)0;
							text = (string)(object)array;
							if (!flag6)
							{
								bool flag7 = array.Length < 2;
								object obj9 = !flag7;
								object obj10 = array.Length - 2;
								bool flag8 = obj10 == null;
								_ = 0;
								object obj11 = ~obj9;
								object obj12 = obj11 | flag8;
								textAlignmentOptions = (TextAlignmentOptions)0;
								text = (string)(object)array;
								if (obj12 == null)
								{
									bool flag9 = array.Length == 3;
									_ = 0;
									textAlignmentOptions = (TextAlignmentOptions)0;
									text = (string)(object)array;
									if (!flag9)
									{
										_ = 0;
										bool flag10 = (object)mesh == null;
										textAlignmentOptions = (TextAlignmentOptions)0;
										text = (string)(object)array;
										if (!flag10)
										{
											// not recovered: Unmanaged memory load: [3CD4E08]
											object obj13 = 0;
											mesh.vertices = array;
											// not recovered: Unknown call target operand: "SzArrayNew"
											Vector2[] array2 = default;
											bool flag11 = array2 == null;
											textAlignmentOptions = (TextAlignmentOptions)0;
											text = (string)4;
											if (!flag11)
											{
												bool flag12 = array2.Length == 0;
												textAlignmentOptions = (TextAlignmentOptions)0;
												text = (string)(object)array2;
												if (!flag12)
												{
													bool flag13 = array2.Length == 1;
													// not recovered: Unmanaged memory load: [3CD5B30]
													object obj14 = 0;
													object obj15 = obj14;
													// not recovered: Unmanaged memory load: [v676 @ X10_v5+98]
													object obj16 = 0;
													num5 = (float)obj16;
													textAlignmentOptions = (TextAlignmentOptions)0;
													text = (string)(object)array2;
													if (!flag13)
													{
														object obj17 = obj14;
														bool flag14 = array2.Length < 2;
														object obj18 = !flag14;
														object obj19 = array2.Length - 2;
														bool flag15 = obj19 == null;
														// not recovered: Unmanaged memory load: [v680 @ X10_v7+98]
														object obj20 = 0;
														// not recovered: Unmanaged memory load: [v379 @ X10_v8+10]
														num5 = 0f;
														// not recovered: Unmanaged memory load: [v379 @ X10_v8+10]
														_ = 0;
														object obj21 = ~obj18;
														object obj22 = obj21 | flag15;
														textAlignmentOptions = (TextAlignmentOptions)0;
														text = (string)(object)array2;
														if (obj22 == null)
														{
															object obj23 = obj14;
															bool flag16 = array2.Length == 3;
															// not recovered: Unmanaged memory load: [v686 @ X10_v9+98]
															int num6 = 0;
															// not recovered: Unmanaged memory load: [v856 @ X10_v13 (System.Int32)+8]
															num5 = 0f;
															// not recovered: Unmanaged memory load: [v856 @ X10_v13 (System.Int32)+8]
															_ = 0;
															textAlignmentOptions = (TextAlignmentOptions)0;
															text = (string)(object)array2;
															if (!flag16)
															{
																object obj24 = obj14;
																// not recovered: Unmanaged memory load: [v691 @ X8_v10+98]
																object obj25 = 0;
																// not recovered: Unmanaged memory load: [v505 @ X8_v11+28]
																num5 = 0f;
																// not recovered: Unmanaged memory load: [3CD4B30]
																object obj26 = 0;
																// not recovered: Unmanaged memory load: [v505 @ X8_v11+28]
																_ = 0;
																mesh.uv = array2;
																// not recovered: Unknown call target operand: "SzArrayNew"
																int[] array3 = default;
																bool flag17 = array3 == null;
																textAlignmentOptions = (TextAlignmentOptions)0;
																text = (string)6;
																if (!flag17)
																{
																	nint num7 = (nint)array3;
																	int num8 = array3.Length;
																	// not recovered: Unmanaged memory load: [v700 @ X8_v12 (Il2CppClass<System.Int32[]>)+FC]
																	object obj27 = (nint)num8 * (nint)0;
																	bool flag18 = (nint)obj27 < 25;
																	object obj28 = !flag18;
																	if (obj28 == null)
																	{
																		object obj29 = array3 + 32;
																		// not recovered: Unmanaged memory load: [3CD4B40]
																		object obj30 = 0;
																		// not recovered: Method not found @3AE3D60
																		mesh.triangles = array3;
																		mesh.RecalculateBounds();
																		bool flag19 = obj5 == null;
																		textAlignmentOptions = (TextAlignmentOptions)0;
																		text = null;
																		if (!flag19)
																		{
																			GameObject gameObject3 = ((Component)obj5).gameObject;
																			bool flag20 = (object)gameObject3 == null;
																			textAlignmentOptions = (TextAlignmentOptions)0;
																			text = null;
																			if (!flag20)
																			{
																				// not recovered: Unmanaged memory load: [3CD4948]
																				object obj31 = 0;
																				text = (string)obj31;
																				// not recovered: Method not found @1E8AC94
																				MeshFilter meshFilter = default;
																				bool flag21 = (object)meshFilter == null;
																				textAlignmentOptions = (TextAlignmentOptions)0;
																				if (!flag21)
																				{
																					meshFilter.sharedMesh = mesh;
																					bool flag22 = obj5 == null;
																					textAlignmentOptions = (TextAlignmentOptions)0;
																					text = (string)(object)mesh;
																					if (!flag22)
																					{
																						GameObject gameObject4 = ((Component)obj5).gameObject;
																						bool flag23 = (object)gameObject4 == null;
																						textAlignmentOptions = (TextAlignmentOptions)0;
																						text = null;
																						if (!flag23)
																						{
																							// not recovered: Unmanaged memory load: [3CD4950]
																							object obj32 = 0;
																							// not recovered: Method not found @1E8AC94
																							object obj33 = this + 144;
																							string text2 = default;
																							obj33 = text2;
																							// not recovered: Method not found @1833880
																							bool flag24 = obj33 == null;
																							textAlignmentOptions = (TextAlignmentOptions)0;
																							text = text2;
																							if (!flag24)
																							{
																								((Renderer)obj33).sharedMaterial = screenMaterial;
																								bool flag25 = (object)_0024wHNUAG == null;
																								textAlignmentOptions = (TextAlignmentOptions)0;
																								text = (string)(object)screenMaterial;
																								if (!flag25)
																								{
																									_0024wHNUAG.shadowCastingMode = ShadowCastingMode.Off;
																									bool flag26 = obj33 == null;
																									textAlignmentOptions = (TextAlignmentOptions)0;
																									text = null;
																									if (!flag26)
																									{
																										// not recovered: Unmanaged memory load: [3CD5F68]
																										object obj34 = 0;
																										((Renderer)obj33).receiveShadows = false;
																										text = (string)obj34;
																										float num9 = (float)(0 - textReach);
																										// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																										nint num10 = 0;
																										// not recovered: Unmanaged memory load: [A1D998]
																										TextMeshPro textMeshPro = _0024kmurUg((string)obj34, num9, num10, 0f, TextAlignmentOptions.TopLeft);
																										bool flag27 = (object)textMeshPro == null;
																										// not recovered: Unmanaged memory load: [A1D998]
																										num = 0f;
																										num5 = num9;
																										// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																										num3 = 0f;
																										textAlignmentOptions = TextAlignmentOptions.TopLeft;
																										if (!flag27)
																										{
																											// not recovered: Unmanaged memory load: [3CD5F30]
																											object obj35 = 0;
																											nint num11 = (nint)textMeshPro;
																											// not recovered: Unmanaged memory load: [3CD5F50]
																											object obj36 = 0;
																											// not recovered: Indirect call: [v120 @ X9_v7 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
																											text = (string)obj36;
																											Vector2 vector = textReach;
																											// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																											nint num12 = 0;
																											// not recovered: Unmanaged memory load: [A1D998]
																											TextMeshPro textMeshPro2 = _0024kmurUg((string)obj36, (float)vector, num12, 0f, TextAlignmentOptions.TopRight);
																											bool flag28 = (object)textMeshPro2 == null;
																											// not recovered: Unmanaged memory load: [A1D998]
																											num = 0f;
																											num5 = (float)textReach;
																											// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																											num3 = 0f;
																											textAlignmentOptions = TextAlignmentOptions.TopRight;
																											if (!flag28)
																											{
																												// not recovered: Unmanaged memory load: [3CD5F60]
																												object obj37 = 0;
																												// not recovered: Unmanaged memory load: [3CD5F28]
																												object _2 = 0;
																												nint num13 = (nint)textMeshPro2;
																												// not recovered: Unmanaged memory load: [3CD5F38]
																												object obj38 = 0;
																												// not recovered: Indirect call: [v121 @ X9_v8 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
																												// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																												TextMeshPro textMeshPro3 = _0024kmurUg((string)_2, 0f, 0f, 1f, TextAlignmentOptions.Top);
																												object obj39 = this + 160;
																												obj39 = textMeshPro3;
																												// not recovered: Method not found @1833880
																												text = (string)obj38;
																												TextMeshPro textMeshPro4 = _0024kmurUg((string)obj38, 0f, 0f, 1f, TextAlignmentOptions.Center);
																												bool flag29 = (object)textMeshPro4 == null;
																												num = 1f;
																												num5 = 0f;
																												num3 = 0f;
																												textAlignmentOptions = TextAlignmentOptions.Center;
																												if (!flag29)
																												{
																													// not recovered: Unmanaged memory load: [3CD5F58]
																													object obj40 = 0;
																													// not recovered: Unmanaged memory load: [3CD5F40]
																													object _3 = 0;
																													// not recovered: Unmanaged memory load: [3CD5F00]
																													object _4 = 0;
																													// not recovered: Unmanaged memory load: [3CD5F20]
																													object _5 = 0;
																													nint num14 = (nint)textMeshPro4;
																													// not recovered: Unmanaged memory load: [3CD5F48]
																													object _6 = 0;
																													// not recovered: Indirect call: [v754 @ X9_v9 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
																													// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																													float _7 = -0;
																													// not recovered: Unmanaged memory load: [A1DCF8]
																													float num15 = 0f;
																													// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+48]
																													float _8 = num15 - 0f;
																													TextMeshPro textMeshPro5 = _0024kmurUg((string)_3, num9, _8, 1f, TextAlignmentOptions.BottomLeft);
																													object obj41 = this + 184;
																													obj41 = textMeshPro5;
																													// not recovered: Method not found @1833880
																													TextMeshPro textMeshPro6 = _0024kmurUg((string)_4, num9, _7, 1f, TextAlignmentOptions.BottomLeft);
																													object obj42 = this + 168;
																													obj42 = textMeshPro6;
																													// not recovered: Method not found @1833880
																													TextMeshPro textMeshPro7 = _0024kmurUg((string)_5, (float)textReach, _7, 1f, TextAlignmentOptions.BottomRight);
																													object obj43 = this + 176;
																													obj43 = textMeshPro7;
																													// not recovered: Method not found @1833880
																													// not recovered: Unmanaged memory load: [A1DD88]
																													num3 = 0f;
																													// not recovered: Unmanaged memory load: [A1DF48]
																													num = 0f;
																													// not recovered: Unmanaged memory load: [A1DD88]
																													nint num16 = 0;
																													// not recovered: Unmanaged memory load: [A1DF48]
																													TextMeshPro textMeshPro8 = _0024kmurUg((string)_6, 0f, num16, 0f, TextAlignmentOptions.Center);
																													object obj44 = this + 192;
																													obj44 = textMeshPro8;
																													// not recovered: Method not found @1833880
																													object obj45 = obj44;
																													bool flag30 = obj44 == null;
																													num5 = 0f;
																													textAlignmentOptions = TextAlignmentOptions.Center;
																													text = (string)(object)textMeshPro8;
																													if (!flag30)
																													{
																														// not recovered: Unmanaged memory load: [3CD5F10]
																														object obj46 = 0;
																														object obj47 = obj45;
																														text = (string)obj46;
																														// not recovered: Unmanaged memory load: [v123 @ X9_v11+538]
																														textAlignmentOptions = (TextAlignmentOptions)0;
																														// not recovered: Indirect call: [v123 @ X9_v11+530] (should have been resolved before IL gen)
																														bool flag31 = (object)_0024zvWuTf == null;
																														num5 = 0f;
																														if (!flag31)
																														{
																															// not recovered: Unmanaged memory load: [3CD47C0]
																															object obj48 = 0;
																															// not recovered: Unmanaged memory load: [3CD5EF8]
																															object obj49 = 0;
																															Transform transform2 = _0024zvWuTf.transform;
																															object obj50 = obj48;
																															// not recovered: Unmanaged memory load: [v327 @ X8_v35+DC]
																															object obj51 = 0;
																															textAlignmentOptions = (TextAlignmentOptions)obj49;
																															// not recovered: Method not found @1F3AE00
																															UnityEngine.Object obj52 = default;
																															bool flag32 = (object)obj52 == null;
																															num5 = 0f;
																															text = (string)(object)transform2;
																															if (!flag32)
																															{
																																// not recovered: Unmanaged memory load: [3CD5F18]
																																object obj53 = 0;
																																obj52.name = (string)obj53;
																																Transform transform3 = ((GameObject)obj52).transform;
																																bool flag33 = (object)transform3 == null;
																																num5 = 0f;
																																textAlignmentOptions = (TextAlignmentOptions)0;
																																text = null;
																																if (!flag33)
																																{
																																	transform3.localPosition = noseOffset;
																																	Transform transform4 = ((GameObject)obj52).transform;
																																	// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+60]
																																	num = 0f;
																																	// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																																	// not recovered: Unmanaged memory load: [A1DFD0]
																																	obj8 = 0;
																																	quaternion = (Quaternion)(noseTilt * noseOffset);
																																	// not recovered: Unmanaged memory load: [this @ X0 (DroneFeed)+60]
																																	float num17 = 0f;
																																	// not recovered: Unmanaged memory load: [A1DFD0]
																																	num3 = num17 * 0f;
																																	Vector3 euler = default;
																																	Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
																																	bool flag34 = (object)transform4 == null;
																																	num5 = (float)quaternion;
																																	textAlignmentOptions = (TextAlignmentOptions)0;
																																	text = null;
																																	if (!flag34)
																																	{
																																		// not recovered: Unmanaged memory load: [3CD5088]
																																		object obj54 = 0;
																																		// not recovered: Unmanaged memory load: [3CD5EF0]
																																		object obj55 = 0;
																																		transform4.localRotation = quaternion;
																																		list = new List<System.__Canon>();
																																		text = (string)obj55;
																																		// not recovered: Method not found @1E8B59C
																																		object obj56 = default;
																																		bool flag35 = obj56 == null;
																																		num5 = (float)quaternion;
																																		textAlignmentOptions = (TextAlignmentOptions)0;
																																		if (!flag35)
																																		{
																																			// not recovered: Unmanaged memory load: [v281 @ X0_v103+18]
																																			object obj57 = 0;
																																			// not recovered: Unmanaged memory load: [v281 @ X0_v103+18]
																																			bool flag36 = (nint)0 < (nint)1;
																																			textAlignmentOptions = (TextAlignmentOptions)0;
																																			if (flag36)
																																			{
																																				goto IL_12f6;
																																			}
																																			// not recovered: Unmanaged memory load: [3CD5F08]
																																			object obj58 = 0;
																																			// not recovered: Unmanaged memory load: [3CD5070]
																																			object obj59 = 0;
																																			object obj60 = 0;
																																			TextAlignmentOptions textAlignmentOptions2 = (TextAlignmentOptions)0;
																																			string text3 = (string)obj55;
																																			while (true)
																																			{
																																				bool flag37 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj60) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj57);
																																				object obj61 = !flag37;
																																				num5 = (float)quaternion;
																																				textAlignmentOptions = textAlignmentOptions2;
																																				text = text3;
																																				if (obj61 != null)
																																				{
																																					break;
																																				}
																																				object obj62 = obj56 + obj60;
																																				// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																				bool flag38 = (nint)0 == 0;
																																				num5 = (float)quaternion;
																																				textAlignmentOptions = textAlignmentOptions2;
																																				text = text3;
																																				if (!flag38)
																																				{
																																					// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																					string text4 = ((UnityEngine.Object)0).name;
																																					bool flag39 = text4 == null;
																																					num5 = (float)quaternion;
																																					textAlignmentOptions = textAlignmentOptions2;
																																					text = null;
																																					if (!flag39)
																																					{
																																						text = (string)obj58;
																																						bool flag40 = text4.StartsWith((string)obj58);
																																						bool flag41 = !flag40;
																																						textAlignmentOptions = (TextAlignmentOptions)0;
																																						if (flag41)
																																						{
																																							goto IL_12a4;
																																						}
																																						bool flag42 = list == null;
																																						num5 = (float)quaternion;
																																						textAlignmentOptions = (TextAlignmentOptions)0;
																																						if (!flag42)
																																						{
																																							System.__Canon[] items = list._items;
																																							obj51 = obj59;
																																							int version = list._version + 1;
																																							list._version = version;
																																							bool flag43 = list._items == null;
																																							num5 = (float)quaternion;
																																							textAlignmentOptions = (TextAlignmentOptions)0;
																																							if (!flag43)
																																							{
																																								bool flag44 = list._size < items.Length;
																																								object obj63 = !flag44;
																																								if (obj63 == null)
																																								{
																																									int size = list._size + 1;
																																									list._size = size;
																																									obj51 = items.Length;
																																									bool flag45 = list._size < items.Length;
																																									object obj64 = !flag45;
																																									num5 = (float)quaternion;
																																									textAlignmentOptions = (TextAlignmentOptions)0;
																																									if (obj64 != null)
																																									{
																																										break;
																																									}
																																									object obj65 = list._items + list._size;
																																									object obj66 = obj65 + 32;
																																									// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																									obj66 = 0;
																																									// not recovered: Method not found @1833880
																																									textAlignmentOptions = (TextAlignmentOptions)0;
																																									// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																									text = (string)0;
																																								}
																																								else
																																								{
																																									// not recovered: Unmanaged memory load: [v857 @ X9_v15+38]
																																									object obj67 = 0;
																																									// not recovered: Unmanaged memory load: [v913 @ X8_v50+58]
																																									textAlignmentOptions = (TextAlignmentOptions)0;
																																									// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																									list.AddWithResize((System.__Canon)0);
																																									// not recovered: Unmanaged memory load: [v330 @ X8_v46+20]
																																									text = (string)0;
																																								}
																																								goto IL_12a4;
																																							}
																																						}
																																					}
																																				}
																																				goto IL_134c;
																																				IL_12a4:
																																				// not recovered: Unmanaged memory load: [v281 @ X0_v103+18]
																																				obj57 = 0;
																																				obj60++;
																																				object obj68 = obj60;
																																				// not recovered: Unmanaged memory load: [v281 @ X0_v103+18]
																																				bool flag46 = (nint)obj68 < 0;
																																				textAlignmentOptions2 = textAlignmentOptions;
																																				text3 = text;
																																				if (flag46)
																																				{
																																					continue;
																																				}
																																				goto IL_12f6;
																																			}
																																			goto IL_135a;
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																		goto IL_134c;
																	}
																	object obj69 = 10653696 + 1401;
																	object obj70 = 10645504 + 675;
																	// not recovered: Method not found @1833D84
																}
																else
																{
																	object obj71 = 10809344 + 1;
																	// not recovered: Method not found @1833D88
																}
																throw new ArgumentNullException();
															}
														}
													}
												}
												goto IL_135a;
											}
										}
										goto IL_134c;
									}
								}
							}
						}
						goto IL_135a;
					}
				}
			}
		}
		goto IL_134c;
		IL_12f6:
		bool flag47 = list == null;
		num5 = (float)quaternion;
		if (!flag47)
		{
			System.__Canon[] array4 = list.ToArray();
			object obj72 = this + 200;
			obj72 = array4;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_134c;
		IL_135a:
		throw new IndexOutOfRangeException();
		IL_134c:
		NullReferenceException ex = new NullReferenceException();
		goto IL_135a;
	}

	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0x1994214", Offset = "0x1990214", Length = "0x2EC")]
	private unsafe TextMeshPro _0024kmurUg(string _1, float _2, float _3, float _4, TextAlignmentOptions _5)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD4970]
			object obj2 = 0;
			// not recovered: Method not found @1E8AC94
			Component component = default;
			if ((object)component != null)
			{
				GameObject gameObject2 = component.gameObject;
				if ((object)gameObject2 != null)
				{
					gameObject2.layer = 12;
					Transform transform = ((TextMeshPro)component).transform;
					if ((object)transform != null)
					{
						transform.SetParent(_0024dAcJdH, worldPositionStays: false);
						if ((bool)font)
						{
							((TMP_Text)component).font = font;
						}
						((TMP_Text)component).fontSize = _4;
						((TMP_Text)component).alignment = _5;
						((TMP_Text)component).textWrappingMode = TextWrappingModes.NoWrap;
						((TMP_Text)component).richText = true;
						nint num = (nint)component;
						// not recovered: Indirect call: [v232 @ X8_v7 (Il2CppClass<UnityEngine.Component>)+2A0] (should have been resolved before IL gen)
						RectTransform rectTransform = ((TMP_Text)component).rectTransform;
						if ((object)rectTransform != null)
						{
							rectTransform.sizeDelta = (Vector2)2.0;
							object obj3 = default;
							string text = ((Enum)(&obj3)).ToString();
							if (text != null)
							{
								// not recovered: Unmanaged memory load: [3CD6008]
								object value = 0;
								// not recovered: Unmanaged memory load: [3CD5FF8]
								object value2 = 0;
								bool flag = text.Contains((string)value);
								bool flag2 = !flag;
								object obj4 = !flag2;
								Vector2 pivot = (Vector2)0;
								if (obj4 == null)
								{
									// not recovered: Unmanaged memory load: [3CD6000]
									object value3 = 0;
									bool flag3 = text.Contains((string)value3);
									bool flag4 = !flag3;
									object obj5 = !flag4;
									object obj6 = ~obj5;
									pivot = ((obj6 != null) ? ((Vector2)0.5) : ((Vector2)1.0));
								}
								bool flag5 = text.StartsWith((string)value2);
								bool flag6 = !flag5;
								object obj7 = !flag6;
								if (obj7 == null)
								{
									// not recovered: Unmanaged memory load: [3CD6010]
									object value4 = 0;
									bool flag7 = text.StartsWith((string)value4);
									bool flag8 = !flag7;
									object obj8 = !flag8;
									object obj9 = ~obj8;
									if (obj9 != null)
									{
									}
								}
								rectTransform.pivot = pivot;
								rectTransform.localPosition = (Vector3)_2;
								return (TextMeshPro)component;
							}
						}
					}
				}
			}
		}
		return (TextMeshPro)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0x1994500", Offset = "0x1990500", Length = "0x58")]
	public DroneFeed()
	{
		// not recovered: Unmanaged memory load: [A1D1C8]
		width = 0;
		// not recovered: Unmanaged memory load: [A1C5B8]
		lens = 0f;
		// not recovered: Unmanaged memory load: [A1C8D0]
		textReach = (Vector2)0;
		screenHeight = 2.2f;
		// not recovered: Unmanaged memory load: [A1E550]
		noseOffset = (Vector3)0;
		sagAtFull = 0.7f;
		// not recovered: Unmanaged memory load: [A1F010]
		_ = 0;
		base._002Ector();
	}

	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0x1994558", Offset = "0x1990558", Length = "0x68")]
	static DroneFeed()
	{
		// not recovered: Unmanaged memory load: [3CD6018]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5FE0]
		object obj2 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		obj4 = num;
	}
}
