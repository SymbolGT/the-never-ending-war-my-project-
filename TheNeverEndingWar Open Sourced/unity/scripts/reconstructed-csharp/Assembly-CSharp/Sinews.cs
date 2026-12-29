using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001F3")]
public class Sinews : MonoBehaviour
{
	[Token(Token = "0x20001F4")]
	private class _0024rnGkIa
	{
		[Token(Token = "0x40014FC")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024Qmlkek;

		[Token(Token = "0x40014FD")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024DtAfKP;

		[Token(Token = "0x40014FE")]
		[FieldOffset(Offset = "0x20")]
		public WarCorpse _0024qmgvMl;

		[Token(Token = "0x40014FF")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 _0024uoUyci;

		[Token(Token = "0x4001500")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 _0024qBOJrs;

		[Token(Token = "0x4001501")]
		[FieldOffset(Offset = "0x40")]
		public readonly Vector3[] _0024mCrTJh;

		[Token(Token = "0x4001502")]
		[FieldOffset(Offset = "0x48")]
		public readonly Vector3[] _0024mreGDO;

		[Token(Token = "0x4001503")]
		[FieldOffset(Offset = "0x50")]
		public float _0024syoaKh;

		[Token(Token = "0x4001504")]
		[FieldOffset(Offset = "0x54")]
		public float _0024rTwtIS;

		[Token(Token = "0x4001505")]
		[FieldOffset(Offset = "0x58")]
		public float _0024TONLYV;

		[Token(Token = "0x4001506")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024FrZcvZ;

		[Token(Token = "0x4001507")]
		[FieldOffset(Offset = "0x60")]
		public float _0024jdOiWe;

		[Token(Token = "0x4001508")]
		[FieldOffset(Offset = "0x64")]
		public byte _0024grYjun;

		[Token(Token = "0x4001509")]
		[FieldOffset(Offset = "0x68")]
		public float _0024ePCshO;

		[Token(Token = "0x6001069")]
		[Address(RVA = "0x1A0C274", Offset = "0x1A08274", Length = "0x80")]
		public _0024rnGkIa()
		{
			// not recovered: Unmanaged memory load: [3CD4930]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj2 = this + 64;
			object obj3 = default;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj4 = this + 72;
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x40014ED")]
	private const int _0024uTAVZq = 8;

	[Token(Token = "0x40014EE")]
	private const int _0024VbJnjV = 5;

	[Token(Token = "0x40014EF")]
	private const int _0024PupZWr = 4;

	[Token(Token = "0x40014F0")]
	private const float _0024DaIQGI = 7f;

	[Token(Token = "0x40014F1")]
	private static Sinews _0024TxgmVX;

	[Token(Token = "0x40014F2")]
	private static float _0024mfWTmh;

	[Token(Token = "0x40014F3")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<_0024rnGkIa> _0024lDVlme;

	[Token(Token = "0x40014F4")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<Vector3> _0024rGLrvg;

	[Token(Token = "0x40014F5")]
	[FieldOffset(Offset = "0x30")]
	private readonly List<Vector3> _0024FjnvaV;

	[Token(Token = "0x40014F6")]
	[FieldOffset(Offset = "0x38")]
	private readonly List<Vector2> _0024RIlgOh;

	[Token(Token = "0x40014F7")]
	[FieldOffset(Offset = "0x40")]
	private readonly List<Color32> _0024VMBwad;

	[Token(Token = "0x40014F8")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<int> _0024McYwOT;

	[Token(Token = "0x40014F9")]
	[FieldOffset(Offset = "0x50")]
	private Mesh _0024zsnFOl;

	[Token(Token = "0x40014FA")]
	[FieldOffset(Offset = "0x58")]
	private MeshRenderer _0024ZzweYy;

	[Token(Token = "0x40014FB")]
	[FieldOffset(Offset = "0x60")]
	private int _0024WzSVlv;

	[Token(Token = "0x1700022D")]
	private static int _0024ZMneaX
	{
		[Token(Token = "0x6001061")]
		[Address(RVA = "0x1A0B844", Offset = "0x1A07844", Length = "0x24")]
		get
		{
			bool flag = HeadsetSettings._0024TuhcKq;
			bool flag2 = !flag;
			object obj = !flag2;
			object obj2 = ~obj;
			if (obj2 == null)
			{
				return 10;
			}
			return 26;
		}
	}

	[Token(Token = "0x6001062")]
	[Address(RVA = "0x1A0B868", Offset = "0x1A07868", Length = "0x380")]
	public static void _0024KoFmQC(Transform _1, Transform _2, Vector3 _3, Vector3 _4, float _5)
	{
		GoreChoice goreChoice = GoreChoice._0024ZMneaX;
		if (!goreChoice || !goreChoice.sinew || !_1 || !_2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD77A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v310 @ X8_v5+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			object obj6 = default;
			GameObject gameObject = new GameObject((string)obj6);
			// not recovered: Unmanaged memory load: [3CD77B0]
			obj6 = 0;
			gameObject.layer = 10;
			// not recovered: Unmanaged memory load: [3CD77A0]
			object obj7 = 0;
			// not recovered: Method not found @1E8AC94
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v361 @ X8_v16+98]
			object obj9 = 0;
			object obj10 = default;
			obj9 = obj10;
			object obj11 = obj;
			// not recovered: Method not found @1833880
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v367 @ X8_v19+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [3CD4B38]
			object obj14 = 0;
			Mesh mesh = new Mesh();
			mesh.name = (string)obj6;
			object obj15 = obj13 + 80;
			obj15 = mesh;
			// not recovered: Method not found @1833880
			object obj16 = obj;
			// not recovered: Unmanaged memory load: [v371 @ X8_v21+98]
			object obj17 = 0;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v226 @ X8_v23+50]
			((Mesh)0).MarkDynamic();
			// not recovered: Unmanaged memory load: [3CD4948]
			object obj19 = 0;
			// not recovered: Method not found @1E8AC94
			object obj20 = obj;
			// not recovered: Unmanaged memory load: [v377 @ X8_v26+98]
			object obj21 = 0;
			object obj22 = obj21;
			// not recovered: Unmanaged memory load: [v227 @ X8_v28+50]
			MeshFilter meshFilter = default;
			meshFilter.sharedMesh = (Mesh)0;
			object obj23 = obj;
			// not recovered: Unmanaged memory load: [v380 @ X8_v29+98]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [3CD4950]
			object obj25 = 0;
			// not recovered: Method not found @1E8AC94
			object obj26 = obj24 + 88;
			object obj27 = default;
			obj26 = obj27;
			// not recovered: Method not found @1833880
			object obj28 = obj;
			// not recovered: Unmanaged memory load: [v384 @ X8_v31+98]
			object obj29 = 0;
			object obj30 = obj29;
			// not recovered: Unmanaged memory load: [v229 @ X8_v33+58]
			((Renderer)0).sharedMaterial = goreChoice.sinew;
			object obj31 = obj;
			// not recovered: Unmanaged memory load: [v386 @ X8_v34+98]
			object obj32 = 0;
			object obj33 = obj32;
			// not recovered: Unmanaged memory load: [v230 @ X8_v36+58]
			((Renderer)0).shadowCastingMode = ShadowCastingMode.Off;
		}
		object obj34 = obj;
		// not recovered: Unmanaged memory load: [A1DE4C]
		float _6 = 0f;
		// not recovered: Unmanaged memory load: [v196 @ X9_v4+98]
		object obj35 = 0;
		// not recovered: Unmanaged memory load: [A1DE4C]
		if (!(_5 < 0f))
		{
			// not recovered: Unmanaged memory load: [A1D9F4]
			bool flag3 = !(_5 > 0f);
			_6 = _5;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [A1D9F4]
				_6 = 0f;
			}
		}
		((Sinews)obj35)._0024zOzhPS(_1, _2, _3, _4, _6);
	}

	[Token(Token = "0x6001063")]
	[Address(RVA = "0x1A0BBE8", Offset = "0x1A07BE8", Length = "0x68C")]
	private void _0024zOzhPS(Transform _1, Transform _2, Vector3 _3, Vector3 _4, float _5)
	{
		int num;
		if (HeadsetSettings._0024TuhcKq)
		{
			Transform transform = _2;
			num = 3;
		}
		else
		{
			int num2 = UnityEngine.Random.Range(5, 8);
			Transform transform = null;
			num = num2;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v108 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [A1D960]
		if (_3 < (object)0)
		{
			object obj4 = 28;
		}
		else
		{
			object obj4 = 64;
		}
		// not recovered: Unmanaged memory load: [A1D960]
		if (_3 < (object)0)
		{
			object obj5 = 32;
		}
		else
		{
			object obj5 = 68;
		}
		// not recovered: Unmanaged memory load: [A1D960]
		if (_3 < (object)0)
		{
			object obj6 = 24;
		}
		else
		{
			object obj6 = 60;
		}
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v131 @ X11_v2]
		object obj8 = default;
		object obj7 = obj8 * 0;
		double num4 = default;
		double num3 = num4;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v126 @ X9_v2]
		double num5 = num3 * 0.0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v131 @ X11_v2]
		object obj9 = _4 * 0;
		double num6 = num4;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v138 @ X10_v3]
		double num7 = num6 * 0.0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v126 @ X9_v2]
		object obj10 = _4 * 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+v138 @ X10_v3]
		object obj11 = obj8 * 0;
		double num8 = (double)obj7 - num5;
		double num9 = num7 - (double)obj9;
		object obj12 = obj10 - obj11;
		double num10 = num8 * num8;
		double num11 = num9 * num9;
		double num12 = num10 + num11;
		object obj13 = obj12 * obj12;
		double num13 = (double)obj13 + num12;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		double num14;
		double num15;
		double num16;
		if (num13 > 0.0)
		{
			num14 = num8 / num13;
			num15 = num9 / num13;
			num16 = (double)obj12 / num13;
		}
		else
		{
			object obj14 = obj;
			// not recovered: Unmanaged memory load: [v188 @ X8_v36+98]
			object obj15 = 0;
			num14 = (double)obj15;
			// not recovered: Unmanaged memory load: [v189 @ X8_v37+4]
			num15 = 0.0;
			// not recovered: Unmanaged memory load: [v189 @ X8_v37+8]
			num16 = 0.0;
		}
		if (num < 1)
		{
			goto IL_0c43;
		}
		double num17 = (double)_4 * num16;
		double num18 = (double)_4 * num15;
		// not recovered: Unmanaged memory load: [A1DFDC]
		double num19 = 0.0;
		// not recovered: Unmanaged memory load: [3CD77B8]
		object obj16 = 0;
		double num20 = num4 * num15;
		double num21 = (double)obj8 * num16;
		double num22 = num4 * num14;
		double num23 = (double)obj8 * num14;
		object obj17 = 10600448 + 1944;
		double num24 = num20 - num21;
		double num25 = num17 - num22;
		double num26 = (double)_4;
		// not recovered: Unmanaged memory load: [A1DFDC]
		double num27 = num26 * 0.0;
		double num28 = num23 - num18;
		double num29 = (double)obj8;
		// not recovered: Unmanaged memory load: [A1DFDC]
		double num30 = num29 * 0.0;
		double num31 = num4;
		// not recovered: Unmanaged memory load: [A1DFDC]
		double num32 = num31 * 0.0;
		object obj18 = 0;
		double num33 = num4;
		double num34 = num30;
		// not recovered: Unmanaged memory load: [A1DB70]
		float num35 = 0f;
		object obj20 = default;
		object obj19 = obj20;
		float num36 = _5;
		object obj30 = default;
		object obj31 = default;
		while (true)
		{
			List<_0024rnGkIa> list = _0024lDVlme;
			if (_0024lDVlme == null)
			{
				break;
			}
			bool flag = HeadsetSettings._0024TuhcKq;
			bool flag2 = !flag;
			object obj21 = !flag2;
			object obj22 = ~obj21;
			object obj23 = ((obj22 != null) ? ((object)26) : ((object)10));
			if (list._size >= (nint)obj23)
			{
				if (_0024lDVlme == null)
				{
					break;
				}
				((List<System.__Canon>)(object)_0024lDVlme).RemoveAt(0);
				Transform transform = null;
			}
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			Vector2 insideUnitCircle2 = UnityEngine.Random.insideUnitCircle;
			float value = UnityEngine.Random.value;
			// not recovered: Unmanaged memory load: [3CD77C0]
			object obj24 = 0;
			_0024rnGkIa obj25 = new _0024rnGkIa();
			if (obj25 == null)
			{
				break;
			}
			object obj26 = obj25 + 16;
			obj26 = _1;
			// not recovered: Method not found @1833880
			object obj27 = obj25 + 24;
			obj27 = _2;
			// not recovered: Method not found @1833880
			if ((object)_1 == null)
			{
				break;
			}
			float num37 = num35 * num36;
			float num38 = (float)num34 * num36;
			// not recovered: Unmanaged memory load: [3CD5BE0]
			object obj28 = 0;
			float num39 = num37 * 0.75f;
			float num40 = num38 * 0.75f;
			// not recovered: Method not found @1E45D68
			object obj29 = obj25 + 32;
			obj29 = obj30;
			// not recovered: Method not found @1833880
			float num41 = (float)num15 * num39;
			float num42 = (float)num14 * num39;
			float num43 = (float)num16 * num39;
			float num44 = (float)obj19 + num41;
			float num45 = (float)num25 * num40;
			float num46 = (float)num24 * num40;
			float num47 = (float)_3 + num42;
			float num48 = (float)num28 * num40;
			float num49 = (float)obj31 + num43;
			float num50 = num45 + num44;
			float num51 = num46 + num47;
			float num52 = num48 + num49;
			float num53 = num50 - (float)num30;
			Vector3 position = (Vector3)((double)num51 - num27);
			float num54 = num52 - (float)num32;
			Vector3 vector = _1.InverseTransformPoint(position);
			if ((object)_2 == null)
			{
				break;
			}
			float num55 = num35 * num36;
			float num56 = (float)num34 * num36;
			float num57 = num55;
			// not recovered: Unmanaged memory load: [A1DB10]
			float num58 = num57 * 0f;
			float num59 = num56;
			// not recovered: Unmanaged memory load: [A1DB10]
			float num60 = num59 * 0f;
			float num61 = num39 + num58;
			float num62 = num40 + num60;
			float num63 = (float)num16 * num61;
			float num64 = (float)num15 * num61;
			float num65 = (float)num14 * num61;
			float num66 = (float)num25 * num62;
			float num67 = (float)num28 * num62;
			float num68 = (float)num24 * num62;
			float num69 = (float)obj31 + num63;
			float num70 = (float)_3 + num65;
			float num71 = (float)obj20 + num64;
			float num72 = value;
			// not recovered: Unmanaged memory load: [A1DF18]
			float num73 = num72 - 0f;
			bool flag3 = num73 < 0f;
			float num74 = num67 + num69;
			float num75 = num68 + num70;
			float num76 = num66 + num71;
			float num77 = (float)num32 + num74;
			float num78 = (float)num30 + num76;
			Vector3 vector2 = (Vector3)(num27 + (double)num75);
			Vector3 vector3 = _2.InverseTransformPoint(vector2);
			obj25._0024qBOJrs = vector2;
			// not recovered: Unmanaged memory load: [A1DEAC]
			nint num79 = 0;
			// not recovered: Unmanaged memory load: [v227 @ X27_v6+v820 @ N_v10 (System.Boolean)*4]
			float num80 = UnityEngine.Random.Range(num79, 0f);
			obj25._0024syoaKh = num80;
			// not recovered: Unmanaged memory load: [A1DDC8]
			nint num81 = 0;
			// not recovered: Unmanaged memory load: [A1DB70]
			float num82 = UnityEngine.Random.Range(num81, 0f);
			obj25._0024rTwtIS = num82;
			float time = Time.time;
			obj25._0024TONLYV = time;
			float num83 = UnityEngine.Random.Range(0f, 3f);
			float num84 = num83 + 7f;
			obj25._0024jdOiWe = num84;
			// not recovered: Unmanaged memory load: [A1DF18]
			int maxExclusive;
			int minInclusive;
			if (value < 0f)
			{
				maxExclusive = 256;
				minInclusive = 215;
			}
			else
			{
				maxExclusive = 140;
				minInclusive = 70;
			}
			int num85 = UnityEngine.Random.Range(minInclusive, maxExclusive);
			obj25._0024grYjun = (byte)num85;
			float value2 = UnityEngine.Random.value;
			float num86 = value2 * 9f;
			obj25._0024ePCshO = num86;
			Vector3 vector4 = _1.TransformPoint(obj25._0024uoUyci);
			Vector3 vector5 = _2.TransformPoint(obj25._0024qBOJrs);
			num35 = (float)obj25._0024qBOJrs - (float)obj25._0024uoUyci;
			// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+38]
			double num87 = 0.0;
			// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+2C]
			num34 = num87 - 0.0;
			// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+3C]
			double num88 = 0.0;
			// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+30]
			num17 = num88 - 0.0;
			object obj32 = 40;
			object obj33 = 0;
			while (true)
			{
				Vector3[] array = obj25._0024mCrTJh;
				Vector3[] array2 = obj25._0024mreGDO;
				double num89 = (double)obj33 / 7.0;
				bool flag4 = num89 < 0.0;
				double num90 = 0.0;
				if (!flag4)
				{
					bool flag5 = !(num89 > 1.0);
					num90 = num89;
					if (!flag5)
					{
						num90 = 1.0;
					}
				}
				if (obj25._0024mreGDO == null)
				{
					break;
				}
				bool flag6 = (nint)obj33 < array2.Length;
				object obj34 = !flag6;
				if (obj34 == null)
				{
					double num91 = (double)num35 * num90;
					double num92 = num34 * num90;
					object obj35 = (object)obj25._0024mreGDO + obj32;
					double num93 = num17 * num90;
					num23 = (double)obj25._0024uoUyci + num91;
					// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+2C]
					num18 = 0.0 + num92;
					// not recovered: Unmanaged memory load: [v558 @ X0_v24 (Sinews+$rnGkIa)+30]
					num22 = 0.0 + num93;
					obj35 = num22;
					if (obj25._0024mCrTJh == null)
					{
						break;
					}
					bool flag7 = (nint)obj33 < array.Length;
					object obj36 = !flag7;
					if (obj36 == null)
					{
						object obj37 = (object)obj25._0024mCrTJh + obj32;
						obj32 += 12;
						obj33++;
						obj37 = num22;
						if ((nint)obj32 != 136)
						{
							continue;
						}
						goto IL_0a79;
					}
				}
				goto IL_0c81;
			}
			break;
			IL_0a79:
			List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024lDVlme;
			if (_0024lDVlme == null)
			{
				break;
			}
			System.__Canon[] items = list2._items;
			object obj38 = obj16;
			int version = list2._version + 1;
			list2._version = version;
			if (list2._items == null)
			{
				break;
			}
			bool flag8 = list2._size < items.Length;
			object obj39 = !flag8;
			if (obj39 == null)
			{
				int size = list2._size + 1;
				list2._size = size;
				bool flag9 = list2._size < items.Length;
				object obj40 = !flag9;
				if (obj40 != null)
				{
					goto IL_0c81;
				}
				object obj41 = list2._items + list2._size;
				object obj42 = obj41 + 32;
				obj42 = obj25;
				// not recovered: Method not found @1833880
				Transform transform = null;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v547 @ X9_v12+38]
				object obj43 = 0;
				// not recovered: Unmanaged memory load: [v944 @ X8_v32+58]
				Transform transform = (Transform)0;
				((List<System.__Canon>)(object)_0024lDVlme).AddWithResize((System.__Canon)(object)obj25);
			}
			obj18++;
			bool flag10 = (nint)obj18 != num;
			num19 = 7.0;
			num33 = 1.0;
			obj19 = obj20;
			num36 = _5;
			if (flag10)
			{
				continue;
			}
			goto IL_0c43;
		}
		goto IL_0c73;
		IL_0c43:
		if ((object)_0024ZzweYy != null)
		{
			_0024ZzweYy.enabled = true;
			return;
		}
		goto IL_0c73;
		IL_0c73:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0c81;
		IL_0c81:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001064")]
	[Address(RVA = "0x1A0C2F4", Offset = "0x1A082F4", Length = "0x1C0")]
	private void LateUpdate()
	{
		List<_0024rnGkIa> list = _0024lDVlme;
		if (list._size != 0)
		{
			float deltaTime = Time.deltaTime;
			List<_0024rnGkIa> list2 = _0024lDVlme;
			int num = list2._size;
			if (list2._size >= 1)
			{
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				object obj = 0;
				float num3 = default;
				do
				{
					num--;
					System.__Canon _ = ((List<System.__Canon>)(object)_0024lDVlme)[num];
					// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+60]
					float num2 = 0f - num3;
					bool flag = obj == null;
					object obj2 = !flag;
					if (obj2 == null)
					{
						obj = 1;
					}
					// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+20]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+20]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [v137 @ X8_v12+21D]
						if ((nint)0 != 0)
						{
							// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
							// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+60]
							int num4 = 0;
						}
					}
					// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+10]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+18]
						if ((bool)(UnityEngine.Object)0)
						{
							// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+60]
							bool flag2 = (nint)0 < (nint)0;
							object obj4 = !flag2;
							// not recovered: Unmanaged memory load: [v121 @ X0_v12 (System.__Canon)+60]
							bool flag3 = (nint)0 == 0;
							object obj5 = ~obj4;
							object obj6 = obj5 | flag3;
							if (obj6 == null)
							{
								_0024hdgTIS((_0024rnGkIa)(object)_, num3);
								continue;
							}
						}
					}
					((List<System.__Canon>)(object)_0024lDVlme).RemoveAt(num);
				}
				while (num > 0);
			}
			_0024kjOFko();
		}
		else if (_0024ZzweYy.enabled)
		{
			_0024ZzweYy.enabled = false;
		}
	}

