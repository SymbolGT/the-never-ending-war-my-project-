using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000187")]
public class Entrails : MonoBehaviour
{
	[Token(Token = "0x2000188")]
	public enum Kind
	{
		[Token(Token = "0x4000F6D")]
		Gut,
		[Token(Token = "0x4000F6E")]
		Meat,
		[Token(Token = "0x4000F6F")]
		Brain,
		[Token(Token = "0x4000F70")]
		Bone
	}

	[Token(Token = "0x2000189")]
	private class _0024XYwtQj
	{
		[Token(Token = "0x4000F71")]
		[FieldOffset(Offset = "0x10")]
		public Renderer _0024pTRkGm;

		[Token(Token = "0x4000F72")]
		[FieldOffset(Offset = "0x18")]
		public float _0024eqbXlO;

		[Token(Token = "0x4000F73")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024fhqxqT;

		[Token(Token = "0x6000C4F")]
		[Address(RVA = "0x19A2F0C", Offset = "0x199EF0C", Length = "0x8")]
		public _0024XYwtQj()
		{
		}
	}

	[Token(Token = "0x200018A")]
	private class _0024alGQRu
	{
		[Token(Token = "0x4000F74")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024iBejrK;

		[Token(Token = "0x4000F75")]
		[FieldOffset(Offset = "0x18")]
		public Vector3 _0024chFhlh;

		[Token(Token = "0x4000F76")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 _0024qTuwsN;

		[Token(Token = "0x4000F77")]
		[FieldOffset(Offset = "0x30")]
		public readonly Vector3[] _0024KwOvsV;

		[Token(Token = "0x4000F78")]
		[FieldOffset(Offset = "0x38")]
		public readonly Vector3[] _0024cmCOSN;

		[Token(Token = "0x4000F79")]
		[FieldOffset(Offset = "0x40")]
		public Kind _0024cTGhWQ;

		[Token(Token = "0x4000F7A")]
		[FieldOffset(Offset = "0x44")]
		public float _0024StjAth;

		[Token(Token = "0x4000F7B")]
		[FieldOffset(Offset = "0x48")]
		public float _0024IiYtCu;

		[Token(Token = "0x4000F7C")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024iGPSSH;

		[Token(Token = "0x4000F7D")]
		[FieldOffset(Offset = "0x50")]
		public float _0024ExqZYm;

		[Token(Token = "0x4000F7E")]
		[FieldOffset(Offset = "0x54")]
		public float _0024bANlQB;

		[Token(Token = "0x4000F7F")]
		[FieldOffset(Offset = "0x58")]
		public float _0024PmJyKj;

		[Token(Token = "0x4000F80")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024hZESaB;

		[Token(Token = "0x4000F81")]
		[FieldOffset(Offset = "0x60")]
		public int _0024woxnsx;

		[Token(Token = "0x4000F82")]
		[FieldOffset(Offset = "0x64")]
		public Vector3 _0024vWSjHf;

		[Token(Token = "0x4000F83")]
		[FieldOffset(Offset = "0x70")]
		public Vector3 _0024YIxMYG;

		[Token(Token = "0x4000F84")]
		[FieldOffset(Offset = "0x7C")]
		public float _0024vuPtSO;

		[Token(Token = "0x6000C50")]
		[Address(RVA = "0x19A2F14", Offset = "0x199EF14", Length = "0x8C")]
		public _0024alGQRu()
		{
			// not recovered: Unmanaged memory load: [3CD4930]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj2 = this + 48;
			object obj3 = default;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj4 = this + 56;
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @1833880
			_0024bANlQB = -9999f;
			base._002Ector();
		}
	}

	[Token(Token = "0x200018B")]
	private class _0024mizpJo
	{
		[Token(Token = "0x4000F85")]
		[FieldOffset(Offset = "0x10")]
		public Mesh _0024bIXFxl;

		[Token(Token = "0x4000F86")]
		[FieldOffset(Offset = "0x18")]
		public Renderer _0024XfiWCW;

		[Token(Token = "0x4000F87")]
		[FieldOffset(Offset = "0x20")]
		public readonly List<_0024alGQRu> _0024EXsvYd;

		[Token(Token = "0x4000F88")]
		[FieldOffset(Offset = "0x28")]
		public Vector3[] _0024YlPWiv;

		[Token(Token = "0x4000F89")]
		[FieldOffset(Offset = "0x30")]
		public Vector3[] _0024rPMTAb;

		[Token(Token = "0x4000F8A")]
		[FieldOffset(Offset = "0x38")]
		public float _0024tDqxfu;

		[Token(Token = "0x4000F8B")]
		[FieldOffset(Offset = "0x3C")]
		public Vector3 _0024QHiyYb;

		[Token(Token = "0x6000C51")]
		[Address(RVA = "0x19A2FA0", Offset = "0x199EFA0", Length = "0x88")]
		public _0024mizpJo()
		{
			// not recovered: Unmanaged memory load: [3CD61B8]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 32;
			obj2 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x4000F54")]
	private const int _0024eoRZpF = 12;

	[Token(Token = "0x4000F55")]
	private const int _0024uKhqOv = 7;

	[Token(Token = "0x4000F56")]
	private const float _0024piuiRO = 1f / 45f;

	[Token(Token = "0x4000F57")]
	public static int _0024kBGifz;

	[Token(Token = "0x4000F58")]
	private static int _0024vZKIkF;

	[Token(Token = "0x4000F59")]
	private static readonly List<Vector3> _0024csZAKx;

	[Token(Token = "0x4000F5A")]
	private static readonly List<Vector3> _0024rmsmPx;

	[Token(Token = "0x4000F5B")]
	private static readonly List<Vector2> _0024yQbkfy;

	[Token(Token = "0x4000F5C")]
	private static readonly List<Vector4> _0024KgGJqV;

	[Token(Token = "0x4000F5D")]
	private static readonly List<Color32> _0024MlFHEe;

	[Token(Token = "0x4000F5E")]
	private static readonly List<int> _0024TjpTRt;

	[Token(Token = "0x4000F5F")]
	private static Vector3[] _0024aSUQfl;

	[Token(Token = "0x4000F60")]
	private static int[] _0024hGaFjH;

	[Token(Token = "0x4000F61")]
	private static Material _0024TlEkoU;

	[Token(Token = "0x4000F62")]
	[FieldOffset(Offset = "0x20")]
	private readonly List<_0024XYwtQj> _0024nDWIQJ;

	[Token(Token = "0x4000F63")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<_0024mizpJo> _0024JhNXSp;

	[Token(Token = "0x4000F64")]
	[FieldOffset(Offset = "0x30")]
	private readonly List<Mesh> _0024JtVfEr;

	[Token(Token = "0x4000F65")]
	[FieldOffset(Offset = "0x38")]
	private MaterialPropertyBlock _0024yAhoOv;

	[Token(Token = "0x4000F66")]
	[FieldOffset(Offset = "0x40")]
	private float _0024NupvNX;

	[Token(Token = "0x4000F67")]
	private static readonly Mesh[] _0024zXTPxt;

	[Token(Token = "0x4000F68")]
	[FieldOffset(Offset = "0x48")]
	private readonly List<_0024alGQRu> _0024RpdaPC;

	[Token(Token = "0x4000F69")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 _0024OqsbyL;

	[Token(Token = "0x4000F6A")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 _0024tCeRix;

	[Token(Token = "0x4000F6B")]
	[FieldOffset(Offset = "0x68")]
	private float _0024nikPTM;

	[Token(Token = "0x17000182")]
	private static Material _0024ZMneaX
	{
		[Token(Token = "0x6000C34")]
		[Address(RVA = "0x199BC20", Offset = "0x1997C20", Length = "0xD8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD58F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v49 @ X9_v1+48]
			bool flag = (UnityEngine.Object)0;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD6128]
				object _ = 0;
				Material material = GoreChoice._0024gENWee((string)_);
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v10+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v84 @ X8_v10+98]
				object obj7 = (nint)0 + (nint)72;
				// not recovered: Method not found @1833880
			}
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v78 @ X8_v6+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v81 @ X8_v7+48]
			return (Material)0;
		}
	}

	[Token(Token = "0x6000C35")]
	[Address(RVA = "0x199BCF8", Offset = "0x1997CF8", Length = "0x30")]
	private static Vector2 _0024LKGmyG(Kind _1)
	{
		if (_1 != Kind.Gut)
		{
			bool flag = _1 < Kind.Bone;
			object obj = !flag;
			object obj2 = ~obj;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
			}
			if (_1 == Kind.Meat)
			{
			}
			if (_1 == Kind.Meat)
			{
			}
			return (Vector2)_1;
		}
		return (Vector2)_1;
	}

	[Token(Token = "0x6000C36")]
	[Address(RVA = "0x199BD28", Offset = "0x1997D28", Length = "0x14C")]
	private static Vector2 _0024TzCOhm(Kind _1, float _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		Vector2 vector2 = default;
		float num6 = default;
		do
		{
			Vector2 vector = (Vector2)obj;
			// not recovered: Unmanaged memory load: [v49 @ X0_v6 (UnityEngine.Vector2)+DC]
			if ((nint)0 != 0)
			{
				bool flag = _1 == Kind.Gut;
				vector2 = vector;
				if (!flag)
				{
					goto IL_003a;
				}
			}
			else
			{
				bool flag2 = _1 == Kind.Gut;
				object obj2 = !flag2;
				vector = vector2;
				if (obj2 != null)
				{
					goto IL_003a;
				}
			}
			goto IL_01c6;
			IL_003a:
			bool flag3 = _1 < Kind.Bone;
			object obj3 = !flag3;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj4 = ~obj3;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
			}
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
			vector2 = vector;
			goto IL_01c6;
			IL_01c6:
			float num = _2 * 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			float num2 = num + num;
			float num3 = _2 - num2;
			if (num3 < 0f || !((double)num3 > 2.0))
			{
				float num4 = _3 * 0.5f;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				float num5 = num4 + num4;
				num6 = _3 - num5;
				if (num6 < 0f)
				{
					break;
				}
			}
		}
		while ((double)num6 > 2.0);
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		return vector2;
	}

	[Token(Token = "0x6000C37")]
	[Address(RVA = "0x199BE74", Offset = "0x1997E74", Length = "0xE4")]
	public static void _0024ZKerVS()
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X8_v5+1C]
		object obj5 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v47 @ X8_v7+10]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v8+1C]
		object obj8 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X8_v9+18]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X8_v10+1C]
		object obj11 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v11+20]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v12+1C]
		object obj14 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v13+28]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v14+1C]
		object obj17 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v15+30]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v16+1C]
		object obj20 = (nint)0 + (nint)1;
		_ = 0;
	}

	[Token(Token = "0x6000C38")]
	[Address(RVA = "0x199BF58", Offset = "0x1997F58", Length = "0xB3C")]
	private static void _0024vEqwvt()
	{
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5490]
		object obj2 = 0;
		List<Vector3> list = new List<Vector3>();
		IEnumerable<int> enumerable = (IEnumerable<int>)obj2;
		Vector3 vector8;
		object obj121;
		List<int> list3;
		Vector3[] array2;
		double num3;
		object obj170;
		if (list != null)
		{
			// not recovered: Unmanaged memory load: [3CD5438]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
			object obj4 = 0;
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
			object obj6 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v81 @ X8_v6+18]
				bool flag = num < 0;
				object obj7 = !flag;
				double num4 = default;
				double num5 = default;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					object obj8 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v81 @ X8_v6+18]
					bool flag2 = num2 < 0;
					object obj9 = !flag2;
					if (obj9 != null)
					{
						goto IL_1e63;
					}
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					object obj10 = (nint)0 * (nint)12;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj11 = 0 + obj10;
					// not recovered: Unmanaged memory load: [A1CBD8]
					num3 = 0.0;
					// not recovered: Unmanaged memory load: [A1CBD8]
					_ = 0;
					_ = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v82 @ X10_v4+38]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v553 @ X8_v109+58]
					enumerable = (IEnumerable<int>)0;
					// not recovered: Unmanaged memory load: [A1DF9C]
					num4 = 0.0;
					list.AddWithResize((Vector3)(-1.0));
					num5 = 0.0;
					num3 = -1.0;
				}
				// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
				object obj13 = 0;
				object obj14 = obj3;
				// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
				object obj15 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v435 @ X8_v9+18]
					bool flag3 = num6 < 0;
					object obj16 = !flag3;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj17 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num7 = 0;
						// not recovered: Unmanaged memory load: [v435 @ X8_v9+18]
						bool flag4 = num7 < 0;
						object obj18 = !flag4;
						if (obj18 != null)
						{
							goto IL_1e63;
						}
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj19 = (nint)0 * (nint)12;
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj20 = 0 + obj19;
						// not recovered: Unmanaged memory load: [A1CD98]
						num3 = 0.0;
						// not recovered: Unmanaged memory load: [A1CD98]
						_ = 0;
						_ = 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v356 @ X10_v7+38]
						object obj21 = 0;
						// not recovered: Unmanaged memory load: [v944 @ X8_v106+58]
						enumerable = (IEnumerable<int>)0;
						// not recovered: Unmanaged memory load: [A1DF9C]
						num4 = 0.0;
						list.AddWithResize((Vector3)1.0);
						num5 = 0.0;
						num3 = 1.0;
					}
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj22 = 0;
					object obj23 = obj3;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
					object obj24 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num8 = 0;
						// not recovered: Unmanaged memory load: [v436 @ X8_v11+18]
						bool flag5 = num8 < 0;
						object obj25 = !flag5;
						if (obj25 == null)
						{
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
							object obj26 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
							nint num9 = 0;
							// not recovered: Unmanaged memory load: [v436 @ X8_v11+18]
							bool flag6 = num9 < 0;
							object obj27 = !flag6;
							if (obj27 != null)
							{
								goto IL_1e63;
							}
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
							object obj28 = (nint)0 * (nint)12;
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
							object obj29 = 0 + obj28;
							// not recovered: Unmanaged memory load: [A1C6C8]
							num3 = 0.0;
							// not recovered: Unmanaged memory load: [A1C6C8]
							_ = 0;
							_ = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v357 @ X10_v9+38]
							object obj30 = 0;
							// not recovered: Unmanaged memory load: [v1041 @ X8_v103+58]
							enumerable = (IEnumerable<int>)0;
							// not recovered: Unmanaged memory load: [A1DB84]
							num4 = 0.0;
							list.AddWithResize((Vector3)(-1.0));
							num5 = 0.0;
							num3 = -1.0;
						}
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj31 = 0;
						object obj32 = obj3;
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
						object obj33 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
							nint num10 = 0;
							// not recovered: Unmanaged memory load: [v437 @ X8_v13+18]
							bool flag7 = num10 < 0;
							object obj34 = !flag7;
							if (obj34 == null)
							{
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								object obj35 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								nint num11 = 0;
								// not recovered: Unmanaged memory load: [v437 @ X8_v13+18]
								bool flag8 = num11 < 0;
								object obj36 = !flag8;
								if (obj36 != null)
								{
									goto IL_1e63;
								}
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								object obj37 = (nint)0 * (nint)12;
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
								object obj38 = 0 + obj37;
								// not recovered: Unmanaged memory load: [A1C6D0]
								num3 = 0.0;
								// not recovered: Unmanaged memory load: [A1C6D0]
								_ = 0;
								_ = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [v358 @ X10_v11+38]
								object obj39 = 0;
								// not recovered: Unmanaged memory load: [v1070 @ X8_v100+58]
								enumerable = (IEnumerable<int>)0;
								// not recovered: Unmanaged memory load: [A1DB84]
								num4 = 0.0;
								list.AddWithResize((Vector3)1.0);
								num5 = 0.0;
								num3 = 1.0;
							}
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
							object obj40 = 0;
							object obj41 = obj3;
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
							object obj42 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
								nint num12 = 0;
								// not recovered: Unmanaged memory load: [v438 @ X8_v15+18]
								bool flag9 = num12 < 0;
								object obj43 = !flag9;
								Vector3 vector;
								if (obj43 == null)
								{
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									object obj44 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num13 = 0;
									// not recovered: Unmanaged memory load: [v438 @ X8_v15+18]
									bool flag10 = num13 < 0;
									object obj45 = !flag10;
									if (obj45 != null)
									{
										goto IL_1e63;
									}
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									object obj46 = (nint)0 * (nint)12;
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									object obj47 = 0 + obj46;
									// not recovered: Unmanaged memory load: [A1C640]
									vector = (Vector3)0;
									// not recovered: Unmanaged memory load: [A1C640]
									_ = 0;
									_ = 1070537661;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v359 @ X10_v13+38]
									object obj48 = 0;
									// not recovered: Unmanaged memory load: [v1097 @ X8_v97+58]
									enumerable = (IEnumerable<int>)0;
									// not recovered: Unmanaged memory load: [A1DF9C]
									num5 = 0.0;
									list.AddWithResize((Vector3)0);
									num4 = -1.0;
									vector = (Vector3)0;
								}
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
								object obj49 = 0;
								object obj50 = obj3;
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
								object obj51 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
								bool flag11 = (nint)0 == 0;
								num3 = (double)vector;
								if (!flag11)
								{
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
									nint num14 = 0;
									// not recovered: Unmanaged memory load: [v439 @ X8_v17+18]
									bool flag12 = num14 < 0;
									object obj52 = !flag12;
									Vector3 vector2;
									if (obj52 == null)
									{
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										object obj53 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										nint num15 = 0;
										// not recovered: Unmanaged memory load: [v439 @ X8_v17+18]
										bool flag13 = num15 < 0;
										object obj54 = !flag13;
										num3 = (double)vector;
										if (obj54 != null)
										{
											goto IL_1e63;
										}
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										object obj55 = (nint)0 * (nint)12;
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
										object obj56 = 0 + obj55;
										// not recovered: Unmanaged memory load: [A1C6B8]
										vector2 = (Vector3)0;
										// not recovered: Unmanaged memory load: [A1C6B8]
										_ = 0;
										_ = 1070537661;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v360 @ X10_v15+38]
										object obj57 = 0;
										// not recovered: Unmanaged memory load: [v1127 @ X8_v94+58]
										enumerable = (IEnumerable<int>)0;
										// not recovered: Unmanaged memory load: [A1DF9C]
										num5 = 0.0;
										list.AddWithResize((Vector3)0);
										num4 = 1.0;
										vector2 = (Vector3)0;
									}
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									object obj58 = 0;
									object obj59 = obj3;
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
									object obj60 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
									bool flag14 = (nint)0 == 0;
									num3 = (double)vector2;
									if (!flag14)
									{
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
										nint num16 = 0;
										// not recovered: Unmanaged memory load: [v440 @ X8_v19+18]
										bool flag15 = num16 < 0;
										object obj61 = !flag15;
										Vector3 vector3;
										if (obj61 == null)
										{
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											object obj62 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											nint num17 = 0;
											// not recovered: Unmanaged memory load: [v440 @ X8_v19+18]
											bool flag16 = num17 < 0;
											object obj63 = !flag16;
											num3 = (double)vector2;
											if (obj63 != null)
											{
												goto IL_1e63;
											}
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											object obj64 = (nint)0 * (nint)12;
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											object obj65 = 0 + obj64;
											// not recovered: Unmanaged memory load: [A1C640]
											vector3 = (Vector3)0;
											// not recovered: Unmanaged memory load: [A1C640]
											_ = 0;
											_ = 3218021309L;
										}
										else
										{
											// not recovered: Unmanaged memory load: [v361 @ X10_v17+38]
											object obj66 = 0;
											// not recovered: Unmanaged memory load: [v1157 @ X8_v91+58]
											enumerable = (IEnumerable<int>)0;
											// not recovered: Unmanaged memory load: [A1DB84]
											num5 = 0.0;
											list.AddWithResize((Vector3)0);
											num4 = -1.0;
											vector3 = (Vector3)0;
										}
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
										object obj67 = 0;
										object obj68 = obj3;
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
										object obj69 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
										bool flag17 = (nint)0 == 0;
										num3 = (double)vector3;
										if (!flag17)
										{
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
											nint num18 = 0;
											// not recovered: Unmanaged memory load: [v441 @ X8_v21+18]
											bool flag18 = num18 < 0;
											object obj70 = !flag18;
											Vector3 vector4;
											if (obj70 == null)
											{
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
												object obj71 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
												nint num19 = 0;
												// not recovered: Unmanaged memory load: [v441 @ X8_v21+18]
												bool flag19 = num19 < 0;
												object obj72 = !flag19;
												num3 = (double)vector3;
												if (obj72 != null)
												{
													goto IL_1e63;
												}
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
												object obj73 = (nint)0 * (nint)12;
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
												object obj74 = 0 + obj73;
												// not recovered: Unmanaged memory load: [A1C6B8]
												vector4 = (Vector3)0;
												// not recovered: Unmanaged memory load: [A1C6B8]
												_ = 0;
												_ = 3218021309L;
											}
											else
											{
												// not recovered: Unmanaged memory load: [v362 @ X10_v19+38]
												object obj75 = 0;
												// not recovered: Unmanaged memory load: [v1187 @ X8_v88+58]
												enumerable = (IEnumerable<int>)0;
												// not recovered: Unmanaged memory load: [A1DB84]
												num5 = 0.0;
												list.AddWithResize((Vector3)0);
												num4 = 1.0;
												vector4 = (Vector3)0;
											}
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											object obj76 = 0;
											object obj77 = obj3;
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
											object obj78 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
											bool flag20 = (nint)0 == 0;
											num3 = (double)vector4;
											if (!flag20)
											{
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
												nint num20 = 0;
												// not recovered: Unmanaged memory load: [v442 @ X8_v23+18]
												bool flag21 = num20 < 0;
												object obj79 = !flag21;
												Vector3 vector5;
												if (obj79 == null)
												{
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													object obj80 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													nint num21 = 0;
													// not recovered: Unmanaged memory load: [v442 @ X8_v23+18]
													bool flag22 = num21 < 0;
													object obj81 = !flag22;
													num3 = (double)vector4;
													if (obj81 != null)
													{
														goto IL_1e63;
													}
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													object obj82 = (nint)0 * (nint)12;
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
													object obj83 = 0 + obj82;
													// not recovered: Unmanaged memory load: [A1CB20]
													vector5 = (Vector3)0;
													// not recovered: Unmanaged memory load: [A1CB20]
													_ = 0;
													_ = 3212836864L;
												}
												else
												{
													// not recovered: Unmanaged memory load: [v363 @ X10_v21+38]
													object obj84 = 0;
													// not recovered: Unmanaged memory load: [v1217 @ X8_v85+58]
													enumerable = (IEnumerable<int>)0;
													// not recovered: Unmanaged memory load: [A1DF9C]
													vector5 = (Vector3)0;
													// not recovered: Unmanaged memory load: [A1DF9C]
													list.AddWithResize((Vector3)0);
													num4 = 0.0;
													num5 = -1.0;
												}
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
												object obj85 = 0;
												object obj86 = obj3;
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
												object obj87 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
												bool flag23 = (nint)0 == 0;
												num3 = (double)vector5;
												if (!flag23)
												{
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
													nint num22 = 0;
													// not recovered: Unmanaged memory load: [v443 @ X8_v25+18]
													bool flag24 = num22 < 0;
													object obj88 = !flag24;
													Vector3 vector6;
													if (obj88 == null)
													{
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
														object obj89 = (nint)0 + (nint)1;
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
														nint num23 = 0;
														// not recovered: Unmanaged memory load: [v443 @ X8_v25+18]
														bool flag25 = num23 < 0;
														object obj90 = !flag25;
														num3 = (double)vector5;
														if (obj90 != null)
														{
															goto IL_1e63;
														}
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
														object obj91 = (nint)0 * (nint)12;
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
														object obj92 = 0 + obj91;
														// not recovered: Unmanaged memory load: [A1CB20]
														vector6 = (Vector3)0;
														// not recovered: Unmanaged memory load: [A1CB20]
														_ = 0;
														_ = 1065353216;
													}
													else
													{
														// not recovered: Unmanaged memory load: [v364 @ X10_v23+38]
														object obj93 = 0;
														// not recovered: Unmanaged memory load: [v1246 @ X8_v82+58]
														enumerable = (IEnumerable<int>)0;
														// not recovered: Unmanaged memory load: [A1DF9C]
														vector6 = (Vector3)0;
														// not recovered: Unmanaged memory load: [A1DF9C]
														list.AddWithResize((Vector3)0);
														num4 = 0.0;
														num5 = 1.0;
													}
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
													object obj94 = 0;
													object obj95 = obj3;
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
													object obj96 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
													bool flag26 = (nint)0 == 0;
													num3 = (double)vector6;
													if (!flag26)
													{
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
														nint num24 = 0;
														// not recovered: Unmanaged memory load: [v444 @ X8_v27+18]
														bool flag27 = num24 < 0;
														object obj97 = !flag27;
														Vector3 vector7;
														if (obj97 == null)
														{
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
															object obj98 = (nint)0 + (nint)1;
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
															nint num25 = 0;
															// not recovered: Unmanaged memory load: [v444 @ X8_v27+18]
															bool flag28 = num25 < 0;
															object obj99 = !flag28;
															num3 = (double)vector6;
															if (obj99 != null)
															{
																goto IL_1e63;
															}
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
															object obj100 = (nint)0 * (nint)12;
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
															object obj101 = 0 + obj100;
															// not recovered: Unmanaged memory load: [A1C5C0]
															vector7 = (Vector3)0;
															// not recovered: Unmanaged memory load: [A1C5C0]
															_ = 0;
															_ = 3212836864L;
														}
														else
														{
															// not recovered: Unmanaged memory load: [v365 @ X10_v25+38]
															object obj102 = 0;
															// not recovered: Unmanaged memory load: [v1275 @ X8_v79+58]
															enumerable = (IEnumerable<int>)0;
															// not recovered: Unmanaged memory load: [A1DB84]
															vector7 = (Vector3)0;
															// not recovered: Unmanaged memory load: [A1DB84]
															list.AddWithResize((Vector3)0);
															num4 = 0.0;
															num5 = -1.0;
														}
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
														object obj103 = 0;
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
														object obj104 = (nint)0 + (nint)1;
														// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
														bool flag29 = (nint)0 == 0;
														num3 = (double)vector7;
														if (!flag29)
														{
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
															nint num26 = 0;
															// not recovered: Unmanaged memory load: [v445 @ X8_v29+18]
															bool flag30 = num26 < 0;
															object obj105 = !flag30;
															if (obj105 == null)
															{
																// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																object obj106 = (nint)0 + (nint)1;
																// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																nint num27 = 0;
																// not recovered: Unmanaged memory load: [v445 @ X8_v29+18]
																bool flag31 = num27 < 0;
																object obj107 = !flag31;
																num3 = (double)vector7;
																if (obj107 != null)
																{
																	goto IL_1e63;
																}
																// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																object obj108 = (nint)0 * (nint)12;
																// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
																object obj109 = 0 + obj108;
																// not recovered: Unmanaged memory load: [A1C5C0]
																vector8 = (Vector3)0;
																// not recovered: Unmanaged memory load: [A1C5C0]
																_ = 0;
																_ = 1065353216;
															}
															else
															{
																// not recovered: Unmanaged memory load: [A1DB84]
																vector8 = (Vector3)0;
																// not recovered: Unmanaged memory load: [A1DB84]
																list.AddWithResize((Vector3)0);
																num4 = 0.0;
																num5 = 1.0;
															}
															// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
															if ((nint)0 >= (nint)1)
															{
																// not recovered: Unmanaged memory load: [3CD4870]
																object obj110 = 0;
																double num28 = num4;
																double num29 = num5;
																Vector3 vector9 = vector8;
																int num30 = 0;
																bool flag32;
																do
																{
																	Vector3 vector10 = list[num30];
																	// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																	double num31 = num29;
																	// not recovered: Unmanaged memory load: [A1DF8C]
																	if (num31 > 0.0)
																	{
																		double num32 = (double)vector9 / num29;
																		num4 = num28 / num29;
																		num5 = num29 / num29;
																		vector8 = (Vector3)num32;
																	}
																	else
																	{
																		object obj111 = obj110;
																		// not recovered: Unmanaged memory load: [v1460 @ X8_v74+98]
																		object obj112 = 0;
																		vector8 = (Vector3)obj112;
																		// not recovered: Unmanaged memory load: [v1461 @ X8_v75+4]
																		num4 = 0.0;
																		// not recovered: Unmanaged memory load: [v1461 @ X8_v75+8]
																		num5 = 0.0;
																	}
																	list[num30] = vector8;
																	num30++;
																	int num33 = num30;
																	// not recovered: Unmanaged memory load: [v65 @ X0_v3 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																	flag32 = (nint)num33 < (nint)0;
																	int num34 = 0;
																	num28 = num4;
																	num29 = num5;
																	vector9 = vector8;
																}
																while (flag32);
															}
															// not recovered: Unmanaged memory load: [3CD4B30]
															object obj113 = 0;
															// not recovered: Unknown call target operand: "SzArrayNew"
															object obj114 = default;
															bool flag33 = obj114 == null;
															num3 = (double)vector8;
															enumerable = (IEnumerable<int>)60;
															if (!flag33)
															{
																object obj115 = obj114;
																// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																nint num35 = 0;
																// not recovered: Unmanaged memory load: [v1408 @ X8_v35+FC]
																int num34 = (int)(num35 * 0);
																bool flag34 = num34 < 241;
																object obj116 = !flag34;
																if (obj116 == null)
																{
																	// not recovered: Unmanaged memory load: [3CD6138]
																	object obj117 = 0;
																	// not recovered: Unmanaged memory load: [3CD5EC0]
																	object obj118 = 0;
																	// not recovered: Unmanaged memory load: [3CD5B00]
																	object obj119 = 0;
																	// not recovered: Unmanaged memory load: [3CD5AF8]
																	object obj120 = 0;
																	// not recovered: Unmanaged memory load: [3CD58F8]
																	obj121 = 0;
																	object obj122 = obj114 + 32;
																	// not recovered: Method not found @3AE3D60
																	Dictionary<int, int> dictionary = new Dictionary<int, int>();
																	List<int> list2 = new List<int>();
																	enumerable = (IEnumerable<int>)obj120;
																	// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																	if ((nint)0 > (nint)0)
																	{
																		object obj123 = 0;
																		object obj124 = 0;
																		list3 = list2;
																		// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																		object obj125 = 0;
																		IEnumerable<int> enumerable2 = default;
																		while (true)
																		{
																			bool flag35 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj124) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj125);
																			object obj126 = !flag35;
																			num3 = (double)vector8;
																			if (obj126 != null)
																			{
																				break;
																			}
																			object obj127 = obj124 + 1;
																			bool flag36 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj127) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj125);
																			object obj128 = !flag36;
																			num3 = (double)vector8;
																			if (obj128 != null)
																			{
																				break;
																			}
																			object obj129 = obj114 + obj124;
																			object obj130 = obj114 + obj127;
																			object obj131 = obj129 + 32;
																			object obj132 = obj130 + 32;
																			bool flag37 = obj123 == null;
																			object obj133 = !flag37;
																			if (obj133 == null)
																			{
																				obj123 = 1;
																			}
																			int num36 = _0024fEDQdV(list, dictionary, (int)obj131, (int)obj132);
																			// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																			bool flag38 = (nint)obj127 < 0;
																			object obj134 = !flag38;
																			int num37 = (int)obj132;
																			num34 = (int)obj131;
																			num3 = (double)vector8;
																			enumerable = (IEnumerable<int>)dictionary;
																			if (obj134 != null)
																			{
																				break;
																			}
																			object obj135 = obj127 + 1;
																			// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																			bool flag39 = (nint)obj135 < 0;
																			object obj136 = !flag39;
																			num37 = (int)obj132;
																			num34 = (int)obj131;
																			num3 = (double)vector8;
																			enumerable = (IEnumerable<int>)dictionary;
																			if (obj136 != null)
																			{
																				break;
																			}
																			object obj137 = obj124 + 2;
																			num34 = (int)obj132;
																			object obj138 = obj114 + obj137;
																			object obj139 = obj138 + 32;
																			num37 = (int)obj139;
																			int num38 = _0024fEDQdV(list, dictionary, (int)obj132, (int)obj139);
																			// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																			bool flag40 = (nint)obj135 < 0;
																			object obj140 = !flag40;
																			num3 = (double)vector8;
																			enumerable = (IEnumerable<int>)dictionary;
																			if (obj140 != null)
																			{
																				break;
																			}
																			num34 = (int)obj139;
																			num37 = (int)obj131;
																			int num39 = _0024fEDQdV(list, dictionary, (int)obj139, (int)obj131);
																			// not recovered: Unmanaged memory load: [3CD4B30]
																			object obj141 = 0;
																			// not recovered: Unknown call target operand: "SzArrayNew"
																			object obj142 = obj135 - 2;
																			// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																			bool flag41 = (nint)obj142 < 0;
																			object obj143 = !flag41;
																			num3 = (double)vector8;
																			enumerable = (IEnumerable<int>)12;
																			if (obj143 != null)
																			{
																				break;
																			}
																			bool flag42 = enumerable2 == null;
																			num3 = (double)vector8;
																			enumerable = enumerable2;
																			if (!flag42)
																			{
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag43 = (nint)0 == 0;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag43)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag44 = (nint)0 == 1;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag44)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag45 = (nint)0 < (nint)2;
																				object obj144 = !flag45;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				object obj145 = -2;
																				bool flag46 = obj145 == null;
																				object obj146 = ~obj144;
																				object obj147 = obj146 | flag46;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj147 != null)
																				{
																					break;
																				}
																				object obj148 = obj142 + 1;
																				// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																				bool flag47 = (nint)obj148 < 0;
																				object obj149 = !flag47;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj149 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag48 = (nint)0 == 3;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag48)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag49 = (nint)0 < (nint)4;
																				object obj150 = !flag49;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				object obj151 = -4;
																				bool flag50 = obj151 == null;
																				object obj152 = ~obj150;
																				object obj153 = obj152 | flag50;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj153 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag51 = (nint)0 == 5;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag51)
																				{
																					break;
																				}
																				object obj154 = obj148 + 1;
																				// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																				bool flag52 = (nint)obj154 < 0;
																				object obj155 = !flag52;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj155 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag53 = (nint)0 < (nint)6;
																				object obj156 = !flag53;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				object obj157 = -6;
																				bool flag54 = obj157 == null;
																				object obj158 = ~obj156;
																				object obj159 = obj158 | flag54;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj159 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag55 = (nint)0 == 7;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag55)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag56 = (nint)0 < (nint)8;
																				object obj160 = !flag56;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				object obj161 = -8;
																				bool flag57 = obj161 == null;
																				object obj162 = ~obj160;
																				object obj163 = obj162 | flag57;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj163 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag58 = (nint)0 == 9;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag58)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag59 = (nint)0 < (nint)10;
																				object obj164 = !flag59;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				object obj165 = -10;
																				bool flag60 = obj165 == null;
																				object obj166 = ~obj164;
																				object obj167 = obj166 | flag60;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (obj167 != null)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v59 (System.Collections.Generic.IEnumerable`1<System.Int32>)+18]
																				bool flag61 = (nint)0 == 11;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (flag61)
																				{
																					break;
																				}
																				bool flag62 = list3 == null;
																				num3 = (double)vector8;
																				enumerable = enumerable2;
																				if (!flag62)
																				{
																					// not recovered: Unmanaged memory load: [3CD6130]
																					object obj168 = 0;
																					num34 = (int)obj168;
																					list3.AddRange(enumerable2);
																					// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																					obj125 = 0;
																					obj124 = obj154 + 1;
																					object obj169 = obj124;
																					// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
																					bool flag63 = (nint)obj169 < 0;
																					enumerable = enumerable2;
																					if (flag63)
																					{
																						continue;
																					}
																					goto IL_1d89;
																				}
																			}
																			goto IL_1e71;
																		}
																		goto IL_1e63;
																	}
																	Vector3[] array = list.ToArray();
																	obj170 = obj121;
																	list3 = list2;
																	array2 = array;
																	goto IL_2013;
																}
																object obj171 = 10653696 + 1401;
																object obj172 = 10645504 + 675;
																// not recovered: Method not found @1833D84
															}
															else
															{
																object obj173 = 10809344 + 1;
																// not recovered: Method not found @1833D88
															}
															throw new ArgumentNullException();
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
		goto IL_1e71;
		IL_1e63:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_1e71;
		IL_1e71:
		throw new NullReferenceException();
		IL_2013:
		// not recovered: Unmanaged memory load: [v1577 @ X8_v42+98]
		object obj174 = 0;
		// not recovered: Unmanaged memory load: [v1577 @ X8_v42+98]
		object obj175 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		bool flag64 = list3 == null;
		num3 = (double)vector8;
		enumerable = (IEnumerable<int>)(object)array2;
		if (!flag64)
		{
			int[] array3 = list3.ToArray();
			object obj176 = obj121;
			// not recovered: Unmanaged memory load: [v1600 @ X8_v46+98]
			object obj177 = 0;
			// not recovered: Unmanaged memory load: [v1600 @ X8_v46+98]
			object obj178 = (nint)0 + (nint)64;
			// not recovered: Method not found @1833880
			return;
		}
		goto IL_1e71;
		IL_1d89:
		Vector3[] array4 = list.ToArray();
		// not recovered: Unmanaged memory load: [3CD58F8]
		obj121 = 0;
		obj170 = obj121;
		// not recovered: Unmanaged memory load: [v526 @ X0_v28+18]
		bool flag65 = (nint)0 > (nint)0;
		array2 = array4;
		if (!flag65)
		{
			array2 = array4;
		}
		goto IL_2013;
	}

	[Token(Token = "0x6000C39")]
	[Address(RVA = "0x199CA94", Offset = "0x1998A94", Length = "0x22C")]
	private static int _0024fEDQdV(List<Vector3> _1, Dictionary<int, int> _2, int _3, int _4)
	{
		object obj = _3 - _4;
		bool flag = (nint)obj < 0;
		int num = _3 ^ _4;
		int num2 = _3 ^ obj;
		int num3 = num & num2;
		bool flag2 = num3 < 0;
		object obj2 = _3 * 100;
		int num4 = _4 + obj2;
		object obj3 = _4 * 100;
		int num5 = _3 + obj3;
		bool flag3 = flag == flag2;
		object obj4 = !flag3;
		object obj5 = ~obj4;
		int key = ((obj5 != null) ? num5 : num4);
		if (_2 != null)
		{
			if (_2.TryGetValue(key, out var value))
			{
				return value;
			}
			if (_1 != null)
			{
				Vector3 vector = _1[_3];
				Vector3 vector2 = _1[_4];
				object obj7 = default;
				object obj6 = obj7 + obj7;
				object obj9 = default;
				object obj8 = obj9 + obj9;
				object obj11 = default;
				object obj10 = obj11 + obj11;
				double num6 = (double)obj6 * 0.5;
				double num7 = (double)obj8 * 0.5;
				double num8 = (double)obj10 * 0.5;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				Vector3 item;
				if ((nint)obj11 > 0)
				{
					double num9 = num6 / (double)obj11;
					double num10 = num7 / (double)obj11;
					double num11 = num8 / (double)obj11;
					item = (Vector3)num9;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj12 = 0;
					object obj13 = obj12;
					// not recovered: Unmanaged memory load: [v312 @ X8_v26+98]
					object obj14 = 0;
					item = (Vector3)obj14;
					// not recovered: Unmanaged memory load: [v313 @ X8_v27+4]
					double num10 = 0.0;
					// not recovered: Unmanaged memory load: [v313 @ X8_v27+8]
					double num11 = 0.0;
				}
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
				object obj16 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [v139 @ X8_v17+18]
					bool flag4 = num12 < 0;
					object obj17 = !flag4;
					if (obj17 == null)
					{
						// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj18 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num13 = 0;
						// not recovered: Unmanaged memory load: [v139 @ X8_v17+18]
						bool flag5 = num13 < 0;
						object obj19 = !flag5;
						if (obj19 != null)
						{
							goto IL_02bb;
						}
						// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj20 = (nint)0 * (nint)12;
						// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj21 = 0 + obj20;
					}
					else
					{
						_1.AddWithResize(item);
					}
					// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					int value2 = (int)(-1);
					_2[key] = value2;
					// not recovered: Unmanaged memory load: [_1 @ X0 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					return (int)(-1);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02bb;
		IL_02bb:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (int)ex2;
	}

	[Token(Token = "0x6000C3A")]
	[Address(RVA = "0x199CCC0", Offset = "0x1998CC0", Length = "0x884")]
	public static void _0024CgEJyb(Matrix4x4 _1, Kind _2, Vector3 _3, Vector3 _4, float _5, float _6, float _7)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v5+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			_0024vEqwvt();
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v104 @ X8_v71+98]
			obj3 = 0;
		}
		// not recovered: Unmanaged memory load: [v97 @ X8_v5+8]
		object obj6 = 0;
		Quaternion rotation = UnityEngine.Random.rotation;
		// not recovered: Unmanaged memory load: [A1DF48]
		float num = UnityEngine.Random.Range(0f, 1.25f);
		// not recovered: Unmanaged memory load: [A1DF48]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1D998]
		float num3 = UnityEngine.Random.Range(num2, 0f);
		// not recovered: Unmanaged memory load: [A1DE3C]
		float num4 = UnityEngine.Random.Range(0.75f, 0f);
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		object obj7 = obj;
		object obj8 = _2 - 2;
		bool flag2 = obj8 == null;
		// not recovered: Unmanaged memory load: [v832 @ X8_v12+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v522 @ X8_v13+38]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v327 @ X25_v4+18]
		if ((nint)0 < (nint)1)
		{
			goto IL_0e09;
		}
		object obj11 = 10600448 + 3296;
		float num5 = (float)_4 * _6;
		object obj12 = default;
		float num6 = (float)obj12 * _6;
		object obj13 = default;
		float num7 = (float)obj13 * _6;
		float num8 = (float)_4 * _5;
		float num9 = (float)obj12 * _5;
		// not recovered: Unmanaged memory load: [v327 @ X25_v4+18]
		object obj14 = 0 & 0xFFFFFFFFL;
		object obj15 = obj10 + 40;
		object obj16 = default;
		float num10 = _1.m00 * (float)obj16;
		object obj17 = default;
		float num11 = _1.m01 * (float)obj17;
		float num12 = num5 * _1.m20;
		float num13 = num6 * _1.m21;
		object obj18 = default;
		float num14 = _1.m02 * (float)obj18;
		float num15 = (float)obj13 * _5;
		float num16 = num9;
		// not recovered: Unmanaged memory load: [A1D998]
		float num17 = num16 * 0f;
		float num18 = num10 + num11;
		float num19 = num12 + num13;
		float num20 = num7 * _1.m22;
		float num21 = num8;
		// not recovered: Unmanaged memory load: [A1D998]
		float num22 = num21 * 0f;
		float num23 = num15;
		// not recovered: Unmanaged memory load: [A1D998]
		float num24 = num23 * 0f;
		float num25 = num18 + num14;
		float num26 = value * 20f;
		float num27 = value2 * 20f;
		float num28 = (float)_3 - num22;
		object obj19 = default;
		float num29 = (float)obj19 - num17;
		object obj20 = default;
		float num30 = (float)obj20 - num24;
		float num31 = num19 + num20;
		object obj21 = 0;
		double num32 = 0.5;
		object obj22 = obj20;
		object obj23 = obj19;
		Vector3 vector = _3;
		float num33 = _5;
		object obj32 = default;
		while (true)
		{
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj21) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
			object obj24 = !flag3;
			if (obj24 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-4]
			nint num34 = 0;
			// not recovered: Unmanaged memory load: [A1D98C]
			object obj25 = num34 * 0;
			float num35 = (float)obj15;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num36 = num35 * 0f;
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-8]
			nint num37 = 0;
			// not recovered: Unmanaged memory load: [A1D98C]
			object obj26 = num37 * 0;
			float num38 = (float)obj25 + num36;
			float x = num26 + (float)obj26;
			float y = num27 + num38;
			float num39 = Mathf.PerlinNoise(x, y);
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-8]
			Vector3 vector2 = (Vector3)(num * 0);
			Vector3 vector3 = (Quaternion)vector * vector2;
			object obj27 = obj;
			// not recovered: Unmanaged memory load: [v1039 @ X8_v28+98]
			object obj28 = 0;
			// not recovered: Unmanaged memory load: [v523 @ X8_v29+8]
			List<Vector3> list = (List<Vector3>)0;
			// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
			object obj29 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
			object obj30 = 0;
			float num40 = num39 * (float)num32;
			// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
			nint num41 = 0;
			// not recovered: Unmanaged memory load: [v524 @ X8_v30+18]
			bool flag4 = num41 < 0;
			object obj31 = !flag4;
			float num42 = num40 + 0.75f;
			float num43 = (float)vector * num42;
			float num44 = (float)obj23 * num42;
			float num45 = (float)obj22 * num42;
			float num46 = num43 * num33;
			float num47 = num44 * num33;
			float num48 = num45 * num33;
			float num49 = num28 + num46;
			float num50 = num29 + num47;
			float num51 = num30 + num48;
			float num52 = _1.m00 * (float)obj32;
			float num53 = _1.m01 * (float)obj16;
			float num54 = num49 * _1.m20;
			float num55 = num50 * _1.m21;
			float num56 = _1.m02 * (float)obj17;
			float num57 = num51 * _1.m22;
			float num58 = num52 + num53;
			float num59 = num54 + num55;
			float num60 = num58 + num56;
			float num61 = num59 + num57;
			Vector3 item = (Vector3)(_1.m03 + num60);
			float num62 = _1.m23 + num61;
			if (obj31 == null)
			{
				// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				object obj33 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				nint num63 = 0;
				// not recovered: Unmanaged memory load: [v524 @ X8_v30+18]
				bool flag5 = num63 < 0;
				object obj34 = !flag5;
				if (obj34 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v489 @ X0_v23 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				object obj35 = (nint)0 * (nint)12;
				object obj36 = obj30 + obj35;
			}
			else
			{
				list.AddWithResize(item);
			}
			object obj37 = obj;
			// not recovered: Unmanaged memory load: [v1103 @ X8_v32+98]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v1110 @ X8_v33+10]
			List<Vector3> list2 = (List<Vector3>)0;
			Vector3 vector4 = vector;
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-8]
			Vector3 vector5 = (Quaternion)vector4 * (Vector3)0;
			float num64 = _1.m00 * (float)obj32;
			float num65 = _1.m01 * (float)obj16;
			float num66 = (float)vector * _1.m20;
			float num67 = _1.m02 * (float)obj17;
			float num68 = (float)obj22 * _1.m22;
			float num69 = num64 + num65;
			float num70 = (float)obj23 * _1.m21;
			float num71 = num69 + num67;
			float num72 = num66 + num70;
			float num73 = num72 + num68;
			float num74 = num71 * num71;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num75 = num73 * num73;
			float num76 = num74 + num75;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 item2;
			if (num76 > 0f)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num77 = num73 / num76;
				// not recovered: Unmanaged memory load: [A1DF8C]
				item2 = (Vector3)(num71 / 0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj39 = 0;
				object obj40 = obj39;
				// not recovered: Unmanaged memory load: [v1175 @ X8_v65+98]
				object obj41 = 0;
				item2 = (Vector3)obj41;
				// not recovered: Unmanaged memory load: [v1176 @ X8_v66+8]
				float num77 = 0f;
			}
			// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
			object obj43 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
			nint num78 = 0;
			// not recovered: Unmanaged memory load: [v525 @ X8_v39+18]
			bool flag6 = num78 < 0;
			object obj44 = !flag6;
			if (obj44 == null)
			{
				// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				object obj45 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				nint num79 = 0;
				// not recovered: Unmanaged memory load: [v525 @ X8_v39+18]
				bool flag7 = num79 < 0;
				object obj46 = !flag7;
				if (obj46 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v137 @ X22_v7 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				object obj47 = (nint)0 * (nint)12;
				object obj48 = obj42 + obj47;
			}
			else
			{
				list2.AddWithResize(item2);
			}
			object obj49 = obj;
			// not recovered: Unmanaged memory load: [v848 @ X10_v11+v390 @ Z_v3 (System.Boolean)*4]
			object obj50 = 0 * obj15;
			// not recovered: Unmanaged memory load: [v848 @ X10_v11+v390 @ Z_v3 (System.Boolean)*4]
			nint num80 = 0;
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-4]
			object obj51 = num80 * 0;
			// not recovered: Unmanaged memory load: [v848 @ X10_v11+v390 @ Z_v3 (System.Boolean)*4]
			nint num81 = 0;
			// not recovered: Unmanaged memory load: [v243 @ X29_v7-8]
			object obj52 = num81 * 0;
			// not recovered: Unmanaged memory load: [v1205 @ X8_v41+98]
			object obj53 = 0;
			// not recovered: Unmanaged memory load: [v526 @ X8_v42+18]
			List<Vector2> list3 = (List<Vector2>)0;
			double num82 = (double)obj50 * 0.5;
			double num83 = (double)obj51 + num82;
			float num84 = (float)obj52 + 0.5f;
			float _8 = (float)num83 + 0.5f;
			Vector2 vector6 = _0024TzCOhm(_2, num84, _8);
			// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
			object obj54 = 0;
			// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
			object obj55 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
			nint num85 = 0;
			// not recovered: Unmanaged memory load: [v527 @ X8_v43+18]
			bool flag8 = num85 < 0;
			object obj56 = !flag8;
			if (obj56 == null)
			{
				// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
				object obj57 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
				nint num86 = 0;
				// not recovered: Unmanaged memory load: [v527 @ X8_v43+18]
				bool flag9 = num86 < 0;
				object obj58 = !flag9;
				if (obj58 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v138 @ X22_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
				object obj59 = obj54 + 0;
			}
			else
			{
				list3.AddWithResize((Vector2)num84);
			}
			object obj60 = obj;
			// not recovered: Unmanaged memory load: [v1230 @ X8_v45+98]
			object obj61 = 0;
			// not recovered: Unmanaged memory load: [v528 @ X8_v46+20]
			List<Vector4> list4 = (List<Vector4>)0;
			// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
			object obj62 = 0;
			// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
			object obj63 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
			nint num87 = 0;
			// not recovered: Unmanaged memory load: [v529 @ X8_v47+18]
			bool flag10 = num87 < 0;
			object obj64 = !flag10;
			if (obj64 == null)
			{
				// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
				object obj65 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
				nint num88 = 0;
				// not recovered: Unmanaged memory load: [v529 @ X8_v47+18]
				bool flag11 = num88 < 0;
				object obj66 = !flag11;
				if (obj66 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v492 @ X0_v33 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
				object obj67 = obj62 + 0;
			}
			else
			{
				list4.AddWithResize((Vector4)num25);
			}
			float num89 = (float)_4 * num46;
			float num90 = (float)obj12 * num47;
			float num91 = num89 + num90;
			float num92 = (float)obj13 * num48;
			float num93 = num92 + num91;
			float num94 = num93 / _5;
			float num95 = num94;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num96 = num95 * 0f;
			float num97 = num96 + 0.75f;
			bool flag12 = num97 < 0f;
			double num98 = 0.0;
			if (!flag12)
			{
				bool flag13 = !((double)num97 > 1.0);
				num98 = num97;
				if (!flag13)
				{
					num98 = 1.0;
				}
			}
			object obj68 = obj;
			// not recovered: Unmanaged memory load: [v1307 @ X8_v50+98]
			object obj69 = 0;
			// not recovered: Unmanaged memory load: [v535 @ X8_v51+28]
			List<Color32> list5 = (List<Color32>)0;
			// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
			object obj70 = 0;
			// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+1C]
			object obj71 = (nint)0 + (nint)1;
			double num99 = num98 * 1127153664.0;
			double num100 = num99 + 1117782016.0;
			object obj72 = num100 & 0xFF;
			object obj73 = obj72 * 65793;
			// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
			nint num101 = 0;
			// not recovered: Unmanaged memory load: [v530 @ X8_v52+18]
			bool flag14 = num101 < 0;
			object obj74 = !flag14;
			Color32 item3 = (Color32)(obj73 | 0xFF000000L);
			if (obj74 == null)
			{
				// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
				object obj75 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
				nint num102 = 0;
				// not recovered: Unmanaged memory load: [v530 @ X8_v52+18]
				bool flag15 = num102 < 0;
				object obj76 = !flag15;
				if (obj76 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v493 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
				object obj77 = obj70 + 0;
			}
			else
			{
				list5.AddWithResize(item3);
			}
			// not recovered: Unmanaged memory load: [v327 @ X25_v4+18]
			obj14 = 0;
			obj21++;
			obj15 += 12;
			object obj78 = obj21;
			// not recovered: Unmanaged memory load: [v327 @ X25_v4+18]
			bool flag16 = (nint)obj78 < 0;
			num32 = 0.5;
			obj22 = obj20;
			obj23 = obj19;
			vector = _3;
			num33 = _5;
			if (flag16)
			{
				continue;
			}
			goto IL_0e09;
		}
		goto IL_1011;
		IL_0e09:
		object obj79 = obj;
		// not recovered: Unmanaged memory load: [v923 @ X8_v17+98]
		object obj80 = 0;
		// not recovered: Unmanaged memory load: [v340 @ X9_v8+40]
		object obj81 = 0;
		object obj82 = 0;
		while (true)
		{
			object obj83 = obj82;
			// not recovered: Unmanaged memory load: [v532 @ X8_v19+18]
			if ((nint)obj83 >= 0)
			{
				return;
			}
			object obj84 = obj82;
			// not recovered: Unmanaged memory load: [v532 @ X8_v19+18]
			bool flag17 = (nint)obj84 < 0;
			object obj85 = !flag17;
			if (obj85 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v340 @ X9_v8+30]
			List<int> list6 = (List<int>)0;
			object obj86 = obj81 + obj82;
			// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+10]
			object obj87 = 0;
			// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj88 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v1041 @ X9_v9+20]
			nint num103 = 0;
			// not recovered: Unmanaged memory load: [v99 @ X8_v6+18]
			int item4 = (int)(num103 + 0);
			// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+18]
			nint num104 = 0;
			// not recovered: Unmanaged memory load: [v533 @ X8_v20+18]
			bool flag18 = num104 < 0;
			object obj89 = !flag18;
			if (obj89 == null)
			{
				// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+18]
				object obj90 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+18]
				nint num105 = 0;
				// not recovered: Unmanaged memory load: [v533 @ X8_v20+18]
				bool flag19 = num105 < 0;
				object obj91 = !flag19;
				if (obj91 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v487 @ X0_v18 (System.Collections.Generic.List`1<System.Int32>)+18]
				object obj92 = obj87 + 0;
			}
			else
			{
				list6.AddWithResize(item4);
			}
			object obj93 = obj;
			obj82++;
			// not recovered: Unmanaged memory load: [v1117 @ X8_v22+98]
			obj80 = 0;
			// not recovered: Unmanaged memory load: [v340 @ X9_v8+40]
			obj81 = 0;
			// not recovered: Unmanaged memory load: [v340 @ X9_v8+40]
			bool flag20 = (nint)0 == 0;
			object obj94 = !flag20;
			if (obj94 == null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_1011;
		IL_1011:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C3B")]
	[Address(RVA = "0x199D544", Offset = "0x1999544", Length = "0x598")]
	public unsafe static GameObject _0024XNXyFh(Transform _1, Vector3 _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj2 = 0;
		Material material = _0024ZMneaX;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v83 @ X8_v4+DC]
		float num = 0f;
		bool flag = material;
		bool flag2 = !flag;
		GameObject gameObject = null;
		List<Vector3>.Enumerator enumerator;
		float num4 = default;
		int num7;
		Vector3 vector2;
		Vector3 vector3;
		float num11;
		float num13;
		Material material3 = default;
		float num19 = default;
		object obj20 = default;
		float num20 = default;
		List<Vector3>.Enumerator enumerator3 = default;
		object obj24 = default;
		GameObject gameObject2 = default;
		object obj25;
		int num6;
		float num2;
		float num18;
		Material material2;
		float num5;
		float num3;
		Vector3 vector;
		float num12 = default;
		int num8;
		if (!flag2)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v7+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v8+50]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v8+50]
			bool flag3 = (nint)0 == 0;
			enumerator = (List<Vector3>.Enumerator)0;
			vector = (Vector3)0;
			num2 = _3;
			num3 = num4;
			material2 = material;
			num5 = num4;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v102 @ X8_v9+18]
				num6 = 0;
				// not recovered: Unmanaged memory load: [v102 @ X8_v9+18]
				num7 = UnityEngine.Random.Range(0, 0);
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v559 @ X8_v50+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v560 @ X8_v51+50]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v560 @ X8_v51+50]
				bool flag4 = (nint)0 == 0;
				enumerator = (List<Vector3>.Enumerator)0;
				vector = (Vector3)0;
				num2 = _3;
				num3 = num4;
				num8 = 0;
				material2 = material;
				num5 = num4;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v451 @ X8_v52+18]
					num = 0f;
					// not recovered: Unmanaged memory load: [v451 @ X8_v52+18]
					bool flag5 = (nint)num7 < (nint)0;
					object obj10 = !flag5;
					float num9 = num7;
					// not recovered: Unmanaged memory load: [v451 @ X8_v52+18]
					float num10 = num9 - 0f;
					bool flag6 = num10 == 0f;
					enumerator = (List<Vector3>.Enumerator)0;
					vector2 = (Vector3)0;
					vector3 = (Vector3)_3;
					num3 = num4;
					num8 = 0;
					material2 = (Material)num7;
					num5 = num4;
					if (obj10 != null)
					{
						goto IL_0f20;
					}
					// not recovered: Unmanaged memory load: [v560 @ X8_v51+50]
					object obj11 = (nint)0 + (nint)num7;
					// not recovered: Unmanaged memory load: [v582 @ X8_v53+20]
					bool flag7 = (UnityEngine.Object)0;
					bool flag8 = !flag7;
					object obj12 = !flag8;
					enumerator = (List<Vector3>.Enumerator)0;
					num11 = num12;
					vector2 = (Vector3)0;
					num13 = _3;
					material3 = (Material)num7;
					num8 = 0;
					num6 = 0;
					material2 = (Material)num7;
					num5 = num4;
					if (obj12 != null)
					{
						goto IL_0ab6;
					}
					_0024ZKerVS();
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj13 = 0;
					object obj14 = obj13;
					// not recovered: Unmanaged memory load: [v703 @ X9_v16+98]
					num = 0f;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+20]
					float num14 = 0f;
					vector = (Vector3)((float*)(nint)num)->m_value;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+4]
					num12 = 0f;
					// not recovered: Unmanaged memory load: [A1D960]
					float num15 = 0f;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+18]
					vector3 = (Vector3)0;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+1C]
					float num16 = 0f;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+8]
					num3 = 0f;
					float value = ((float*)(nint)num)->m_value;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+18]
					nint num17 = 0;
					// not recovered: Unmanaged memory load: [A1D960]
					object obj15 = default;
					_0024CgEJyb((Matrix4x4)(&obj15), Kind.Meat, (Vector3)value, (Vector3)num17, 0f, 0f, 0f);
					object obj16 = obj;
					// not recovered: Unmanaged memory load: [v726 @ X8_v58+98]
					object obj17 = 0;
					// not recovered: Unmanaged memory load: [v452 @ X8_v59+8]
					bool flag9 = (nint)0 == 0;
					enumerator = (List<Vector3>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v423 @ X9_v12 (System.Single)+18]
					num2 = 0f;
					num18 = 0f;
					material3 = (Material)num7;
					num8 = 0;
					material2 = (Material)num7;
					num5 = num4;
					if (!flag9)
					{
						object obj18 = obj13;
						// not recovered: Unmanaged memory load: [v747 @ X8_v60+98]
						object obj19 = 0;
						num19 = (float)obj19;
						// not recovered: Unmanaged memory load: [v749 @ X8_v61+8]
						obj20 = 0;
						// not recovered: Unmanaged memory load: [v452 @ X8_v59+8]
						List<Vector3>.Enumerator enumerator2 = ((List<Vector3>)0).GetEnumerator();
						num12 = num20;
						vector2 = (Vector3)enumerator3;
						float num21 = default;
						while (enumerator.MoveNext())
						{
							object obj21 = obj;
							// not recovered: Unmanaged memory load: [v821 @ X8_v66+98]
							object obj22 = 0;
							// not recovered: Unmanaged memory load: [v822 @ X8_v67+8]
							object obj23 = 0;
							// not recovered: Unmanaged memory load: [v822 @ X8_v67+8]
							if ((nint)0 != 0)
							{
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								num12 = num20 / num12;
								// not recovered: Unmanaged memory load: [v649 @ X8_v68+18]
								vector2 = (Vector3)(num21 / 0);
								num19 += num12;
								obj20 += vector2;
								num3 = num21;
								continue;
							}
							goto IL_0ebb;
						}
						// not recovered: Method not found @277284C
						enumerator = enumerator3;
						num20 = 0f;
						obj24 = 0;
						gameObject2 = (GameObject)(&enumerator);
						num2 = (float)vector3;
						num18 = 0f;
						material3 = (Material)num7;
						num8 = 0;
						num6 = 0;
						gameObject = (GameObject)(&enumerator);
						obj25 = 6;
						material2 = (Material)num7;
						num5 = num4;
						goto IL_1166;
					}
				}
			}
			goto IL_07b7;
		}
		goto IL_0eb6;
		IL_07b7:
		throw new NullReferenceException();
		IL_0ebb:
		NullReferenceException ex = new NullReferenceException();
		enumerator = enumerator3;
		num20 = 0f;
		obj24 = 0;
		gameObject2 = (GameObject)(&enumerator);
		num18 = 0f;
		material3 = (Material)num7;
		num8 = 0;
		num6 = 0;
		material2 = (Material)num7;
		num5 = num4;
		goto IL_0f20;
		IL_0f20:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		goto IL_0f2e;
		IL_0f2e:
		// not recovered: Method not found @186C100
		object obj26;
		OutOfMemoryException ex3;
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num20 = 1f;
			obj26 = obj24;
		}
		else
		{
			bool flag10 = num6 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag10)
			{
				goto IL_1143;
			}
			// not recovered: Method not found @3AE3D70
			object obj27 = default;
			obj26 = obj27;
			// not recovered: Method not found @3AE3D80
			obj24 = obj27;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj26 == null;
		object obj28 = !flag11;
		if (obj28 == null)
		{
			num2 = (float)vector3;
			num6 = 0;
			gameObject = gameObject2;
			obj25 = 0;
			goto IL_1166;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		ex3 = ex5;
		num6 = 0;
		goto IL_1143;
		IL_0ab6:
		object obj29 = obj;
		// not recovered: Unmanaged memory load: [v691 @ X8_v24+98]
		object obj30 = 0;
		// not recovered: Unmanaged memory load: [v692 @ X8_v25+50]
		object obj31 = 0;
		// not recovered: Unmanaged memory load: [v692 @ X8_v25+50]
		bool flag12 = (nint)0 == 0;
		num12 = num11;
		vector = vector2;
		num2 = num13;
		num3 = num3;
		if (!flag12)
		{
			Material material4 = material2;
			// not recovered: Unmanaged memory load: [v456 @ X8_v26+18]
			bool flag13 = (nint)material4 < 0;
			object obj10 = !flag13;
			float num22 = (float)material2;
			// not recovered: Unmanaged memory load: [v456 @ X8_v26+18]
			float num10 = num22 - 0f;
			bool flag6 = num10 == 0f;
			num12 = num11;
			vector3 = (Vector3)num13;
			num3 = num3;
			if (obj10 != null)
			{
				goto IL_0f20;
			}
			// not recovered: Unmanaged memory load: [v692 @ X8_v25+50]
			object obj32 = 0 + material3;
			// not recovered: Unmanaged memory load: [3CD6148]
			num = 0f;
			float value2 = ((float*)(nint)num)->m_value;
			// not recovered: Unmanaged memory load: [v457 @ X8_v27+20]
			Renderer renderer = _0024ifJmtq((string)value2, null, (Mesh)0);
			bool flag14 = (object)renderer == null;
			num12 = num11;
			vector = vector2;
			num2 = num13;
			num3 = num3;
			// not recovered: Unmanaged memory load: [v457 @ X8_v27+20]
			num8 = 0;
			if (!flag14)
			{
				GameObject gameObject3 = renderer.gameObject;
				bool flag15 = (object)gameObject3 == null;
				num12 = num11;
				vector = vector2;
				num2 = num13;
				num3 = num3;
				// not recovered: Unmanaged memory load: [v457 @ X8_v27+20]
				num8 = 0;
				material2 = (Material)(object)renderer;
				if (!flag15)
				{
					gameObject3.layer = 2;
					Transform transform = renderer.transform;
					Quaternion rotation = UnityEngine.Random.rotation;
					bool flag16 = (object)transform == null;
					num12 = num11;
					vector = vector2;
					num2 = num13;
					num3 = num3;
					num8 = 0;
					material2 = (Material)(object)renderer;
					if (!flag16)
					{
						transform.SetPositionAndRotation(_2, (Quaternion)vector2);
						Transform transform2 = renderer.transform;
						// not recovered: Unmanaged memory load: [A1D960]
						float num23 = UnityEngine.Random.Range(0.5f, 0f);
						// not recovered: Unmanaged memory load: [A1DCE0]
						num12 = 0f;
						// not recovered: Unmanaged memory load: [A1D790]
						nint num24 = 0;
						// not recovered: Unmanaged memory load: [A1DCE0]
						float num25 = UnityEngine.Random.Range(num24, 0f);
						bool flag17 = (object)transform2 == null;
						float num16 = num11;
						vector = (Vector3)num25;
						num2 = (float)vector2;
						num3 = num5;
						float num14 = num5;
						num18 = num13;
						float num15 = num13;
						num8 = 0;
						num = 10604544f;
						material2 = (Material)(object)renderer;
						if (!flag17)
						{
							num3 = num25 * _3;
							num12 = num23 * _3;
							transform2.localScale = (Vector3)_3;
							Transform transform3 = renderer.transform;
							bool flag18 = (object)transform3 == null;
							num16 = num11;
							vector = (Vector3)_3;
							num2 = (float)vector2;
							num14 = num3;
							num18 = num13;
							num15 = num13;
							num8 = 0;
							num = 10604544f;
							material2 = (Material)(object)renderer;
							num5 = num23;
							if (!flag18)
							{
								transform3.SetParent(_1, worldPositionStays: true);
								gameObject = renderer.gameObject;
								goto IL_0eb6;
							}
						}
					}
				}
			}
		}
		goto IL_07b7;
		IL_1166:
		bool flag19 = num20 == 0f;
		object obj33 = !flag19;
		vector3 = (Vector3)num2;
		ex2 = (IndexOutOfRangeException)(object)gameObject;
		if (obj33 == null)
		{
			bool flag20 = (nint)obj25 < 6;
			object obj10 = !flag20;
			float num10 = (float)obj25 - 6f;
			if ((nint)obj25 != 6)
			{
				bool flag21 = obj25 == null;
				object obj34 = !flag21;
				if (obj34 != null)
				{
					goto IL_0eb6;
				}
			}
			object obj35 = obj;
			// not recovered: Unmanaged memory load: [v853 @ X8_v11+98]
			object obj36 = 0;
			// not recovered: Unmanaged memory load: [v453 @ X8_v12+8]
			bool flag22 = (nint)0 == 0;
			vector = vector2;
			num = num20;
			if (!flag22)
			{
				float num27 = default;
				float num26 = num27;
				// not recovered: Unmanaged memory load: [v453 @ X8_v12+8]
				List<Vector3> list = (List<Vector3>)0;
				float num28 = num12;
				float num29 = num3;
				int num30 = 0;
				int num31 = num8;
				float num35 = default;
				while (true)
				{
					int num32 = num30;
					// not recovered: Unmanaged memory load: [v562 @ X22_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					bool flag23 = (nint)num32 < (nint)0;
					obj10 = !flag23;
					float num33 = num30;
					// not recovered: Unmanaged memory load: [v562 @ X22_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					num10 = num33 - 0f;
					bool flag6 = num10 == 0f;
					int num34 = num30;
					// not recovered: Unmanaged memory load: [v562 @ X22_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					bool flag10 = (nint)num34 >= (nint)0;
					num27 = num26;
					num12 = num28;
					vector = vector2;
					num3 = num29;
					num8 = num31;
					num = num20;
					if (flag10)
					{
						break;
					}
					Vector3 vector4 = list[num30];
					num3 = num29 - (float)obj20;
					vector = (list[num30] = vector2 - num19);
					object obj37 = obj;
					num30++;
					// not recovered: Unmanaged memory load: [v880 @ X8_v15+98]
					object obj38 = 0;
					// not recovered: Unmanaged memory load: [v450 @ X8_v16+8]
					bool flag24 = (nint)0 == 0;
					object obj39 = !flag24;
					num27 = num35;
					num12 = num35;
					num8 = 0;
					num = num20;
					num26 = num35;
					// not recovered: Unmanaged memory load: [v450 @ X8_v16+8]
					list = (List<Vector3>)0;
					num28 = num35;
					vector2 = vector;
					num29 = num3;
					num31 = 0;
					if (obj39 != null)
					{
						continue;
					}
					goto IL_07b7;
				}
				// not recovered: Unmanaged memory load: [3CD4B38]
				object obj40 = 0;
				Mesh mesh = new Mesh();
				if ((object)mesh != null)
				{
					// not recovered: Unmanaged memory load: [3CD6148]
					object obj41 = 0;
					mesh.name = (string)obj41;
					object obj42 = obj;
					// not recovered: Unmanaged memory load: [v693 @ X8_v34+98]
					object obj43 = 0;
					// not recovered: Unmanaged memory load: [v696 @ X8_v35+8]
					mesh.SetVertices((List<Vector3>)0);
					object obj44 = obj;
					// not recovered: Unmanaged memory load: [v721 @ X8_v36+98]
					object obj45 = 0;
					// not recovered: Unmanaged memory load: [v724 @ X8_v37+10]
					mesh.SetNormals((List<Vector3>)0);
					object obj46 = obj;
					// not recovered: Unmanaged memory load: [v741 @ X8_v38+98]
					object obj47 = 0;
					// not recovered: Unmanaged memory load: [v745 @ X8_v39+18]
					mesh.SetUVs(0, (List<Vector2>)0);
					object obj48 = obj;
					// not recovered: Unmanaged memory load: [v779 @ X8_v40+98]
					object obj49 = 0;
					// not recovered: Unmanaged memory load: [v783 @ X8_v41+20]
					mesh.SetUVs(1, (List<Vector4>)0);
					object obj50 = obj;
					// not recovered: Unmanaged memory load: [v794 @ X8_v42+98]
					object obj51 = 0;
					// not recovered: Unmanaged memory load: [v797 @ X8_v43+28]
					mesh.SetColors((List<Color32>)0);
					object obj52 = obj;
					// not recovered: Unmanaged memory load: [v813 @ X8_v44+98]
					object obj53 = 0;
					// not recovered: Unmanaged memory load: [v815 @ X8_v45+30]
					mesh.SetTriangles((List<int>)0, 0);
					mesh.RecalculateBounds();
					object obj54 = obj;
					// not recovered: Unmanaged memory load: [v829 @ X8_v46+98]
					object obj55 = 0;
					// not recovered: Unmanaged memory load: [v830 @ X8_v47+50]
					object obj56 = 0;
					// not recovered: Unmanaged memory load: [v830 @ X8_v47+50]
					bool flag25 = (nint)0 == 0;
					object obj57 = 0;
					num8 = 0;
					if (!flag25)
					{
						// not recovered: Unmanaged memory load: [v455 @ X8_v48+18]
						num = 0f;
						Material material5 = material2;
						// not recovered: Unmanaged memory load: [v455 @ X8_v48+18]
						bool flag26 = (nint)material5 < 0;
						obj10 = !flag26;
						float num36 = (float)material2;
						// not recovered: Unmanaged memory load: [v455 @ X8_v48+18]
						num10 = num36 - 0f;
						bool flag6 = num10 == 0f;
						obj57 = 0;
						vector2 = vector;
						vector3 = (Vector3)num2;
						num8 = 0;
						num6 = 0;
						if (obj10 == null)
						{
							// not recovered: Unmanaged memory load: [v830 @ X8_v47+50]
							object obj58 = 0 + material3;
							object obj59 = obj58 + 32;
							obj59 = mesh;
							// not recovered: Method not found @1833880
							obj57 = 0;
							num11 = num12;
							vector2 = vector;
							num13 = num2;
							num8 = 0;
							num6 = (int)mesh;
							goto IL_0ab6;
						}
						goto IL_0f20;
					}
				}
			}
			goto IL_07b7;
		}
		goto IL_0f2e;
		IL_1143:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		GameObject result = default;
		return result;
		IL_0eb6:
		return gameObject;
	}

	[Token(Token = "0x6000C3C")]
	[Address(RVA = "0x199DC58", Offset = "0x1999C58", Length = "0xB00")]
	public unsafe static void _0024IXHmQQ(Matrix4x4 _1, Vector3 _2, Vector3 _3, float _4, float _5)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v4+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v90 @ X8_v5+18]
			object obj5 = 0;
			GoreChoice goreChoice = GoreChoice._0024ZMneaX;
			// not recovered: Unmanaged memory load: [3CD5438]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CD57B0]
			object obj7 = 0;
			bool flag = goreChoice;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v760 @ X8_v9+98]
			object obj10 = 0;
			Vector3 fromDirection = default;
			Vector3 toDirection = default;
			Quaternion quaternion = Quaternion.Internal_FromToRotation(in fromDirection, in toDirection);
			float value = UnityEngine.Random.value;
			// not recovered: Unmanaged memory load: [A1E034]
			float num = 0f;
			float num2 = value;
			// not recovered: Unmanaged memory load: [A1E034]
			float num3 = num2 * 0f;
			float num4 = _4;
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [A1DE50]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v761 @ X8_v10+18]
			Quaternion quaternion2 = (Quaternion)0;
			object obj13 = 0;
			Color32 color = (Color32)(&toDirection);
			List<Color32> list = null;
			float num9 = default;
			float num10 = default;
			Vector3 vector = default;
			object obj27 = default;
			object obj30 = default;
			object obj37 = default;
			object obj40 = default;
			object obj41 = default;
			object obj42 = default;
			object obj43 = default;
			while (true)
			{
				Color32 color2 = (((nint)obj11 != 4) ? ((Color32)(-1)) : ((Color32)4284111450L));
				if ((nint)obj11 == 1)
				{
					color2 = (Color32)4292335575L;
				}
				float num5 = (float)obj11;
				// not recovered: Unmanaged memory load: [A1DE08]
				float num6 = num5 * 0f;
				Color32 color3 = ((obj11 != null) ? color2 : ((Color32)4282137660L));
				float num7 = 0f;
				while (true)
				{
					if (obj11 != null)
					{
						bool flag2 = (nint)obj11 < 3;
						object obj14 = !flag2;
						object obj15 = obj11 - 3;
						bool flag3 = obj15 == null;
						object obj16 = !flag3;
						object obj17 = obj14 & obj16;
						if (obj17 == null)
						{
							goto IL_01c3;
						}
					}
					object obj18 = num7 & 7;
					// not recovered: Unmanaged memory load: [A1DE50]
					object obj19 = obj18 * 0;
					object obj20 = obj19 + obj19;
					double num8 = (double)obj20 * 0.125;
					num9 = num3 + (float)num8;
					// not recovered: Method not found @3AE3DE0
					// not recovered: Unmanaged memory load: [A1DC70]
					object obj21 = obj18 * 0;
					float x = num3 + (float)obj21;
					// not recovered: Unmanaged memory load: [A1DE64]
					num10 = Mathf.PerlinNoise(x, 0f);
					float num19;
					object obj23;
					object obj22;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [A1DCF0]
						obj22 = 0;
						float num11 = num9;
						// not recovered: Unmanaged memory load: [A1D980]
						float num12 = num11 * 0f;
						// not recovered: Unmanaged memory load: [A1DEB8]
						obj23 = 0;
						float num13 = num10;
						// not recovered: Unmanaged memory load: [A1DEB8]
						float num14 = num13 * 0f;
						float num15 = num12;
						// not recovered: Unmanaged memory load: [A1DCF0]
						float num16 = num15 + 0f;
						float num17 = num16 + num14;
						float num18 = num17;
						// not recovered: Unmanaged memory load: [A1DA9C]
						num19 = num18 + 0f;
						goto IL_191f;
					}
					goto IL_01c3;
					IL_191f:
					bool flag4 = obj11 == null;
					// not recovered: Unmanaged memory load: [A1DA04]
					double num20 = 0.0;
					if (!flag4)
					{
						if ((nint)obj11 != 1)
						{
							if ((nint)obj11 != 2)
							{
								if ((nint)obj11 == 3)
								{
									double num21 = num19;
									// not recovered: Unmanaged memory load: [A1D87C]
									num20 = num21 + 0.0;
								}
								else
								{
									num20 = 0.25;
								}
							}
							else
							{
								num20 = num19;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DF3C]
							num20 = 0.0;
						}
					}
					// not recovered: Method not found @3AE3E00
					object obj24 = obj8;
					float num22 = (float)vector * _4;
					// not recovered: Unmanaged memory load: [v1186 @ X8_v29+98]
					object obj25 = 0;
					// not recovered: Unmanaged memory load: [v1192 @ X8_v30+18]
					object obj26 = 0 * obj27;
					object obj28 = obj;
					// not recovered: Unmanaged memory load: [v1200 @ X8_v31+98]
					object obj29 = 0;
					float num23 = num22 * (float)obj30;
					object obj31 = obj26 * obj27;
					// not recovered: Unmanaged memory load: [v511 @ X8_v32+8]
					List<Vector3> list2 = (List<Vector3>)0;
					Vector3 vector2 = (Vector3)(num23 + obj31);
					Vector3 vector3 = quaternion2 * vector2;
					// not recovered: Unmanaged memory load: [v511 @ X8_v32+8]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
					object obj32 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj33 = 0;
					object obj34 = obj6;
					// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					object obj35 = _2 + quaternion2;
					// not recovered: Unmanaged memory load: [v761 @ X8_v10+20]
					object obj36 = obj37 + 0;
					// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num24 = 0;
					// not recovered: Unmanaged memory load: [v512 @ X8_v33+18]
					bool flag5 = num24 < 0;
					object obj38 = !flag5;
					object obj39 = obj40 + obj40;
					float num25 = _1.m00 * (float)obj41;
					float num26 = _1.m01 * (float)obj42;
					float num27 = (float)obj35 * _1.m20;
					float num28 = (float)obj36 * _1.m21;
					float num29 = _1.m02 * (float)obj43;
					float num30 = (float)obj39 * _1.m22;
					float num31 = num25 + num26;
					float num32 = num27 + num28;
					float num33 = num31 + num29;
					float num34 = num32 + num30;
					Vector3 item = (Vector3)(_1.m03 + num33);
					float num35 = _1.m23 + num34;
					if (obj38 == null)
					{
						// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj44 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num36 = 0;
						// not recovered: Unmanaged memory load: [v512 @ X8_v33+18]
						bool flag6 = num36 < 0;
						object obj45 = !flag6;
						if (obj45 != null)
						{
							goto IL_17ef;
						}
						// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj46 = (nint)0 * (nint)12;
						// not recovered: Unmanaged memory load: [v207 @ X23_v5 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj47 = 0 + obj46;
						color = (Color32)(&vector);
					}
					else
					{
						// not recovered: Unmanaged memory load: [v448 @ X9_v17+38]
						object obj48 = 0;
						// not recovered: Unmanaged memory load: [v1234 @ X8_v113+58]
						color = (Color32)0;
						// not recovered: Unmanaged memory load: [v511 @ X8_v32+8]
						((List<Vector3>)0).AddWithResize(item);
					}
					object obj49 = obj;
					bool flag7 = (nint)obj11 < 3;
					object obj50 = !flag7;
					// not recovered: Unmanaged memory load: [v1253 @ X8_v35+98]
					object obj51 = 0;
					// not recovered: Unmanaged memory load: [v1264 @ X8_v36+10]
					List<Vector3> list3 = (List<Vector3>)0;
					object obj52 = ~obj50;
					Vector3 vector4 = vector;
					if (obj52 == null)
					{
						object obj53 = obj8;
						// not recovered: Unmanaged memory load: [v1266 @ X8_v111+98]
						object obj54 = 0;
						Vector3 vector5 = vector;
						// not recovered: Unmanaged memory load: [A1DF3C]
						object obj55 = vector5 * 0;
						// not recovered: Unmanaged memory load: [v1269 @ X8_v112+18]
						vector4 = (Vector3)(0 - obj55);
					}
					Vector3 vector6 = quaternion2 * vector4;
					float num37 = _1.m00 * (float)obj41;
					float num38 = _1.m01 * (float)obj42;
					num4 = (float)quaternion2 * _1.m20;
					float num39 = _1.m02 * (float)obj43;
					float num40 = (float)obj40 * _1.m22;
					float num41 = num37 + num38;
					// not recovered: Unmanaged memory load: [v761 @ X8_v10+20]
					float num42 = 0f * _1.m21;
					float num43 = num41 + num39;
					float num44 = num4 + num42;
					float num45 = num44 + num40;
					float num46 = num43 * num43;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					float num47 = num45 * num45;
					float num48 = num46 + num47;
					// not recovered: Unmanaged memory load: [A1DF8C]
					obj12 = 0;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					Vector3 item2;
					if (num48 > 0f)
					{
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						num = num45 / num48;
						// not recovered: Unmanaged memory load: [A1DF8C]
						item2 = (Vector3)(num43 / 0);
					}
					else
					{
						object obj56 = obj8;
						// not recovered: Unmanaged memory load: [v1351 @ X8_v108+98]
						object obj57 = 0;
						item2 = (Vector3)obj57;
						// not recovered: Unmanaged memory load: [v1352 @ X8_v109+8]
						num = 0f;
					}
					// not recovered: Unmanaged memory load: [v1264 @ X8_v36+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj58 = 0;
					object obj59 = obj6;
					// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
					object obj60 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num49 = 0;
					// not recovered: Unmanaged memory load: [v513 @ X8_v46+18]
					bool flag8 = num49 < 0;
					object obj61 = !flag8;
					if (obj61 == null)
					{
						// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj62 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num50 = 0;
						// not recovered: Unmanaged memory load: [v513 @ X8_v46+18]
						bool flag9 = num50 < 0;
						object obj63 = !flag9;
						if (obj63 != null)
						{
							goto IL_17ef;
						}
						// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj64 = (nint)0 * (nint)12;
						// not recovered: Unmanaged memory load: [v208 @ X23_v6 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj65 = 0 + obj64;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v449 @ X9_v21+38]
						object obj66 = 0;
						// not recovered: Unmanaged memory load: [v1368 @ X8_v106+58]
						color = (Color32)0;
						// not recovered: Unmanaged memory load: [v1264 @ X8_v36+10]
						((List<Vector3>)0).AddWithResize(item2);
					}
					object obj67 = obj;
					// not recovered: Unmanaged memory load: [v1386 @ X8_v48+98]
					object obj68 = 0;
					// not recovered: Unmanaged memory load: [v1388 @ X8_v49+18]
					List<Vector2> list4 = (List<Vector2>)0;
					float _6;
					Kind _7;
					if ((nint)obj11 == 4)
					{
						// not recovered: Unmanaged memory load: [A1DF3C]
						_6 = 0f;
						_7 = Kind.Meat;
					}
					else
					{
						_6 = num6;
						_7 = Kind.Bone;
					}
					Vector2 vector7 = _0024TzCOhm(_7, num7, _6);
					// not recovered: Unmanaged memory load: [v1388 @ X8_v49+18]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
					object obj69 = 0;
					// not recovered: Unmanaged memory load: [3CD5B78]
					object obj70 = 0;
					// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
					object obj71 = (nint)0 + (nint)1;
					object obj72 = obj70;
					// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
					nint num51 = 0;
					// not recovered: Unmanaged memory load: [v515 @ X8_v51+18]
					bool flag10 = num51 < 0;
					object obj73 = !flag10;
					if (obj73 == null)
					{
						// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
						object obj74 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
						nint num52 = 0;
						// not recovered: Unmanaged memory load: [v515 @ X8_v51+18]
						bool flag11 = num52 < 0;
						object obj75 = !flag11;
						if (obj75 != null)
						{
							goto IL_17ef;
						}
						// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
						nint num53 = 0;
						// not recovered: Unmanaged memory load: [v209 @ X23_v7 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
						object obj76 = num53 + 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v451 @ X9_v25+38]
						object obj77 = 0;
						// not recovered: Unmanaged memory load: [v1409 @ X8_v103+58]
						color = (Color32)0;
						// not recovered: Unmanaged memory load: [v1388 @ X8_v49+18]
						((List<Vector2>)0).AddWithResize((Vector2)num7);
					}
					object obj78 = obj;
					// not recovered: Unmanaged memory load: [v1415 @ X8_v53+98]
					object obj79 = 0;
					// not recovered: Unmanaged memory load: [v516 @ X8_v54+20]
					List<Vector4> list5 = (List<Vector4>)0;
					// not recovered: Unmanaged memory load: [v516 @ X8_v54+20]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
					object obj80 = 0;
					// not recovered: Unmanaged memory load: [3CD6140]
					object obj81 = 0;
					// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+1C]
					object obj82 = (nint)0 + (nint)1;
					object obj83 = obj81;
					// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
					nint num54 = 0;
					// not recovered: Unmanaged memory load: [v517 @ X8_v55+18]
					bool flag12 = num54 < 0;
					object obj84 = !flag12;
					if (obj84 == null)
					{
						// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						object obj85 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						nint num55 = 0;
						// not recovered: Unmanaged memory load: [v517 @ X8_v55+18]
						bool flag13 = num55 < 0;
						object obj86 = !flag13;
						if (obj86 != null)
						{
							goto IL_17ef;
						}
						// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+10]
						nint num56 = 0;
						// not recovered: Unmanaged memory load: [v475 @ X0_v34 (System.Collections.Generic.List`1<UnityEngine.Vector4>)+18]
						object obj87 = num56 + 0;
						_ = 0;
						_ = 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v453 @ X9_v29+38]
						object obj88 = 0;
						// not recovered: Unmanaged memory load: [v1430 @ X8_v101+58]
						color = (Color32)0;
						// not recovered: Unmanaged memory load: [v516 @ X8_v54+20]
						((List<Vector4>)0).AddWithResize((Vector4)0);
						obj12 = 0;
						num = 0f;
					}
					object obj89 = obj;
					// not recovered: Unmanaged memory load: [v1438 @ X8_v57+98]
					object obj90 = 0;
					// not recovered: Unmanaged memory load: [v518 @ X8_v58+28]
					list = (List<Color32>)0;
					// not recovered: Unmanaged memory load: [v518 @ X8_v58+28]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
					object obj91 = 0;
					// not recovered: Unmanaged memory load: [3CD57B8]
					object obj92 = 0;
					// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+1C]
					object obj93 = (nint)0 + (nint)1;
					object obj94 = obj92;
					// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
					nint num57 = 0;
					// not recovered: Unmanaged memory load: [v519 @ X8_v59+18]
					bool flag14 = num57 < 0;
					object obj95 = !flag14;
					if (obj95 == null)
					{
						// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
						object obj96 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
						nint num58 = 0;
						// not recovered: Unmanaged memory load: [v519 @ X8_v59+18]
						bool flag15 = num58 < 0;
						object obj97 = !flag15;
						if (obj97 != null)
						{
							goto IL_17ef;
						}
						// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+10]
						nint num59 = 0;
						// not recovered: Unmanaged memory load: [v1054 @ X0_v17 (System.Collections.Generic.List`1<UnityEngine.Color32>)+18]
						object obj98 = num59 + 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v455 @ X9_v33+38]
						object obj99 = 0;
						// not recovered: Unmanaged memory load: [v1453 @ X8_v99+58]
						obj13 = 0;
						// not recovered: Unmanaged memory load: [v518 @ X8_v58+28]
						((List<Color32>)0).AddWithResize(color3);
						color = color3;
					}
					num7++;
					bool flag16 = num7 != 9f;
					// not recovered: Unmanaged memory load: [v761 @ X8_v10+18]
					quaternion2 = (Quaternion)0;
					if (flag16)
					{
						continue;
					}
					goto IL_0dcc;
					IL_01c3:
					float num60 = num9;
					// not recovered: Unmanaged memory load: [A1DD3C]
					float num61 = num60 * 0f;
					float num62 = num10;
					// not recovered: Unmanaged memory load: [A1D7FC]
					float num63 = num62 + 0f;
					float num64 = num61;
					// not recovered: Unmanaged memory load: [A1DF48]
					float num65 = num64 + 0f;
					float num66 = num63;
					// not recovered: Unmanaged memory load: [A1D90C]
					float num67 = num66 * 0f;
					num19 = num65 + num67;
					// not recovered: Unmanaged memory load: [A1D7FC]
					obj23 = 0;
					// not recovered: Unmanaged memory load: [A1D90C]
					obj22 = 0;
					goto IL_191f;
				}
				break;
				IL_0dcc:
				obj11++;
				bool flag17 = (nint)obj11 != 5;
				// not recovered: Unmanaged memory load: [v761 @ X8_v10+18]
				quaternion2 = (Quaternion)0;
				if (flag17)
				{
					continue;
				}
				object obj100 = 0;
				while (true)
				{
					object obj101 = 0;
					while (true)
					{
						object obj102 = obj;
						// not recovered: Unmanaged memory load: [v1505 @ X8_v63+98]
						object obj103 = 0;
						// not recovered: Unmanaged memory load: [v520 @ X8_v64+30]
						List<int> list6 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v520 @ X8_v64+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj104 = 0;
						object obj105 = obj7;
						// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj106 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						int num68 = (int)(obj5 + obj101);
						// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num69 = 0;
						// not recovered: Unmanaged memory load: [v521 @ X8_v65+18]
						bool flag18 = num69 < 0;
						object obj107 = !flag18;
						if (obj107 == null)
						{
							// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj108 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num70 = 0;
							// not recovered: Unmanaged memory load: [v521 @ X8_v65+18]
							bool flag19 = num70 < 0;
							object obj109 = !flag19;
							if (obj109 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num71 = 0;
							// not recovered: Unmanaged memory load: [v477 @ X0_v38 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj110 = num71 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v457 @ X9_v37+38]
							object obj111 = 0;
							// not recovered: Unmanaged memory load: [v1518 @ X8_v97+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v520 @ X8_v64+30]
							((List<int>)0).AddWithResize(num68);
						}
						object obj112 = obj;
						// not recovered: Unmanaged memory load: [v1523 @ X8_v67+98]
						object obj113 = 0;
						// not recovered: Unmanaged memory load: [v522 @ X8_v68+30]
						List<int> list7 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v522 @ X8_v68+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj114 = 0;
						object obj115 = obj7;
						// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj116 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						int item3 = num68 + 9;
						// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num72 = 0;
						// not recovered: Unmanaged memory load: [v523 @ X8_v69+18]
						bool flag20 = num72 < 0;
						object obj117 = !flag20;
						if (obj117 == null)
						{
							// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj118 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num73 = 0;
							// not recovered: Unmanaged memory load: [v523 @ X8_v69+18]
							bool flag21 = num73 < 0;
							object obj119 = !flag21;
							if (obj119 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num74 = 0;
							// not recovered: Unmanaged memory load: [v478 @ X0_v39 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj120 = num74 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v459 @ X9_v39+38]
							object obj121 = 0;
							// not recovered: Unmanaged memory load: [v1536 @ X8_v95+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v522 @ X8_v68+30]
							((List<int>)0).AddWithResize(item3);
						}
						object obj122 = obj;
						// not recovered: Unmanaged memory load: [v1541 @ X8_v71+98]
						object obj123 = 0;
						// not recovered: Unmanaged memory load: [v524 @ X8_v72+30]
						List<int> list8 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v524 @ X8_v72+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj124 = 0;
						object obj125 = obj7;
						// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj126 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						object obj127 = obj5 + obj101;
						int item4 = obj127 + 1;
						// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num75 = 0;
						// not recovered: Unmanaged memory load: [v525 @ X8_v73+18]
						bool flag22 = num75 < 0;
						object obj128 = !flag22;
						if (obj128 == null)
						{
							// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj129 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num76 = 0;
							// not recovered: Unmanaged memory load: [v525 @ X8_v73+18]
							bool flag23 = num76 < 0;
							object obj130 = !flag23;
							if (obj130 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num77 = 0;
							// not recovered: Unmanaged memory load: [v479 @ X0_v40 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj131 = num77 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v461 @ X9_v41+38]
							object obj132 = 0;
							// not recovered: Unmanaged memory load: [v1554 @ X8_v93+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v524 @ X8_v72+30]
							((List<int>)0).AddWithResize(item4);
						}
						object obj133 = obj;
						// not recovered: Unmanaged memory load: [v1559 @ X8_v75+98]
						object obj134 = 0;
						// not recovered: Unmanaged memory load: [v526 @ X8_v76+30]
						List<int> list9 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v526 @ X8_v76+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj135 = 0;
						object obj136 = obj7;
						// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj137 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num78 = 0;
						// not recovered: Unmanaged memory load: [v527 @ X8_v77+18]
						bool flag24 = num78 < 0;
						object obj138 = !flag24;
						if (obj138 == null)
						{
							// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj139 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num79 = 0;
							// not recovered: Unmanaged memory load: [v527 @ X8_v77+18]
							bool flag25 = num79 < 0;
							object obj140 = !flag25;
							if (obj140 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num80 = 0;
							// not recovered: Unmanaged memory load: [v480 @ X0_v41 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj141 = num80 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v463 @ X9_v43+38]
							object obj142 = 0;
							// not recovered: Unmanaged memory load: [v1572 @ X8_v91+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v526 @ X8_v76+30]
							((List<int>)0).AddWithResize(item4);
						}
						object obj143 = obj;
						// not recovered: Unmanaged memory load: [v1577 @ X8_v79+98]
						object obj144 = 0;
						// not recovered: Unmanaged memory load: [v528 @ X8_v80+30]
						List<int> list10 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v528 @ X8_v80+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj145 = 0;
						object obj146 = obj7;
						// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj147 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num81 = 0;
						// not recovered: Unmanaged memory load: [v529 @ X8_v81+18]
						bool flag26 = num81 < 0;
						object obj148 = !flag26;
						if (obj148 == null)
						{
							// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj149 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num82 = 0;
							// not recovered: Unmanaged memory load: [v529 @ X8_v81+18]
							bool flag27 = num82 < 0;
							object obj150 = !flag27;
							if (obj150 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num83 = 0;
							// not recovered: Unmanaged memory load: [v481 @ X0_v42 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj151 = num83 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v465 @ X9_v45+38]
							object obj152 = 0;
							// not recovered: Unmanaged memory load: [v1590 @ X8_v89+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v528 @ X8_v80+30]
							((List<int>)0).AddWithResize(item3);
						}
						object obj153 = obj;
						// not recovered: Unmanaged memory load: [v1595 @ X8_v83+98]
						object obj154 = 0;
						// not recovered: Unmanaged memory load: [v530 @ X8_v84+30]
						List<int> list11 = (List<int>)0;
						// not recovered: Unmanaged memory load: [v530 @ X8_v84+30]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+10]
						object obj155 = 0;
						object obj156 = obj7;
						// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+1C]
						object obj157 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						object obj158 = obj5 + obj101;
						int item5 = obj158 + 10;
						// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+18]
						nint num84 = 0;
						// not recovered: Unmanaged memory load: [v531 @ X8_v85+18]
						bool flag28 = num84 < 0;
						object obj159 = !flag28;
						if (obj159 == null)
						{
							// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj160 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+18]
							nint num85 = 0;
							// not recovered: Unmanaged memory load: [v531 @ X8_v85+18]
							bool flag29 = num85 < 0;
							object obj161 = !flag29;
							if (obj161 != null)
							{
								goto IL_17ef;
							}
							// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+10]
							nint num86 = 0;
							// not recovered: Unmanaged memory load: [v482 @ X0_v43 (System.Collections.Generic.List`1<System.Int32>)+18]
							object obj162 = num86 + 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v467 @ X9_v47+38]
							object obj163 = 0;
							// not recovered: Unmanaged memory load: [v1608 @ X8_v87+58]
							obj13 = 0;
							// not recovered: Unmanaged memory load: [v530 @ X8_v84+30]
							((List<int>)0).AddWithResize(item5);
						}
						obj101++;
						if ((nint)obj101 != 8)
						{
							continue;
						}
						goto IL_17a4;
					}
					break;
					IL_17a4:
					obj100++;
					obj5 += 9;
					if ((nint)obj100 == 4)
					{
						return;
					}
				}
				break;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_17ef;
		IL_17ef:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C3D")]
	[Address(RVA = "0x199E758", Offset = "0x199A758", Length = "0x31C")]
	public unsafe void _0024PVPalW(Transform _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v4+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v66 @ X8_v5+18]
			if ((nint)0 == 0)
			{
				return;
			}
			Material material = _0024ZMneaX;
			if (!material)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4B38]
			object obj5 = 0;
			Mesh mesh = new Mesh();
			if ((object)mesh != null)
			{
				// not recovered: Unmanaged memory load: [3CD6150]
				object _3 = (mesh.name = (string)0);
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v301 @ X8_v13+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v304 @ X8_v14+8]
				mesh.SetVertices((List<Vector3>)0);
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v306 @ X8_v15+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v309 @ X8_v16+10]
				mesh.SetNormals((List<Vector3>)0);
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v311 @ X8_v17+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v315 @ X8_v18+18]
				mesh.SetUVs(0, (List<Vector2>)0);
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v317 @ X8_v19+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v321 @ X8_v20+20]
				mesh.SetUVs(1, (List<Vector4>)0);
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v323 @ X8_v21+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v326 @ X8_v22+28]
				mesh.SetColors((List<Color32>)0);
				object obj16 = obj;
				// not recovered: Unmanaged memory load: [v328 @ X8_v23+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v331 @ X8_v24+30]
				mesh.SetTriangles((List<int>)0, 0);
				mesh.RecalculateBounds();
				Bounds bounds = mesh.bounds;
				object obj19 = default;
				object obj18 = obj19 + obj19;
				object obj21 = default;
				object obj20 = obj21 + obj21;
				object obj22 = obj18 * obj18;
				object obj23 = obj20 * obj20;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				float amount = (float)obj22 + (float)obj23;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				Bounds bounds2 = default;
				bounds2.Expand(amount);
				object obj24 = default;
				mesh.bounds = (Bounds)(&obj24);
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024JtVfEr;
				if (_0024JtVfEr != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag = list._size < items.Length;
						object obj25 = !flag;
						if (obj25 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag2 = list._size < items.Length;
							object obj26 = !flag2;
							if (obj26 != null)
							{
								goto IL_03f1;
							}
							object obj27 = list._items + list._size;
							object obj28 = obj27 + 32;
							obj28 = mesh;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)_0024JtVfEr).AddWithResize((System.__Canon)(object)mesh);
						}
						Renderer _4 = _0024ifJmtq((string)_3, _1, mesh);
						_0024ArXFOF(_4, _2);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_03f1;
		IL_03f1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C3E")]
	[Address(RVA = "0x199DADC", Offset = "0x1999ADC", Length = "0x17C")]
	private static Renderer _0024ifJmtq(string _1, Transform _2, Mesh _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		if ((object)gameObject != null)
		{
			gameObject.layer = 10;
			if ((bool)_2)
			{
				Transform transform = gameObject.transform;
				if ((object)transform == null)
				{
					goto IL_0146;
				}
				transform.SetParent(_2, worldPositionStays: false);
			}
			// not recovered: Unmanaged memory load: [3CD4948]
			object obj2 = 0;
			// not recovered: Method not found @1E8AC94
			MeshFilter meshFilter = default;
			if ((object)meshFilter != null)
			{
				// not recovered: Unmanaged memory load: [3CD4950]
				object obj3 = 0;
				meshFilter.sharedMesh = _3;
				// not recovered: Method not found @1E8AC94
				Material sharedMaterial = _0024ZMneaX;
				Renderer renderer = default;
				if ((object)renderer != null)
				{
					renderer.sharedMaterial = sharedMaterial;
					renderer.shadowCastingMode = ShadowCastingMode.Off;
					return renderer;
				}
			}
		}
		goto IL_0146;
		IL_0146:
		return (Renderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000C3F")]
	[Address(RVA = "0x199EA74", Offset = "0x199AA74", Length = "0x124")]
	public void _0024ArXFOF(Renderer _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD6158]
		object obj = 0;
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024nDWIQJ;
		_0024XYwtQj obj2 = new _0024XYwtQj();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			float time = Time.time;
			if (_0024nDWIQJ != null)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag = list._size < items.Length;
					object obj4 = !flag;
					if (obj4 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag2 = list._size < items.Length;
						object obj5 = !flag2;
						if (obj5 != null)
						{
							goto IL_01a8;
						}
						object obj6 = list._items + list._size;
						object obj7 = obj6 + 32;
						obj7 = obj2;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)_0024nDWIQJ).AddWithResize((System.__Canon)(object)obj2);
					}
					_0024hEvoxI(_1, 0f);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01a8;
		IL_01a8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C40")]
	[Address(RVA = "0x199EB98", Offset = "0x199AB98", Length = "0xD4")]
	private void _0024hEvoxI(Renderer _1, float _2)
	{
		object obj = this + 56;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4988]
			object obj3 = 0;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			obj = materialPropertyBlock;
			// not recovered: Method not found @1833880
		}
		_1.GetPropertyBlock((MaterialPropertyBlock)obj, 0);
		// not recovered: Unmanaged memory load: [3CD6168]
		object obj4 = 0;
		((MaterialPropertyBlock)obj).SetFloat((string)obj4, _2);
		_1.SetPropertyBlock((MaterialPropertyBlock)obj, 0);
	}

	[Token(Token = "0x6000C41")]
	[Address(RVA = "0x199EC6C", Offset = "0x199AC6C", Length = "0x78")]
	public void _0024jJPGqZ(Transform _1, Vector3 _2, Vector3 _3, float _4)
	{
		Vector3 vector = _1.InverseTransformPoint(_2);
		_0024OqsbyL = _2;
		Vector3 vector2 = _1.InverseTransformDirection(_3);
		_0024tCeRix = _3;
		_0024nikPTM = _4;
	}

	[Token(Token = "0x6000C42")]
	[Address(RVA = "0x199ECE4", Offset = "0x199ACE4", Length = "0x308")]
	public void _0024ddnJzU(Transform _1, Vector3 _2, Vector3 _3, Kind _4, float _5, float _6, float _7)
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v81 @ X8_v4+4]
		if (0 >= (nint)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v81 @ X8_v4+4]
		object obj4 = (nint)0 + (nint)1;
		// not recovered: Unmanaged memory load: [3CD6178]
		object obj5 = 0;
		_0024alGQRu obj6 = new _0024alGQRu();
		if (obj6 != null)
		{
			object obj7 = obj6 + 16;
			obj7 = _1;
			// not recovered: Method not found @1833880
			if ((object)_1 != null)
			{
				Vector3 vector = _1.InverseTransformPoint(_2);
				obj6._0024chFhlh = _2;
				Vector3 vector2 = _1.InverseTransformDirection(_3);
				obj6._0024qTuwsN = _3;
				obj6._0024cTGhWQ = _4;
				obj6._0024StjAth = _5;
				obj6._0024IiYtCu = _6;
				obj6._0024ExqZYm = _7;
				float time = Time.time;
				float num = UnityEngine.Random.Range(0f, 0.5f);
				float num2 = time + num;
				obj6._0024iGPSSH = num2;
				float value = UnityEngine.Random.value;
				float num3 = value * 1.1120148E+09f;
				obj6._0024hZESaB = num3;
				obj6._0024vWSjHf = _0024OqsbyL;
				// not recovered: Unmanaged memory load: [this @ X0 (Entrails)+58]
				_ = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Entrails)+64]
				_ = 0;
				obj6._0024YIxMYG = _0024tCeRix;
				obj6._0024vuPtSO = _0024nikPTM;
				object obj8 = 12;
				object obj9 = 40;
				object obj10 = 0;
				object obj15 = default;
				object obj16 = default;
				object obj17 = default;
				object obj18 = default;
				while (true)
				{
					Vector3[] array = obj6._0024cmCOSN;
					if (obj6._0024cmCOSN == null)
					{
						break;
					}
					bool flag = (nint)obj10 < array.Length;
					object obj11 = !flag;
					if (obj11 == null)
					{
						object obj12 = (object)obj6._0024cmCOSN + obj9;
						Vector3[] array2 = obj6._0024KwOvsV;
						object obj13 = obj8;
						// not recovered: Unmanaged memory load: [A1DFD4]
						object obj14 = obj13 * 0;
						float num4 = (float)obj14 + _6;
						float num5 = (float)_3 * num4;
						float num6 = (float)obj15 * num4;
						float num7 = (float)obj16 * num4;
						float num8 = (float)_2 - num5;
						float num9 = (float)obj17 - num6;
						float num10 = (float)obj18 - num7;
						obj12 = num10;
						if (obj6._0024KwOvsV == null)
						{
							break;
						}
						bool flag2 = (nint)obj10 < array2.Length;
						object obj19 = !flag2;
						if (obj19 == null)
						{
							object obj20 = (object)obj6._0024KwOvsV + obj9;
							obj9 += 12;
							obj10++;
							obj8--;
							obj20 = num10;
							if ((nint)obj9 != 184)
							{
								continue;
							}
							goto IL_0391;
						}
					}
					goto IL_04df;
				}
			}
		}
		goto IL_04d1;
		IL_04d1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04df;
		IL_0391:
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024RpdaPC;
		if (_0024RpdaPC != null)
		{
			System.__Canon[] items = list._items;
			int version = list._version + 1;
			list._version = version;
			if (list._items != null)
			{
				bool flag3 = list._size < items.Length;
				object obj21 = !flag3;
				if (obj21 == null)
				{
					int size = list._size + 1;
					list._size = size;
					bool flag4 = list._size < items.Length;
					object obj22 = !flag4;
					if (obj22 == null)
					{
						object obj23 = list._items + list._size;
						object obj24 = obj23 + 32;
						obj24 = obj6;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_04df;
				}
				((List<System.__Canon>)(object)_0024RpdaPC).AddWithResize((System.__Canon)(object)obj6);
				return;
			}
		}
		goto IL_04d1;
		IL_04df:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C43")]
	[Address(RVA = "0x199EFEC", Offset = "0x199AFEC", Length = "0x8E0")]
	public void _0024Qtdrdv()
	{
		List<_0024alGQRu> list = _0024RpdaPC;
		bool flag = _0024RpdaPC == null;
		IntPtr intPtr = default;
		IEnumerable<System.__Canon> enumerable = (IEnumerable<System.__Canon>)(nint)intPtr;
		Entrails entrails = this;
		object obj = 66646016;
		object obj2 = default;
		if (!flag)
		{
			if (list._size == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD58F8]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD47C0]
			obj = 0;
			Material material = _0024ZMneaX;
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v595 @ X8_v13+DC]
			int num = 0;
			bool flag2 = material;
			bool flag3 = !flag2;
			enumerable = null;
			Material material2 = material;
			entrails = this;
			if (flag3)
			{
				goto IL_1910;
			}
			// not recovered: Unmanaged memory load: [3CD6190]
			object obj4 = 0;
			_0024mizpJo obj5 = new _0024mizpJo();
			bool flag4 = obj5 == null;
			_0024mizpJo obj6 = obj5;
			enumerable = null;
			material2 = material;
			entrails = this;
			if (!flag4)
			{
				bool flag5 = obj5._0024EXsvYd == null;
				obj6 = obj5;
				enumerable = null;
				material2 = material;
				entrails = this;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CD6180]
					object obj7 = 0;
					enumerable = (IEnumerable<System.__Canon>)_0024RpdaPC;
					int num2 = (int)obj7;
					((List<System.__Canon>)(object)obj5._0024EXsvYd).AddRange((IEnumerable<System.__Canon>)_0024RpdaPC);
					List<_0024alGQRu> list2 = _0024RpdaPC;
					bool flag6 = _0024RpdaPC == null;
					obj6 = obj5;
					material2 = material;
					entrails = this;
					if (!flag6)
					{
						num2 = list2._size;
						num = list2._version + 1;
						bool flag7 = list2._size < 1;
						object obj8 = !flag7;
						object obj9 = list2._size - 1;
						bool flag8 = obj9 == null;
						list2._size = 0;
						list2._version = num;
						if (list2._size >= 1)
						{
							Array.Clear(list2._items, 0, list2._size);
							object obj10 = 0;
							enumerable = null;
						}
						List<_0024alGQRu> list3 = obj5._0024EXsvYd;
						bool flag9 = obj5._0024EXsvYd == null;
						obj6 = obj5;
						material2 = material;
						entrails = this;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [3CD4930]
							obj = 0;
							object obj11 = list3._size + list3._size;
							object obj12 = obj11 << 5;
							// not recovered: Unknown call target operand: "SzArrayNew"
							Vector2[] array = (Vector2[])(obj5 + 40);
							IEnumerable<System.__Canon> enumerable2 = default;
							array = (Vector2[])(object)enumerable2;
							// not recovered: Method not found @1833880
							nint num3 = (nint)array;
							bool flag10 = array == null;
							obj6 = obj5;
							enumerable = enumerable2;
							material2 = material;
							entrails = this;
							if (!flag10)
							{
								// not recovered: Unknown call target operand: "SzArrayNew"
								Color32[] array2 = (Color32[])(obj5 + 48);
								IEnumerable<System.__Canon> enumerable3 = default;
								array2 = (Color32[])(object)enumerable3;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v167 @ X22_v3 (UnityEngine.Color32[])-8]
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [v167 @ X22_v3 (UnityEngine.Color32[])-8]
								bool flag11 = (nint)0 == 0;
								obj6 = obj5;
								enumerable = enumerable3;
								material2 = material;
								entrails = this;
								if (!flag11)
								{
									// not recovered: Unmanaged memory load: [3CD4E08]
									num = 0;
									// not recovered: Unmanaged memory load: [v475 @ X8_v23+18]
									enumerable = (IEnumerable<System.__Canon>)0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									nint num4 = (nint)array;
									bool flag12 = array == null;
									obj6 = obj5;
									material2 = material;
									entrails = this;
									if (!flag12)
									{
										// not recovered: Unmanaged memory load: [3CD6120]
										num = 0;
										// not recovered: Unmanaged memory load: [v476 @ X8_v24 (Il2CppClass<UnityEngine.Vector2[]>)+18]
										enumerable = (IEnumerable<System.__Canon>)0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj14 = obj2;
										// not recovered: Unmanaged memory load: [v810 @ X8_v25+98]
										object obj15 = 0;
										// not recovered: Unmanaged memory load: [v811 @ X8_v26+30]
										object obj16 = 0;
										// not recovered: Unmanaged memory load: [v811 @ X8_v26+30]
										bool flag13 = (nint)0 == 0;
										obj6 = obj5;
										material2 = material;
										entrails = this;
										if (!flag13)
										{
											// not recovered: Unmanaged memory load: [v477 @ X8_v27+1C]
											num = (int)((nint)0 + (nint)1);
											_ = 0;
											List<System.__Canon> list4 = (List<System.__Canon>)(object)obj5._0024EXsvYd;
											bool flag14 = obj5._0024EXsvYd == null;
											obj6 = obj5;
											material2 = material;
											entrails = this;
											if (!flag14)
											{
												// not recovered: Unmanaged memory load: [3CD57B0]
												object obj17 = 0;
												float num6 = default;
												float num5 = num6;
												float num8 = default;
												float num7 = num8;
												object obj19 = default;
												object obj18 = obj19;
												object obj21 = default;
												object obj20 = obj21;
												object obj23 = default;
												object obj22 = obj23;
												object obj25 = default;
												object obj24 = obj25;
												int num10 = default;
												int num9 = num10;
												int num12 = default;
												int num11 = num12;
												System.__Canon _Canon2 = default;
												System.__Canon _Canon = _Canon2;
												int num13 = num2;
												_0024mizpJo obj26 = obj5;
												int num14 = num;
												Material material3 = material;
												Entrails entrails2 = null;
												object obj27 = obj;
												Vector2[] array3 = default;
												Color32[] array4 = default;
												object obj88;
												do
												{
													bool flag15 = (nint)entrails2 < list4._size;
													obj8 = !flag15;
													obj9 = entrails2 - list4._size;
													flag8 = obj9 == null;
													System.__Canon _Canon3;
													if ((nint)entrails2 < list4._size)
													{
														_Canon3 = list4[(int)entrails2];
														bool flag16 = _Canon3 == null;
														num6 = num5;
														num8 = num7;
														obj19 = obj18;
														obj21 = obj20;
														obj23 = obj22;
														obj25 = obj24;
														num10 = num9;
														num12 = num11;
														_Canon2 = _Canon;
														num2 = 0;
														obj6 = obj26;
														enumerable = (IEnumerable<System.__Canon>)entrails2;
														num = num14;
														material2 = material3;
														entrails = entrails2;
														obj = obj27;
														if (flag16)
														{
															break;
														}
														object obj28 = (object)entrails2 + (object)entrails2;
														object obj29 = obj28 << 5;
														num2 = 0;
														int num15 = (int)entrails2;
														material2 = null;
														obj = 0;
														while (true)
														{
															Material material4 = material2;
															// not recovered: Unmanaged memory load: [A1DAD8]
															obj19 = material4 * 0;
															enumerable = (IEnumerable<System.__Canon>)num15;
															entrails = null;
															while (true)
															{
																// not recovered: Unmanaged memory load: [v409 @ X0_v60 (System.__Canon)+60]
																obj21 = 0;
																double num16 = (double)entrails / 7.0;
																double num17 = num16 * 0.5;
																float num18 = (float)num17;
																// not recovered: Unmanaged memory load: [v409 @ X0_v60 (System.__Canon)+5C]
																num8 = num18 + 0f;
																float num19 = (float)obj19;
																// not recovered: Unmanaged memory load: [v409 @ X0_v60 (System.__Canon)+5C]
																num6 = num19 + 0f;
																// not recovered: Unmanaged memory load: [v409 @ X0_v60 (System.__Canon)+40]
																Vector2 vector = _0024TzCOhm(Kind.Gut, num8, num6);
																bool flag17 = array3 == null;
																obj23 = obj22;
																obj25 = obj24;
																num10 = num9;
																num12 = num11;
																_Canon2 = _Canon3;
																obj6 = obj26;
																num = num14;
																if (flag17)
																{
																	break;
																}
																object obj30 = obj + (object)entrails;
																num = array3.Length;
																// not recovered: Unmanaged memory load: [v409 @ X0_v60 (System.__Canon)+60]
																obj26 = (_0024mizpJo)(obj30 + 0);
																bool flag18 = (nint)obj26 < array3.Length;
																obj8 = !flag18;
																obj9 = obj26 - array3.Length;
																flag8 = obj9 == null;
																if (obj8 == null)
																{
																	object obj31 = (object)array3 + (object)obj26;
																	int num20 = UnityEngine.Random.Range(205, 256);
																	bool flag19 = array4 == null;
																	obj23 = obj22;
																	obj25 = obj24;
																	num10 = num9;
																	num12 = (int)obj26;
																	_Canon2 = _Canon3;
																	num2 = 0;
																	obj6 = obj26;
																	enumerable = (IEnumerable<System.__Canon>)256;
																	if (flag19)
																	{
																		break;
																	}
																	bool flag20 = (nint)obj26 < array4.Length;
																	object obj32 = !flag20;
																	if (obj32 == null)
																	{
																		int num21 = num20 & 0xFF;
																		bool flag21 = (nint)material2 == 11;
																		object obj33 = num21 * 65793;
																		num14 = (int)((object)array4 + (object)obj26);
																		object obj34 = obj33 | 0xFF000000L;
																		num11 = (int)obj26;
																		num2 = 0;
																		enumerable = (IEnumerable<System.__Canon>)256;
																		if (!flag21)
																		{
																			bool flag22 = (nint)entrails < 7;
																			obj8 = !flag22;
																			obj9 = entrails - 7;
																			flag8 = (nint)entrails == 7;
																			num11 = (int)obj26;
																			num2 = 0;
																			enumerable = (IEnumerable<System.__Canon>)256;
																			if (!flag8)
																			{
																				object obj35 = obj2;
																				// not recovered: Unmanaged memory load: [v1015 @ X8_v52+98]
																				object obj36 = 0;
																				// not recovered: Unmanaged memory load: [v481 @ X8_v53+30]
																				List<int> list5 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v481 @ X8_v53+30]
																				bool flag23 = (nint)0 == 0;
																				obj23 = obj22;
																				obj25 = obj24;
																				num10 = num9;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				num2 = 0;
																				obj6 = obj26;
																				enumerable = (IEnumerable<System.__Canon>)256;
																				num = num14;
																				if (flag23)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj37 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag24 = (nint)0 == 0;
																				obj23 = obj22;
																				obj25 = obj24;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				num2 = 0;
																				obj6 = obj26;
																				enumerable = (IEnumerable<System.__Canon>)256;
																				if (flag24)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num10 = 0;
																				// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																				obj25 = 0;
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num22 = 0;
																				// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																				bool flag25 = num22 < 0;
																				obj8 = !flag25;
																				// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num23 = 0;
																				// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																				obj9 = num23 - 0;
																				flag8 = obj9 == null;
																				if (obj8 == null)
																				{
																					// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj38 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																					num = 0;
																					// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num24 = 0;
																					// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																					bool flag26 = num24 < 0;
																					obj8 = !flag26;
																					// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num25 = 0;
																					// not recovered: Unmanaged memory load: [v482 @ X8_v54+18]
																					obj9 = num25 - 0;
																					flag8 = obj9 == null;
																					if (obj8 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num26 = 0;
																					// not recovered: Unmanaged memory load: [v412 @ X0_v69 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj39 = num26 + 0;
																					num2 = 0;
																					enumerable = (IEnumerable<System.__Canon>)256;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj40 = 0;
																					// not recovered: Unmanaged memory load: [v1034 @ X8_v85+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v481 @ X8_v53+30]
																					((List<int>)0).AddWithResize((int)obj26);
																					enumerable = (IEnumerable<System.__Canon>)obj26;
																				}
																				object obj41 = obj2;
																				// not recovered: Unmanaged memory load: [v1039 @ X8_v56+98]
																				object obj42 = 0;
																				// not recovered: Unmanaged memory load: [v483 @ X8_v57+30]
																				List<int> list6 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v483 @ X8_v57+30]
																				bool flag27 = (nint)0 == 0;
																				obj23 = obj22;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				obj6 = obj26;
																				if (flag27)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj43 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag28 = (nint)0 == 0;
																				obj23 = obj22;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				obj6 = obj26;
																				if (flag28)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num10 = 0;
																				// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																				obj25 = 0;
																				object obj44 = obj + (object)entrails;
																				obj23 = obj44 + obj21;
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num27 = 0;
																				// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																				bool flag29 = num27 < 0;
																				obj8 = !flag29;
																				// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num28 = 0;
																				// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																				obj9 = num28 - 0;
																				flag8 = obj9 == null;
																				obj6 = (_0024mizpJo)(obj23 + 8);
																				if (obj8 == null)
																				{
																					// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj45 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																					num = 0;
																					// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num29 = 0;
																					// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																					bool flag30 = num29 < 0;
																					obj8 = !flag30;
																					// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num30 = 0;
																					// not recovered: Unmanaged memory load: [v484 @ X8_v58+18]
																					obj9 = num30 - 0;
																					flag8 = obj9 == null;
																					if (obj8 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num31 = 0;
																					// not recovered: Unmanaged memory load: [v413 @ X0_v70 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj46 = num31 + 0;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj47 = 0;
																					// not recovered: Unmanaged memory load: [v1053 @ X8_v83+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v483 @ X8_v57+30]
																					((List<int>)0).AddWithResize((int)obj6);
																					enumerable = (IEnumerable<System.__Canon>)obj6;
																				}
																				object obj48 = obj2;
																				// not recovered: Unmanaged memory load: [v1058 @ X8_v60+98]
																				object obj49 = 0;
																				// not recovered: Unmanaged memory load: [v485 @ X8_v61+30]
																				List<int> list7 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v485 @ X8_v61+30]
																				bool flag31 = (nint)0 == 0;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				if (flag31)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj50 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag32 = (nint)0 == 0;
																				num12 = (int)obj26;
																				_Canon2 = _Canon3;
																				if (flag32)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num10 = 0;
																				// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																				obj25 = 0;
																				object obj51 = obj + (object)entrails;
																				obj23 = obj51 + obj21;
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num32 = 0;
																				// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																				bool flag33 = num32 < 0;
																				obj8 = !flag33;
																				// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num33 = 0;
																				// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																				obj9 = num33 - 0;
																				flag8 = obj9 == null;
																				num12 = obj23 + 1;
																				if (obj8 == null)
																				{
																					// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj52 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																					num = 0;
																					// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num34 = 0;
																					// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																					bool flag34 = num34 < 0;
																					obj8 = !flag34;
																					// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num35 = 0;
																					// not recovered: Unmanaged memory load: [v486 @ X8_v62+18]
																					obj9 = num35 - 0;
																					flag8 = obj9 == null;
																					if (obj8 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num36 = 0;
																					// not recovered: Unmanaged memory load: [v414 @ X0_v71 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj53 = num36 + 0;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj54 = 0;
																					// not recovered: Unmanaged memory load: [v1073 @ X8_v81+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v485 @ X8_v61+30]
																					((List<int>)0).AddWithResize(num12);
																					enumerable = (IEnumerable<System.__Canon>)num12;
																				}
																				object obj55 = obj2;
																				// not recovered: Unmanaged memory load: [v1081 @ X8_v64+98]
																				object obj56 = 0;
																				// not recovered: Unmanaged memory load: [v487 @ X8_v65+30]
																				List<int> list8 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v487 @ X8_v65+30]
																				bool flag35 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag35)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj57 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag36 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag36)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num10 = 0;
																				// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																				obj25 = 0;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num37 = 0;
																				// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																				bool flag37 = num37 < 0;
																				obj8 = !flag37;
																				// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num38 = 0;
																				// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																				obj9 = num38 - 0;
																				flag8 = obj9 == null;
																				if (obj8 == null)
																				{
																					// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj58 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																					num = 0;
																					// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num39 = 0;
																					// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																					bool flag38 = num39 < 0;
																					obj8 = !flag38;
																					// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num40 = 0;
																					// not recovered: Unmanaged memory load: [v488 @ X8_v66+18]
																					obj9 = num40 - 0;
																					flag8 = obj9 == null;
																					if (obj8 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num41 = 0;
																					// not recovered: Unmanaged memory load: [v415 @ X0_v72 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj59 = num41 + 0;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj60 = 0;
																					// not recovered: Unmanaged memory load: [v1111 @ X8_v79+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v487 @ X8_v65+30]
																					((List<int>)0).AddWithResize(num12);
																					enumerable = (IEnumerable<System.__Canon>)num12;
																				}
																				object obj61 = obj2;
																				// not recovered: Unmanaged memory load: [v1119 @ X8_v68+98]
																				object obj62 = 0;
																				// not recovered: Unmanaged memory load: [v489 @ X8_v69+30]
																				List<int> list9 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v489 @ X8_v69+30]
																				bool flag39 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag39)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj63 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag40 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag40)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num10 = 0;
																				// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																				obj25 = 0;
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num42 = 0;
																				// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																				bool flag41 = num42 < 0;
																				obj8 = !flag41;
																				// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num43 = 0;
																				// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																				obj9 = num43 - 0;
																				flag8 = obj9 == null;
																				if (obj8 == null)
																				{
																					// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj64 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																					num = 0;
																					// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num44 = 0;
																					// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																					bool flag42 = num44 < 0;
																					obj8 = !flag42;
																					// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num45 = 0;
																					// not recovered: Unmanaged memory load: [v490 @ X8_v70+18]
																					obj9 = num45 - 0;
																					flag8 = obj9 == null;
																					if (obj8 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num46 = 0;
																					// not recovered: Unmanaged memory load: [v416 @ X0_v73 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj65 = num46 + 0;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj66 = 0;
																					// not recovered: Unmanaged memory load: [v1137 @ X8_v77+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v489 @ X8_v69+30]
																					((List<int>)0).AddWithResize((int)obj6);
																					enumerable = (IEnumerable<System.__Canon>)obj6;
																				}
																				object obj67 = obj2;
																				// not recovered: Unmanaged memory load: [v1142 @ X8_v72+98]
																				object obj68 = 0;
																				// not recovered: Unmanaged memory load: [v491 @ X8_v73+30]
																				List<int> list10 = (List<int>)0;
																				// not recovered: Unmanaged memory load: [v491 @ X8_v73+30]
																				bool flag43 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag43)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+10]
																				object obj69 = 0;
																				num = (int)obj17;
																				// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+1C]
																				num10 = (int)((nint)0 + (nint)1);
																				// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+10]
																				bool flag44 = (nint)0 == 0;
																				_Canon2 = _Canon3;
																				if (flag44)
																				{
																					break;
																				}
																				// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+18]
																				num9 = 0;
																				// not recovered: Unmanaged memory load: [v492 @ X8_v74+18]
																				obj24 = 0;
																				object obj70 = obj + (object)entrails;
																				obj22 = obj70 + obj21;
																				// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+18]
																				nint num47 = 0;
																				// not recovered: Unmanaged memory load: [v492 @ X8_v74+18]
																				bool flag45 = num47 < 0;
																				object obj71 = !flag45;
																				int num48 = obj22 + 9;
																				if (obj71 == null)
																				{
																					// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj72 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v492 @ X8_v74+18]
																					num14 = 0;
																					// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+18]
																					nint num49 = 0;
																					// not recovered: Unmanaged memory load: [v492 @ X8_v74+18]
																					bool flag46 = num49 < 0;
																					object obj73 = !flag46;
																					if (obj73 != null)
																					{
																						goto IL_20eb;
																					}
																					// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+10]
																					nint num50 = 0;
																					// not recovered: Unmanaged memory load: [v417 @ X0_v74 (System.Collections.Generic.List`1<System.Int32>)+18]
																					object obj74 = num50 + 0;
																					num11 = num12;
																					obj26 = obj6;
																					enumerable = (IEnumerable<System.__Canon>)num48;
																				}
																				else
																				{
																					// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
																					object obj75 = 0;
																					// not recovered: Unmanaged memory load: [v1012 @ X8_v75+58]
																					num2 = 0;
																					// not recovered: Unmanaged memory load: [v491 @ X8_v73+30]
																					((List<int>)0).AddWithResize(num48);
																					num11 = num12;
																					obj26 = obj6;
																					enumerable = (IEnumerable<System.__Canon>)num48;
																					num14 = num;
																				}
																			}
																		}
																		entrails = (Entrails)(entrails + 1);
																		bool flag47 = (nint)entrails < 8;
																		obj8 = !flag47;
																		obj9 = entrails - 8;
																		flag8 = obj9 == null;
																		if ((nint)entrails != 8)
																		{
																			continue;
																		}
																		goto IL_17b0;
																	}
																}
																goto IL_20eb;
															}
															break;
															IL_17b0:
															material2 = (Material)(material2 + 1);
															obj += 8;
															bool flag48 = (nint)material2 < 12;
															obj8 = !flag48;
															obj9 = material2 - 12;
															flag8 = obj9 == null;
															bool flag49 = (nint)material2 != 12;
															num15 = (int)enumerable;
															if (flag49)
															{
																continue;
															}
															goto IL_1830;
														}
														break;
													}
													// not recovered: Unmanaged memory load: [3CD4B38]
													object obj76 = 0;
													Mesh mesh = new Mesh();
													bool flag50 = (object)mesh == null;
													num10 = num9;
													_Canon2 = (System.__Canon)(object)mesh;
													num2 = num13;
													enumerable = null;
													num = num14;
													entrails = entrails2;
													obj = obj27;
													if (flag50)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [3CD5960]
													obj = (mesh.name = (string)0);
													entrails = (Entrails)(obj26 + 16);
													entrails = (Entrails)(object)mesh;
													// not recovered: Method not found @1833880
													bool flag51 = (object)entrails == null;
													num10 = num9;
													_Canon2 = (System.__Canon)(object)mesh;
													num2 = 0;
													num = num14;
													if (flag51)
													{
														break;
													}
													((Mesh)(object)entrails).MarkDynamic();
													Renderer renderer = _0024ifJmtq((string)obj, null, obj26._0024bIXFxl);
													_Canon2 = (System.__Canon)(obj26 + 24);
													_Canon2 = (System.__Canon)(object)renderer;
													// not recovered: Method not found @1833880
													bool flag52 = _Canon2 == null;
													num10 = num9;
													num2 = (int)obj26._0024bIXFxl;
													num = num14;
													if (flag52)
													{
														break;
													}
													Transform transform = ((Component)(object)_Canon2).transform;
													bool flag53 = (object)this == null;
													num10 = num9;
													num2 = (int)obj26._0024bIXFxl;
													enumerable = null;
													num = num14;
													if (flag53)
													{
														break;
													}
													Transform parent = base.transform;
													bool flag54 = (object)transform == null;
													num10 = num9;
													num2 = (int)obj26._0024bIXFxl;
													enumerable = null;
													num = num14;
													if (flag54)
													{
														break;
													}
													transform.SetParent(parent, worldPositionStays: true);
													((Entrails)(object)transform)._0024qLWGcg(obj26);
													bool flag55 = (object)obj26._0024bIXFxl == null;
													num10 = num9;
													object obj10 = 0;
													num2 = 1;
													num = num14;
													if (flag55)
													{
														break;
													}
													obj26._0024bIXFxl.uv = array3;
													bool flag56 = (object)entrails == null;
													num10 = num9;
													obj10 = 0;
													num2 = 0;
													num = num14;
													if (flag56)
													{
														break;
													}
													((Mesh)(object)entrails).colors32 = array4;
													bool flag57 = (object)entrails == null;
													num10 = num9;
													obj10 = 0;
													num2 = 0;
													num = num14;
													if (flag57)
													{
														break;
													}
													object obj77 = obj2;
													// not recovered: Unmanaged memory load: [v1060 @ X8_v34+98]
													object obj78 = 0;
													Entrails entrails3 = entrails;
													// not recovered: Unmanaged memory load: [v496 @ X8_v35+30]
													((Mesh)(object)entrails3).SetTriangles((List<int>)0, 0);
													List<System.__Canon> list11 = (List<System.__Canon>)(object)_0024JtVfEr;
													bool flag58 = _0024JtVfEr == null;
													num10 = num9;
													obj10 = 0;
													num2 = 0;
													num = num14;
													if (flag58)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [3CD58D0]
													object obj79 = 0;
													System.__Canon[] items = list11._items;
													num = (int)obj79;
													num10 = list11._version + 1;
													list11._version = num10;
													bool flag59 = list11._items == null;
													obj10 = 0;
													num2 = 0;
													if (flag59)
													{
														break;
													}
													num10 = list11._size;
													bool flag60 = list11._size < items.Length;
													obj8 = !flag60;
													obj9 = list11._size - items.Length;
													flag8 = obj9 == null;
													if (obj8 == null)
													{
														int size = list11._size + 1;
														list11._size = size;
														num = items.Length;
														bool flag61 = list11._size < items.Length;
														obj8 = !flag61;
														obj9 = list11._size - items.Length;
														flag8 = obj9 == null;
														if (obj8 != null)
														{
															goto IL_20eb;
														}
														object obj80 = list11._items + list11._size;
														object obj81 = obj80 + 32;
														obj81 = entrails;
														// not recovered: Method not found @1833880
														num2 = 0;
													}
													else
													{
														// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+38]
														object obj82 = 0;
														// not recovered: Unmanaged memory load: [v1094 @ X8_v40+58]
														num2 = 0;
														((List<System.__Canon>)(object)_0024JtVfEr).AddWithResize((System.__Canon)(object)entrails);
													}
													List<System.__Canon> list12 = (List<System.__Canon>)(object)_0024JhNXSp;
													bool flag62 = _0024JhNXSp == null;
													obj10 = 0;
													if (flag62)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [3CD6188]
													object obj83 = 0;
													System.__Canon[] items2 = list12._items;
													num = (int)obj83;
													num10 = list12._version + 1;
													list12._version = num10;
													bool flag63 = list12._items == null;
													obj10 = 0;
													if (flag63)
													{
														break;
													}
													bool flag64 = list12._size < items2.Length;
													object obj84 = !flag64;
													if (obj84 == null)
													{
														int size2 = list12._size + 1;
														list12._size = size2;
														bool flag65 = list12._size < items2.Length;
														object obj85 = !flag65;
														if (obj85 == null)
														{
															object obj86 = list12._items + list12._size;
															object obj87 = obj86 + 32;
															obj87 = obj26;
															// not recovered: Method not found @1833880
															return;
														}
														goto IL_20eb;
													}
													((List<System.__Canon>)(object)_0024JhNXSp).AddWithResize((System.__Canon)(object)obj26);
													return;
													IL_20eb:
													throw new IndexOutOfRangeException();
													IL_1830:
													list4 = (List<System.__Canon>)(object)obj5._0024EXsvYd;
													entrails = (Entrails)(entrails2 + 1);
													bool flag66 = obj5._0024EXsvYd == null;
													obj88 = !flag66;
													obj23 = obj22;
													obj25 = obj24;
													num10 = num9;
													num12 = num11;
													_Canon2 = _Canon3;
													obj6 = obj5;
													num = num14;
													num5 = num6;
													num7 = num8;
													obj18 = obj19;
													obj20 = obj21;
													_Canon = _Canon3;
													num13 = num2;
													obj26 = obj5;
													material3 = material2;
													entrails2 = entrails;
													obj27 = obj;
												}
												while (obj88 != null);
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
		goto IL_1902;
		IL_1910:
		List<_0024alGQRu> list13 = entrails._0024RpdaPC;
		if (entrails._0024RpdaPC != null)
		{
			object obj89 = obj2;
			// not recovered: Unmanaged memory load: [v747 @ X9_v3+98]
			int num = 0;
			// not recovered: Unmanaged memory load: [v381 @ X9_v46 (System.Int32)+4]
			object obj90 = -list13._size;
			List<_0024alGQRu> list14 = entrails._0024RpdaPC;
			if (entrails._0024RpdaPC != null)
			{
				int version = list14._version + 1;
				list14._size = 0;
				list14._version = version;
				if (list14._size >= 1)
				{
					Array.Clear(list14._items, 0, list14._size);
				}
				return;
			}
		}
		goto IL_1902;
		IL_1902:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1910;
	}

	[Token(Token = "0x6000C44")]
	[Address(RVA = "0x19A0464", Offset = "0x199C464", Length = "0x69C")]
	public unsafe void _0024VQBqbi(float _1)
	{
		float time = Time.time;
		List<_0024XYwtQj> list = _0024nDWIQJ;
		bool flag = _0024nDWIQJ == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		float num = time;
		Entrails entrails = this;
		object obj;
		object obj2;
		double num3 = default;
		float num4 = default;
		System.__Canon _Canon;
		nint num5 = default;
		nint num10;
		float num8;
		UnityEngine.Object obj7;
		System.__Canon _Canon2;
		if (!flag)
		{
			int num2 = list._size;
			// not recovered: Unmanaged memory load: [3CD47C0]
			obj = 0;
			if (list._size < 1)
			{
				obj2 = 0;
				goto IL_0d80;
			}
			num = time;
			obj2 = 0;
			while (true)
			{
				flag = _0024nDWIQJ == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				num3 = 1.0;
				num4 = time;
				entrails = this;
				if (flag)
				{
					break;
				}
				num2--;
				_Canon = ((List<System.__Canon>)(object)_0024nDWIQJ)[num2];
				flag = _Canon == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				num5 = num2;
				object obj3 = 0;
				num3 = 1.0;
				num4 = time;
				entrails = this;
				if (flag)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+1C]
				num = 0f;
				// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+1C]
				bool flag2 = (nint)0 < (nint)0;
				object obj4 = !flag2;
				// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+1C]
				bool flag3 = (nint)0 == 0;
				object obj5 = ~obj4;
				object obj6 = obj5 | flag3;
				float num6 = 1f;
				if (obj6 == null)
				{
					float num7 = time;
					// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+18]
					num8 = num7 - 0f;
					float num9 = num8;
					// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+1C]
					num6 = num9 / 0f;
				}
				// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+10]
				obj7 = (UnityEngine.Object)0;
				bool flag4 = obj2 == null;
				object obj8 = !flag4;
				if (obj8 == null)
				{
					object obj9 = obj;
					// not recovered: Unmanaged memory load: [v692 @ X0_v106+DC]
					list = (List<_0024XYwtQj>)0;
					obj2 = 1;
				}
				bool flag5 = obj7;
				bool flag6 = !flag5;
				Renderer renderer = null;
				if (!flag6)
				{
					bool flag7 = num6 < 0f;
					num = 0f;
					if (!flag7)
					{
						bool flag8 = !((double)num6 > 1.0);
						num = num6;
						if (!flag8)
						{
							num = 1f;
						}
					}
					// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+10]
					renderer = (Renderer)0;
					// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+10]
					_0024hEvoxI((Renderer)0, num);
				}
				bool flag9 = !((double)num6 < 1.0);
				num5 = (nint)renderer;
				if (!flag9)
				{
					// not recovered: Unmanaged memory load: [v273 @ X0_v95 (System.__Canon)+10]
					bool flag10 = (UnityEngine.Object)0;
					bool flag11 = !flag10;
					object obj10 = !flag11;
					num5 = unchecked((nint)null);
					num10 = unchecked((nint)null);
					obj3 = 0;
					if (obj10 != null)
					{
						goto IL_0313;
					}
				}
				flag = _0024nDWIQJ == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				_Canon2 = _Canon;
				obj3 = 0;
				num3 = 1.0;
				num4 = time;
				entrails = this;
				if (flag)
				{
					break;
				}
				((List<System.__Canon>)(object)_0024nDWIQJ).RemoveAt(num2);
				num10 = num2;
				obj3 = 0;
				goto IL_0313;
				IL_0313:
				bool flag12 = num2 > 0;
				_Canon2 = _Canon;
				num5 = num10;
				if (flag12)
				{
					continue;
				}
				goto IL_0342;
			}
		}
		goto IL_0af4;
		IL_0b3c:
		// not recovered: Method not found @1924FDC
		List<_0024XYwtQj> list2 = default;
		Entrails entrails2;
		object obj11;
		object obj12 = default;
		OutOfMemoryException ex;
		if (num5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			list2 = (List<_0024XYwtQj>)1;
			entrails2 = (Entrails)1;
			obj11 = obj12;
		}
		else
		{
			bool flag13 = num5 != 1;
			OutOfMemoryException ex2 = default;
			ex = ex2;
			if (flag13)
			{
				goto IL_104c;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj11 = obj13;
			// not recovered: Method not found @3AE3D80
			obj12 = obj13;
			entrails2 = (Entrails)(object)list;
		}
		// not recovered: Method not found @277284C
		bool flag14 = obj11 == null;
		flag = !flag14;
		List<_0024XYwtQj> list4 = default;
		List<_0024XYwtQj> list3 = list4;
		num5 = unchecked((nint)null);
		if (flag)
		{
			goto IL_0c52;
		}
		num5 = unchecked((nint)null);
		NullReferenceException ex4;
		NullReferenceException ex3 = ex4;
		list = null;
		goto IL_1063;
		IL_0b1f:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0b2d;
		IL_0b2d:
		// not recovered: Method not found @15D4904
		// not recovered: Method not found @15D4A5C
		NullReferenceException ex6 = default;
		ex4 = ex6;
		OutOfMemoryException ex7 = default;
		ex = ex7;
		goto IL_0b3c;
		IL_0d80:
		// not recovered: Unmanaged memory load: [A1DA14]
		num8 = 0f;
		// not recovered: Unmanaged memory load: [3CD58F8]
		obj7 = (UnityEngine.Object)0;
		num = _0024NupvNX + _1;
		// not recovered: Unmanaged memory load: [A1D934]
		num3 = 0.0;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		_0024NupvNX = _1;
		// not recovered: Unmanaged memory load: [A1D934]
		bool flag15 = _1 < 0f;
		enumerator = (List<System.__Canon>.Enumerator)0;
		object obj14 = 0;
		enumerator2 = (List<System.__Canon>.Enumerator)0;
		List<_0024XYwtQj> list5 = list2;
		list = (List<_0024XYwtQj>)10604544;
		List<_0024XYwtQj> list6;
		List<System.__Canon>.Enumerator enumerator5 = default;
		if (!flag15)
		{
			// not recovered: Unmanaged memory load: [A1D938]
			float num6 = 0f;
			enumerator = (List<System.__Canon>.Enumerator)0;
			obj14 = 0;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			list6 = list2;
			num = _1;
			list = (List<_0024XYwtQj>)10604544;
			num += num6;
			_0024NupvNX = num;
			flag = _0024JhNXSp == null;
			list2 = list6;
			num4 = time;
			entrails = this;
			if (!flag)
			{
				List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)_0024JhNXSp).GetEnumerator();
				list3 = list4;
				List<System.__Canon>.Enumerator enumerator4 = enumerator5;
				entrails2 = (Entrails)(object)list6;
				while (enumerator2.MoveNext())
				{
					bool flag16 = obj14 == null;
					object obj15 = !flag16;
					list = (List<_0024XYwtQj>)(object)entrails2;
					if (obj15 == null)
					{
						nint num11 = (nint)obj7;
						// not recovered: Unmanaged memory load: [v880 @ X0_v90 (Il2CppClass<UnityEngine.Object>)+DC]
						list = (List<_0024XYwtQj>)0;
						obj14 = 1;
					}
					bool flag17 = Awake((_0024mizpJo)(object)list6, time);
					bool flag18 = !flag17;
					enumerator4 = (List<System.__Canon>.Enumerator)time;
					entrails2 = (Entrails)(object)list;
					if (flag18)
					{
						continue;
					}
					goto IL_0437;
				}
				_Canon2 = (System.__Canon)9;
				num = (float)enumerator4;
				// not recovered: Method not found @277284C
				enumerator2 = enumerator5;
				list2 = null;
				obj12 = 0;
				num5 = unchecked((nint)null);
				num4 = time;
				flag = true;
				entrails = this;
				goto IL_0c52;
			}
		}
		else
		{
			flag = _0024JhNXSp == null;
			list2 = list5;
			num4 = time;
			entrails = this;
			if (!flag)
			{
				List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)(object)_0024JhNXSp).GetEnumerator();
				list = list5;
				float num12 = default;
				while (enumerator2.MoveNext())
				{
					flag = list5 == null;
					enumerator2 = (List<System.__Canon>.Enumerator)num12;
					list2 = null;
					obj12 = 0;
					num = num12;
					num5 = unchecked((nint)null);
					num4 = time;
					entrails = this;
					if (flag)
					{
						goto IL_0b02;
					}
					bool flag19 = obj2 == null;
					object obj16 = !flag19;
					if (obj16 == null)
					{
						object obj17 = obj;
						// not recovered: Unmanaged memory load: [v894 @ X0_v64+DC]
						list = (List<_0024XYwtQj>)0;
						obj2 = 1;
					}
					// not recovered: Unmanaged memory load: [v131 @ stack_-C8_v14 (System.Collections.Generic.List`1<Entrails+$XYwtQj>)+18]
					if (!(UnityEngine.Object)0)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v131 @ stack_-C8_v14 (System.Collections.Generic.List`1<Entrails+$XYwtQj>)+18]
					flag = (nint)0 == 0;
					enumerator2 = (List<System.__Canon>.Enumerator)num12;
					list2 = null;
					obj12 = 0;
					num = num12;
					num5 = unchecked((nint)null);
					num4 = time;
					entrails = this;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [v131 @ stack_-C8_v14 (System.Collections.Generic.List`1<Entrails+$XYwtQj>)+18]
						Transform _2 = ((Component)0).transform;
						bool flag20 = obj14 == null;
						object obj18 = !flag20;
						if (obj18 == null)
						{
							nint num13 = (nint)obj7;
							// not recovered: Unmanaged memory load: [v1111 @ X0_v61 (Il2CppClass<UnityEngine.Object>)+DC]
							list = (List<_0024XYwtQj>)0;
							obj14 = 1;
						}
						_0024ZpljxV(_2);
						continue;
					}
					goto IL_0b1f;
				}
				// not recovered: Method not found @277284C
				enumerator2 = (List<System.__Canon>.Enumerator)num12;
				list2 = null;
				obj12 = 0;
				num = num12;
				num5 = unchecked((nint)null);
				num4 = time;
				ex3 = (NullReferenceException)(&enumerator2);
				list = (List<_0024XYwtQj>)17;
				entrails = this;
				goto IL_1063;
			}
		}
		goto IL_0af4;
		IL_1063:
		if (list2 == null)
		{
			if ((nint)list != 17)
			{
				bool flag21 = list == null;
				object obj19 = !flag21;
				if (obj19 != null)
				{
					return;
				}
			}
			if ((double)_1 < num3)
			{
				return;
			}
			if (entrails._0024JhNXSp == null)
			{
				goto IL_0af4;
			}
			List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)entrails._0024JhNXSp).GetEnumerator();
			num = (float)enumerator5;
			while (enumerator2.MoveNext())
			{
				bool flag22 = obj14 == null;
				object obj20 = !flag22;
				if (obj20 == null)
				{
					obj14 = 1;
				}
				bool flag23 = Awake((_0024mizpJo)(object)list2, num4);
				bool flag24 = !flag23;
				num = num4;
				entrails = (Entrails)(object)list2;
				if (!flag24)
				{
					((Entrails)flag23)._0024qLWGcg((_0024mizpJo)(object)list2);
					num = num4;
					entrails = (Entrails)(object)list2;
				}
			}
			// not recovered: Method not found @277284C
			enumerator2 = enumerator5;
			list2 = null;
			obj12 = 0;
			num5 = unchecked((nint)null);
			ex3 = (NullReferenceException)(&enumerator2);
			flag = true;
			list = null;
		}
		goto IL_0b10;
		IL_0437:
		if (list6 != null)
		{
			if (((_0024mizpJo)(object)list6)._0024EXsvYd != null)
			{
				List<System.__Canon>.Enumerator enumerator8 = ((List<System.__Canon>)(object)((_0024mizpJo)(object)list6)._0024EXsvYd).GetEnumerator();
				List<System.__Canon>.Enumerator enumerator9 = default;
				num = (float)enumerator9;
				while (enumerator.MoveNext())
				{
					_0024eyLNwS((_0024alGQRu)(object)list3, time);
					num = time;
				}
				// not recovered: Method not found @277284C
				OutOfMemoryException ex8 = new OutOfMemoryException();
				enumerator = enumerator9;
				list4 = null;
				enumerator2 = enumerator5;
				list2 = null;
				obj12 = 0;
				_Canon2 = (System.__Canon)11;
				num5 = unchecked((nint)null);
				num4 = time;
				ex5 = (NullReferenceException)(object)ex8;
				flag = true;
				list = list3;
				entrails = this;
			}
			else
			{
				ex5 = new NullReferenceException();
				list4 = list3;
				enumerator2 = enumerator5;
				list2 = null;
				obj12 = 0;
				num = time;
				num5 = unchecked((nint)null);
				num4 = time;
				entrails = this;
			}
		}
		else
		{
			ex5 = new NullReferenceException();
			list4 = list3;
			enumerator2 = enumerator5;
			list2 = null;
			obj12 = 0;
			num = time;
			num5 = unchecked((nint)null);
			num4 = time;
			entrails = this;
		}
		goto IL_0b2d;
		IL_104c:
		// not recovered: Method not found @15D4A5C
		NullReferenceException ex9 = default;
		ex4 = ex9;
		goto IL_0b3c;
		IL_0c52:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		list4 = list3;
		list = (List<_0024XYwtQj>)(object)entrails2;
		ex = ex10;
		goto IL_104c;
		IL_0342:
		_Canon2 = _Canon;
		num5 = num10;
		goto IL_0d80;
		IL_0b02:
		ex3 = new NullReferenceException();
		goto IL_0b10;
		IL_0b10:
		// not recovered: Method not found @186C100
		goto IL_0b1f;
		IL_0af4:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0b02;
	}

	[Token(Token = "0x6000C45")]
	[Address(RVA = "0x19A199C", Offset = "0x199D99C", Length = "0x634")]
	public unsafe void _0024QYlhGE(Entrails _1, Transform _2, Transform _3, Renderer _4, Stump _5)
	{
		List<_0024XYwtQj> list = _0024nDWIQJ;
		bool flag = _0024nDWIQJ == null;
		Transform transform = _3;
		int num = (int)_1;
		bool flag2 = (byte)(int)_2 != 0;
		object obj;
		if (!flag)
		{
			int num2 = list._size;
			if (list._size < 1)
			{
				transform = _3;
				num = (int)_1;
				flag2 = (byte)(int)_2 != 0;
				obj = 0;
				goto IL_12d4;
			}
			// not recovered: Unmanaged memory load: [3CD6160]
			object obj2 = 0;
			transform = _3;
			num = (int)_1;
			flag2 = (byte)(int)_2 != 0;
			obj = 0;
			MeshFilter meshFilter = default;
			while (_0024nDWIQJ != null)
			{
				num2--;
				System.__Canon _Canon = ((List<System.__Canon>)(object)_0024nDWIQJ)[num2];
				bool flag3 = _Canon == null;
				num = num2;
				flag2 = false;
				if (flag3)
				{
					break;
				}
				bool flag4 = obj == null;
				object obj3 = !flag4;
				if (obj3 == null)
				{
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v713 @ X0_v101+DC]
					list = (List<_0024XYwtQj>)0;
					obj = 1;
				}
				// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
				bool flag5 = (UnityEngine.Object)0;
				bool flag6 = !flag5;
				num = 0;
				flag2 = false;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
					if ((UnityEngine.Object)0 != _4)
					{
						// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
						bool flag7 = (nint)0 == 0;
						num = (int)_4;
						flag2 = false;
						if (flag7)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
						Transform transform2 = ((Component)0).transform;
						bool flag8 = (object)transform2 == null;
						num = 0;
						flag2 = false;
						if (flag8)
						{
							break;
						}
						Transform parent = transform2.parent;
						bool flag9 = parent != _2;
						bool flag10 = !flag9;
						object obj6 = !flag10;
						num = (int)_2;
						flag2 = false;
						if (obj6 != null)
						{
							goto IL_0861;
						}
					}
					// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
					if ((UnityEngine.Object)0 != _4)
					{
						// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
						bool flag11 = (nint)0 == 0;
						num = (int)_4;
						flag2 = false;
						if (flag11)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD5D98]
						object obj7 = 0;
						num = (int)obj7;
						// not recovered: Method not found @1E45870
						bool flag12 = (object)meshFilter == null;
						flag2 = false;
						if (flag12)
						{
							break;
						}
						Mesh sharedMesh = meshFilter.sharedMesh;
						bool flag13 = _0024JtVfEr == null;
						num = 0;
						flag2 = false;
						if (flag13)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD5978]
						object obj8 = 0;
						flag2 = (byte)(int)obj8 != 0;
						bool flag14 = ((List<System.__Canon>)(object)_0024JtVfEr).Remove((System.__Canon)(object)sharedMesh);
						bool flag15 = (object)_1 == null;
						num = (int)sharedMesh;
						if (flag15)
						{
							break;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_1._0024JtVfEr;
						bool flag16 = _1._0024JtVfEr == null;
						num = (int)sharedMesh;
						if (flag16)
						{
							break;
						}
						System.__Canon[] items = list2._items;
						// not recovered: Unmanaged memory load: [3CD58D0]
						object obj9 = 0;
						int version = list2._version + 1;
						object obj10 = obj9;
						list2._version = version;
						bool flag17 = list2._items == null;
						num = (int)sharedMesh;
						if (flag17)
						{
							break;
						}
						bool flag18 = list2._size < items.Length;
						object obj11 = !flag18;
						if (obj11 == null)
						{
							int size = list2._size + 1;
							list2._size = size;
							bool flag19 = list2._size < items.Length;
							object obj12 = !flag19;
							num = (int)sharedMesh;
							if (obj12 != null)
							{
								goto IL_1204;
							}
							object obj13 = list2._items + list2._size;
							object obj14 = obj13 + 32;
							obj14 = sharedMesh;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v147 @ X9_v31+38]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v851 @ X8_v41+58]
							flag2 = false;
							((List<System.__Canon>)(object)_1._0024JtVfEr).AddWithResize((System.__Canon)(object)sharedMesh);
						}
						// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
						Transform transform3 = ((Component)0).transform;
						bool flag20 = (object)transform3 == null;
						num = 0;
						if (flag20)
						{
							break;
						}
						transform3.SetParent(_3, worldPositionStays: false);
						// not recovered: Unmanaged memory load: [v316 @ X0_v63 (System.__Canon)+10]
						GameObject gameObject = ((Component)0).gameObject;
						bool flag21 = (object)_5 == null;
						transform = null;
						num = 0;
						flag2 = false;
						if (flag21)
						{
							break;
						}
						_5._0024vRUaeC(gameObject);
						transform = null;
						num = (int)gameObject;
						flag2 = false;
					}
					else
					{
						bool flag22 = (object)_1 == null;
						object obj16 = !flag22;
						num = (int)_4;
						flag2 = false;
						if (obj16 == null)
						{
							num = (int)_4;
							flag2 = false;
							break;
						}
					}
					if (_0024nDWIQJ == null)
					{
						break;
					}
					List<System.__Canon> list3 = (List<System.__Canon>)(object)_1._0024nDWIQJ;
					System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024nDWIQJ)[num2];
					bool flag23 = _1._0024nDWIQJ == null;
					num = num2;
					flag2 = false;
					if (flag23)
					{
						break;
					}
					System.__Canon[] items2 = list3._items;
					object obj17 = obj2;
					int version2 = list3._version + 1;
					list3._version = version2;
					bool flag24 = list3._items == null;
					num = num2;
					flag2 = false;
					if (flag24)
					{
						break;
					}
					bool flag25 = list3._size < items2.Length;
					object obj18 = !flag25;
					if (obj18 == null)
					{
						int size2 = list3._size + 1;
						list3._size = size2;
						obj17 = items2.Length;
						bool flag26 = list3._size < items2.Length;
						object obj19 = !flag26;
						num = (int)_Canon2;
						flag2 = false;
						if (obj19 != null)
						{
							goto IL_1204;
						}
						object obj20 = list3._items + list3._size;
						object obj21 = obj20 + 32;
						obj21 = _Canon2;
						// not recovered: Method not found @1833880
						flag2 = false;
						list = (List<_0024XYwtQj>)(object)list3._items;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v586 @ X9_v8+38]
						list = (List<_0024XYwtQj>)0;
						// not recovered: Unmanaged memory load: [v506 @ X8_v31 (System.Collections.Generic.List`1<Entrails+$XYwtQj>)+58]
						flag2 = false;
						((List<System.__Canon>)(object)_1._0024nDWIQJ).AddWithResize(_Canon2);
					}
					bool flag27 = _0024nDWIQJ == null;
					num = (int)_Canon2;
					if (flag27)
					{
						break;
					}
					((List<System.__Canon>)(object)_0024nDWIQJ).RemoveAt(num2);
					num = num2;
					flag2 = false;
				}
				goto IL_0861;
				IL_0861:
				if (num2 > 0)
				{
					continue;
				}
				goto IL_12d4;
			}
		}
		goto IL_11f6;
		IL_1398:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_11bd:
		NullReferenceException ex = new NullReferenceException();
		List<System.__Canon>.Enumerator enumerator2 = default;
		List<System.__Canon>.Enumerator enumerator = enumerator2;
		List<System.__Canon>.Enumerator enumerator3;
		IndexOutOfRangeException ex2 = (IndexOutOfRangeException)(&enumerator3);
		num = 0;
		flag2 = false;
		OutOfMemoryException ex3 = (OutOfMemoryException)(object)ex;
		goto IL_1398;
		IL_12d4:
		List<_0024mizpJo> list4 = _0024JhNXSp;
		if (_0024JhNXSp != null)
		{
			int num3 = list4._size;
			int num4 = list4._size - 1;
			if (list4._size < 1)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD6188]
			object obj22 = 0;
			enumerator3 = (List<System.__Canon>.Enumerator)0;
			while (_0024JhNXSp != null)
			{
				System.__Canon _Canon3 = ((List<System.__Canon>)(object)_0024JhNXSp)[num4];
				bool flag28 = _Canon3 == null;
				num = num4;
				flag2 = false;
				if (flag28)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v330 @ X0_v20 (System.__Canon)+20]
				bool flag29 = (nint)0 == 0;
				num = num4;
				flag2 = false;
				if (flag29)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v330 @ X0_v20 (System.__Canon)+20]
				System.__Canon _Canon4 = ((List<System.__Canon>)0)[0];
				bool flag30 = _Canon4 == null;
				num = 0;
				flag2 = false;
				if (flag30)
				{
					break;
				}
				bool flag31 = obj == null;
				object obj23 = !flag31;
				System.__Canon[] array = (System.__Canon[])num3;
				if (obj23 == null)
				{
					// not recovered: Unmanaged memory load: [3CD47C0]
					object obj24 = 0;
					object obj25 = obj24;
					// not recovered: Unmanaged memory load: [v763 @ X0_v58+DC]
					array = (System.__Canon[])0;
					obj = 1;
				}
				// not recovered: Unmanaged memory load: [v332 @ X0_v22 (System.__Canon)+10]
				bool flag32 = (UnityEngine.Object)0 != _2;
				bool flag33 = !flag32;
				object obj26 = !flag33;
				num = (int)_2;
				flag2 = false;
				if (obj26 != null)
				{
					int num5 = num4 - 1;
					bool flag34 = num4 > 0;
					num3 = (int)array;
					num4 = num5;
					if (!flag34)
					{
						return;
					}
					continue;
				}
				goto IL_0a35;
			}
		}
		goto IL_11f6;
		IL_1212:
		// not recovered: Method not found @186C100
		ex3 = new OutOfMemoryException();
		goto IL_1398;
		IL_11f6:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1204;
		IL_0a35:
		// not recovered: Unmanaged memory load: [v330 @ X0_v20 (System.__Canon)+20]
		bool flag35 = (nint)0 == 0;
		num = (int)_2;
		flag2 = false;
		if (flag35)
		{
			goto IL_11f6;
		}
		// not recovered: Unmanaged memory load: [v330 @ X0_v20 (System.__Canon)+20]
		List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)0).GetEnumerator();
		while (enumerator3.MoveNext())
		{
			if (false)
			{
				object obj27 = 0 + 16;
				obj27 = _3;
				// not recovered: Method not found @1833880
				continue;
			}
			goto IL_11bd;
		}
		// not recovered: Method not found @277284C
		enumerator = enumerator2;
		ex2 = (IndexOutOfRangeException)(&enumerator3);
		num = 0;
		flag2 = false;
		IndexOutOfRangeException ex5 = (IndexOutOfRangeException)(&enumerator3);
		goto IL_1212;
		IL_1204:
		ex5 = new IndexOutOfRangeException();
		goto IL_1212;
	}

	[Token(Token = "0x6000C46")]
	[Address(RVA = "0x19A1FD0", Offset = "0x199DFD0", Length = "0x4A4")]
	public unsafe void _0024YMVHCf(float _1)
	{
		float time = Time.time;
		bool flag = !(_1 > 0f);
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		float num = time;
		_0024mizpJo obj;
		List<System.__Canon>.Enumerator enumerator4 = default;
		_0024mizpJo obj6;
		Entrails entrails = default;
		nint num3 = default;
		Entrails entrails2;
		NullReferenceException ex6;
		OutOfMemoryException ex5;
		if (!flag)
		{
			enumerator = (List<System.__Canon>.Enumerator)0;
			_0024mizpJo obj2 = default;
			obj = obj2;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			num = time;
			object obj3 = 0;
			object obj4 = 0;
			if (_0024JhNXSp != null)
			{
				List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)_0024JhNXSp).GetEnumerator();
				float num2 = time + (float)obj4;
				num = (float)enumerator4;
				bool flag3;
				if (enumerator2.MoveNext())
				{
					if (obj != null)
					{
						if (obj._0024EXsvYd != null)
						{
							List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)obj._0024EXsvYd).GetEnumerator();
							List<System.__Canon>.Enumerator enumerator6 = default;
							num = (float)enumerator6;
							_0024mizpJo _2 = default;
							while (enumerator.MoveNext())
							{
								bool flag2 = obj3 == null;
								object obj5 = !flag2;
								if (obj5 == null)
								{
									obj3 = 1;
								}
								_0024eyLNwS((_0024alGQRu)(object)_2, num2);
								num = num2;
							}
							// not recovered: Method not found @277284C
							OutOfMemoryException ex = new OutOfMemoryException();
							enumerator = enumerator6;
							_2 = null;
							obj6 = null;
							enumerator2 = enumerator4;
							entrails = null;
							num3 = unchecked((nint)null);
							flag3 = true;
							entrails2 = this;
						}
						else
						{
							NullReferenceException ex2 = new NullReferenceException();
							obj6 = null;
							enumerator2 = enumerator4;
							entrails = null;
							num3 = unchecked((nint)null);
							OutOfMemoryException ex = (OutOfMemoryException)(object)ex2;
							entrails2 = this;
						}
					}
					else
					{
						NullReferenceException ex3 = new NullReferenceException();
						obj6 = null;
						enumerator2 = enumerator4;
						entrails = null;
						num3 = unchecked((nint)null);
						OutOfMemoryException ex = (OutOfMemoryException)(object)ex3;
						entrails2 = this;
					}
					goto IL_04a2;
				}
				// not recovered: Method not found @277284C
				OutOfMemoryException ex4 = new OutOfMemoryException();
				// not recovered: Method not found @15D4A5C
				obj6 = null;
				enumerator2 = enumerator4;
				entrails = null;
				num3 = unchecked((nint)null);
				flag3 = true;
				entrails2 = this;
				ex5 = ex4;
				goto IL_04b1;
			}
		}
		else
		{
			bool flag3 = _0024JhNXSp == null;
			obj = null;
			if (!flag3)
			{
				List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)(object)_0024JhNXSp).GetEnumerator();
				while (true)
				{
					bool flag4 = enumerator2.MoveNext();
					if (!flag4)
					{
						break;
					}
					((Entrails)flag4)._0024qLWGcg(null);
				}
				// not recovered: Method not found @277284C
				obj6 = null;
				enumerator2 = enumerator4;
				entrails = null;
				num = (float)enumerator4;
				num3 = unchecked((nint)null);
				ex6 = (NullReferenceException)(&enumerator2);
				flag3 = true;
				entrails2 = this;
				goto IL_0493;
			}
		}
		ex6 = new NullReferenceException();
		obj6 = obj;
		entrails2 = this;
		goto IL_0493;
		IL_0493:
		// not recovered: Method not found @186C100
		goto IL_04a2;
		IL_04b1:
		OutOfMemoryException ex7 = default;
		object obj7 = default;
		NullReferenceException ex8 = default;
		NullReferenceException ex10 = default;
		while (true)
		{
			// not recovered: Method not found @1924FDC
			if (num3 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj6 = (_0024mizpJo)1;
				entrails2 = entrails;
			}
			else
			{
				bool flag5 = num3 != 1;
				ex5 = ex7;
				if (flag5)
				{
					goto IL_0733;
				}
				// not recovered: Method not found @3AE3D70
				entrails2 = (Entrails)obj7;
				// not recovered: Method not found @3AE3D80
				entrails = (Entrails)obj7;
			}
			// not recovered: Method not found @277284C
			bool flag3 = (object)entrails2 == null;
			num3 = unchecked((nint)null);
			ex6 = ex8;
			if (flag3)
			{
				break;
			}
			OutOfMemoryException ex9 = new OutOfMemoryException();
			num3 = unchecked((nint)null);
			ex5 = ex9;
			goto IL_0733;
			IL_0733:
			// not recovered: Method not found @15D4A5C
			ex8 = ex10;
		}
		if (obj6 == null)
		{
			return;
		}
		goto IL_0493;
		IL_04a2:
		// not recovered: Method not found @15D4904
		// not recovered: Method not found @15D4A5C
		NullReferenceException ex11 = default;
		ex8 = ex11;
		OutOfMemoryException ex12 = default;
		ex5 = ex12;
		goto IL_04b1;
	}

	[Token(Token = "0x6000C47")]
	[Address(RVA = "0x19A0B00", Offset = "0x199CB00", Length = "0x128")]
	private static bool Awake(_0024mizpJo _1, float _2)
	{
		float num6;
		if (_1 != null && _1._0024EXsvYd != null)
		{
			System.__Canon _Canon = ((List<System.__Canon>)(object)_1._0024EXsvYd)[0];
			if (_Canon != null)
			{
				// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+10]
				if (!(UnityEngine.Object)0)
				{
					return false;
				}
				// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+10]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+18]
					Vector3 vector = ((Transform)num).TransformPoint((Vector3)0);
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+18]
					object obj = 0 - _1._0024QHiyYb;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+1C]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$mizpJo)+40]
					object obj2 = num2 - 0;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+20]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$mizpJo)+44]
					object obj3 = num3 - 0;
					object obj4 = obj * obj;
					object obj5 = obj2 * obj2;
					object obj6 = obj4 + obj5;
					object obj7 = obj3 * obj3;
					object obj8 = obj6 + obj7;
					// not recovered: Unmanaged memory load: [A1DA4C]
					if ((nint)obj8 <= 0)
					{
						// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+4C]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+50]
						object obj9 = num4 + 0;
						double num5 = (double)obj9 + 1.5;
						if (!(num5 > (double)_2))
						{
							num6 = _1._0024tDqxfu;
							goto IL_0275;
						}
					}
					_1._0024tDqxfu = _2;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+18]
					_1._0024QHiyYb = (Vector3)0;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+1C]
					_ = 0;
					// not recovered: Unmanaged memory load: [v50 @ X0_v5 (System.__Canon)+20]
					_ = 0;
					num6 = _2;
					goto IL_0275;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0275:
		float num7 = _2 - num6;
		float num8 = num7 - 1.5f;
		return num8 < 0f;
	}

	[Token(Token = "0x6000C48")]
	[Address(RVA = "0x19A0C28", Offset = "0x199CC28", Length = "0xCB0")]
	private static void _0024eyLNwS(_0024alGQRu _1, float _2)
	{
		if (_1 != null)
		{
			if (!_1._0024iBejrK)
			{
				return;
			}
			if ((object)_1._0024iBejrK != null)
			{
				Vector3 vector = _1._0024iBejrK.TransformPoint(_1._0024chFhlh);
				if ((object)_1._0024iBejrK != null)
				{
					Vector3 vector2 = _1._0024iBejrK.TransformDirection(_1._0024qTuwsN);
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj = 0;
					bool flag = _1._0024PmJyKj < _2;
					object obj2 = !flag;
					float num = _1._0024PmJyKj - _2;
					bool flag2 = num == 0f;
					object obj3 = !flag2;
					object obj4 = obj2 & obj3;
					// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+20]
					object obj5 = 0;
					if (obj4 == null)
					{
						object obj6 = obj;
						float num2 = _2;
						// not recovered: Unmanaged memory load: [A1DC98]
						float num3 = num2 + 0f;
						_1._0024PmJyKj = num3;
						// not recovered: Unmanaged memory load: [v1026 @ X8_v96+98]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v1032 @ X8_v97+18]
						nint num4 = 0;
						// not recovered: Unmanaged memory load: [A1DDC8]
						object obj8 = num4 * 0;
						Vector3 origin = _1._0024chFhlh + obj8;
						// not recovered: Unmanaged memory load: [v1032 @ X8_v97+24]
						float num7;
						if (Physics.Raycast(origin, (Vector3)0, out var _, 3f, 1, QueryTriggerInteraction.Ignore))
						{
							float num5 = _1._0024IiYtCu;
							// not recovered: Unmanaged memory load: [A1DF48]
							float num6 = num5 * 0f;
							object obj9 = default;
							num7 = (float)obj9 + num6;
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DB20]
							num7 = 0f;
						}
						_1._0024bANlQB = num7;
						// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+20]
						obj5 = 0;
					}
					float num8 = _2 - _1._0024iGPSSH;
					float num9 = num8 / _1._0024ExqZYm;
					bool flag3 = num9 < 0f;
					double num10 = 0.0;
					if (!flag3)
					{
						bool flag4 = !((double)num9 > 1.0);
						num10 = num9;
						if (!flag4)
						{
							num10 = 1.0;
						}
					}
					double num11 = num10 + num10;
					double num12 = num10 * num10;
					double num13 = 3.0 - num11;
					double num14 = num12 * num13;
					double num15 = num14 * 10.0;
					// not recovered: Unmanaged memory load: [A1DB10]
					double num16;
					if (num15 < 0.0)
					{
						// not recovered: Unmanaged memory load: [A1DB10]
						num16 = 0.0;
					}
					else
					{
						num16 = num15;
					}
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					double num17 = (double)_1._0024StjAth / 10.0;
					double num18 = 11.0 - num15;
					double num19 = num18 - 10.0;
					bool flag5 = num19 < 0.0;
					object obj10 = num18 ^ 0xA;
					object obj11 = num18 ^ num19;
					object obj12 = obj10 & obj11;
					bool flag6 = (nint)obj12 < 0;
					bool flag7 = flag5 == flag6;
					object obj13 = !flag7;
					if ((int)(~obj13) != 0)
					{
						num18 = 10.0;
					}
					object obj14 = ~num18;
					object obj15 = num18 & obj14;
					double num20 = 10.0 - (double)obj15;
					double num21 = num16 - num20;
					bool flag8 = num21 < 0.0;
					double num22 = 0.0;
					if (!flag8)
					{
						bool flag9 = !(num21 > 1.0);
						num22 = num21;
						if (!flag9)
						{
							num22 = 1.0;
						}
					}
					// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
					float num23 = 0f * _1._0024IiYtCu;
					object obj17 = default;
					object obj16 = _1._0024qTuwsN * obj17;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj18 = obj16 * _1._0024qTuwsN;
					float num24 = num23;
					// not recovered: Unmanaged memory load: [A1DD40]
					float num25 = num24 * 0f;
					float num26 = (float)obj5 - num25;
					double num27 = num17 * num22;
					object obj19 = _1._0024chFhlh + obj18;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					int num28 = obj15 + 1;
					object obj20 = obj15;
					object obj21 = 0;
					object obj22 = 0;
					object obj26 = default;
					object obj55 = default;
					object obj101 = default;
					object obj123 = default;
					object obj154 = default;
					while (true)
					{
						Vector3[] array = _1._0024cmCOSN;
						if (_1._0024cmCOSN == null)
						{
							break;
						}
						bool flag10 = (nint)obj21 < array.Length;
						object obj23 = !flag10;
						if (obj23 == null)
						{
							Vector3[] array2 = _1._0024KwOvsV;
							object obj24 = (object)_1._0024cmCOSN + obj22;
							object obj25 = _1._0024qTuwsN * obj26;
							// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
							object obj27 = 0 * obj20;
							double num29 = (double)obj25 * num27;
							// not recovered: Unmanaged memory load: [A1DFD4]
							object obj28 = obj27 * 0;
							double num30 = (double)obj19 + num29;
							float num31 = num26 - (float)obj28;
							if (_1._0024KwOvsV == null)
							{
								break;
							}
							bool flag11 = (nint)obj21 < array2.Length;
							object obj29 = !flag11;
							if (obj29 == null)
							{
								obj20--;
								object obj30 = (object)_1._0024KwOvsV + obj22;
								obj21++;
								object obj31 = obj20 + 1;
								bool flag12 = obj31 == null;
								obj22 += 12;
								object obj32 = !flag12;
								if (obj32 != null)
								{
									continue;
								}
								if ((object)_1._0024iBejrK == null)
								{
									break;
								}
								Vector3 vector3 = _1._0024iBejrK.TransformPoint(_1._0024vWSjHf);
								if ((object)_1._0024iBejrK == null)
								{
									break;
								}
								Vector3 vector4 = _1._0024iBejrK.TransformDirection(_1._0024YIxMYG);
								object obj33 = obj;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [v1268 @ X8_v23+98]
								object obj34 = 0;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+74]
								nint num32 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+74]
								object obj35 = num32 * 0;
								// not recovered: Unmanaged memory load: [v1272 @ X8_v24+24]
								double num33 = 0.0 * num30;
								// not recovered: Unmanaged memory load: [v1272 @ X8_v24+2C]
								nint num34 = 0;
								// not recovered: Unmanaged memory load: [A1D844]
								object obj36 = num34 * 0;
								double num35 = num33 * (double)num26;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [A1D934]
								object obj37 = obj36 * 0;
								double num36 = num35 * (double)num26;
								// not recovered: Unmanaged memory load: [A1D934]
								object obj38 = obj37 * 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
								nint num37 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
								object obj39 = num37 * 0;
								double num38 = num36 * num33;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
								nint num39 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
								object obj40 = num39 * 0;
								object obj41 = obj15 * 12;
								// not recovered: Unmanaged memory load: [A1DEB8]
								object obj42 = obj38 * 0;
								object obj43 = obj41 + 52;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								object obj44 = _1._0024qTuwsN * _1._0024YIxMYG;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+28]
								nint num40 = 0;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+74]
								object obj45 = num40 * 0;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								object obj46 = _1._0024YIxMYG * _1._0024YIxMYG;
								object obj47 = obj44 + obj45;
								object obj48 = obj46 + obj35;
								object obj49 = obj40 + obj48;
								object obj50 = obj39 + obj47;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								object obj51 = obj50 / obj49;
								object obj52 = _1._0024YIxMYG * obj17;
								// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
								object obj53 = 0 * obj51;
								// not recovered: Unmanaged memory load: [A1DF48]
								object obj54 = obj55 * 0;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Unmanaged memory load: [3CD4860]
								object obj56 = 0;
								int num41 = num28;
								object obj57 = obj53;
								while (true)
								{
									Vector3[] array3 = _1._0024KwOvsV;
									if (_1._0024KwOvsV == null)
									{
										break;
									}
									bool flag13 = num41 < array3.Length;
									object obj58 = !flag13;
									if (obj58 == null)
									{
										Vector3[] array4 = _1._0024cmCOSN;
										if (_1._0024cmCOSN == null)
										{
											break;
										}
										bool flag14 = num41 < array4.Length;
										object obj59 = !flag14;
										if (obj59 == null)
										{
											object obj60 = (object)_1._0024KwOvsV + obj43;
											object obj61 = (object)_1._0024cmCOSN + obj43;
											// not recovered: Unmanaged memory load: [v1333 @ X8_v34-8]
											nint num42 = 0;
											// not recovered: Unmanaged memory load: [v321 @ X9_v20-8]
											object obj62 = num42 - 0;
											object obj63 = obj60 - obj61;
											object obj64 = obj62 * _1._0024vWSjHf;
											// not recovered: Unmanaged memory load: [A1DF5C]
											object obj65 = obj63 * 0;
											object obj66 = obj64 * obj64;
											object obj67 = obj65 * obj65;
											// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
											object obj68 = obj67 + obj66;
											// not recovered: Unmanaged memory load: [A1D8C8]
											if ((nint)obj68 > 0)
											{
												// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
												// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
												object obj69 = obj64 / obj67;
												object obj70 = obj65;
												// not recovered: Unmanaged memory load: [A1D8C8]
												object obj71 = obj70 / 0;
												// not recovered: Unmanaged memory load: [A1D8C8]
												obj64 = obj69 * 0;
												// not recovered: Unmanaged memory load: [A1DD50]
												obj65 = obj71 * 0;
											}
											Vector3[] array5 = _1._0024KwOvsV;
											if (_1._0024KwOvsV == null)
											{
												break;
											}
											bool flag15 = num41 < array5.Length;
											object obj72 = !flag15;
											if (obj72 == null)
											{
												Vector3[] array6 = _1._0024cmCOSN;
												if (_1._0024cmCOSN == null)
												{
													break;
												}
												bool flag16 = num41 < array6.Length;
												object obj73 = !flag16;
												if (obj73 == null)
												{
													object obj74 = (object)_1._0024KwOvsV + obj43;
													object obj75 = (object)_1._0024cmCOSN + obj43;
													// not recovered: Unmanaged memory load: [v1371 @ X8_v37-8]
													_ = 0;
													obj75 = obj74;
													Vector3[] array7 = _1._0024KwOvsV;
													if (_1._0024KwOvsV == null)
													{
														break;
													}
													bool flag17 = num41 < array7.Length;
													object obj76 = !flag17;
													if (obj76 == null)
													{
														object obj77 = (object)_1._0024KwOvsV + obj43;
														double num43 = num38 + (double)obj64;
														object obj78 = obj42 + obj65;
														double num44 = num43;
														// not recovered: Unmanaged memory load: [v1375 @ X8_v39-8]
														double num45 = num44 + 0.0;
														object obj79 = obj78 + obj77;
														obj77 = obj79;
														Vector3[] array8 = _1._0024KwOvsV;
														if (_1._0024KwOvsV == null)
														{
															break;
														}
														bool flag18 = num41 < array8.Length;
														object obj80 = !flag18;
														if (obj80 == null)
														{
															object obj81 = obj;
															// not recovered: Unmanaged memory load: [v1379 @ X9_v26+98]
															object obj82 = 0;
															Vector3 vector5 = _1._0024YIxMYG;
															// not recovered: Unmanaged memory load: [v1382 @ X9_v27+18]
															object obj83 = vector5 * 0;
															// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+74]
															nint num46 = 0;
															// not recovered: Unmanaged memory load: [v1382 @ X9_v27+1C]
															object obj84 = num46 * 0;
															object obj85 = obj83 + obj84;
															// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
															nint num47 = 0;
															// not recovered: Unmanaged memory load: [v1382 @ X9_v27+20]
															object obj86 = num47 * 0;
															object obj87 = obj86 + obj85;
															// not recovered: Unmanaged memory load: [A1DB10]
															if ((nint)obj87 > 0)
															{
																object obj88 = obj56;
																object obj89 = (object)_1._0024KwOvsV + obj43;
																// not recovered: Unmanaged memory load: [v1403 @ X9_v57+98]
																object obj90 = 0;
																// not recovered: Unmanaged memory load: [v124 @ X22_v6-8]
																object obj91 = 0 - _1._0024vWSjHf;
																object obj92 = obj89;
																// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+6C]
																object obj93 = obj92 - 0;
																if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj49) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj90))
																{
																	object obj94 = _1._0024YIxMYG * obj91;
																	// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+74]
																	object obj95 = 0 * obj17;
																	object obj96 = obj94 + obj95;
																	// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
																	object obj97 = 0 * obj93;
																	object obj98 = obj97 + obj96;
																	object obj99 = obj98 / obj49;
																	object obj100 = _1._0024YIxMYG * obj101;
																	// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+78]
																	object obj102 = 0 * obj99;
																	obj91 -= obj100;
																	obj93 -= obj102;
																}
																object obj103 = obj91 * obj91;
																object obj104 = obj93 * obj93;
																// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
																object obj105 = obj103 + obj104;
																// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																// not recovered: Unmanaged memory load: [A1DF8C]
																object obj106;
																object obj108;
																if ((nint)obj105 > 0)
																{
																	// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																	obj106 = obj93 / obj105;
																	object obj107 = obj91;
																	// not recovered: Unmanaged memory load: [A1DF8C]
																	obj108 = obj107 / 0;
																}
																else
																{
																	object obj109 = obj;
																	// not recovered: Unmanaged memory load: [v1549 @ X8_v90+98]
																	object obj110 = 0;
																	obj108 = obj110;
																	// not recovered: Unmanaged memory load: [v1550 @ X8_v91+8]
																	obj106 = 0;
																}
																object obj111 = obj56;
																// not recovered: Unmanaged memory load: [v1584 @ X8_v83+98]
																object obj112 = 0;
																object obj113 = ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj49) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj112)) ? obj53 : ((object)0));
																// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																obj57 = obj54 * obj87;
																// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
																object obj114 = obj108 * 0;
																// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
																object obj115 = obj52 & obj53;
																object obj116 = obj106;
																// not recovered: Unmanaged memory load: [A1D90C]
																object obj117 = obj116 * 0;
																object obj118 = _1._0024qTuwsN - obj115;
																// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
																object obj119 = 0 - obj113;
																object obj120 = obj114 + obj118;
																object obj121 = obj117 + obj119;
																object obj122 = obj120 * obj123;
																object obj124 = obj57 * obj121;
																// not recovered: Unmanaged memory load: [v124 @ X22_v6-8]
																object obj125 = 0 + obj122;
																object obj126 = obj89 + obj124;
																obj89 = obj126;
															}
															obj43 += 12;
															num41++;
															if ((nint)obj43 != 184)
															{
																continue;
															}
															Vector3[] array9 = _1._0024KwOvsV;
															if (_1._0024KwOvsV == null)
															{
																break;
															}
															bool flag19 = num28 < array9.Length;
															object obj127 = !flag19;
															if (obj127 == null)
															{
																object obj128 = num28 * 12;
																object obj129 = (object)_1._0024KwOvsV + obj128;
																float num48 = _1._0024IiYtCu;
																// not recovered: Unmanaged memory load: [A1DD40]
																float num49 = num48 * 0f;
																// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																double num50 = num27 + (double)num49;
																object obj130 = _1._0024qTuwsN * obj101;
																// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
																double num51 = 0.0 * num50;
																object obj131 = obj19 + obj130;
																double num52 = (double)num26 + num51;
																// not recovered: Unmanaged memory load: [v1516 @ X8_v43+20]
																object obj132 = obj131 - 0;
																double num53 = num52;
																// not recovered: Unmanaged memory load: [v1516 @ X8_v43+28]
																double num54 = num53 - 0.0;
																object obj133 = obj132 * obj57;
																// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																double num55 = num54;
																// not recovered: Unmanaged memory load: [A1DC98]
																double num56 = num55 * 0.0;
																object obj134 = obj15 + obj15;
																// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
																nint num57 = 0;
																// not recovered: Unmanaged memory load: [A1DF8C]
																object obj135 = num57 * 0;
																// not recovered: Unmanaged memory load: [v1516 @ X8_v43+20]
																object obj136 = 0 + obj133;
																object obj137 = obj134 << 2;
																// not recovered: Unmanaged memory load: [v1516 @ X8_v43+28]
																double num58 = 0.0 + num56;
																double num59 = num17;
																// not recovered: Unmanaged memory load: [A1DD40]
																double num60 = num59 * 0.0;
																object obj138 = 0;
																object obj139 = 0;
																while (true)
																{
																	object obj140 = 0;
																	object obj141 = obj15;
																	while (true)
																	{
																		bool flag20 = obj140 == null;
																		object obj142 = !flag20;
																		double num61 = num17;
																		if (obj142 == null)
																		{
																			float num62 = _1._0024IiYtCu;
																			// not recovered: Unmanaged memory load: [A1DD40]
																			float num63 = num62 * 0f;
																			num61 = num27 + (double)num63;
																		}
																		Vector3[] array10 = _1._0024KwOvsV;
																		if (_1._0024KwOvsV == null)
																		{
																			break;
																		}
																		object obj143 = obj141 + 1;
																		bool flag21 = (nint)obj143 < array10.Length;
																		object obj144 = !flag21;
																		if (obj144 == null)
																		{
																			object obj145 = (object)_1._0024KwOvsV + obj137;
																			object obj146 = obj145 + obj140;
																			// not recovered: Unmanaged memory load: [v1634 @ X8_v48+2C]
																			nint num64 = 0;
																			// not recovered: Unmanaged memory load: [v1634 @ X8_v48+20]
																			object obj147 = num64 - 0;
																			// not recovered: Unmanaged memory load: [v1634 @ X8_v48+34]
																			nint num65 = 0;
																			// not recovered: Unmanaged memory load: [v1634 @ X8_v48+28]
																			object obj148 = num65 - 0;
																			Vector3[] array11 = _1._0024KwOvsV;
																			object obj149 = obj147 * obj147;
																			object obj150 = obj148 * obj148;
																			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
																			object obj151 = obj149 + obj150;
																			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																			// not recovered: Unmanaged memory load: [A1DF8C]
																			object obj152;
																			if ((nint)obj151 < 0)
																			{
																				// not recovered: Unmanaged memory load: [A1DF8C]
																				obj152 = 0;
																			}
																			else
																			{
																				obj152 = obj151;
																			}
																			// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
																			// not recovered: Unmanaged memory load: [A1DF8C]
																			if ((nint)obj151 < 0)
																			{
																				obj148 = obj135;
																			}
																			double num66 = (double)obj152 - num61;
																			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
																			double num67 = num66 / (double)obj152;
																			// not recovered: Not implemented instruction: "Instruction BIT not yet implemented."
																			object obj153 = obj147 * obj154;
																			double num68 = (double)obj148 * num67;
																			if (obj140 != null)
																			{
																				if (array11 == null)
																				{
																					break;
																				}
																				bool flag22 = (nint)obj141 < array11.Length;
																				object obj155 = !flag22;
																				if (obj155 != null)
																				{
																					goto IL_16a6;
																				}
																				object obj156 = (object)array11 + obj137;
																				object obj157 = obj156 + obj140;
																				obj153 *= 63;
																				num68 *= 0.5;
																				object obj158 = obj153;
																				// not recovered: Unmanaged memory load: [v1684 @ X8_v77+20]
																				object obj159 = obj158 + 0;
																				double num69 = num68;
																				// not recovered: Unmanaged memory load: [v1684 @ X8_v77+28]
																				double num70 = num69 + 0.0;
																				array11 = _1._0024KwOvsV;
																			}
																			if (array11 == null)
																			{
																				break;
																			}
																			bool flag23 = (nint)obj143 < array11.Length;
																			object obj160 = !flag23;
																			if (obj160 == null)
																			{
																				object obj161 = obj137 + obj140;
																				obj140 += 12;
																				obj141++;
																				object obj162 = (object)array11 + obj161;
																				object obj163 = obj137 + obj140;
																				// not recovered: Unmanaged memory load: [v1613 @ X8_v52+2C]
																				object obj164 = 0 - obj153;
																				// not recovered: Unmanaged memory load: [v1613 @ X8_v52+34]
																				double num71 = 0.0 - num68;
																				if ((nint)obj163 != 132)
																				{
																					continue;
																				}
																				goto IL_12f8;
																			}
																		}
																		goto IL_16a6;
																	}
																	break;
																	IL_1646:
																	int num72 = num28;
																	do
																	{
																		bool flag24 = obj138 == null;
																		object obj165 = !flag24;
																		if (obj165 == null)
																		{
																			obj138 = 1;
																		}
																		_0024QXPqKD(_1, num72, _1._0024vWSjHf, _1._0024YIxMYG);
																		num72++;
																	}
																	while (num72 != 12);
																	obj139++;
																	if ((nint)obj139 == 7)
																	{
																		return;
																	}
																	continue;
																	IL_12f8:
																	bool flag25 = (nint)obj15 < 9;
																	object obj166 = !flag25;
																	object obj167 = obj15 - 9;
																	bool flag26 = obj167 == null;
																	object obj168 = !flag26;
																	object obj169 = obj166 & obj168;
																	if (obj169 == null)
																	{
																		object obj170 = 0;
																		object obj171 = obj15;
																		while (true)
																		{
																			Vector3[] array12 = _1._0024KwOvsV;
																			if (_1._0024KwOvsV == null)
																			{
																				break;
																			}
																			object obj172 = obj171 + 2;
																			bool flag27 = (nint)obj172 < array12.Length;
																			object obj173 = !flag27;
																			if (obj173 == null)
																			{
																				object obj174 = (object)_1._0024KwOvsV + obj137;
																				object obj175 = obj174 + obj170;
																				bool flag28 = obj170 == null;
																				object obj176 = !flag28;
																				double num73 = num60;
																				if (obj176 == null)
																				{
																					float num74 = _1._0024IiYtCu;
																					// not recovered: Unmanaged memory load: [A1DD40]
																					float num75 = num74 * 0f;
																					double num76 = num27 + (double)num75;
																					double num77 = num17 + num76;
																					double num78 = num77;
																					// not recovered: Unmanaged memory load: [A1D710]
																					num73 = num78 * 0.0;
																				}
																				// not recovered: Unmanaged memory load: [v1787 @ X8_v62+38]
																				nint num79 = 0;
																				// not recovered: Unmanaged memory load: [v1787 @ X8_v62+20]
																				object obj177 = num79 - 0;
																				// not recovered: Unmanaged memory load: [v1787 @ X8_v62+40]
																				nint num80 = 0;
																				// not recovered: Unmanaged memory load: [v1787 @ X8_v62+28]
																				object obj178 = num80 - 0;
																				object obj179 = obj177 * obj177;
																				object obj180 = obj178 * obj178;
																				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
																				object obj181 = obj179 + obj180;
																				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
																				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj181) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num73))
																				{
																					// not recovered: Unmanaged memory load: [A1DF14]
																					object obj183;
																					double num82;
																					if ((nint)obj181 < 0)
																					{
																						object obj182 = _1._0024qTuwsN * obj101;
																						// not recovered: Unmanaged memory load: [_1 @ X0 (Entrails+$alGQRu)+2C]
																						double num81 = 0.0 * num73;
																						obj183 = obj182 * 63;
																						num82 = num81 * 0.5;
																					}
																					else
																					{
																						double num83 = num73 - (double)obj181;
																						double num84 = num83 / (double)obj181;
																						double num85 = num84 * 0.5;
																						obj183 = obj177 * obj154;
																						num82 = (double)obj178 * num85;
																					}
																					Vector3[] array13 = _1._0024KwOvsV;
																					bool flag29 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj171) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
																					object obj184 = !flag29;
																					object obj185 = obj171 - obj15;
																					bool flag30 = obj185 == null;
																					object obj186 = ~obj184;
																					object obj187 = obj186 | flag30;
																					if (obj187 == null)
																					{
																						if (_1._0024KwOvsV == null)
																						{
																							break;
																						}
																						bool flag31 = (nint)obj171 < array13.Length;
																						object obj188 = !flag31;
																						if (obj188 != null)
																						{
																							goto IL_16a6;
																						}
																						object obj189 = (object)_1._0024KwOvsV + obj137;
																						object obj190 = obj189 + obj170;
																						// not recovered: Unmanaged memory load: [v1883 @ X8_v73+20]
																						object obj191 = 0 - obj183;
																						// not recovered: Unmanaged memory load: [v1883 @ X8_v73+28]
																						double num86 = 0.0 - num82;
																						array13 = _1._0024KwOvsV;
																					}
																					if (array13 == null)
																					{
																						break;
																					}
																					bool flag32 = (nint)obj172 < array13.Length;
																					object obj192 = !flag32;
																					if (obj192 != null)
																					{
																						goto IL_16a6;
																					}
																					object obj193 = (object)array13 + obj137;
																					object obj194 = obj193 + obj170;
																					object obj195 = obj183;
																					// not recovered: Unmanaged memory load: [v1858 @ X8_v71+38]
																					object obj196 = obj195 + 0;
																					double num87 = num82;
																					// not recovered: Unmanaged memory load: [v1858 @ X8_v71+40]
																					double num88 = num87 + 0.0;
																				}
																				obj170 += 12;
																				obj171++;
																				object obj197 = obj137 + obj170;
																				if ((nint)obj197 != 120)
																				{
																					continue;
																				}
																				goto IL_1646;
																			}
																			goto IL_16a6;
																		}
																		break;
																	}
																	goto IL_1646;
																}
																break;
															}
														}
													}
												}
											}
										}
									}
									goto IL_16a6;
								}
								break;
							}
						}
						goto IL_16a6;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_16a6;
		IL_16a6:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C49")]
	[Address(RVA = "0x19A2474", Offset = "0x199E474", Length = "0x37C")]
	private static void _0024QXPqKD(_0024alGQRu _1, int _2, Vector3 _3, Vector3 _4)
	{
		if (_1 != null)
		{
			Vector3[] array = _1._0024KwOvsV;
			if (_1._0024KwOvsV != null)
			{
				bool flag = array.Length < _2;
				object obj = !flag;
				object obj2 = array.Length - _2;
				bool flag2 = obj2 == null;
				object obj3 = ~obj;
				object obj4 = obj3 | flag2;
				if (obj4 != null)
				{
					goto IL_08cf;
				}
				object obj5 = _2 * 12;
				object obj6 = (object)_1._0024KwOvsV + obj5;
				// not recovered: Unmanaged memory load: [v332 @ X8_v4+20]
				object obj7 = 0 - _3;
				// not recovered: Unmanaged memory load: [v332 @ X8_v4+28]
				object obj9 = default;
				object obj8 = 0 - obj9;
				Vector3 vector = default;
				object obj10 = vector * obj7;
				object obj12 = default;
				object obj13 = default;
				object obj11 = obj12 * obj13;
				object obj15 = default;
				object obj14 = obj15 * obj8;
				object obj16 = obj10 + obj11;
				object obj17 = obj14 + obj16;
				float num = (float)obj17 - _1._0024IiYtCu;
				// not recovered: Unmanaged memory load: [A1DA04]
				if (num > 0f && num < 0f)
				{
					object obj19 = default;
					object obj18 = vector * obj19;
					object obj20 = obj15 * obj17;
					object obj21 = obj7 - obj18;
					object obj22 = obj8 - obj20;
					object obj23 = obj22 * obj22;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					float num2 = _1._0024IiYtCu + _1._0024vuPtSO;
					float num3 = num2 - (float)obj23;
					if (num3 > 0f)
					{
						object obj24 = 0f - num;
						Vector3[] array2 = _1._0024KwOvsV;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24))
						{
							if (_1._0024KwOvsV == null)
							{
								goto IL_08c1;
							}
							bool flag3 = array2.Length < _2;
							object obj25 = !flag3;
							object obj26 = array2.Length - _2;
							bool flag4 = obj26 == null;
							object obj27 = ~obj25;
							object obj28 = obj27 | flag4;
							if (obj28 != null)
							{
								goto IL_08cf;
							}
							object obj29 = _2 * 12;
							object obj30 = (object)_1._0024KwOvsV + obj29;
							object obj31 = obj30 + 32;
							// not recovered: Unmanaged memory load: [A1DF8C]
							object obj32;
							object obj33;
							if ((nint)obj23 > 0)
							{
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								obj32 = obj22 / obj23;
								// not recovered: Unmanaged memory load: [A1DF8C]
								obj33 = obj21 / 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj34 = 0;
								object obj35 = obj34;
								// not recovered: Unmanaged memory load: [v618 @ X8_v30+98]
								object obj36 = 0;
								obj33 = obj36;
								// not recovered: Unmanaged memory load: [v619 @ X8_v31+8]
								obj32 = 0;
							}
							object obj38 = default;
							object obj37 = obj33 * obj38;
							float num4 = num3 * (float)obj32;
							object obj39 = obj31 + obj37;
							// not recovered: Unmanaged memory load: [v536 @ X24_v7+8]
							float num5 = 0f + num4;
							obj31 = obj39;
						}
						else
						{
							if (_1._0024KwOvsV == null)
							{
								goto IL_08c1;
							}
							bool flag5 = array2.Length < _2;
							object obj40 = !flag5;
							object obj41 = array2.Length - _2;
							bool flag6 = obj41 == null;
							object obj42 = ~obj40;
							object obj43 = obj42 | flag6;
							if (obj43 != null)
							{
								goto IL_08cf;
							}
							object obj45 = default;
							object obj44 = vector * obj45;
							float num6 = (float)obj15 * num;
							object obj46 = _2 * 12;
							object obj47 = (object)_1._0024KwOvsV + obj46;
							// not recovered: Unmanaged memory load: [v546 @ X8_v22+20]
							object obj48 = 0 - obj44;
							// not recovered: Unmanaged memory load: [v546 @ X8_v22+28]
							float num7 = 0f - num6;
						}
						Vector3[] array3 = _1._0024cmCOSN;
						if (_1._0024cmCOSN == null)
						{
							goto IL_08c1;
						}
						bool flag7 = array3.Length < _2;
						object obj49 = !flag7;
						object obj50 = array3.Length - _2;
						bool flag8 = obj50 == null;
						object obj51 = ~obj49;
						object obj52 = obj51 | flag8;
						if (obj52 == null)
						{
							Vector3[] array4 = _1._0024KwOvsV;
							if (_1._0024KwOvsV == null)
							{
								goto IL_08c1;
							}
							bool flag9 = array4.Length < _2;
							object obj53 = !flag9;
							object obj54 = array4.Length - _2;
							bool flag10 = obj54 == null;
							object obj55 = ~obj53;
							object obj56 = obj55 | flag10;
							if (obj56 == null)
							{
								object obj57 = _2 * 12;
								object obj58 = (object)_1._0024cmCOSN + obj57;
								object obj59 = _2 * 12;
								object obj60 = (object)_1._0024KwOvsV + obj59;
								object obj61 = obj58 + 32;
								// not recovered: Unmanaged memory load: [v497 @ X9_v16+20]
								object obj62 = 0 - obj61;
								// not recovered: Unmanaged memory load: [v497 @ X9_v16+28]
								nint num8 = 0;
								// not recovered: Unmanaged memory load: [v499 @ X8_v21+8]
								object obj63 = num8 - 0;
								object obj64 = obj62 * 0;
								double num9 = (double)obj63 * 0.25;
								object obj65 = obj61 + obj64;
								// not recovered: Unmanaged memory load: [v499 @ X8_v21+8]
								double num10 = 0.0 + num9;
								obj61 = obj65;
								goto IL_08ef;
							}
						}
						goto IL_08cf;
					}
				}
				goto IL_08ef;
			}
		}
		goto IL_08c1;
		IL_08c1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08cf;
		IL_08ef:
		Vector3[] array5 = _1._0024KwOvsV;
		if (_1._0024KwOvsV == null)
		{
			goto IL_08c1;
		}
		bool flag11 = array5.Length < _2;
		object obj66 = !flag11;
		object obj67 = array5.Length - _2;
		bool flag12 = obj67 == null;
		object obj68 = ~obj66;
		object obj69 = obj68 | flag12;
		if (obj69 == null)
		{
			object obj70 = _2 * 12;
			object obj71 = (object)_1._0024KwOvsV + obj70;
			object obj72 = obj71 + 36;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj72) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)_1._0024bANlQB))
			{
				return;
			}
			obj72 = _1._0024bANlQB;
			Vector3[] array6 = _1._0024cmCOSN;
			if (_1._0024cmCOSN == null)
			{
				goto IL_08c1;
			}
			bool flag13 = array6.Length < _2;
			object obj73 = !flag13;
			object obj74 = array6.Length - _2;
			bool flag14 = obj74 == null;
			object obj75 = ~obj73;
			object obj76 = obj75 | flag14;
			if (obj76 == null)
			{
				Vector3[] array7 = _1._0024KwOvsV;
				if (_1._0024KwOvsV == null)
				{
					goto IL_08c1;
				}
				bool flag15 = array7.Length < _2;
				object obj77 = !flag15;
				object obj78 = array7.Length - _2;
				bool flag16 = obj78 == null;
				object obj79 = ~obj77;
				object obj80 = obj79 | flag16;
				if (obj80 == null)
				{
					object obj81 = _2 * 12;
					object obj82 = (object)_1._0024cmCOSN + obj81;
					object obj83 = _2 * 12;
					object obj84 = (object)_1._0024KwOvsV + obj83;
					object obj85 = obj82 + 32;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Unmanaged memory load: [v606 @ X9_v11+20]
					object obj86 = 0 - obj85;
					// not recovered: Unmanaged memory load: [v606 @ X9_v11+28]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [v524 @ X8_v16+8]
					object obj87 = num11 - 0;
					object obj88 = obj86 * 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					object obj89 = obj87 * 0;
					object obj90 = obj85 + obj88;
					// not recovered: Unmanaged memory load: [v524 @ X8_v16+8]
					object obj91 = 0 + obj89;
					obj85 = obj90;
					return;
				}
			}
		}
		goto IL_08cf;
		IL_08cf:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C4A")]
	[Address(RVA = "0x19A18D8", Offset = "0x199D8D8", Length = "0xC4")]
	private static void _0024ZpljxV(Transform _1)
	{
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v18 @ X8_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v19 @ X9_v3+98]
		object obj6 = 0;
		_1.SetPositionAndRotation((Vector3)obj6, (Quaternion)obj5);
		Vector3 lossyScale = _1.lossyScale;
		double num = (double)obj6 + -1.0;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (!(num < 0.0))
		{
			Vector3 localScale = _1.localScale;
			Vector3 localScale2 = (Vector3)(num / obj6);
			_1.localScale = localScale2;
		}
	}

	[Token(Token = "0x6000C4B")]
	[Address(RVA = "0x199F8CC", Offset = "0x199B8CC", Length = "0xB98")]
	private unsafe void _0024qLWGcg(_0024mizpJo _1)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v4+14]
		double num = 0.0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v4+C]
		double num2 = 0.0;
		GoreChoice goreChoice = GoreChoice._0024ZMneaX;
		Vector3 vector = (Vector3)obj;
		// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+DC]
		Vector3 vector2 = (Vector3)0;
		bool flag = goreChoice;
		bool flag2 = _1 == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3[] array = null;
		Vector3[] array5;
		if (!flag2)
		{
			bool flag3 = _1._0024EXsvYd == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			array = null;
			if (!flag3)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [v78 @ X8_v4+C]
				double num4 = default;
				double num3 = 0.0 * num4;
				// not recovered: Unmanaged memory load: [v78 @ X8_v4+14]
				double num5 = 0.0;
				// not recovered: Unmanaged memory load: [A1DFEC]
				double num6 = num5 * 0.0;
				// not recovered: Unmanaged memory load: [v78 @ X8_v4+14]
				double num7 = 0.0;
				// not recovered: Unmanaged memory load: [A1DFEC]
				double num8 = num7 * 0.0;
				double num9 = 0.0 - num8;
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1._0024EXsvYd).GetEnumerator();
				// not recovered: Unmanaged memory load: [A1DAC0]
				double num10 = 0.0;
				bool flag4 = !flag;
				object obj5 = !flag4;
				object obj6 = ~obj5;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [A1DF3C]
					double num11 = 0.0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [A1DAC0]
					double num11 = 0.0;
				}
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [3CD47E8]
				object obj7 = 0;
				Vector3[] array3 = default;
				Vector3[] array2 = array3;
				double num12 = num6;
				// not recovered: Unmanaged memory load: [A1DF3C]
				double num13 = 0.0;
				// not recovered: Unmanaged memory load: [A1E038]
				num4 = 0.0;
				vector2 = (Vector3)1050253722;
				vector = (Vector3)10608640;
				object obj12 = default;
				object obj15 = default;
				object obj45 = default;
				object obj48 = default;
				object obj68 = default;
				object obj69 = default;
				object obj70 = default;
				object obj71 = default;
				object obj81 = default;
				object obj82 = default;
				object obj86 = default;
				object obj47 = default;
				object obj37 = default;
				double num31 = default;
				object obj95 = default;
				List<System.__Canon>.Enumerator enumerator3 = default;
				while (enumerator.MoveNext())
				{
					bool flag5 = array3 == null;
					array = null;
					if (flag5)
					{
						goto IL_15d0;
					}
					// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
					vector = (Vector3)0;
					// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
					bool flag6 = (nint)0 == 0;
					array = null;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
						vector2 = (Vector3)0;
						// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
						bool flag7 = (nint)0 < (nint)11;
						object obj8 = !flag7;
						// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
						object obj9 = -11;
						bool flag8 = obj9 == null;
						object obj10 = ~obj8;
						object obj11 = obj10 | flag8;
						obj12 = obj12;
						array = null;
						if (obj11 == null)
						{
							object obj13 = obj2;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+A4]
							num2 = 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+20]
							double num14 = 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+A8]
							double num15 = 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+24]
							num = 0.0;
							// not recovered: Unmanaged memory load: [v765 @ X9_v16+98]
							object obj14 = 0;
							// not recovered: Unmanaged memory load: [v765 @ X9_v16+98]
							array2 = (Vector3[])((nint)0 + (nint)60);
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+4C]
							double num16 = 0.0;
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							// not recovered: Unmanaged memory load: [3F8F2A2]
							vector2 = (Vector3)0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+A8]
							double num17 = 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+24]
							double num18 = num17 - 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+A4]
							double num19 = 0.0;
							// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+20]
							double num20 = num19 - 0.0;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+50]
							double num21 = 0.0;
							// not recovered: Unmanaged memory load: [A1DE08]
							double num22 = num21 * 0.0;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+4C]
							double num23 = 0.0;
							// not recovered: Unmanaged memory load: [A1DE08]
							double num24 = num23 * 0.0;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+44]
							double num25 = 0.0 + num22;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+40]
							double num26 = 0.0 + num24;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							double num27 = num18 * num25;
							double num28 = num18 * (double)obj15;
							double num29 = num20 * num26;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+40]
							double num30 = 0.0 * num31;
							num10 = num29 - num28;
							double num32 = num27 - num30;
							double num33 = num10 * num10;
							double num34 = num32 * num32;
							// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
							num13 = num33 + num34;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							double num35 = num13;
							// not recovered: Unmanaged memory load: [A1DF8C]
							double num38;
							if (num35 > 0.0)
							{
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								double num36 = num32;
								// not recovered: Unmanaged memory load: [A1DF8C]
								double num37 = num36 / 0.0;
								num4 = num10 / num13;
								num38 = num37;
							}
							else
							{
								object obj16 = obj2;
								// not recovered: Unmanaged memory load: [v1046 @ X8_v113+98]
								object obj17 = 0;
								// not recovered: Unmanaged memory load: [v1047 @ X8_v114+8]
								num4 = 0.0;
								num38 = (double)obj17;
							}
							object obj18 = 0;
							object obj19 = 0;
							obj12 = obj12;
							// not recovered: Unmanaged memory load: [A1DF8C]
							double num39 = 0.0;
							double num40 = num4;
							// not recovered: Unmanaged memory load: [v770 @ X9_v17+50]
							double num41 = 0.0;
							array = null;
							double num52;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								vector = (Vector3)0;
								nint num42;
								float num43;
								object obj34;
								object obj35;
								if (obj19 != null)
								{
									object obj26;
									if ((nint)obj19 == 11)
									{
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
										if ((nint)0 == 0)
										{
											goto IL_1598;
										}
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										array2 = (Vector3[])0;
										object obj20 = obj19;
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										bool flag9 = (nint)obj20 < 0;
										object obj21 = !flag9;
										if (obj21 != null)
										{
											goto IL_15a6;
										}
										vector2 = (Vector3)(obj19 - 1);
										Vector3 vector3 = vector2;
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										bool flag10 = vector3 < (object)0;
										object obj22 = !flag10;
										if (obj22 != null)
										{
											goto IL_15b4;
										}
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
										object obj23 = (nint)0 + (nint)32;
										object obj24 = obj19 * 12;
										array2 = (Vector3[])(object)(obj23 + obj24);
										object obj25 = vector2 * 12;
										obj26 = obj23 + obj25;
										num42 = (nint)array2;
										// not recovered: Unmanaged memory load: [v1416 @ X10_v11 (UnityEngine.Vector3[])+4]
										num43 = 0f;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
										if ((nint)0 == 0)
										{
											goto IL_1552;
										}
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										array2 = (Vector3[])0;
										vector2 = (Vector3)(obj19 + 1);
										Vector3 vector4 = vector2;
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										bool flag11 = vector4 < (object)0;
										object obj27 = !flag11;
										if (obj27 != null)
										{
											goto IL_1560;
										}
										object obj28 = obj19 - 1;
										object obj29 = obj28;
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
										bool flag12 = (nint)obj29 < 0;
										object obj30 = !flag12;
										if (obj30 != null)
										{
											goto IL_158a;
										}
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
										object obj31 = (nint)0 + (nint)32;
										object obj32 = vector2 * 12;
										vector2 = (Vector3)(obj31 + obj32);
										object obj33 = obj28 * 12;
										obj26 = obj31 + obj33;
										num42 = (nint)vector2.x;
										num43 = vector2.y;
									}
									obj34 = obj26;
									// not recovered: Unmanaged memory load: [v1589 @ X8_v108+4]
									obj35 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
									if ((nint)0 == 0)
									{
										goto IL_156e;
									}
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
									vector2 = (Vector3)0;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
									object obj36 = 0 & 0xFFFFFFFEL;
									if (obj36 == null)
									{
										goto IL_157c;
									}
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+2C]
									num42 = 0;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+20]
									obj34 = 0;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+30]
									num43 = 0f;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+24]
									obj35 = 0;
								}
								num = (double)num42 - (double)obj34;
								num2 = (double)num43 - (double)obj35;
								double num44 = num * num;
								double num45 = num2 * num2;
								double num46 = num44 + num45;
								num14 = num46 + (double)obj37;
								double num47 = num14;
								// not recovered: Unmanaged memory load: [A1E038]
								double num50;
								if (num47 > 0.0)
								{
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									// not recovered: Unmanaged memory load: [A1E038]
									nint num48 = 0;
									// not recovered: Unmanaged memory load: [A1DF8C]
									if (num48 > 0)
									{
										double num49 = num;
										// not recovered: Unmanaged memory load: [A1E038]
										num50 = num49 / 0.0;
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										double num51 = num2;
										// not recovered: Unmanaged memory load: [A1E038]
										num52 = num51 / 0.0;
									}
									else
									{
										object obj38 = obj2;
										// not recovered: Unmanaged memory load: [v1721 @ X8_v97+98]
										object obj39 = 0;
										num50 = (double)obj39;
										// not recovered: Unmanaged memory load: [v1669 @ X8_v98+4]
										num52 = 0.0;
									}
								}
								else
								{
									object obj40 = obj2;
									// not recovered: Unmanaged memory load: [v1629 @ X8_v92+98]
									object obj41 = 0;
									// not recovered: Unmanaged memory load: [v1630 @ X8_v93+18]
									num50 = 0.0;
									// not recovered: Unmanaged memory load: [v1630 @ X8_v93+1C]
									num52 = 0.0;
								}
								double num53 = num50 * num50;
								double num54 = num52 * num52;
								// not recovered: Unmanaged memory load: [3CD4860]
								object obj42 = 0;
								double num55 = num53 + num54;
								object obj43 = obj42;
								// not recovered: Unmanaged memory load: [v1677 @ X8_v39+98]
								object obj44 = 0;
								double num56 = (double)obj37 + num55;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num56) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44))
								{
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									double num57 = num40 * (double)obj45;
									double num58 = num38 * (double)obj44;
									// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
									double num59 = num57 + num58;
									double num60 = num59 / num56;
									object obj46 = obj44 * obj47;
									double num61 = num60 * (double)obj45;
									num20 = num38 - (double)obj46;
									num31 = num40 - num61;
									obj12 = obj48;
									num40 = num31;
									num38 = num20;
								}
								object obj49 = obj7;
								double num62 = num38 * num38;
								double num63 = num40 * num40;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								double num64 = num62 + num63;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DF8C]
								if (num64 > 0.0)
								{
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									num39 = num40 / num64;
									double num65 = num38;
									// not recovered: Unmanaged memory load: [A1DF8C]
									num13 = num65 / 0.0;
								}
								else
								{
									object obj50 = obj2;
									// not recovered: Unmanaged memory load: [v1753 @ X8_v89+98]
									object obj51 = 0;
									num13 = (double)obj51;
									// not recovered: Unmanaged memory load: [v1754 @ X8_v90+8]
									num39 = 0.0;
								}
								double num66 = num13 * num13;
								double num67 = num39 * num39;
								// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
								double num68 = num66 + num67;
								bool flag13 = !(num68 < 0.5);
								num40 = num39;
								num38 = num13;
								num10 = 0.5;
								if (!flag13)
								{
									object obj52 = obj2;
									// not recovered: Unmanaged memory load: [3F8F2A2]
									vector2 = (Vector3)0;
									// not recovered: Unmanaged memory load: [v1776 @ X8_v81+98]
									object obj53 = 0;
									obj49 = obj7;
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									double num69 = num52;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+40]
									double num70 = num69 * 0.0;
									double num71 = 0.5;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+40]
									double num72 = num71 * 0.0;
									double num73 = num70 - num72;
									double num74 = num50;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+40]
									double num75 = num74 * 0.0;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+3C]
									double num76 = 0.0 * num52;
									num10 = num75 - num76;
									double num77 = num73 * num73;
									// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
									double num78 = num10 * num10;
									num13 = num78 + num77;
									// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
									double num79 = num13;
									// not recovered: Unmanaged memory load: [A1DF8C]
									double num82;
									if (num79 > 0.0)
									{
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										double num80 = num73;
										// not recovered: Unmanaged memory load: [A1DF8C]
										double num81 = num80 / 0.0;
										num82 = num10 / num13;
										num38 = num81;
									}
									else
									{
										object obj54 = obj2;
										// not recovered: Unmanaged memory load: [v1955 @ X8_v86+98]
										object obj55 = 0;
										// not recovered: Unmanaged memory load: [v1956 @ X8_v87+8]
										num82 = 0.0;
										num38 = (double)obj55;
									}
									obj37 = obj48;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+40]
									num31 = 0.0;
									// not recovered: Unmanaged memory load: [v1778 @ X8_v82+3C]
									num20 = 0.0;
									// not recovered: Unmanaged memory load: [A1DF8C]
									num39 = 0.0;
									num40 = num82;
								}
								bool flag14 = obj19 == null;
								double num83 = 0.0;
								if (!flag14)
								{
									// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+40]
									bool flag15 = (nint)0 == 0;
									object obj56 = !flag15;
									num83 = 0.0;
									if (obj56 == null)
									{
										// not recovered: Unmanaged memory load: [A1DEB8]
										num10 = 0.0;
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+48]
										double num84 = 0.0;
										// not recovered: Unmanaged memory load: [A1DEB8]
										num83 = num84 * 0.0;
									}
								}
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								vector = (Vector3)0;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								bool flag16 = (nint)0 == 0;
								num27 = num52;
								if (flag16)
								{
									goto IL_1520;
								}
								// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
								vector2 = (Vector3)0;
								object obj57 = obj19;
								// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+18]
								bool flag17 = (nint)obj57 < 0;
								object obj58 = !flag17;
								if (obj58 != null)
								{
									goto IL_150a;
								}
								// not recovered: Unmanaged memory load: [A1DEC0]
								num14 = 0.0;
								object obj59 = obj19 * 12;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								object obj60 = 0 + obj59;
								double num85 = (double)obj19;
								// not recovered: Unmanaged memory load: [A1DEC0]
								double num86 = num85 * 0.0;
								float num87 = (float)num86;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+5C]
								float num88 = num87 + 0f;
								// not recovered: Method not found @3AE3DE0
								object obj61 = obj19;
								// not recovered: Unmanaged memory load: [A1DB18]
								object obj62 = obj61 * 0;
								float num89 = (float)obj62;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+5C]
								float num90 = num89 + 0f;
								// not recovered: Method not found @3AE3DC0
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+40]
								double num92;
								double num95;
								double num96;
								float num97;
								float num98;
								float num108;
								float num109;
								float num110;
								if ((nint)0 != 0)
								{
									double num91 = (double)obj19 / 11.0;
									if (!flag)
									{
										bool flag18 = num91 < 0.0;
										num92 = 0.0;
										if (!flag18)
										{
											bool flag19 = !(num91 > 1.0);
											num92 = num91;
											if (!flag19)
											{
												num92 = 1.0;
											}
										}
										double num93 = num92;
										// not recovered: Unmanaged memory load: [A1D840]
										double num94 = num93 * 0.0;
										num95 = num94 + num14;
										// not recovered: Unmanaged memory load: [3CD4870]
										obj2 = 0;
										num96 = num83;
										num97 = num88;
										num98 = num90;
										num41 = num95;
										goto IL_1e53;
									}
									bool flag20 = num91 < 0.0;
									// not recovered: Unmanaged memory load: [3CD4870]
									obj2 = 0;
									num14 = 0.0;
									if (!flag20)
									{
										bool flag21 = !(num91 > 1.0);
										num14 = num91;
										if (!flag21)
										{
											num14 = 1.0;
										}
									}
									object obj63 = obj19;
									// not recovered: Unmanaged memory load: [A1D790]
									object obj64 = obj63 * 0;
									float num99 = (float)obj64;
									// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+5C]
									float x = num99 + 0f;
									float num100 = Mathf.PerlinNoise(x, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array3[5]));
									float num101 = num100;
									// not recovered: Unmanaged memory load: [A1DF3C]
									float num102 = num101 * 0f;
									// not recovered: Unmanaged memory load: [A1DE3C]
									num13 = 0.0;
									double num103 = num14;
									// not recovered: Unmanaged memory load: [A1D7A8]
									double num104 = num103 * 0.0;
									// not recovered: Unmanaged memory load: [A1D960]
									num39 = 0.0;
									float num105 = num102;
									// not recovered: Unmanaged memory load: [A1D960]
									float num106 = num105 + 0f;
									double num107 = num104;
									// not recovered: Unmanaged memory load: [A1DE3C]
									num92 = num107 + 0.0;
									num108 = (float)num92 * num106;
									num109 = num90;
									num110 = num108;
									object obj65 = 0;
								}
								else
								{
									object obj66 = obj19;
									// not recovered: Unmanaged memory load: [A1DE3C]
									object obj67 = obj66 * 0;
									float num111 = (float)obj67;
									// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+5C]
									float x2 = num111 + 0f;
									float num112 = Mathf.PerlinNoise(x2, (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array3[5]));
									float num113 = num112;
									// not recovered: Unmanaged memory load: [A1DEA0]
									float num114 = num113 * 0f;
									// not recovered: Unmanaged memory load: [A1DF94]
									num92 = 0.0;
									float num115 = num114;
									// not recovered: Unmanaged memory load: [A1DF94]
									num108 = num115 + 0f;
									// not recovered: Unmanaged memory load: [3CD4870]
									obj2 = 0;
									num109 = num90;
									num110 = num108;
									object obj65 = 0;
								}
								num96 = num83;
								num97 = num88;
								num98 = num109;
								num41 = num110;
								num95 = num108;
								goto IL_1e53;
								IL_157c:
								IndexOutOfRangeException ex = new IndexOutOfRangeException();
								goto IL_158a;
								IL_1552:
								NullReferenceException ex2 = new NullReferenceException();
								goto IL_1560;
								IL_1520:
								NullReferenceException ex3 = new NullReferenceException();
								num4 = num83;
								goto IL_1536;
								IL_1e53:
								if ((nint)obj19 == 11)
								{
									// not recovered: Method not found @3AE3A60
									return;
								}
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
								double num116 = num52 * num95;
								double num117 = num92 * num13;
								double num118 = num50 * (double)obj68;
								double num119 = num52 * num38;
								num = num116 - num117;
								num2 = num118 - num119;
								double num120 = num40 * (double)num97;
								num13 = num38 * (double)obj69;
								double num121 = num2 * (double)num98;
								num39 = num * (double)obj70;
								double num122 = num120 + num121;
								double num123 = num13 + num39;
								double num124 = num123 * (double)obj71;
								double num125 = num96 * num122;
								// not recovered: Unmanaged memory load: [v1963 @ X23_v15+20]
								num15 = 0.0 + num124;
								// not recovered: Unmanaged memory load: [v1963 @ X23_v15+28]
								num16 = 0.0 + num125;
								num20 = num38;
								object obj72 = 0;
								while (true)
								{
									object obj73 = obj72 * 613566757;
									// not recovered: Unmanaged memory load: [A1DE50]
									num10 = 0.0;
									object obj74 = obj73 >> 32;
									vector2 = (Vector3)(obj72 - obj74);
									object obj75 = obj74 + vector2;
									object obj76 = obj75 >> 2;
									object obj77 = obj76 - obj76;
									vector = (Vector3)(obj72 + obj77);
									double num126 = (double)vector;
									// not recovered: Unmanaged memory load: [A1DE50]
									double num127 = num126 * 0.0;
									double num128 = num127 + num127;
									double num129 = num128 / 7.0;
									// not recovered: Method not found @3AE3E00
									Vector3[] array4 = _1._0024rPMTAb;
									if (_1._0024rPMTAb != null)
									{
										vector2 = (Vector3)(obj18 + obj72);
										object obj28 = array4.Length;
										Vector3 vector5 = vector2;
										// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+60]
										vector = vector5 + 0;
										bool flag22 = vector < (object)array4.Length;
										object obj78 = !flag22;
										if (obj78 != null)
										{
											goto IL_14e4;
										}
										object obj79 = vector * 12;
										object obj80 = (object)_1._0024rPMTAb + obj79;
										num39 = num * (double)obj12;
										num13 = num38 * (double)obj12;
										double num130 = num40 * (double)obj81;
										num20 = num2 * (double)obj82;
										num129 = num13 + num39;
										num10 = num130 + num20;
										array2 = _1._0024YlPWiv;
										bool flag23 = _1._0024YlPWiv == null;
										array4 = _1._0024YlPWiv;
										vector2 = vector;
										if (!flag23)
										{
											obj28 = array2.Length;
											bool flag24 = vector < (object)array2.Length;
											object obj83 = !flag24;
											array4 = _1._0024YlPWiv;
											vector2 = vector;
											if (obj83 == null)
											{
												object obj84 = vector * 12;
												object obj85 = (object)_1._0024YlPWiv + obj84;
												obj72++;
												double num131 = num129 * (double)obj48;
												double num132 = num10;
												// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+48]
												double num133 = num132 * 0.0;
												double num134 = num131 * (double)obj48;
												double num135 = num41 * num133;
												num4 = num15 + num134;
												num10 = num16 + num135;
												bool flag25 = (nint)obj72 != 8;
												num13 = num41;
												if (!flag25)
												{
													break;
												}
												continue;
											}
											goto IL_14d6;
										}
									}
									else
									{
										NullReferenceException ex4 = new NullReferenceException();
									}
									NullReferenceException ex5 = new NullReferenceException();
									goto IL_14d6;
									IL_14e4:
									IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
									num31 = num40;
									num83 = num129;
									array = (Vector3[])(&obj81);
									goto IL_150a;
									IL_14d6:
									IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
									goto IL_14e4;
								}
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								Vector3 vector6 = (Vector3)0;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								bool flag26 = (nint)0 == 0;
								obj47 = obj12;
								obj37 = obj86;
								num31 = num40;
								num27 = num52;
								num13 = num41;
								array = (Vector3[])(&obj81);
								vector2 = vector;
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								vector = (Vector3)0;
								if (flag26)
								{
									goto IL_1536;
								}
								// not recovered: Unmanaged memory load: [v2044 @ X8_v67 (UnityEngine.Vector3)+18]
								vector2 = (Vector3)0;
								object obj87 = obj19;
								// not recovered: Unmanaged memory load: [v2044 @ X8_v67 (UnityEngine.Vector3)+18]
								bool flag27 = (nint)obj87 < 0;
								object obj88 = !flag27;
								obj47 = obj12;
								obj37 = obj86;
								num31 = num40;
								num27 = num52;
								num13 = num41;
								array = (Vector3[])(&obj81);
								// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
								vector = (Vector3)0;
								if (obj88 == null)
								{
									object obj89 = obj19 * 12;
									// not recovered: Unmanaged memory load: [v391 @ stack_-C8 (UnityEngine.Vector3[])+30]
									vector = (Vector3)(0 + obj89);
									obj19++;
									obj18 += 8;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+28]
									num4 = 0.0;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+20]
									num10 = 0.0;
									// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
									double num136 = num12;
									// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+28]
									if (num136 < 0.0)
									{
										num31 = num12;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+28]
										num31 = 0.0;
									}
									double num137 = num9 - num4;
									bool flag28 = num137 < 0.0;
									bool flag29 = num137 == 0.0;
									object obj90 = num9 ^ num4;
									object obj91 = num9 ^ num137;
									object obj92 = obj90 & obj91;
									bool flag30 = (nint)obj92 < 0;
									// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
									// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
									bool flag31 = flag28 == flag30;
									object obj93 = !flag29;
									object obj94 = flag31 & obj93;
									obj6 = ~obj94;
									if (obj6 != null)
									{
										num9 = num4;
									}
									bool flag32 = (nint)obj19 != 12;
									obj47 = obj12;
									obj37 = obj86;
									num27 = num52;
									num20 = num3;
									num12 = num31;
									num13 = num41;
									array = (Vector3[])(&obj81);
									if (!flag32)
									{
										break;
									}
									continue;
								}
								goto IL_1544;
								IL_1560:
								IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
								goto IL_156e;
								IL_156e:
								NullReferenceException ex9 = new NullReferenceException();
								goto IL_157c;
								IL_1598:
								NullReferenceException ex10 = new NullReferenceException();
								goto IL_15a6;
								IL_1544:
								IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
								goto IL_1552;
								IL_158a:
								IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
								goto IL_1598;
								IL_15b4:
								IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
								goto IL_15c2;
								IL_1536:
								NullReferenceException ex14 = new NullReferenceException();
								goto IL_1544;
								IL_15a6:
								IndexOutOfRangeException ex15 = new IndexOutOfRangeException();
								goto IL_15b4;
								IL_150a:
								IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
								num27 = num52;
								goto IL_1520;
							}
							obj47 = obj95;
							obj37 = obj86;
							num27 = num52;
							num20 = num3;
							num12 = num31;
							num13 = num41;
							continue;
						}
						goto IL_15c2;
					}
					goto IL_15de;
					IL_15d0:
					NullReferenceException ex17 = new NullReferenceException();
					goto IL_15de;
					IL_15de:
					NullReferenceException ex18 = new NullReferenceException();
					enumerator = enumerator3;
					goto IL_15f8;
					IL_15c2:
					IndexOutOfRangeException ex19 = new IndexOutOfRangeException();
					goto IL_15d0;
				}
				// not recovered: Method not found @277284C
				enumerator = enumerator3;
				array5 = null;
				goto IL_136e;
			}
		}
		goto IL_15f8;
		IL_15f8:
		NullReferenceException ex20 = new NullReferenceException();
		bool flag33 = (nint)array == 2;
		Vector3[] array6 = array;
		if (!flag33)
		{
			bool flag34 = (nint)array != 1;
			NullReferenceException ex21 = ex20;
			if (!flag34)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @277284C
				object obj96 = default;
				bool flag35 = obj96 == null;
				array5 = null;
				if (!flag35)
				{
					array6 = null;
					throw new OutOfMemoryException();
				}
				goto IL_136e;
			}
		}
		else
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			// not recovered: Method not found @277284C
			// not recovered: Method not found @186C100
			NullReferenceException ex22 = default;
			NullReferenceException ex21 = ex22;
		}
		// not recovered: Method not found @277284C
		throw new OutOfMemoryException();
		IL_136e:
		bool flag36 = (object)_1._0024XfiWCW == null;
		array = array5;
		if (!flag36)
		{
			Transform _2 = _1._0024XfiWCW.transform;
			// not recovered: Unmanaged memory load: [3CD58F8]
			object obj97 = 0;
			vector = (Vector3)obj97;
			// not recovered: Unmanaged memory load: [v2328 @ X8_v62 (UnityEngine.Vector3)+DC]
			vector2 = (Vector3)0;
			_0024ZpljxV(_2);
			bool flag37 = (object)_1._0024bIXFxl == null;
			array = null;
			if (!flag37)
			{
				array = _1._0024YlPWiv;
				_1._0024bIXFxl.vertices = _1._0024YlPWiv;
				bool flag38 = (object)_1._0024bIXFxl == null;
				nint num138 = unchecked((nint)null);
				if (!flag38)
				{
					_1._0024bIXFxl.normals = _1._0024rPMTAb;
					bool flag39 = (object)_1._0024bIXFxl == null;
					num138 = unchecked((nint)null);
					array = _1._0024rPMTAb;
					if (!flag39)
					{
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						object obj98 = default;
						_1._0024bIXFxl.bounds = (Bounds)(&obj98);
						return;
					}
				}
			}
		}
		goto IL_15f8;
	}

	[Token(Token = "0x6000C4C")]
	[Address(RVA = "0x19A27F0", Offset = "0x199E7F0", Length = "0x2A4")]
	private unsafe void OnDestroy()
	{
		bool flag = _0024JhNXSp == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Entrails entrails = this;
		object obj9 = default;
		NullReferenceException ex4 = default;
		nint num2 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD58F8]
			object obj3 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024JhNXSp).GetEnumerator();
			object obj4 = 0;
			NullReferenceException ex = (NullReferenceException)(&enumerator);
			List<System.__Canon>.Enumerator enumerator3 = default;
			List<System.__Canon>.Enumerator enumerator4;
			while (enumerator.MoveNext())
			{
				object obj5 = obj3;
				bool flag2 = obj4 == null;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					obj4 = 1;
				}
				if (obj2 != null)
				{
					// not recovered: Unmanaged memory load: [v96 @ stack_-70+20]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v96 @ stack_-70+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v228 @ X0_v47+98]
						ex = (NullReferenceException)0;
						// not recovered: Unmanaged memory load: [v161 @ X9_v1 (System.NullReferenceException)+4]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v278 @ X8_v20+18]
						object obj8 = num - 0;
						continue;
					}
				}
				else
				{
					NullReferenceException ex2 = new NullReferenceException();
				}
				NullReferenceException ex3 = new NullReferenceException();
				obj = 0;
				enumerator = enumerator3;
				obj9 = 0;
				enumerator4 = enumerator3;
				num2 = unchecked((nint)null);
				ex4 = (NullReferenceException)(&enumerator);
				entrails = this;
				goto IL_026e;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			enumerator = enumerator3;
			obj9 = 0;
			enumerator4 = enumerator3;
			num2 = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator);
			ex5 = (NullReferenceException)(&enumerator);
			entrails = this;
			goto IL_0127;
		}
		goto IL_026e;
		IL_047a:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0127:
		bool flag3 = obj == null;
		object obj10 = !flag3;
		if (obj10 == null)
		{
			if (entrails._0024JtVfEr == null)
			{
				goto IL_026e;
			}
			List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)entrails._0024JtVfEr).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator6 = default;
			entrails = (Entrails)(&enumerator6);
			object obj11 = 0;
			while (enumerator6.MoveNext())
			{
				bool flag4 = obj11 == null;
				object obj12 = !flag4;
				if (obj12 == null)
				{
					obj11 = 1;
				}
				bool flag5 = (UnityEngine.Object)null;
				bool flag6 = !flag5;
				entrails = null;
				if (!flag6)
				{
					UnityEngine.Object.Destroy(null);
					entrails = null;
				}
			}
			// not recovered: Method not found @277284C
			obj = 0;
			obj9 = 0;
			num2 = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator6);
			ex5 = (NullReferenceException)(&enumerator6);
		}
		goto IL_027c;
		IL_027c:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex6;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj13 = obj9;
		}
		else
		{
			bool flag7 = num2 != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag7)
			{
				goto IL_047a;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj9 = obj14;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj13 == null;
		num2 = unchecked((nint)null);
		ex5 = ex4;
		if (flag8)
		{
			goto IL_0127;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex6 = ex8;
		goto IL_047a;
		IL_026e:
		ex5 = new NullReferenceException();
		goto IL_027c;
	}

	[Token(Token = "0x6000C4D")]
	[Address(RVA = "0x19A2A94", Offset = "0x199EA94", Length = "0x184")]
	public Entrails()
	{
		// not recovered: Unmanaged memory load: [3CD6198]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD61A8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5C20]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD61B8]
		object obj4 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj5 = this + 32;
		obj5 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj6 = this + 40;
		obj6 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj7 = this + 48;
		obj7 = list3;
		// not recovered: Method not found @1833880
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj8 = this + 72;
		obj8 = list4;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000C4E")]
	[Address(RVA = "0x19A2C18", Offset = "0x199EC18", Length = "0x2F4")]
	static Entrails()
	{
		// not recovered: Unmanaged memory load: [3CD58F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5E50]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD5B88]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD5E58]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD61C8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD61D0]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CD5E68]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD5E70]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj10 = 0;
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X8_v3+98]
		object obj12 = 0;
		obj12 = 18;
		List<Vector3> list = new List<Vector3>(1024);
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v5+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v86 @ X8_v5+98]
		object obj15 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		List<Vector3> list2 = new List<Vector3>(1024);
		object obj16 = obj;
		// not recovered: Unmanaged memory load: [v106 @ X8_v7+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X8_v7+98]
		object obj18 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		List<Vector2> list3 = new List<Vector2>(1024);
		object obj19 = obj;
		// not recovered: Unmanaged memory load: [v126 @ X8_v9+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v126 @ X8_v9+98]
		object obj21 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		List<Vector4> list4 = new List<Vector4>(1024);
		object obj22 = obj;
		// not recovered: Unmanaged memory load: [v145 @ X8_v11+98]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v145 @ X8_v11+98]
		object obj24 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		List<Color32> list5 = new List<Color32>(1024);
		object obj25 = obj;
		// not recovered: Unmanaged memory load: [v156 @ X8_v13+98]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [v156 @ X8_v13+98]
		object obj27 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		List<int> list6 = new List<int>(3072);
		// not recovered: Unmanaged memory load: [3CD5D00]
		object obj28 = 0;
		object obj29 = obj;
		// not recovered: Unmanaged memory load: [v169 @ X8_v17+98]
		object obj30 = 0;
		// not recovered: Unmanaged memory load: [v169 @ X8_v17+98]
		object obj31 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD61D8]
		object obj32 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj33 = obj;
		// not recovered: Unmanaged memory load: [v180 @ X8_v21+98]
		object obj34 = 0;
		// not recovered: Unmanaged memory load: [v180 @ X8_v21+98]
		object obj35 = (nint)0 + (nint)80;
		// not recovered: Method not found @1833880
	}
}