	[Token(Token = "0x6001065")]
	[Address(RVA = "0x1A0C4B4", Offset = "0x1A084B4", Length = "0x6FC")]
	private static void _0024hdgTIS(_0024rnGkIa _1, float _2)
	{
		object obj;
		object obj2;
		float num;
		double num9;
		object obj8;
		if (_1 != null && (object)_1._0024Qmlkek != null)
		{
			Vector3 vector = _1._0024Qmlkek.TransformPoint(_1._0024uoUyci);
			if ((object)_1._0024DtAfKP != null)
			{
				Vector3 vector2 = _1._0024DtAfKP.TransformPoint(_1._0024qBOJrs);
				// not recovered: Unmanaged memory load: [3CD47E8]
				obj = 0;
				obj2 = obj;
				bool flag = _1._0024FrZcvZ > 0f;
				num = _2;
				if (!flag)
				{
					object obj3 = _1._0024uoUyci - _1._0024qBOJrs;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+2C]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+38]
					object obj4 = num2 - 0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+30]
					double num3 = 0.0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+3C]
					double num4 = num3 - 0.0;
					object obj5 = obj3 * obj3;
					object obj6 = obj4 * obj4;
					object obj7 = obj5 + obj6;
					double num5 = num4 * num4;
					double num6 = num5 + (double)obj7;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					if (!(num6 > (double)_1._0024rTwtIS))
					{
						double num7 = num6;
						// not recovered: Unmanaged memory load: [A1DF24]
						double num8 = num7 * 0.0;
						// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
						num9 = num8 / 7.0;
						obj8 = 0;
						num = _2;
						goto IL_1104;
					}
					float time = Time.time;
					_1._0024FrZcvZ = time;
					float num10 = UnityEngine.Random.Range(3.5f, 6f);
					object obj9 = _1._0024uoUyci + _1._0024qBOJrs;
					if (_1._0024jdOiWe < num10)
					{
						num10 = _1._0024jdOiWe;
					}
					double num11 = (double)obj9 * 0.5;
					_1._0024jdOiWe = num10;
					float time2 = Time.time;
					// not recovered: Unmanaged memory load: [3CD77A8]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v847 @ X8_v56+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v848 @ X8_v57+8]
					bool flag2 = !(time2 > 0f);
					Vector3 vector3 = (Vector3)time2;
					if (!flag2)
					{
						float time3 = Time.time;
						object obj13 = obj10;
						float num12 = time3;
						// not recovered: Unmanaged memory load: [A1DFE0]
						float num13 = num12 + 0f;
						// not recovered: Unmanaged memory load: [v883 @ X8_v64+98]
						object obj14 = 0;
						GoreChoice goreChoice = GoreChoice._0024ZMneaX;
						bool flag3 = goreChoice;
						bool flag4 = !flag3;
						vector3 = (Vector3)num13;
						if (!flag4)
						{
							if ((object)goreChoice == null)
							{
								goto IL_0ddd;
							}
							AudioClip[] snaps = goreChoice.snaps;
							// not recovered: Unmanaged memory load: [A1DF18]
							bool flag5 = GoreChoice._0024MQXyVF(snaps, (Vector3)num11, 0f, 9f);
							vector3 = (Vector3)num11;
						}
					}
					Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
					Vector3 _3 = vector3;
					// not recovered: Unmanaged memory load: [A1DBBC]
					GunFX._0024qtYPYC((Vector3)num11, _3, 0f);
					obj2 = 0;
					num = _2;
				}
				float num14 = _1._0024rTwtIS;
				// not recovered: Unmanaged memory load: [A1E028]
				float num15 = num14 * 0f;
				// not recovered: Unmanaged memory load: [A1DE4C]
				float num16 = 0f;
				// not recovered: Unmanaged memory load: [A1DE4C]
				if (!(num15 < 0f))
				{
					// not recovered: Unmanaged memory load: [A1DFE0]
					bool flag6 = !(num15 > 0f);
					num16 = num15;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [A1DFE0]
						num16 = 0f;
					}
				}
				num9 = (double)num16 * 0.25;
				obj8 = 1;
				goto IL_1104;
			}
		}
		goto IL_0ddd;
		IL_1104:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj15 = 0;
		float num17 = num;
		// not recovered: Unmanaged memory load: [A1D844]
		float num18 = num17 * 0f;
		object obj16 = obj15;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [v794 @ X8_v12+98]
		object obj17 = 0;
		float num19 = num18 * num;
		float num20 = num19;
		// not recovered: Unmanaged memory load: [A1D90C]
		float num21 = num20 * 0f;
		// not recovered: Unmanaged memory load: [v798 @ X8_v13+24]
		object obj19 = default;
		object obj18 = 0 * obj19;
		float num22 = num21;
		// not recovered: Unmanaged memory load: [v798 @ X8_v13+2C]
		float num23 = num22 * 0f;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [A1E050]
		object obj20 = 0;
		object obj21 = 1;
		object obj22 = 52;
		object obj54 = default;
		while (true)
		{
			Vector3[] array = _1._0024mCrTJh;
			if (_1._0024mCrTJh == null)
			{
				break;
			}
			bool flag7 = (nint)obj21 < array.Length;
			object obj23 = !flag7;
			if (obj23 == null)
			{
				Vector3[] array2 = _1._0024mreGDO;
				if (_1._0024mreGDO == null)
				{
					break;
				}
				bool flag8 = (nint)obj21 < array2.Length;
				object obj24 = !flag8;
				if (obj24 == null)
				{
					object obj25 = (object)_1._0024mCrTJh + obj22;
					object obj26 = (object)_1._0024mreGDO + obj22;
					// not recovered: Unmanaged memory load: [v875 @ X8_v19-8]
					float num24 = 0f;
					// not recovered: Unmanaged memory load: [v123 @ X9_v11-8]
					float num25 = num24 - 0f;
					float num26 = (float)obj25 - (float)obj26;
					float num27 = num25 * num25;
					float num28 = num26 * num26;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					float num29 = num28 + num27;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num29) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20))
					{
						obj2 = obj;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						float num30 = num25 / num28;
						float num31 = num26 / num27;
						num25 = num30 * num23;
						float num32 = num31;
						// not recovered: Unmanaged memory load: [A1DCDC]
						num26 = num32 * 0f;
					}
					Vector3[] array3 = _1._0024mCrTJh;
					if (_1._0024mCrTJh == null)
					{
						break;
					}
					bool flag9 = (nint)obj21 < array3.Length;
					object obj27 = !flag9;
					if (obj27 == null)
					{
						Vector3[] array4 = _1._0024mreGDO;
						if (_1._0024mreGDO == null)
						{
							break;
						}
						object obj28 = array4.Length;
						bool flag10 = (nint)obj21 < array4.Length;
						object obj29 = !flag10;
						if (obj29 == null)
						{
							object obj30 = (object)_1._0024mCrTJh + obj22;
							object obj31 = (object)_1._0024mreGDO + obj22;
							// not recovered: Unmanaged memory load: [v933 @ X8_v22-8]
							_ = 0;
							obj31 = obj30;
							Vector3[] array5 = _1._0024mCrTJh;
							if (_1._0024mCrTJh == null)
							{
								break;
							}
							bool flag11 = (nint)obj21 < array5.Length;
							object obj32 = !flag11;
							if (obj32 == null)
							{
								float num33 = num25;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+2C]
								float num34 = num33 * 0f;
								float num35 = num26;
								// not recovered: Unmanaged memory load: [A1DCFC]
								float num36 = num35 * 0f;
								object obj33 = (object)_1._0024mCrTJh + obj22;
								obj22 += 12;
								obj21++;
								Vector3 vector4 = (Vector3)obj33;
								float num37 = (float)obj18 + num34;
								float num38 = num23 + num36;
								// not recovered: Unmanaged memory load: [v838 @ X8_v24-8]
								Vector3 vector5 = (Vector3)0;
								float num39 = num37;
								// not recovered: Unmanaged memory load: [v838 @ X8_v24-8]
								float num40 = num39 + 0f;
								float num41 = num38 + (float)obj33;
								obj33 = num41;
								if ((nint)obj22 != 124)
								{
									continue;
								}
								object obj34 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+2C]
								object obj35 = 0;
								while (true)
								{
									IL_10d5:
									Vector3[] array6 = _1._0024mCrTJh;
									if (_1._0024mCrTJh == null)
									{
										break;
									}
									_ = _1._0024uoUyci;
									// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+2C]
									_ = 0;
									// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+30]
									_ = 0;
									Vector3[] array7 = _1._0024mCrTJh;
									if (_1._0024mCrTJh == null)
									{
										break;
									}
									object obj36 = array7.Length;
									_ = _1._0024qBOJrs;
									// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+38]
									_ = 0;
									// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+3C]
									_ = 0;
									object obj37 = 0;
									// not recovered: Unmanaged memory load: [_1 @ X0 (Sinews+$rnGkIa)+3C]
									double num42 = 0.0;
									Vector3 vector6 = _1._0024qBOJrs;
									while (true)
									{
										object obj38 = obj37 - 3;
										bool flag12 = obj38 == null;
										object obj39 = !flag12;
										object obj40 = ~obj39;
										object obj41 = ((obj40 != null) ? obj8 : ((object)0));
										object obj42 = obj41 & 1;
										object obj43;
										Vector3 vector8;
										Vector3 vector9;
										object obj64;
										float num63;
										float num64;
										object obj65;
										object obj66;
										object obj67;
										if (obj42 != null)
										{
											obj43 = 4;
										}
										else
										{
											Vector3[] array8 = _1._0024mCrTJh;
											if (_1._0024mCrTJh == null)
											{
												break;
											}
											obj43 = obj37 + 1;
											bool flag13 = (nint)obj43 < array8.Length;
											object obj44 = !flag13;
											if (obj44 != null)
											{
												goto IL_0deb;
											}
											object obj45 = _1._0024mCrTJh + 32;
											object obj46 = obj43 * 12;
											obj36 = obj45 + obj46;
											// not recovered: Unmanaged memory load: [3F8F2A2]
											obj28 = 0;
											object obj47 = obj37 * 12;
											object obj48 = obj45 + obj47;
											// not recovered: Unmanaged memory load: [v960 @ X9_v20+8]
											num26 = 0f;
											obj35 = obj36;
											obj20 = obj48;
											// not recovered: Unmanaged memory load: [v1048 @ X8_v35+8]
											num25 = 0f;
											obj2 = obj;
											num42 = (double)obj36 - (double)obj48;
											// not recovered: Unmanaged memory load: [v960 @ X9_v20+8]
											float num43 = 0f;
											// not recovered: Unmanaged memory load: [v1048 @ X8_v35+8]
											float num44 = num43 - 0f;
											double num45 = num42 * num42;
											float num46 = num44 * num44;
											// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
											vector6 = (Vector3)(num45 + (double)num46);
											// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
											double num47 = (double)vector6 - num9;
											bool flag14 = num47 < 0.0;
											object obj49 = !flag14;
											object obj50 = ~obj49;
											object obj51 = ((obj50 != null) ? obj8 : ((object)0));
											Vector3 vector7 = vector6;
											// not recovered: Unmanaged memory load: [A1DF8C]
											bool flag15 = vector7 < (object)0;
											vector4 = (Vector3)num46;
											vector5 = (Vector3)num44;
											if (!flag15)
											{
												object obj52 = obj51 & 1;
												bool flag16 = obj52 == null;
												object obj53 = !flag16;
												vector4 = (Vector3)num46;
												vector5 = (Vector3)num44;
												if (obj53 == null)
												{
													double num48 = (double)vector6 - num9;
													double num49 = num48 / (double)vector6;
													double num50 = num49 * 0.5;
													double num51 = num42 * (double)obj54;
													double num52 = (double)num44 * num50;
													if (obj37 != null)
													{
														Vector3[] array9 = _1._0024mCrTJh;
														if ((nint)obj43 != 7)
														{
															if (_1._0024mCrTJh == null)
															{
																break;
															}
															bool flag17 = (nint)obj37 < array9.Length;
															object obj55 = !flag17;
															if (obj55 == null)
															{
																object obj56 = obj37 * 12;
																object obj57 = (object)_1._0024mCrTJh + obj56;
																double num53 = num51;
																// not recovered: Unmanaged memory load: [v1083 @ X8_v41+20]
																double num54 = num53 + 0.0;
																double num55 = num52;
																// not recovered: Unmanaged memory load: [v1083 @ X8_v41+28]
																double num56 = num55 + 0.0;
																Vector3[] array10 = _1._0024mCrTJh;
																if (_1._0024mCrTJh == null)
																{
																	break;
																}
																obj36 = array10.Length;
																bool flag18 = (nint)obj43 < array10.Length;
																object obj58 = !flag18;
																if (obj58 == null)
																{
																	object obj59 = obj43 * 12;
																	object obj60 = (object)_1._0024mCrTJh + obj59;
																	// not recovered: Unmanaged memory load: [v1026 @ X8_v43+20]
																	vector5 = (Vector3)0;
																	// not recovered: Unmanaged memory load: [v1026 @ X8_v43+28]
																	vector4 = (Vector3)0;
																	// not recovered: Unmanaged memory load: [v1026 @ X8_v43+20]
																	vector6 = (Vector3)(0 - num51);
																	// not recovered: Unmanaged memory load: [v1026 @ X8_v43+28]
																	num42 = 0.0 - num52;
																	goto IL_102c;
																}
															}
														}
														else
														{
															if (_1._0024mCrTJh == null)
															{
																break;
															}
															bool flag19 = (nint)obj37 < array9.Length;
															object obj61 = !flag19;
															if (obj61 == null)
															{
																object obj62 = obj37 * 12;
																object obj63 = (object)_1._0024mCrTJh + obj62;
																double num57 = num51 + num51;
																double num58 = num52 + num52;
																// not recovered: Unmanaged memory load: [v1043 @ X8_v40+20]
																vector8 = (Vector3)0;
																// not recovered: Unmanaged memory load: [v1043 @ X8_v40+28]
																vector9 = (Vector3)0;
																double num59 = num57;
																// not recovered: Unmanaged memory load: [v1043 @ X8_v40+20]
																double num60 = num59 + 0.0;
																double num61 = num58;
																// not recovered: Unmanaged memory load: [v1043 @ X8_v40+28]
																double num62 = num61 + 0.0;
																obj64 = obj28;
																num63 = num25;
																num64 = num26;
																obj65 = obj20;
																obj66 = obj35;
																obj67 = obj2;
																goto IL_0c53;
															}
														}
														goto IL_0deb;
													}
													Vector3[] array11 = _1._0024mCrTJh;
													if (_1._0024mCrTJh == null)
													{
														break;
													}
													obj36 = array11.Length;
													double num65 = num51 + num51;
													double num66 = num52 + num52;
													// not recovered: Unmanaged memory load: [v388 @ X8_v38 (UnityEngine.Vector3[])+2C]
													vector5 = (Vector3)0;
													// not recovered: Unmanaged memory load: [v388 @ X8_v38 (UnityEngine.Vector3[])+34]
													vector4 = (Vector3)0;
													// not recovered: Unmanaged memory load: [v388 @ X8_v38 (UnityEngine.Vector3[])+2C]
													vector6 = (Vector3)(0 - num65);
													// not recovered: Unmanaged memory load: [v388 @ X8_v38 (UnityEngine.Vector3[])+34]
													num42 = 0.0 - num66;
													obj43 = 1;
												}
											}
										}
										goto IL_102c;
										IL_0c53:
										obj34++;
										bool flag20 = (nint)obj34 != 5;
										obj28 = obj64;
										vector4 = vector9;
										num25 = num63;
										num26 = num64;
										obj20 = obj65;
										obj35 = obj66;
										vector5 = vector8;
										obj2 = obj67;
										if (!flag20)
										{
											return;
										}
										goto IL_10d5;
										IL_102c:
										bool flag21 = (nint)obj43 != 7;
										obj64 = obj28;
										vector9 = vector4;
										num63 = num25;
										num64 = num26;
										obj65 = obj20;
										obj66 = obj35;
										vector8 = vector5;
										obj67 = obj2;
										obj37 = obj43;
										if (flag21)
										{
											continue;
										}
										goto IL_0c53;
									}
									break;
								}
								break;
							}
						}
					}
				}
			}
			goto IL_0deb;
		}
		goto IL_0ddd;
		IL_0deb:
		throw new IndexOutOfRangeException();
		IL_0ddd:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0deb;
	}

	[Token(Token = "0x6001066")]
	[Address(RVA = "0x1A0CBB0", Offset = "0x1A08BB0", Length = "0xDA8")]
	private unsafe void _0024kjOFko()
	{
		List<Vector3> list = _0024rGLrvg;
		bool flag = _0024rGLrvg == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		OutOfMemoryException ex = (OutOfMemoryException)66646016;
		List<System.__Canon> list3;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v69 @ X8_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
			object obj = (nint)0 + (nint)1;
			_ = 0;
			List<Vector3> list2 = _0024FjnvaV;
			bool flag2 = _0024FjnvaV == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex = (OutOfMemoryException)66646016;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v79 @ X8_v11 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
				object obj2 = (nint)0 + (nint)1;
				_ = 0;
				list3 = (List<System.__Canon>)(object)_0024lDVlme;
				bool flag3 = _0024lDVlme == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				ex = (OutOfMemoryException)66646016;
				if (!flag3)
				{
					if (_0024WzSVlv == list3._size)
					{
						goto IL_022f;
					}
					List<Vector2> list4 = _0024RIlgOh;
					bool flag4 = _0024RIlgOh == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex = (OutOfMemoryException)66646016;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v305 @ X8_v138 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
						object obj3 = (nint)0 + (nint)1;
						_ = 0;
						List<Color32> list5 = _0024VMBwad;
						bool flag5 = _0024VMBwad == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						ex = (OutOfMemoryException)66646016;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [v306 @ X8_v139 (System.Collections.Generic.List`1<UnityEngine.Color32>)+1C]
							object obj4 = (nint)0 + (nint)1;
							_ = 0;
							List<int> list6 = _0024McYwOT;
							bool flag6 = _0024McYwOT == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							ex = (OutOfMemoryException)66646016;
							if (!flag6)
							{
								// not recovered: Unmanaged memory load: [v307 @ X8_v140 (System.Collections.Generic.List`1<System.Int32>)+1C]
								object obj5 = (nint)0 + (nint)1;
								_ = 0;
								list3 = (List<System.__Canon>)(object)_0024lDVlme;
								bool flag7 = _0024lDVlme == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								ex = (OutOfMemoryException)66646016;
								if (!flag7)
								{
									goto IL_022f;
								}
							}
						}
					}
				}
			}
		}
		goto IL_2858;
		IL_273c:
		bool flag8 = (object)_0024zsnFOl == null;
		double num2;
		double num = num2;
		double num4;
		double num3 = num4;
		object obj7;
		object obj6 = obj7;
		double num6;
		double num5 = num6;
		double num8;
		double num7 = num8;
		double num10;
		double num9 = num10;
		double num12;
		double num11 = num12;
		List<System.__Canon>.Enumerator enumerator2 = default;
		enumerator = enumerator2;
		double num14;
		double num13 = num14;
		nint num15;
		IntPtr intPtr = num15;
		ex = (OutOfMemoryException)_0024WzSVlv;
		if (!flag8)
		{
			_0024zsnFOl.RecalculateBounds();
			List<_0024rnGkIa> list7 = _0024lDVlme;
			bool flag9 = _0024lDVlme == null;
			num = num2;
			num3 = num4;
			obj6 = obj7;
			num5 = num6;
			num7 = num8;
			num9 = num10;
			num11 = num12;
			enumerator = enumerator2;
			num13 = num14;
			nint num16 = unchecked((nint)null);
			intPtr = num15;
			ex = (OutOfMemoryException)_0024WzSVlv;
			if (!flag9)
			{
				_0024WzSVlv = list7._size;
				return;
			}
		}
		goto IL_2858;
		IL_022f:
		// not recovered: Unmanaged memory load: [3CD5438]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD5B78]
		num15 = 0;
		// not recovered: Unmanaged memory load: [3CD57B8]
		object obj9 = 0;
		List<System.__Canon>.Enumerator enumerator3 = list3.GetEnumerator();
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj11 = 0;
		object obj12 = 12;
		// not recovered: Unmanaged memory load: [A1D790]
		num14 = 0.0;
		object obj13 = default;
		object obj57 = default;
		object obj87 = default;
		double num60 = default;
		Vector3 vector2 = default;
		object obj98 = default;
		object obj99 = default;
		double num69 = default;
		object obj190 = default;
		List<Vector2> list20;
		object obj191 = default;
		List<Vector2> list13 = default;
		while (true)
		{
			nint num17;
			if (enumerator.MoveNext())
			{
				List<Vector3> list8 = _0024rGLrvg;
				bool flag10 = _0024rGLrvg == null;
				num17 = unchecked((nint)null);
				if (flag10)
				{
					goto IL_21ec;
				}
				bool flag11 = obj13 == null;
				num17 = unchecked((nint)null);
				if (!flag11)
				{
					// not recovered: Unmanaged memory load: [v470 @ stack_-C8+60]
					double num18 = 0.0;
					// not recovered: Unmanaged memory load: [A1D994]
					double num19 = num18 / 0.0;
					bool flag12 = num19 < 0.0;
					double num20 = 0.0;
					// not recovered: Unmanaged memory load: [A1D994]
					num11 = 0.0;
					if (!flag12)
					{
						bool flag13 = !(num19 > 1.0);
						num20 = num19;
						num11 = 1.0;
						if (!flag13)
						{
							num20 = 1.0;
							num11 = 1.0;
						}
					}
					// not recovered: Unmanaged memory load: [v470 @ stack_-C8+5C]
					bool flag14 = (nint)0 > (nint)0;
					double num21 = 1.0;
					if (!flag14)
					{
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
						object obj14 = 0;
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
						bool flag15 = (nint)0 == 0;
						num14 = 1.0;
						num17 = unchecked((nint)null);
						if (flag15)
						{
							goto IL_2216;
						}
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+18]
						bool flag16 = (nint)0 == 0;
						num14 = 1.0;
						num17 = unchecked((nint)null);
						if (flag16)
						{
							goto IL_2208;
						}
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+18]
						bool flag17 = (nint)0 < (nint)7;
						object obj15 = !flag17;
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+18]
						object obj16 = -7;
						bool flag18 = obj16 == null;
						object obj17 = ~obj15;
						object obj18 = obj17 | flag18;
						num14 = 1.0;
						num17 = unchecked((nint)null);
						if (obj18 != null)
						{
							goto IL_2224;
						}
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+20]
						nint num22 = 0;
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+74]
						object obj19 = num22 - 0;
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+28]
						nint num23 = 0;
						// not recovered: Unmanaged memory load: [v1070 @ X8_v133+7C]
						object obj20 = num23 - 0;
						object obj21 = obj19 * obj19;
						object obj22 = obj20 * obj20;
						// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
						object obj23 = obj22 + obj21;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						double num24 = (double)obj23;
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+54]
						double num25 = num24 / 0.0;
						bool flag19 = num25 < 0.0;
						double num26 = 0.0;
						if (!flag19)
						{
							bool flag20 = !(num25 > 1.0);
							num26 = num25;
							if (!flag20)
							{
								num26 = 1.0;
							}
						}
						double num27 = num26;
						// not recovered: Unmanaged memory load: [A1DED8]
						double num28 = num27 * 0.0;
						num21 = num28 + 1.0;
					}
					double num29 = num21 + -1.0;
					// not recovered: Unmanaged memory load: [v693 @ X8_v24 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					object obj24 = 0;
					num11 = -1.0;
					num14 = num29;
					num17 = unchecked((nint)null);
					int num30 = _0024WzSVlv;
					object obj25 = 0;
					double num41;
					bool flag76;
					do
					{
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
						object obj26 = 0;
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
						if ((nint)0 == 0)
						{
							goto IL_21d0;
						}
						object obj27 = obj25 + 1;
						object obj28 = obj27 - 7;
						bool flag21 = (nint)obj28 < 0;
						object obj29 = obj27 ^ 7;
						object obj30 = obj27 ^ obj28;
						object obj31 = obj29 & obj30;
						bool flag22 = (nint)obj31 < 0;
						bool flag23 = flag21 == flag22;
						object obj32 = !flag23;
						object obj33 = ~obj32;
						object obj34 = ((obj33 != null) ? ((object)7) : obj27);
						// not recovered: Unmanaged memory load: [v1267 @ X8_v33+18]
						bool flag24 = (nint)obj34 < 0;
						object obj35 = !flag24;
						if (obj35 != null)
						{
							goto IL_21c2;
						}
						object obj36 = obj25 - 1;
						bool flag25 = (nint)obj36 < 0;
						bool flag26 = obj36 == null;
						object obj37 = obj25 ^ 1;
						object obj38 = obj25 ^ obj36;
						object obj39 = obj37 & obj38;
						bool flag27 = (nint)obj39 < 0;
						bool flag28 = flag25 == flag27;
						object obj40 = !flag26;
						object obj41 = flag28 & obj40;
						object obj42 = ~obj41;
						object obj43 = ((obj42 != null) ? ((object)1) : obj25);
						object obj44 = obj43 - 1;
						// not recovered: Unmanaged memory load: [v1267 @ X8_v33+18]
						bool flag29 = (nint)obj44 < 0;
						object obj45 = !flag29;
						if (obj45 != null)
						{
							goto IL_21de;
						}
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
						object obj46 = (nint)0 + (nint)32;
						object obj47 = obj34 * obj12;
						object obj48 = obj46 + obj47;
						object obj49 = obj44 * obj12;
						object obj50 = obj46 + obj49;
						object obj51 = obj48 - obj50;
						// not recovered: Unmanaged memory load: [v1641 @ X9_v26+4]
						nint num31 = 0;
						// not recovered: Unmanaged memory load: [v1643 @ X8_v38+4]
						object obj52 = num31 - 0;
						object obj53 = obj51 * obj51;
						object obj54 = obj52 * obj52;
						object obj55 = obj53 + obj54;
						object obj56 = obj55 + obj57;
						// not recovered: Unmanaged memory load: [A1E054]
						object obj59;
						object obj60;
						if ((nint)obj56 > 0)
						{
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							// not recovered: Unmanaged memory load: [A1E054]
							nint num32 = 0;
							// not recovered: Unmanaged memory load: [A1DF8C]
							if (num32 > 0)
							{
								// not recovered: Unmanaged memory load: [A1E054]
								object obj58 = obj51 / 0;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [A1E054]
								obj59 = obj52 / 0;
								obj60 = obj58;
							}
							else
							{
								object obj61 = obj11;
								// not recovered: Unmanaged memory load: [v1745 @ X8_v130+98]
								object obj62 = 0;
								// not recovered: Unmanaged memory load: [v1720 @ X8_v131+4]
								obj59 = 0;
								obj60 = obj62;
							}
						}
						else
						{
							object obj63 = obj11;
							// not recovered: Unmanaged memory load: [v1673 @ X8_v124+98]
							object obj64 = 0;
							// not recovered: Unmanaged memory load: [v1674 @ X8_v125+1C]
							obj59 = 0;
							// not recovered: Unmanaged memory load: [v1674 @ X8_v125+18]
							obj60 = 0;
						}
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						object obj65 = obj11;
						// not recovered: Unmanaged memory load: [v1723 @ X8_v40+98]
						object obj66 = 0;
						object obj67 = obj59;
						// not recovered: Unmanaged memory load: [A1D790]
						if ((nint)obj67 < 0)
						{
							object obj68 = 24;
						}
						else
						{
							object obj68 = 60;
						}
						object obj69 = obj59;
						// not recovered: Unmanaged memory load: [A1D790]
						if ((nint)obj69 < 0)
						{
							object obj70 = 28;
						}
						else
						{
							object obj70 = 64;
						}
						object obj71 = obj59;
						// not recovered: Unmanaged memory load: [A1D790]
						if ((nint)obj71 < 0)
						{
							object obj72 = 32;
						}
						else
						{
							object obj72 = 68;
						}
						// not recovered: Unmanaged memory load: [3F8F2A2]
						object obj73 = 0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						object obj74 = obj59;
						// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1757 @ X11_v21]
						object obj75 = obj74 * 0;
						double num33 = num;
						// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1752 @ X10_v19]
						double num34 = num33 * 0.0;
						double num35 = (double)obj75 - num34;
						object obj76 = obj60;
						// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1752 @ X10_v19]
						object obj77 = obj76 * 0;
						// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1747 @ X9_v29]
						object obj78 = 0 * obj59;
						double num36 = (double)obj77 - (double)obj78;
						double num37 = num35 * num35;
						// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
						double num38 = num36 * num36;
						double num39 = num38 + num37;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DF8C]
						double num42;
						if (num39 > 0.0)
						{
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							double num40 = num35 / num38;
							num41 = num36 / num39;
							num42 = num40;
						}
						else
						{
							object obj79 = obj11;
							// not recovered: Unmanaged memory load: [v1815 @ X8_v121+98]
							object obj80 = 0;
							// not recovered: Unmanaged memory load: [v1816 @ X8_v122+8]
							num41 = 0.0;
							num42 = (double)obj80;
						}
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+5C]
						object obj84;
						double num43;
						double num45;
						double num46;
						if ((nint)0 > (nint)0)
						{
							object obj81 = obj25 - 3;
							bool flag30 = (nint)obj81 < 2;
							object obj82 = !flag30;
							object obj83 = ~obj82;
							obj84 = obj25;
							num43 = 0.0;
							if (obj83 != null)
							{
								goto IL_2ae6;
							}
							object obj85 = obj25;
							// not recovered: Unmanaged memory load: [A1DEC8]
							object obj86 = obj85 * 0;
							double num44 = (double)obj86;
							// not recovered: Unmanaged memory load: [v470 @ stack_-C8+68]
							num45 = num44 + 0.0;
							// not recovered: Method not found @3AE3DE0
							// not recovered: Unmanaged memory load: [A1DC98]
							num46 = 0.0;
							obj84 = obj25;
						}
						else
						{
							double num47 = (double)obj25 / 7.0;
							double num48 = num47;
							// not recovered: Unmanaged memory load: [A1DE50]
							double num49 = num48 * 0.0;
							// not recovered: Method not found @3AE3DE0
							bool flag31 = num49 < 0.0;
							num46 = 0.0;
							if (!flag31)
							{
								bool flag32 = !(num49 > 1.0);
								num46 = num49;
								if (!flag32)
								{
									num46 = 1.0;
								}
							}
							obj84 = obj25;
							num45 = num29;
						}
						double num50 = num45 * num46;
						num43 = num50 + 1.0;
						num36 = 1.0;
						goto IL_2ae6;
						IL_2ae6:
						// not recovered: Unmanaged memory load: [A1DE08]
						num5 = 0.0;
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						double num51 = (double)obj84;
						// not recovered: Unmanaged memory load: [A1DE08]
						double num52 = num51 * 0.0;
						// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
						double num53 = num * num36;
						num9 = (double)obj59 * num41;
						num7 = (double)obj59 * num42;
						num3 = (double)obj60 * (double)obj87;
						double num54 = num20;
						// not recovered: Unmanaged memory load: [v470 @ stack_-C8+50]
						num = num54 * 0.0;
						double num55 = num53 - num9;
						double num56 = num7 - num3;
						double num57 = num * num43;
						object obj88 = 0;
						Color32 color;
						bool flag75;
						do
						{
							// not recovered: Unmanaged memory load: [A1DE50]
							num11 = 0.0;
							object obj89 = (((nint)obj88 != 5) ? obj88 : ((object)0));
							double num58 = (double)obj89 * num11;
							double num59 = num58 + num58;
							num14 = num59 / 5.0;
							// not recovered: Method not found @3AE3E00
							// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
							object obj90 = 0;
							// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
							bool flag33 = (nint)0 == 0;
							color = (Color32)(&num60);
							if (flag33)
							{
								goto IL_20ae;
							}
							object obj91 = obj25;
							// not recovered: Unmanaged memory load: [v2019 @ X8_v50+18]
							bool flag34 = (nint)obj91 < 0;
							object obj92 = !flag34;
							color = (Color32)(&num60);
							Vector3 vector;
							if (obj92 == null)
							{
								List<Vector3> list9 = _0024rGLrvg;
								bool flag35 = _0024rGLrvg == null;
								vector = (Vector3)num14;
								color = (Color32)(&num60);
								if (!flag35)
								{
									object obj93 = obj25 * obj12;
									// not recovered: Unmanaged memory load: [v470 @ stack_-C8+40]
									object obj94 = 0 + obj93;
									// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									object obj95 = 0;
									// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
									object obj96 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v2111 @ X9_v54+28]
									num11 = 0.0;
									// not recovered: Unmanaged memory load: [v2111 @ X9_v54+20]
									num9 = 0.0;
									object obj97 = obj8;
									// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									bool flag36 = (nint)0 == 0;
									num7 = num60;
									vector = vector2;
									color = (Color32)(&num60);
									if (!flag36)
									{
										num = num55 * (double)obj98;
										double num61 = num56 * (double)vector2;
										double num62 = num42 * (double)obj99;
										double num63 = num41 * num60;
										// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										nint num64 = 0;
										// not recovered: Unmanaged memory load: [v2115 @ X8_v72+18]
										bool flag37 = num64 < 0;
										object obj100 = !flag37;
										num3 = num62 + num;
										double num65 = num63 + num61;
										double num66 = num3 * (double)obj99;
										num7 = num57 * num65;
										// not recovered: Unmanaged memory load: [v2111 @ X9_v54+20]
										vector = (Vector3)(num66 + 0);
										double num67 = num7;
										// not recovered: Unmanaged memory load: [v2111 @ X9_v54+28]
										num9 = num67 + 0.0;
										if (obj100 == null)
										{
											// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											object obj101 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											nint num68 = 0;
											// not recovered: Unmanaged memory load: [v2115 @ X8_v72+18]
											bool flag38 = num68 < 0;
											object obj102 = !flag38;
											num5 = num41;
											num14 = (double)vector;
											color = (Color32)(&num60);
											if (obj102 != null)
											{
												goto IL_20f4;
											}
											// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											object obj103 = 0 * obj12;
											// not recovered: Unmanaged memory load: [v2082 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											object obj104 = 0 + obj103;
											color = (Color32)(&num60);
										}
										else
										{
											// not recovered: Unmanaged memory load: [v2119 @ X9_v55+38]
											object obj105 = 0;
											// not recovered: Unmanaged memory load: [v2361 @ X8_v114+58]
											color = (Color32)0;
											_0024rGLrvg.AddWithResize(vector);
											num11 = num69;
										}
										List<Vector3> list10 = _0024FjnvaV;
										if (_0024FjnvaV != null)
										{
											// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											object obj106 = 0;
											object obj107 = obj8;
											// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
											object obj108 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
												nint num70 = 0;
												// not recovered: Unmanaged memory load: [v2535 @ X8_v75+18]
												bool flag39 = num70 < 0;
												object obj109 = !flag39;
												if (obj109 == null)
												{
													// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													object obj110 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													nint num71 = 0;
													// not recovered: Unmanaged memory load: [v2535 @ X8_v75+18]
													bool flag40 = num71 < 0;
													object obj111 = !flag40;
													num5 = num41;
													num14 = num3;
													if (obj111 != null)
													{
														goto IL_2102;
													}
													// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													object obj112 = 0 * obj12;
													// not recovered: Unmanaged memory load: [v2487 @ X0_v114 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
													object obj113 = 0 + obj112;
													num14 = num3;
												}
												else
												{
													// not recovered: Unmanaged memory load: [v2538 @ X9_v58+38]
													object obj114 = 0;
													// not recovered: Unmanaged memory load: [v2664 @ X8_v112+58]
													color = (Color32)0;
													_0024FjnvaV.AddWithResize((Vector3)num3);
													num9 = num65;
													num11 = num69;
													num14 = num3;
												}
												if (num30 == list3._size)
												{
													goto IL_106d;
												}
												List<Vector2> list11 = _0024RIlgOh;
												bool flag41 = _0024RIlgOh == null;
												num5 = num41;
												if (!flag41)
												{
													// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
													object obj115 = 0;
													// not recovered: Unmanaged memory load: [v470 @ stack_-C8+68]
													num11 = 0.0;
													object obj116 = num15;
													// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
													object obj117 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
													bool flag42 = (nint)0 == 0;
													num5 = num41;
													if (!flag42)
													{
														// not recovered: Unmanaged memory load: [A1DF3C]
														num9 = 0.0;
														// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
														nint num72 = 0;
														// not recovered: Unmanaged memory load: [v2387 @ X8_v78+18]
														bool flag43 = num72 < 0;
														object obj118 = !flag43;
														double num73 = (double)obj88 / 5.0;
														double num74 = num73;
														// not recovered: Unmanaged memory load: [A1DF3C]
														double num75 = num74 * 0.0;
														// not recovered: Unmanaged memory load: [v470 @ stack_-C8+68]
														Vector2 vector3 = (Vector2)(num75 + 0);
														num11 = num52 + num11;
														if (obj118 == null)
														{
															// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
															object obj119 = (nint)0 + (nint)1;
															// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
															nint num76 = 0;
															// not recovered: Unmanaged memory load: [v2387 @ X8_v78+18]
															bool flag44 = num76 < 0;
															object obj120 = !flag44;
															num5 = num41;
															num14 = (double)vector3;
															if (obj120 != null)
															{
																goto IL_213a;
															}
															// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
															nint num77 = 0;
															// not recovered: Unmanaged memory load: [v2383 @ X0_v116 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
															object obj121 = num77 + 0;
														}
														else
														{
															// not recovered: Unmanaged memory load: [v2381 @ X9_v60+38]
															object obj122 = 0;
															// not recovered: Unmanaged memory load: [v2983 @ X8_v107+58]
															color = (Color32)0;
															_0024RIlgOh.AddWithResize(vector3);
														}
														List<Color32> list12 = _0024VMBwad;
														bool flag45 = _0024VMBwad == null;
														num5 = num41;
														vector = vector3;
														if (!flag45)
														{
															// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
															object obj123 = 0;
															object obj124 = obj9;
															// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+1C]
															object obj125 = (nint)0 + (nint)1;
															// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
															bool flag46 = (nint)0 == 0;
															num5 = num41;
															vector = vector3;
															if (!flag46)
															{
																// not recovered: Unmanaged memory load: [v470 @ stack_-C8+64]
																object obj126 = (nint)0 << 16;
																// not recovered: Unmanaged memory load: [v470 @ stack_-C8+64]
																obj73 = obj126 | 0;
																object obj127 = obj73;
																// not recovered: Unmanaged memory load: [v470 @ stack_-C8+64]
																object obj128 = obj127 | 0;
																// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
																nint num78 = 0;
																// not recovered: Unmanaged memory load: [v2293 @ X8_v80+18]
																bool flag47 = num78 < 0;
																object obj129 = !flag47;
																color = (Color32)(obj128 | 0xFF000000L);
																if (obj129 == null)
																{
																	// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
																	object obj130 = (nint)0 + (nint)1;
																	// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
																	nint num79 = 0;
																	// not recovered: Unmanaged memory load: [v2293 @ X8_v80+18]
																	bool flag48 = num79 < 0;
																	object obj131 = !flag48;
																	num5 = num41;
																	num14 = (double)vector3;
																	if (obj131 != null)
																	{
																		goto IL_2148;
																	}
																	// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
																	nint num80 = 0;
																	// not recovered: Unmanaged memory load: [v2287 @ X0_v117 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
																	object obj132 = num80 + 0;
																}
																else
																{
																	// not recovered: Unmanaged memory load: [v2285 @ X9_v62+38]
																	object obj133 = 0;
																	// not recovered: Unmanaged memory load: [v3144 @ X8_v105+58]
																	list13 = (List<Vector2>)0;
																	_0024VMBwad.AddWithResize(color);
																}
																bool flag49 = (nint)obj25 == 7;
																num14 = (double)vector3;
																if (!flag49)
																{
																	bool flag50 = (nint)obj88 == 5;
																	num14 = (double)vector3;
																	if (!flag50)
																	{
																		List<int> list14 = _0024McYwOT;
																		bool flag51 = _0024McYwOT == null;
																		num5 = num41;
																		num14 = (double)vector3;
																		if (!flag51)
																		{
																			// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+10]
																			object obj134 = 0;
																			// not recovered: Unmanaged memory load: [3CD57B0]
																			object obj135 = 0;
																			// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+1C]
																			object obj136 = (nint)0 + (nint)1;
																			object obj137 = obj135;
																			// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+10]
																			bool flag52 = (nint)0 == 0;
																			num5 = num41;
																			num14 = (double)vector3;
																			if (!flag52)
																			{
																				// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num81 = 0;
																				// not recovered: Unmanaged memory load: [v2348 @ X8_v82+18]
																				bool flag53 = num81 < 0;
																				object obj138 = !flag53;
																				int num82 = (int)(obj24 + obj88);
																				if (obj138 == null)
																				{
																					// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj139 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num83 = 0;
																					// not recovered: Unmanaged memory load: [v2348 @ X8_v82+18]
																					bool flag54 = num83 < 0;
																					object obj140 = !flag54;
																					num5 = num41;
																					num14 = (double)vector3;
																					if (obj140 != null)
																					{
																						goto IL_2172;
																					}
																					// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num84 = 0;
																					// not recovered: Unmanaged memory load: [v2342 @ X0_v118 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj141 = num84 + 0;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v2340 @ X9_v66+38]
																					object obj142 = 0;
																					// not recovered: Unmanaged memory load: [v3172 @ X8_v103+58]
																					list13 = (List<Vector2>)0;
																					_0024McYwOT.AddWithResize(num82);
																					color = (Color32)num82;
																				}
																				List<int> list15 = _0024McYwOT;
																				bool flag55 = _0024McYwOT == null;
																				num5 = num41;
																				num14 = (double)vector3;
																				if (!flag55)
																				{
																					// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+10]
																					object obj143 = 0;
																					// not recovered: Unmanaged memory load: [3CD57B0]
																					object obj144 = 0;
																					// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+1C]
																					object obj145 = (nint)0 + (nint)1;
																					object obj146 = obj144;
																					// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+10]
																					bool flag56 = (nint)0 == 0;
																					num5 = num41;
																					num14 = (double)vector3;
																					if (!flag56)
																					{
																						int num85 = num82 + 6;
																						// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+18]
																						nint num86 = 0;
																						// not recovered: Unmanaged memory load: [v2724 @ X8_v84+18]
																						bool flag57 = num86 < 0;
																						object obj147 = !flag57;
																						if (obj147 == null)
																						{
																							// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+18]
																							object obj148 = (nint)0 + (nint)1;
																							// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+18]
																							nint num87 = 0;
																							// not recovered: Unmanaged memory load: [v2724 @ X8_v84+18]
																							bool flag58 = num87 < 0;
																							object obj149 = !flag58;
																							num5 = num41;
																							num14 = (double)vector3;
																							if (obj149 != null)
																							{
																								goto IL_2180;
																							}
																							// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+10]
																							nint num88 = 0;
																							// not recovered: Unmanaged memory load: [v2718 @ X0_v119 (System.Collections.Generic.List`1<System.Int32>)+18]
																							object obj150 = num88 + 0;
																						}
																						else
																						{
																							// not recovered: Unmanaged memory load: [v2716 @ X9_v70+38]
																							object obj151 = 0;
																							// not recovered: Unmanaged memory load: [v3190 @ X8_v101+58]
																							list13 = (List<Vector2>)0;
																							_0024McYwOT.AddWithResize(num85);
																							color = (Color32)num85;
																						}
																						List<int> list16 = _0024McYwOT;
																						bool flag59 = _0024McYwOT == null;
																						num5 = num41;
																						num14 = (double)vector3;
																						if (!flag59)
																						{
																							// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+10]
																							object obj152 = 0;
																							// not recovered: Unmanaged memory load: [3CD57B0]
																							object obj153 = 0;
																							// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+1C]
																							object obj154 = (nint)0 + (nint)1;
																							object obj155 = obj153;
																							// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+10]
																							bool flag60 = (nint)0 == 0;
																							num5 = num41;
																							num14 = (double)vector3;
																							if (!flag60)
																							{
																								object obj156 = obj24 + obj88;
																								// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+18]
																								nint num89 = 0;
																								// not recovered: Unmanaged memory load: [v2229 @ X8_v86+18]
																								bool flag61 = num89 < 0;
																								object obj157 = !flag61;
																								int num90 = obj156 + 1;
																								if (obj157 == null)
																								{
																									// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+18]
																									object obj158 = (nint)0 + (nint)1;
																									// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+18]
																									nint num91 = 0;
																									// not recovered: Unmanaged memory load: [v2229 @ X8_v86+18]
																									bool flag62 = num91 < 0;
																									object obj159 = !flag62;
																									num5 = num41;
																									num14 = (double)vector3;
																									if (obj159 != null)
																									{
																										goto IL_218e;
																									}
																									// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+10]
																									nint num92 = 0;
																									// not recovered: Unmanaged memory load: [v2223 @ X0_v120 (System.Collections.Generic.List`1<System.Int32>)+18]
																									object obj160 = num92 + 0;
																								}
																								else
																								{
																									// not recovered: Unmanaged memory load: [v2221 @ X9_v74+38]
																									object obj161 = 0;
																									// not recovered: Unmanaged memory load: [v3209 @ X8_v99+58]
																									list13 = (List<Vector2>)0;
																									_0024McYwOT.AddWithResize(num90);
																									color = (Color32)num90;
																								}
																								List<int> list17 = _0024McYwOT;
																								bool flag63 = _0024McYwOT == null;
																								num5 = num41;
																								num14 = (double)vector3;
																								if (!flag63)
																								{
																									// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+10]
																									object obj162 = 0;
																									// not recovered: Unmanaged memory load: [3CD57B0]
																									object obj163 = 0;
																									// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+1C]
																									object obj164 = (nint)0 + (nint)1;
																									object obj165 = obj163;
																									// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+10]
																									bool flag64 = (nint)0 == 0;
																									num5 = num41;
																									num14 = (double)vector3;
																									if (!flag64)
																									{
																										// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+18]
																										nint num93 = 0;
																										// not recovered: Unmanaged memory load: [v2660 @ X8_v88+18]
																										bool flag65 = num93 < 0;
																										object obj166 = !flag65;
																										if (obj166 == null)
																										{
																											// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+18]
																											object obj167 = (nint)0 + (nint)1;
																											// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+18]
																											nint num94 = 0;
																											// not recovered: Unmanaged memory load: [v2660 @ X8_v88+18]
																											bool flag66 = num94 < 0;
																											object obj168 = !flag66;
																											num5 = num41;
																											num14 = (double)vector3;
																											if (obj168 != null)
																											{
																												goto IL_219c;
																											}
																											// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+10]
																											nint num95 = 0;
																											// not recovered: Unmanaged memory load: [v2654 @ X0_v121 (System.Collections.Generic.List`1<System.Int32>)+18]
																											object obj169 = num95 + 0;
																										}
																										else
																										{
																											// not recovered: Unmanaged memory load: [v2652 @ X9_v78+38]
																											object obj170 = 0;
																											// not recovered: Unmanaged memory load: [v3227 @ X8_v97+58]
																											list13 = (List<Vector2>)0;
																											_0024McYwOT.AddWithResize(num90);
																											color = (Color32)num90;
																										}
																										List<int> list18 = _0024McYwOT;
																										bool flag67 = _0024McYwOT == null;
																										num5 = num41;
																										num14 = (double)vector3;
																										if (!flag67)
																										{
																											// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+10]
																											object obj171 = 0;
																											// not recovered: Unmanaged memory load: [3CD57B0]
																											object obj172 = 0;
																											// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+1C]
																											object obj173 = (nint)0 + (nint)1;
																											object obj174 = obj172;
																											// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+10]
																											bool flag68 = (nint)0 == 0;
																											num5 = num41;
																											num14 = (double)vector3;
																											if (!flag68)
																											{
																												// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+18]
																												nint num96 = 0;
																												// not recovered: Unmanaged memory load: [v2444 @ X8_v90+18]
																												bool flag69 = num96 < 0;
																												object obj175 = !flag69;
																												if (obj175 == null)
																												{
																													// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+18]
																													object obj176 = (nint)0 + (nint)1;
																													// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+18]
																													nint num97 = 0;
																													// not recovered: Unmanaged memory load: [v2444 @ X8_v90+18]
																													bool flag70 = num97 < 0;
																													object obj177 = !flag70;
																													num5 = num41;
																													num14 = (double)vector3;
																													if (obj177 != null)
																													{
																														goto IL_2156;
																													}
																													// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+10]
																													nint num98 = 0;
																													// not recovered: Unmanaged memory load: [v2438 @ X0_v122 (System.Collections.Generic.List`1<System.Int32>)+18]
																													object obj178 = num98 + 0;
																												}
																												else
																												{
																													// not recovered: Unmanaged memory load: [v2436 @ X9_v82+38]
																													object obj179 = 0;
																													// not recovered: Unmanaged memory load: [v3245 @ X8_v95+58]
																													list13 = (List<Vector2>)0;
																													_0024McYwOT.AddWithResize(num85);
																													color = (Color32)num85;
																												}
																												List<int> list19 = _0024McYwOT;
																												bool flag71 = _0024McYwOT == null;
																												num5 = num41;
																												num14 = (double)vector3;
																												if (!flag71)
																												{
																													// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+10]
																													object obj180 = 0;
																													// not recovered: Unmanaged memory load: [3CD57B0]
																													object obj181 = 0;
																													// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+1C]
																													object obj182 = (nint)0 + (nint)1;
																													object obj183 = obj181;
																													// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+10]
																													bool flag72 = (nint)0 == 0;
																													num5 = num41;
																													num14 = (double)vector3;
																													if (!flag72)
																													{
																														obj73 = obj24 + obj88;
																														// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+18]
																														nint num99 = 0;
																														// not recovered: Unmanaged memory load: [v2595 @ X8_v92+18]
																														bool flag73 = num99 < 0;
																														object obj184 = !flag73;
																														int num100 = obj73 + 7;
																														if (obj184 == null)
																														{
																															// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+18]
																															object obj185 = (nint)0 + (nint)1;
																															// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+18]
																															nint num101 = 0;
																															// not recovered: Unmanaged memory load: [v2595 @ X8_v92+18]
																															bool flag74 = num101 < 0;
																															object obj186 = !flag74;
																															num5 = num41;
																															num14 = (double)vector3;
																															color = (Color32)num100;
																															if (obj186 != null)
																															{
																																goto IL_2164;
																															}
																															// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+10]
																															nint num102 = 0;
																															// not recovered: Unmanaged memory load: [v2589 @ X0_v123 (System.Collections.Generic.List`1<System.Int32>)+18]
																															object obj187 = num102 + 0;
																															obj12 = 12;
																															num14 = (double)vector3;
																															color = (Color32)num100;
																															num30 = _0024WzSVlv;
																														}
																														else
																														{
																															// not recovered: Unmanaged memory load: [v2587 @ X9_v86+38]
																															object obj188 = 0;
																															// not recovered: Unmanaged memory load: [v2835 @ X8_v93+58]
																															list13 = (List<Vector2>)0;
																															_0024McYwOT.AddWithResize(num100);
																															obj12 = 12;
																															num14 = (double)vector3;
																															color = (Color32)num100;
																															num30 = _0024WzSVlv;
																														}
																														goto IL_106d;
																													}
																												}
																												goto IL_2110;
																											}
																										}
																										goto IL_20e6;
																									}
																								}
																								goto IL_211e;
																							}
																						}
																						goto IL_20ca;
																					}
																				}
																				goto IL_212c;
																			}
																		}
																		goto IL_20d8;
																	}
																}
																goto IL_106d;
															}
														}
														goto IL_208a;
													}
												}
												goto IL_20a0;
											}
										}
										NullReferenceException ex2 = new NullReferenceException();
										num5 = num41;
									}
								}
								NullReferenceException ex3 = new NullReferenceException();
								goto IL_208a;
							}
							goto IL_20bc;
							IL_2110:
							NullReferenceException ex4 = new NullReferenceException();
							goto IL_211e;
							IL_2172:
							IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
							goto IL_2180;
							IL_208a:
							NullReferenceException ex6 = new NullReferenceException();
							num14 = (double)vector;
							goto IL_20a0;
							IL_20ae:
							NullReferenceException ex7 = new NullReferenceException();
							goto IL_20bc;
							IL_20a0:
							NullReferenceException ex8 = new NullReferenceException();
							goto IL_20ae;
							IL_20e6:
							NullReferenceException ex9 = new NullReferenceException();
							goto IL_20f4;
							IL_20ca:
							NullReferenceException ex10 = new NullReferenceException();
							goto IL_20d8;
							IL_2102:
							IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
							goto IL_2110;
							IL_20d8:
							NullReferenceException ex12 = new NullReferenceException();
							goto IL_20e6;
							IL_20f4:
							IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
							goto IL_2102;
							IL_20bc:
							IndexOutOfRangeException ex14 = new IndexOutOfRangeException();
							goto IL_20ca;
							IL_213a:
							IndexOutOfRangeException ex15 = new IndexOutOfRangeException();
							goto IL_2148;
							IL_2148:
							IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
							goto IL_2156;
							IL_211e:
							NullReferenceException ex17 = new NullReferenceException();
							goto IL_212c;
							IL_2164:
							IndexOutOfRangeException ex18 = new IndexOutOfRangeException();
							goto IL_2172;
							IL_212c:
							NullReferenceException ex19 = new NullReferenceException();
							goto IL_213a;
							IL_2156:
							IndexOutOfRangeException ex20 = new IndexOutOfRangeException();
							goto IL_2164;
							IL_2180:
							IndexOutOfRangeException ex21 = new IndexOutOfRangeException();
							goto IL_218e;
							IL_218e:
							IndexOutOfRangeException ex22 = new IndexOutOfRangeException();
							goto IL_219c;
							IL_219c:
							IndexOutOfRangeException ex23 = new IndexOutOfRangeException();
							// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1757 @ X11_v21]
							obj6 = 0;
							num17 = (nint)color;
							goto IL_21c2;
							IL_106d:
							obj88++;
							flag75 = (nint)obj88 != 6;
							num5 = num41;
						}
						while (flag75);
						object obj189 = obj24 + 6;
						// not recovered: Unmanaged memory load: [3CD47E8]
						obj10 = 0;
						flag76 = (nint)obj27 != 8;
						obj24 = obj189;
						obj57 = obj190;
						// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1757 @ X11_v21]
						obj6 = 0;
						num5 = num41;
						num17 = (nint)color;
						obj25 = obj27;
						continue;
						IL_21de:
						IndexOutOfRangeException ex24 = new IndexOutOfRangeException();
						goto IL_21ec;
						IL_21d0:
						NullReferenceException ex25 = new NullReferenceException();
						goto IL_21de;
						IL_21c2:
						IndexOutOfRangeException ex26 = new IndexOutOfRangeException();
						goto IL_21d0;
					}
					while (flag76);
					obj57 = obj190;
					// not recovered: Unmanaged memory load: [v1728 @ X8_v41+v1757 @ X11_v21]
					obj6 = 0;
					num5 = num41;
					continue;
				}
				goto IL_21fa;
			}
			// not recovered: Method not found @277284C
			list20 = list13;
			num2 = num;
			num4 = num3;
			obj7 = obj6;
			num6 = num5;
			num8 = num7;
			num10 = num9;
			num12 = num11;
			nint num16 = unchecked((nint)null);
			break;
			IL_2da6:
			// not recovered: Method not found @277284C
			throw new OutOfMemoryException();
			IL_21ec:
			NullReferenceException ex27 = new NullReferenceException();
			goto IL_21fa;
			IL_21fa:
			NullReferenceException ex28 = new NullReferenceException();
			goto IL_2208;
			IL_2224:
			IndexOutOfRangeException ex29 = new IndexOutOfRangeException();
			bool flag77 = num17 == 2;
			enumerator = enumerator2;
			num13 = num14;
			num16 = num17;
			intPtr = num17;
			ex = (OutOfMemoryException)(object)ex29;
			OutOfMemoryException ex30;
			if (!flag77)
			{
				bool flag78 = num17 != 1;
				enumerator = enumerator2;
				num13 = num14;
				intPtr = num17;
				ex30 = (OutOfMemoryException)(object)ex29;
				if (flag78)
				{
					goto IL_2da6;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @277284C
				bool flag79 = obj191 == null;
				object obj192 = !flag79;
				list20 = list13;
				num2 = num;
				num4 = num3;
				obj7 = obj6;
				num6 = num5;
				num8 = num7;
				num10 = num9;
				num12 = num11;
				num16 = unchecked((nint)null);
				num15 = num17;
				enumerator = enumerator2;
				num13 = num14;
				intPtr = num17;
				if (obj192 == null)
				{
					break;
				}
			}
			else
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @277284C
				// not recovered: Method not found @186C100
			}
			OutOfMemoryException ex31 = new OutOfMemoryException();
			ex30 = ex31;
			goto IL_2da6;
			IL_2208:
			IndexOutOfRangeException ex32 = new IndexOutOfRangeException();
			goto IL_2216;
			IL_2216:
			NullReferenceException ex33 = new NullReferenceException();
			goto IL_2224;
		}
		if (_0024WzSVlv != list3._size)
		{
			bool flag80 = (object)_0024zsnFOl == null;
			list13 = list20;
			num = num2;
			num3 = num4;
			obj6 = obj7;
			num5 = num6;
			num7 = num8;
			num9 = num10;
			num11 = num12;
			enumerator = enumerator2;
			num13 = num14;
			intPtr = num15;
			ex = (OutOfMemoryException)_0024WzSVlv;
			if (flag80)
			{
				goto IL_2858;
			}
			_0024zsnFOl.Clear();
			nint num16 = unchecked((nint)null);
		}
		bool flag81 = (object)_0024zsnFOl == null;
		list13 = list20;
		num = num2;
		num3 = num4;
		obj6 = obj7;
		num5 = num6;
		num7 = num8;
		num9 = num10;
		num11 = num12;
		enumerator = enumerator2;
		num13 = num14;
		intPtr = num15;
		ex = (OutOfMemoryException)_0024WzSVlv;
		if (!flag81)
		{
			_0024zsnFOl.SetVertices(_0024rGLrvg);
			bool flag82 = (object)_0024zsnFOl == null;
			list13 = null;
			num = num2;
			num3 = num4;
			obj6 = obj7;
			num5 = num6;
			num7 = num8;
			num9 = num10;
			num11 = num12;
			enumerator = enumerator2;
			num13 = num14;
			nint num16 = (nint)_0024rGLrvg;
			intPtr = num15;
			ex = (OutOfMemoryException)_0024WzSVlv;
			if (!flag82)
			{
				_0024zsnFOl.SetNormals(_0024FjnvaV);
				bool flag83 = _0024WzSVlv == list3._size;
				list13 = null;
				num16 = (nint)_0024FjnvaV;
				if (flag83)
				{
					goto IL_273c;
				}
				bool flag84 = (object)_0024zsnFOl == null;
				list13 = null;
				num = num2;
				num3 = num4;
				obj6 = obj7;
				num5 = num6;
				num7 = num8;
				num9 = num10;
				num11 = num12;
				enumerator = enumerator2;
				num13 = num14;
				num16 = (nint)_0024FjnvaV;
				intPtr = num15;
				ex = (OutOfMemoryException)_0024WzSVlv;
				if (!flag84)
				{
					list13 = _0024RIlgOh;
					_0024zsnFOl.SetUVs(0, _0024RIlgOh);
					bool flag85 = (object)_0024zsnFOl == null;
					object obj193 = 0;
					num = num2;
					num3 = num4;
					obj6 = obj7;
					num5 = num6;
					num7 = num8;
					num9 = num10;
					num11 = num12;
					enumerator = enumerator2;
					num13 = num14;
					num16 = unchecked((nint)null);
					intPtr = num15;
					ex = (OutOfMemoryException)_0024WzSVlv;
					if (!flag85)
					{
						_0024zsnFOl.SetColors(_0024VMBwad);
						bool flag86 = (object)_0024zsnFOl == null;
						obj193 = 0;
						list13 = null;
						num = num2;
						num3 = num4;
						obj6 = obj7;
						num5 = num6;
						num7 = num8;
						num9 = num10;
						num11 = num12;
						enumerator = enumerator2;
						num13 = num14;
						num16 = (nint)_0024VMBwad;
						intPtr = num15;
						ex = (OutOfMemoryException)_0024WzSVlv;
						if (!flag86)
						{
							_0024zsnFOl.SetTriangles(_0024McYwOT, 0);
							obj193 = 0;
							list13 = null;
							num16 = (nint)_0024McYwOT;
							goto IL_273c;
						}
					}
				}
			}
		}
		goto IL_2858;
		IL_2858:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001067")]
	[Address(RVA = "0x1A0D958", Offset = "0x1A09958", Length = "0x78")]
	private void OnDestroy()
	{
		if ((bool)_0024zsnFOl)
		{
			UnityEngine.Object.Destroy(_0024zsnFOl);
		}
	}

	[Token(Token = "0x6001068")]
	[Address(RVA = "0x1A0D9D0", Offset = "0x1A099D0", Length = "0x1FC")]
	public Sinews()
	{
		// not recovered: Unmanaged memory load: [3CD77C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5B88]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD5E68]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj5 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 32;
		obj6 = list;
		// not recovered: Method not found @1833880
		List<Vector3> list2 = new List<Vector3>();
		object obj7 = this + 40;
		obj7 = list2;
		// not recovered: Method not found @1833880
		List<Vector3> list3 = new List<Vector3>();
		object obj8 = this + 48;
		obj8 = list3;
		// not recovered: Method not found @1833880
		List<Vector2> list4 = new List<Vector2>();
		object obj9 = this + 56;
		obj9 = list4;
		// not recovered: Method not found @1833880
		List<Color32> list5 = new List<Color32>();
		object obj10 = this + 64;
		obj10 = list5;
		// not recovered: Method not found @1833880
		List<int> list6 = new List<int>();
		object obj11 = this + 72;
		obj11 = list6;
		// not recovered: Method not found @1833880
		_0024WzSVlv = -1;
		base._002Ector();
	}
}
