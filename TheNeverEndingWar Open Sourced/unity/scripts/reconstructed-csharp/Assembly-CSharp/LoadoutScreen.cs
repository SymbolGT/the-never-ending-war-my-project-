using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001C2")]
public class LoadoutScreen : MonoBehaviour
{
	[Token(Token = "0x20001C3")]
	private class _0024CdMeoW
	{
		[Token(Token = "0x400133B")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024TnTGjf;

		[Token(Token = "0x400133C")]
		[FieldOffset(Offset = "0x18")]
		public Vector2 _0024TOaQoa;

		[Token(Token = "0x400133D")]
		[FieldOffset(Offset = "0x20")]
		public Renderer _0024eiBDmM;

		[Token(Token = "0x400133E")]
		[FieldOffset(Offset = "0x28")]
		public Renderer _0024OETNvE;

		[Token(Token = "0x400133F")]
		[FieldOffset(Offset = "0x30")]
		public TextMeshPro _0024CZyywp;

		[Token(Token = "0x4001340")]
		[FieldOffset(Offset = "0x38")]
		public TextMeshPro _0024fnaqhd;

		[Token(Token = "0x4001341")]
		[FieldOffset(Offset = "0x40")]
		public Transform _0024phFFAo;

		[Token(Token = "0x4001342")]
		[FieldOffset(Offset = "0x48")]
		public int _0024pLEzxC;

		[Token(Token = "0x4001343")]
		[FieldOffset(Offset = "0x4C")]
		public int _0024zVErJi;

		[Token(Token = "0x4001344")]
		[FieldOffset(Offset = "0x50")]
		public float _0024VaKCaA;

		[Token(Token = "0x4001345")]
		[FieldOffset(Offset = "0x54")]
		public bool _0024CjEVEH;

		[Token(Token = "0x4001346")]
		[FieldOffset(Offset = "0x55")]
		public bool _0024zJgTYI;

		[Token(Token = "0x6000F10")]
		[Address(RVA = "0x19EE99C", Offset = "0x19EA99C", Length = "0x8")]
		public _0024CdMeoW()
		{
		}
	}

	[Token(Token = "0x4001324")]
	private const int _0024OFuLbj = 0;

	[Token(Token = "0x4001325")]
	private const int _0024CfxVuj = 1;

	[Token(Token = "0x4001326")]
	private const int _0024NVRHPy = 2;

	[Token(Token = "0x4001327")]
	private const int _0024DkqZNJ = 3;

	[Token(Token = "0x4001328")]
	private const float _0024eQZcph = 1.3f;

	[Token(Token = "0x4001329")]
	private const float _0024OfZlHv = 1.06f;

	[Token(Token = "0x400132A")]
	private const float _0024rrWeyf = 0.016f;

	[Token(Token = "0x400132B")]
	private static readonly string[] _0024iEzrLF;

	[Token(Token = "0x400132C")]
	private static readonly string[] _0024mwTBbv;

	[Token(Token = "0x400132D")]
	private static readonly string[] _0024myXIPy;

	[Token(Token = "0x400132E")]
	private static readonly Color _0024nVssCc;

	[Token(Token = "0x400132F")]
	private static readonly Color _0024arWBFM;

	[Token(Token = "0x4001330")]
	private static readonly Color _0024ILejyJ;

	[Token(Token = "0x4001331")]
	private static readonly Color _0024DwEYLk;

	[CompilerGenerated]
	[Token(Token = "0x4001332")]
	[FieldOffset(Offset = "0x20")]
	private bool _0024aWnQiF;

	[Token(Token = "0x4001333")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<_0024CdMeoW> _0024lToQXB;

	[Token(Token = "0x4001334")]
	[FieldOffset(Offset = "0x30")]
	private readonly Transform[] _0024BShGbd;

	[Token(Token = "0x4001335")]
	[FieldOffset(Offset = "0x38")]
	private readonly _0024CdMeoW[] _0024VymXRe;

	[Token(Token = "0x4001336")]
	[FieldOffset(Offset = "0x40")]
	private MaterialPropertyBlock _0024zKkfYy;

	[Token(Token = "0x4001337")]
	[FieldOffset(Offset = "0x48")]
	private TextMeshPro _0024OQQuwY;

	[Token(Token = "0x4001338")]
	[FieldOffset(Offset = "0x50")]
	private Color _0024iSOPAd;

	[Token(Token = "0x4001339")]
	[FieldOffset(Offset = "0x60")]
	private GorillaBodyRig _0024RqfoBB;

	[Token(Token = "0x400133A")]
	[FieldOffset(Offset = "0x68")]
	private int _0024YyMhdq;

	[Token(Token = "0x170001FA")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000EFF")]
		[Address(RVA = "0x19EB7A0", Offset = "0x19E77A0", Length = "0x8")]
		get
		{
			return _0024aWnQiF;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F00")]
		[Address(RVA = "0x19EB7A8", Offset = "0x19E77A8", Length = "0x8")]
		private set
		{
			_0024aWnQiF = value;
		}
	}

	[Token(Token = "0x6000F01")]
	[Address(RVA = "0x19EB7B0", Offset = "0x19E77B0", Length = "0x1C4")]
	public static LoadoutScreen _0024UfrxeY(Transform _1, Vector3 _2, float _3, GameMenu _4, GorillaBodyRig _5, Color _6)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7088]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					transform2.localPosition = _2;
					Transform transform3 = gameObject.transform;
					// not recovered: Unmanaged memory load: [A1DFD0]
					Quaternion localRotation = (Quaternion)(_3 * 0);
					Vector3 euler = default;
					Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
					if ((object)transform3 != null)
					{
						// not recovered: Unmanaged memory load: [3CD7090]
						object obj3 = 0;
						transform3.localRotation = localRotation;
						// not recovered: Method not found @1E8AC94
						LoadoutScreen loadoutScreen = default;
						if ((object)loadoutScreen != null)
						{
							object obj4 = loadoutScreen + 96;
							obj4 = _5;
							// not recovered: Method not found @1833880
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							object obj5 = 0 - _6;
							object obj7 = default;
							object obj6 = obj5 * obj7;
							Color color = _6 + obj6;
							loadoutScreen._0024iSOPAd = color;
							loadoutScreen._0024CDvhrV(_4);
							return loadoutScreen;
						}
					}
				}
			}
		}
		return (LoadoutScreen)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000F02")]
	[Address(RVA = "0x19EB974", Offset = "0x19E7974", Length = "0x96C")]
	private void _0024CDvhrV(GameMenu _1)
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 64;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v106 @ X8_v7+98]
		object obj5 = 0;
		object obj6 = obj5;
		Transform _2 = base.transform;
		bool flag = (object)_1 == null;
		string text = null;
		object obj8;
		int num4;
		Transform transform;
		int num2;
		nint num3;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD70A0]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CD7098]
			obj8 = 0;
			// not recovered: Unmanaged memory load: [A1DE10]
			float num = 0f;
			// not recovered: Unmanaged memory load: [A1DE3C]
			Renderer _3 = _1._0024dupaYR(_2, (string)obj7, (Vector3)0, (Vector2)0);
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v808 @ X8_v16+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v813 @ X8_v17+1C]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v813 @ X8_v17+20]
			Vector2 vector = (Vector2)0;
			// not recovered: Unmanaged memory load: [v813 @ X8_v17+24]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v813 @ X8_v17+18]
			_0024YigsTH(_3, (Color)0);
			num2 = 0;
			num3 = (nint)obj7;
			// not recovered: Unmanaged memory load: [v813 @ X8_v17+18]
			Vector2 vector2 = (Vector2)0;
			num4 = 0;
			while (true)
			{
				transform = base.transform;
				object obj14 = obj8;
				// not recovered: Unmanaged memory load: [v901 @ X8_v21+98]
				object obj15 = 0;
				object obj16 = obj15;
				bool flag2 = obj15 == null;
				text = null;
				if (flag2)
				{
					break;
				}
				int num5 = num4;
				// not recovered: Unmanaged memory load: [v644 @ X8_v23+18]
				bool flag3 = (nint)num5 < (nint)0;
				object obj17 = !flag3;
				text = null;
				if (obj17 == null)
				{
					object obj18 = num4 - 1;
					object obj19 = obj15 + num4;
					// not recovered: Unmanaged memory load: [v898 @ X8_v24+20]
					string text2 = (string)0;
					// not recovered: Unmanaged memory load: [A1E044]
					vector2 = (Vector2)(obj18 * 0);
					int _4 = num4;
					// not recovered: Unmanaged memory load: [v898 @ X8_v24+20]
					nint num6 = 0;
					Vector2 _5 = vector2;
					// not recovered: Unmanaged memory load: [A1DF6C]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [A1D710]
					_0024CdMeoW obj20 = _0024PjesxR(_1, transform, 0, _4, (string)num6, _5, (Vector2)num7, 0f);
					int num8 = num4 + 1;
					bool flag4 = num8 != 3;
					int num9 = num4;
					num2 = 0;
					// not recovered: Unmanaged memory load: [A1D710]
					num = 0f;
					// not recovered: Unmanaged memory load: [A1DF6C]
					vector = (Vector2)0;
					// not recovered: Unmanaged memory load: [A1DD50]
					obj13 = 0;
					num3 = (nint)transform;
					// not recovered: Unmanaged memory load: [A1D7BC]
					obj12 = 0;
					num4 = num8;
					if (flag4)
					{
						continue;
					}
					goto IL_01c3;
				}
				goto IL_1c61;
			}
		}
		goto IL_1c53;
		IL_01c3:
		object obj21 = 32;
		object obj22 = -3;
		num2 = 0;
		num3 = (nint)transform;
		text = (string)(object)_1;
		IndexOutOfRangeException ex = default;
		while (true)
		{
			object obj23 = obj8;
			// not recovered: Unmanaged memory load: [v1000 @ X8_v26+98]
			object obj24 = 0;
			object obj25 = obj24;
			bool flag5 = obj24 == null;
			int num9 = num4;
			// not recovered: Unmanaged memory load: [A1D710]
			float num = 0f;
			// not recovered: Unmanaged memory load: [A1DF6C]
			Vector2 vector = (Vector2)0;
			// not recovered: Unmanaged memory load: [A1DD50]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [A1D7BC]
			object obj12 = 0;
			if (flag5)
			{
				break;
			}
			object obj26 = obj22 + 3;
			// not recovered: Unmanaged memory load: [v645 @ X8_v28+18]
			bool flag6 = (nint)obj26 < 0;
			object obj27 = !flag6;
			num9 = num4;
			// not recovered: Unmanaged memory load: [A1D710]
			num = 0f;
			// not recovered: Unmanaged memory load: [A1DF6C]
			vector = (Vector2)0;
			// not recovered: Unmanaged memory load: [A1DD50]
			obj13 = 0;
			// not recovered: Unmanaged memory load: [A1D7BC]
			obj12 = 0;
			if (obj27 == null)
			{
				Transform[] array = _0024BShGbd;
				// not recovered: Unmanaged memory load: [v645 @ X8_v28+v184 @ X24_v5]
				GameObject gameObject = new GameObject((string)0);
				bool flag7 = (object)gameObject == null;
				num9 = num4;
				// not recovered: Unmanaged memory load: [A1D710]
				num = 0f;
				// not recovered: Unmanaged memory load: [A1DF6C]
				vector = (Vector2)0;
				// not recovered: Unmanaged memory load: [A1DD50]
				obj13 = 0;
				num3 = unchecked((nint)null);
				// not recovered: Unmanaged memory load: [A1D7BC]
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v645 @ X8_v28+v184 @ X24_v5]
				text = (string)0;
				if (flag7)
				{
					break;
				}
				Transform transform2 = gameObject.transform;
				bool flag8 = _0024BShGbd == null;
				num9 = num4;
				// not recovered: Unmanaged memory load: [A1D710]
				num = 0f;
				// not recovered: Unmanaged memory load: [A1DF6C]
				vector = (Vector2)0;
				// not recovered: Unmanaged memory load: [A1DD50]
				obj13 = 0;
				num3 = unchecked((nint)null);
				// not recovered: Unmanaged memory load: [A1D7BC]
				obj12 = 0;
				text = null;
				if (flag8)
				{
					break;
				}
				bool flag9 = (object)transform2 == null;
				string text3 = null;
				if (!flag9)
				{
					nint num10 = (nint)array;
					// not recovered: Unmanaged memory load: [v867 @ X8_v103 (Il2CppClass<UnityEngine.Transform[]>)+40]
					text3 = (string)0;
					// not recovered: Method not found @1833984
					bool flag10 = ex == null;
					num9 = num4;
					// not recovered: Unmanaged memory load: [A1D710]
					num = 0f;
					// not recovered: Unmanaged memory load: [A1DF6C]
					vector = (Vector2)0;
					// not recovered: Unmanaged memory load: [A1DD50]
					obj13 = 0;
					num3 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [A1D7BC]
					obj12 = 0;
					// not recovered: Unmanaged memory load: [v867 @ X8_v103 (Il2CppClass<UnityEngine.Transform[]>)+40]
					text = (string)0;
					if (flag10)
					{
						goto IL_1c6f;
					}
				}
				bool flag11 = (nint)obj26 < array.Length;
				object obj28 = !flag11;
				num9 = num4;
				// not recovered: Unmanaged memory load: [A1D710]
				num = 0f;
				// not recovered: Unmanaged memory load: [A1DF6C]
				vector = (Vector2)0;
				// not recovered: Unmanaged memory load: [A1DD50]
				obj13 = 0;
				num3 = unchecked((nint)null);
				// not recovered: Unmanaged memory load: [A1D7BC]
				obj12 = 0;
				text = text3;
				if (obj28 == null)
				{
					object obj29 = (object)_0024BShGbd + obj21;
					// not recovered: Method not found @1833880
					Transform[] array2 = _0024BShGbd;
					bool flag12 = _0024BShGbd == null;
					num9 = num4;
					// not recovered: Unmanaged memory load: [A1D710]
					num = 0f;
					// not recovered: Unmanaged memory load: [A1DF6C]
					vector = (Vector2)0;
					// not recovered: Unmanaged memory load: [A1DD50]
					obj13 = 0;
					num3 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [A1D7BC]
					obj12 = 0;
					text = (string)(object)transform2;
					if (flag12)
					{
						break;
					}
					bool flag13 = (nint)obj26 < array2.Length;
					object obj30 = !flag13;
					// not recovered: Unmanaged memory load: [3CD7098]
					obj8 = 0;
					num9 = num4;
					// not recovered: Unmanaged memory load: [A1D710]
					num = 0f;
					// not recovered: Unmanaged memory load: [A1DF6C]
					vector = (Vector2)0;
					// not recovered: Unmanaged memory load: [A1DD50]
					obj13 = 0;
					num3 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [A1D7BC]
					obj12 = 0;
					text = (string)(object)transform2;
					if (obj30 == null)
					{
						Transform transform3 = base.transform;
						// not recovered: Unmanaged memory load: [v646 @ X8_v31 (UnityEngine.Transform[])+v184 @ X24_v5]
						bool flag14 = (nint)0 == 0;
						num9 = num4;
						// not recovered: Unmanaged memory load: [A1D710]
						num = 0f;
						// not recovered: Unmanaged memory load: [A1DF6C]
						vector = (Vector2)0;
						// not recovered: Unmanaged memory load: [A1DD50]
						obj13 = 0;
						num3 = unchecked((nint)null);
						// not recovered: Unmanaged memory load: [A1D7BC]
						obj12 = 0;
						text = null;
						if (flag14)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v646 @ X8_v31 (UnityEngine.Transform[])+v184 @ X24_v5]
						((Transform)0).SetParent(transform3, worldPositionStays: false);
						obj22++;
						obj21 += 8;
						num2 = 0;
						num3 = unchecked((nint)null);
						text = (string)(object)transform3;
						continue;
					}
				}
			}
			goto IL_1c61;
		}
		goto IL_1c53;
		IL_1c53:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_1c61;
		IL_1c61:
		ex = new IndexOutOfRangeException();
		goto IL_1c6f;
		IL_1c6f:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000F03")]
	[Address(RVA = "0x19EC38C", Offset = "0x19E838C", Length = "0x468")]
	private _0024CdMeoW _0024PjesxR(GameMenu _1, Transform _2, int _3, int _4, string _5, Vector2 _6, Vector2 _7, float _8)
	{
		// not recovered: Unmanaged memory load: [3CD70B8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		string text = (string)obj + _5;
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD70C8]
				object obj3 = 0;
				transform.SetParent(_2, worldPositionStays: false);
				transform.localPosition = _6;
				_0024CdMeoW obj4 = new _0024CdMeoW();
				if (obj4 != null)
				{
					object obj5 = obj4 + 16;
					obj5 = transform;
					// not recovered: Method not found @1833880
					if ((object)_1 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v387 @ X8_v9+98]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [3CD4960]
						object _9 = 0;
						// not recovered: Unmanaged memory load: [3CD4AA0]
						object obj9 = 0;
						Renderer renderer = _1._0024dupaYR(transform, (string)_9, (Vector3)obj8, _7);
						object obj10 = obj4 + 32;
						obj10 = renderer;
						// not recovered: Method not found @1833880
						int num = (int)(_3 & 0xFFFFFFFDL);
						bool flag = num == 0;
						object obj11 = !flag;
						object obj14 = default;
						if (obj11 == null)
						{
							object obj12 = _3 - 2;
							bool flag2 = obj12 == null;
							object obj13 = 10600448 + 2520;
							double num2 = (double)obj14 * -0.5;
							// not recovered: Unmanaged memory load: [A1DB70]
							Vector2 vector = _7 * 0;
							// not recovered: Unmanaged memory load: [3CD70D8]
							object _10 = 0;
							// not recovered: Unmanaged memory load: [v419 @ X9_v22+v411 @ Z_v13 (System.Boolean)*4]
							double num3 = 0.0 + num2;
							Vector2 _11 = ((_3 != 2) ? vector : _7);
							Renderer renderer2 = _1._0024dupaYR(transform, (string)_10, (Vector3)0, _11);
							object obj15 = obj4 + 40;
							obj15 = renderer2;
							// not recovered: Method not found @1833880
							_0024YigsTH((Renderer)obj15, _0024iSOPAd);
						}
						object obj16 = 10600448 + 1792;
						string _12 = (string)obj9;
						// not recovered: Unmanaged memory load: [A1DE08]
						object obj17 = obj14 - 0;
						bool flag3 = (nint)obj17 < 0;
						double num4 = (double)obj14 * 0.5;
						object obj18 = _3 - 2;
						bool flag4 = obj18 == null;
						// not recovered: Unmanaged memory load: [v464 @ X9_v7+v469 @ N_v5 (System.Boolean)*4]
						double num5 = 0.0 - num4;
						object obj19 = !flag4;
						object obj20 = ~obj19;
						TextAlignmentOptions _13 = ((obj20 != null) ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
						// not recovered: Unmanaged memory load: [A1D870]
						Vector2 vector2 = _7 + 0;
						if (_3 == 2)
						{
							// not recovered: Unmanaged memory load: [A1DFD8]
							object obj21 = 0;
						}
						else
						{
							object obj21 = obj14;
						}
						if (_3 == 2)
						{
							double num6 = num5;
						}
						else
						{
							double num6 = 0.0;
						}
						TextMeshPro textMeshPro = _1._0024BpZxtD(transform, _12, _5, (Vector3)0, vector2, _8, (Color)4575657222473777152L, _13);
						object obj22 = obj4 + 48;
						obj22 = textMeshPro;
						// not recovered: Method not found @1833880
						if (_3 == 2)
						{
							// not recovered: Unmanaged memory load: [A1DE08]
							object obj23 = obj14 - 0;
							bool flag5 = (nint)obj23 < 0;
							object obj24 = 10600448 + 2864;
							// not recovered: Unmanaged memory load: [3CD70D0]
							object obj25 = 0;
							// not recovered: Unmanaged memory load: [3CD4A78]
							object obj26 = 0;
							float num7 = _8;
							// not recovered: Unmanaged memory load: [A1DF48]
							float _14 = num7 * 0f;
							// not recovered: Unmanaged memory load: [v527 @ X8_v22+v520 @ N_v12 (System.Boolean)*4]
							double num6 = 0.0 - num4;
							_12 = (string)obj25;
							string text2 = (string)obj26;
							// not recovered: Unmanaged memory load: [A1DCAC]
							object obj21 = 0;
							TextMeshPro textMeshPro2 = _1._0024BpZxtD(transform, (string)obj25, (string)obj26, (Vector3)0, vector2, _14, (Color)4551878217637476434L, TextAlignmentOptions.Left);
							object obj27 = obj4 + 56;
							obj27 = textMeshPro2;
							// not recovered: Method not found @1833880
							_13 = TextAlignmentOptions.Left;
							object obj28 = 0;
							Vector2 vector3 = vector2;
							// not recovered: Unmanaged memory load: [A1DEA8]
							object obj29 = 0;
							double num8 = 0.0;
						}
						else
						{
							if (obj22 == null)
							{
								goto IL_068b;
							}
							((TMP_Text)obj22).characterSpacing = 5f;
							object obj28 = 0;
							float _14 = _8;
							Vector2 vector3 = vector2;
							// not recovered: Unmanaged memory load: [A1DEA8]
							object obj29 = 0;
							double num8 = 5.0;
							string text2 = _5;
						}
						List<System.__Canon> list = (List<System.__Canon>)(object)_0024lToQXB;
						if (_0024lToQXB != null)
						{
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag6 = list._size < items.Length;
								object obj30 = !flag6;
								if (obj30 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag7 = list._size < items.Length;
									object obj31 = !flag7;
									if (obj31 != null)
									{
										goto IL_0699;
									}
									object obj32 = list._items + list._size;
									object obj33 = obj32 + 32;
									obj33 = obj4;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024lToQXB).AddWithResize((System.__Canon)(object)obj4);
								}
								return obj4;
							}
						}
					}
				}
			}
		}
		goto IL_068b;
		IL_068b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0699;
		IL_0699:
		return (_0024CdMeoW)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F04")]
	[Address(RVA = "0x19ED0E4", Offset = "0x19E90E4", Length = "0xE4")]
	private static Transform _0024IiLNMd(_0024CdMeoW _1)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6F68]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if (_1 != null && (object)transform != null)
			{
				transform.SetParent(_1._0024TnTGjf, worldPositionStays: false);
				transform.localPosition = (Vector3)0;
				transform.localScale = (Vector3)1.0;
				return transform;
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000F05")]
	[Address(RVA = "0x19EC7F4", Offset = "0x19E87F4", Length = "0x27C")]
	private static Transform _0024LvIKCD(_0024CdMeoW _1, Mesh _2, Material _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD70E0]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			Transform parent = _0024IiLNMd(_1);
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD6A10]
				object obj3 = 0;
				transform.SetParent(parent, worldPositionStays: false);
				transform.localPosition = (Vector3)0;
				Vector3 euler = default;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [A1D430]
				transform.localRotation = (Quaternion)0;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v199 @ X8_v9+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v125 @ X8_v10+C]
				Vector3 localScale = (Vector3)(0 * _4);
				transform.localScale = localScale;
				GameObject gameObject2 = new GameObject((string)obj3);
				if ((object)gameObject2 != null)
				{
					Transform transform2 = gameObject2.transform;
					if ((object)transform2 != null)
					{
						transform2.SetParent(transform, worldPositionStays: false);
						Transform transform3 = gameObject2.transform;
						if ((object)_2 != null)
						{
							Bounds bounds = _2.bounds;
							if ((object)transform3 != null)
							{
								// not recovered: Unmanaged memory load: [3CD4948]
								object obj7 = 0;
								Vector3 localPosition = 0 - euler;
								transform3.localPosition = localPosition;
								// not recovered: Method not found @1E8AC94
								MeshFilter meshFilter = default;
								if ((object)meshFilter != null)
								{
									// not recovered: Unmanaged memory load: [3CD4950]
									object obj8 = 0;
									meshFilter.sharedMesh = _2;
									// not recovered: Method not found @1E8AC94
									Renderer renderer = default;
									if ((object)renderer != null)
									{
										renderer.sharedMaterial = _3;
										renderer.shadowCastingMode = ShadowCastingMode.Off;
										return transform;
									}
								}
							}
						}
					}
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000F06")]
	[Address(RVA = "0x19ECA70", Offset = "0x19E8A70", Length = "0x5FC")]
	private static Transform _0024VCytiI(_0024CdMeoW _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj4 = null;
		if (!flag2)
		{
			bool flag3 = string.IsNullOrEmpty(_2);
			bool flag4 = !flag3;
			object obj5 = !flag4;
			obj4 = null;
			if (obj5 == null)
			{
				if (obj3 == null)
				{
					goto IL_07e7;
				}
				int num = ((Armory)obj3)._0024FSEhaq(_2);
				int num2 = (int)(num & 0x80000000L);
				bool flag5 = num2 == 0;
				object obj6 = !flag5;
				if (obj6 == null)
				{
					GameObject gameObject = ((Armory)obj3)._0024sjBZFZ(num);
					obj4 = gameObject;
				}
				else
				{
					obj4 = null;
				}
			}
		}
		bool flag6 = obj4;
		bool flag7 = !flag6;
		Transform result = null;
		if (flag7)
		{
			goto IL_07e2;
		}
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj7 = 0;
		object obj8 = default;
		GameObject gameObject2 = new GameObject((string)obj8);
		// not recovered: Unmanaged memory load: [3CD70E0]
		obj8 = 0;
		Transform transform;
		object obj12;
		Vector3 localPosition;
		double num5;
		Vector3 euler = default;
		double num21;
		if ((object)gameObject2 != null)
		{
			transform = gameObject2.transform;
			// not recovered: Unmanaged memory load: [3CD7098]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v584 @ X8_v16+DC]
			object obj11 = 0;
			Transform parent = _0024IiLNMd(_1);
			if ((object)transform != null)
			{
				transform.SetParent(parent, worldPositionStays: false);
				transform.localPosition = (Vector3)0;
				if ((object)obj4 != null)
				{
					Transform transform2 = ((GameObject)obj4).transform;
					if ((object)transform2 != null)
					{
						transform2.SetParent(transform, worldPositionStays: false);
						Transform transform3 = ((GameObject)obj4).transform;
						if ((object)transform3 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							obj12 = 0;
							object obj13 = obj12;
							// not recovered: Unmanaged memory load: [v772 @ X8_v18+98]
							object obj14 = 0;
							transform3.localPosition = (Vector3)obj14;
							Transform transform4 = ((GameObject)obj4).transform;
							if ((object)transform4 != null)
							{
								// not recovered: Unmanaged memory load: [3CD4D50]
								object obj15 = 0;
								object obj16 = obj15;
								// not recovered: Unmanaged memory load: [v777 @ X8_v22+98]
								object obj17 = 0;
								// not recovered: Unmanaged memory load: [v587 @ X8_v23+C]
								object obj18 = 0;
								transform4.localRotation = (Quaternion)obj17;
								Transform transform5 = ((GameObject)obj4).transform;
								if ((object)transform5 != null)
								{
									object obj19 = obj12;
									// not recovered: Unmanaged memory load: [v779 @ X8_v24+98]
									object obj20 = 0;
									// not recovered: Unmanaged memory load: [v781 @ X8_v25+C]
									localPosition = (Vector3)0;
									// not recovered: Unmanaged memory load: [v781 @ X8_v25+C]
									transform5.localScale = (Vector3)0;
									// not recovered: Unmanaged memory load: [3CD70E8]
									object obj21 = 0;
									// not recovered: Method not found @1E8B59C
									object obj22 = default;
									if (obj22 != null)
									{
										// not recovered: Unmanaged memory load: [v561 @ X0_v30+18]
										object obj23 = 0;
										// not recovered: Unmanaged memory load: [v561 @ X0_v30+18]
										if ((nint)0 >= (nint)1)
										{
											// not recovered: Unmanaged memory load: [3CD4968]
											object obj24 = 0;
											object obj25 = 0;
											object obj26 = 0;
											double num3 = 0.0;
											double num4 = 0.0;
											num5 = 0.0;
											double num6 = 0.0;
											UnityEngine.Object obj29 = default;
											object obj31 = default;
											object obj32 = default;
											object obj42 = default;
											object obj44 = default;
											Vector3 vector = default;
											object obj47 = default;
											object obj48 = default;
											object obj50 = default;
											object obj51 = default;
											object obj53 = default;
											object obj55 = default;
											object obj57 = default;
											object obj60 = default;
											object obj61 = default;
											object obj63 = default;
											object obj65 = default;
											object obj66 = default;
											object obj73 = default;
											while (true)
											{
												bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23);
												object obj27 = !flag8;
												if (obj27 != null)
												{
													break;
												}
												object obj28 = obj22 + obj26;
												// not recovered: Unmanaged memory load: [v589 @ X8_v35+20]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v589 @ X8_v35+20]
													Mesh sharedMesh = ((MeshFilter)0).sharedMesh;
													if (!sharedMesh)
													{
														goto IL_0706;
													}
													// not recovered: Method not found @1E45870
													if ((bool)obj29)
													{
														if ((object)obj29 == null)
														{
															goto IL_07e7;
														}
														((Renderer)obj29).shadowCastingMode = ShadowCastingMode.Off;
													}
													Transform transform6 = ((GameObject)obj4).transform;
													if ((object)transform6 != null)
													{
														Matrix4x4 worldToLocalMatrix = transform6.worldToLocalMatrix;
														// not recovered: Unmanaged memory load: [v589 @ X8_v35+20]
														Transform transform7 = ((Component)0).transform;
														if ((object)transform7 != null)
														{
															Matrix4x4 localToWorldMatrix = transform7.localToWorldMatrix;
															// not recovered: Method not found @198C7C0
															// not recovered: Unmanaged memory load: [v589 @ X8_v35+20]
															Mesh sharedMesh2 = ((MeshFilter)0).sharedMesh;
															if ((object)sharedMesh2 != null)
															{
																Bounds bounds = sharedMesh2.bounds;
																object obj30 = obj12;
																obj31 = obj31;
																obj32 = obj32;
																double num7 = num6;
																double num8 = num4;
																object obj33 = obj25;
																double num9 = num3;
																double num10 = num5;
																object obj34 = 0;
																object obj35 = 0;
																bool flag13;
																do
																{
																	object obj36 = obj35 & 2;
																	object obj37 = obj34 & 2;
																	object obj38 = obj36 - 1;
																	object obj39 = obj37 - 1;
																	object obj40 = obj34 & 4;
																	object obj41 = obj42 * obj38;
																	object obj43 = obj44 * obj39;
																	double num11 = (double)obj40 + -1.0;
																	object obj45 = vector + obj41;
																	object obj46 = obj47 + obj43;
																	double num12 = (double)obj48 * num11;
																	object obj49 = obj50 * obj51;
																	object obj52 = obj44 * obj53;
																	object obj54 = obj55 * obj45;
																	double num13 = (double)obj55 + num12;
																	object obj56 = obj57 * obj46;
																	object obj58 = obj52 + obj49;
																	object obj59 = obj60 * obj61;
																	object obj62 = obj56 + obj54;
																	double num14 = (double)obj63 * num13;
																	object obj64 = obj59 + obj58;
																	double num15 = num14 + (double)obj62;
																	num6 = (double)obj65 + (double)obj64;
																	num4 = (double)obj66 + num15;
																	object obj67 = obj33 & 1;
																	if (obj67 != null)
																	{
																		num15 = num8 - num10;
																		num14 = num7 - num9;
																		double num16 = num9 + num7;
																		double num17 = num10 + num8;
																		// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
																		// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
																		if (!(num15 < num4))
																		{
																			num15 = num4;
																		}
																		double num18 = num17 - num4;
																		bool flag9 = num18 < 0.0;
																		bool flag10 = num18 == 0.0;
																		object obj68 = num17 ^ num4;
																		object obj69 = num17 ^ num18;
																		object obj70 = obj68 & obj69;
																		bool flag11 = (nint)obj70 < 0;
																		// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
																		// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
																		bool flag12 = flag9 == flag11;
																		obj31 = !flag10;
																		object obj71 = flag12 & obj31;
																		obj32 = ~obj71;
																		if (obj32 != null)
																		{
																			num17 = num4;
																		}
																		double num19 = num16 - num14;
																		double num20 = num17 - num15;
																		num3 = num19 * 63.0;
																		num5 = num20 * 0.5;
																		num6 = num14 + num3;
																		num4 = num15 + num5;
																	}
																	else
																	{
																		// not recovered: Unmanaged memory load: [v824 @ X10_v4+98]
																		obj40 = 0;
																		num3 = (double)obj40 * 63.0;
																		// not recovered: Unmanaged memory load: [v811 @ X11_v4+8]
																		num5 = 0.0 * 0.5;
																	}
																	obj11 = obj34 + 1;
																	obj35 += 2;
																	flag13 = (nint)obj11 != 8;
																	object obj72 = obj73;
																	Vector3 vector2 = euler;
																	obj25 = 1;
																	obj18 = obj42;
																	localPosition = vector;
																	num7 = num6;
																	num8 = num4;
																	obj33 = 1;
																	num9 = num3;
																	num10 = num5;
																	obj34 = obj11;
																}
																while (flag13);
																goto IL_0706;
															}
														}
													}
												}
												goto IL_07e7;
												IL_0706:
												// not recovered: Unmanaged memory load: [v561 @ X0_v30+18]
												obj23 = 0;
												obj26++;
												object obj74 = obj26;
												// not recovered: Unmanaged memory load: [v561 @ X0_v30+18]
												if ((nint)obj74 < 0)
												{
													continue;
												}
												goto IL_0748;
											}
											goto IL_07f5;
										}
										num21 = 0.0;
										goto IL_0af4;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_07e7;
		IL_0af4:
		Transform transform8 = ((GameObject)obj4).transform;
		if ((object)transform8 != null)
		{
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			transform8.localPosition = localPosition;
			// not recovered: Unmanaged memory load: [A1DDC8]
			double num22 = 0.0;
			object obj75 = obj12;
			// not recovered: Unmanaged memory load: [v899 @ X8_v31+98]
			object obj76 = 0;
			double num23 = num21;
			// not recovered: Unmanaged memory load: [A1DDC8]
			if (!(num23 < 0.0))
			{
				num22 = num21;
			}
			double num24 = 0.25 / num22;
			// not recovered: Unmanaged memory load: [v902 @ X8_v32+C]
			Vector3 localScale = (Vector3)(num24 * 0);
			transform.localScale = localScale;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [A1C788]
			transform.localRotation = (Quaternion)0;
			result = transform;
			goto IL_07e2;
		}
		goto IL_07e7;
		IL_07e2:
		return result;
		IL_0748:
		num21 = num5 + num5;
		goto IL_0af4;
		IL_07f5:
		return (Transform)(object)new IndexOutOfRangeException();
		IL_07e7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_07f5;
	}

	[Token(Token = "0x6000F07")]
	[Address(RVA = "0x19ED06C", Offset = "0x19E906C", Length = "0x78")]
	private void _0024NbyHUU(int _1)
	{
		_0024YyMhdq = _1;
		object obj = 0;
		while (true)
		{
			Transform[] array = _0024BShGbd;
			if (_0024BShGbd != null)
			{
				bool flag = (nint)obj < array.Length;
				object obj2 = !flag;
				if (obj2 != null)
				{
					break;
				}
				object obj3 = (object)_0024BShGbd + obj;
				// not recovered: Unmanaged memory load: [v28 @ X8_v5+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v28 @ X8_v5+20]
					GameObject gameObject = ((Component)0).gameObject;
					if ((object)gameObject != null)
					{
						object obj4 = _1 - obj;
						bool active = obj4 == null;
						gameObject.SetActive(active);
						obj++;
						if ((nint)obj == 3)
						{
							_0024Ywsolz();
							return;
						}
						continue;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000F08")]
	[Address(RVA = "0x19ED1C8", Offset = "0x19E91C8", Length = "0x6D8")]
	private unsafe void _0024Ywsolz()
	{
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X8_v7+98]
		object obj3 = 0;
		GearLocker gearLocker = (GearLocker)obj3;
		bool flag = obj3 == null;
		int num = 0;
		object obj5 = default;
		object obj4 = obj5;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		LoadoutScreen loadoutScreen = this;
		object obj33 = default;
		NullReferenceException ex6 = default;
		bool flag25 = default;
		object obj42;
		object obj43;
		NullReferenceException ex10;
		nint num2 = default;
		if (!flag)
		{
			((GearLocker)obj3)._0024rgbDsG(_0024RqfoBB);
			// not recovered: Unmanaged memory load: [3CD4C20]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v337 @ X8_v48+98]
			object obj8 = 0;
			bool flag2 = obj8 == null;
			num = 0;
			obj4 = obj5;
			enumerator = (List<System.__Canon>.Enumerator)0;
			string text = null;
			num2 = (nint)_0024RqfoBB;
			loadoutScreen = this;
			if (!flag2)
			{
				bool flag3 = ((Loadout)obj8)._0024yOjqiO;
				bool flag4 = _0024lToQXB == null;
				num = 0;
				obj4 = obj5;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text = null;
				num2 = (nint)_0024RqfoBB;
				loadoutScreen = this;
				if (!flag4)
				{
					List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024lToQXB).GetEnumerator();
					object obj9 = obj3 + 52;
					object obj10 = obj3 + 44;
					object obj11 = this + 104;
					object obj12 = obj3 + 40;
					object obj13 = obj3 + 48;
					object obj14 = 0;
					List<System.__Canon>.Enumerator enumerator4 = default;
					List<System.__Canon>.Enumerator enumerator3 = enumerator4;
					text = null;
					Renderer renderer = default;
					while (enumerator.MoveNext())
					{
						bool flag5 = obj5 == null;
						UnityEngine.Object obj15 = null;
						if (flag5)
						{
							goto IL_0cec;
						}
						// not recovered: Unmanaged memory load: [v167 @ stack_-90+10]
						bool flag6 = (nint)0 == 0;
						obj15 = null;
						bool flag10;
						bool flag19;
						bool flag22;
						bool flag12;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+10]
							Transform parent = ((Transform)0).parent;
							Transform[] array = _0024BShGbd;
							bool flag7 = _0024BShGbd == null;
							obj15 = null;
							if (!flag7)
							{
								bool flag8 = array.Length == 0;
								obj15 = null;
								if (flag8)
								{
									goto IL_0cde;
								}
								UnityEngine.Object obj16 = array[0];
								bool flag9 = obj14 == null;
								object obj17 = !flag9;
								if (obj17 == null)
								{
									obj14 = 1;
								}
								flag10 = parent == obj16;
								// not recovered: Unmanaged memory load: [v167 @ stack_-90+10]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v167 @ stack_-90+10]
									Transform parent2 = ((Transform)0).parent;
									Transform[] array2 = _0024BShGbd;
									bool flag11 = _0024BShGbd == null;
									flag12 = flag10;
									text = null;
									obj15 = null;
									if (flag11)
									{
										goto IL_0d08;
									}
									object obj18 = array2.Length & 0xFFFFFFFEL;
									bool flag13 = obj18 == null;
									flag12 = flag10;
									text = null;
									num2 = unchecked((nint)null);
									if (flag13)
									{
										goto IL_0d1e;
									}
									bool flag14 = parent2 == array2[1];
									// not recovered: Unmanaged memory load: [v167 @ stack_-90+48]
									object obj20;
									bool flag15;
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v167 @ stack_-90+48]
										if ((nint)0 == 1)
										{
											if (flag3)
											{
												flag15 = false;
												goto IL_0fcc;
											}
											// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
											obj16 = (UnityEngine.Object)0;
											bool flag16 = !flag10;
											bool flag17 = !flag16;
											object obj19 = !flag17;
											obj20 = ((obj19 != null) ? obj13 : obj12);
										}
										else
										{
											// not recovered: Unmanaged memory load: [v167 @ stack_-90+48]
											object obj21 = -2;
											bool flag18 = obj21 == null;
											bool flag17 = !flag18;
											object obj22 = flag17 | flag10;
											object obj23 = obj22 | flag14;
											object obj24 = obj23 & 1;
											if (obj24 != null)
											{
												// not recovered: Unmanaged memory load: [v167 @ stack_-90+48]
												flag17 = (nint)0 != 2;
												flag12 = flag10;
												text = null;
												if (flag17)
												{
													continue;
												}
												// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
												flag19 = ((GearLocker)obj3)._0024AkayYn(0);
												object obj25 = !flag19;
												object obj26 = 1 & obj25;
												if (flag3)
												{
													goto IL_0423;
												}
												bool flag20;
												object obj27;
												if (flag10)
												{
													if ((nint)obj12 == 2)
													{
														goto IL_0423;
													}
													flag20 = flag17;
													obj27 = obj10;
												}
												else
												{
													flag17 = (nint)obj13 != 1;
													flag20 = flag17;
													obj27 = obj9;
													if (flag17)
													{
														goto IL_0423;
													}
												}
												// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
												object obj28 = 0 - obj27;
												bool flag21 = obj28 == null;
												flag17 = flag20;
												flag22 = flag21;
												goto IL_1036;
											}
											// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
											obj16 = (UnityEngine.Object)0;
											// not recovered: Unmanaged memory load: [3CD4C20]
											object obj29 = 0;
											object obj30 = obj29;
											// not recovered: Unmanaged memory load: [v1228 @ X8_v76+98]
											object obj31 = 0;
											bool flag23 = obj31 == null;
											flag12 = flag10;
											text = null;
											num2 = (nint)array2[1];
											if (flag23)
											{
												goto IL_0d2c;
											}
											obj20 = obj31 + 40;
										}
									}
									else
									{
										// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
										obj16 = (UnityEngine.Object)0;
										obj20 = obj11;
									}
									object obj32 = (object)obj16 - obj20;
									bool flag24 = obj32 == null;
									flag15 = flag24;
									goto IL_0fcc;
								}
								NullReferenceException ex = new NullReferenceException();
								text = null;
								obj15 = obj16;
							}
							NullReferenceException ex2 = new NullReferenceException();
							goto IL_0cde;
						}
						goto IL_0cfa;
						IL_0cfa:
						NullReferenceException ex3 = new NullReferenceException();
						goto IL_0d08;
						IL_0d08:
						NullReferenceException ex4 = new NullReferenceException();
						num2 = (nint)obj15;
						goto IL_0d1e;
						IL_0423:
						flag22 = false;
						goto IL_1036;
						IL_0d2c:
						NullReferenceException ex5 = new NullReferenceException();
						num = 0;
						obj4 = 0;
						enumerator = enumerator4;
						obj33 = 0;
						ex6 = (NullReferenceException)(&enumerator);
						flag25 = flag3;
						loadoutScreen = this;
						goto IL_0d72;
						IL_0cde:
						IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
						goto IL_0cec;
						IL_1036:
						// not recovered: Unmanaged memory load: [v167 @ stack_-90+38]
						flag12 = false;
						if (flag19)
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							object obj34 = 0;
							num2 = (nint)obj34;
							text = null;
						}
						else
						{
							GearLocker.Skin[] skins = gearLocker.skins;
							bool flag26 = gearLocker.skins == null;
							num = 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							text = null;
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
							num2 = 0;
							loadoutScreen = this;
							if (flag26)
							{
								goto IL_0dd4;
							}
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
							bool flag27 = (nint)0 < (nint)skins.Length;
							object obj35 = !flag27;
							num = 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							text = null;
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
							num2 = 0;
							loadoutScreen = this;
							if (obj35 != null)
							{
								goto IL_0dc6;
							}
							GearLocker.Skin[] skins2 = gearLocker.skins;
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
							object obj36 = skins2 + 0;
							// not recovered: Unmanaged memory load: [v1310 @ X8_v93+20]
							bool flag28 = (nint)0 == 0;
							num = 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							text = null;
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+4C]
							num2 = 0;
							loadoutScreen = this;
							if (flag28)
							{
								goto IL_0de2;
							}
							// not recovered: Unmanaged memory load: [v1310 @ X8_v93+20]
							int num3 = (int)((nint)0 + (nint)24);
							string text2 = ((int*)num3)->ToString();
							// not recovered: Unmanaged memory load: [3CD7100]
							object obj37 = 0;
							// not recovered: Unmanaged memory load: [3CD7108]
							object obj38 = 0;
							text = (string)obj38;
							string text3 = (string)obj37 + text2 + (string)obj38;
							object obj39 = 0;
							num2 = (nint)text3;
						}
						bool flag29 = !flag12;
						num = 0;
						obj4 = 0;
						enumerator = enumerator4;
						obj33 = 0;
						ex6 = (NullReferenceException)(&enumerator);
						flag25 = flag3;
						loadoutScreen = this;
						if (!flag29)
						{
							bool value = ((bool*)(flag12 ? 1 : 0))->m_value;
							// not recovered: Unmanaged memory load: [v322 @ X8_v85 (System.Boolean)+538]
							text = (string)0;
							// not recovered: Indirect call: [v322 @ X8_v85 (System.Boolean)+530] (should have been resolved before IL gen)
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+40]
							bool flag30 = (nint)0 == 0;
							num = 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							loadoutScreen = this;
							if (flag30)
							{
								goto IL_0d80;
							}
							// not recovered: Unmanaged memory load: [3CD5108]
							object obj40 = 0;
							num2 = (nint)obj40;
							// not recovered: Method not found @1E45A58
							bool flag31 = _0024zKkfYy == null;
							num = 0;
							flag12 = (byte)(int)renderer != 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							loadoutScreen = this;
							if (flag31)
							{
								goto IL_0d8e;
							}
							_0024zKkfYy.Clear();
							// not recovered: Unmanaged memory load: [v167 @ stack_-90+55]
							bool flag32 = (nint)0 == 0;
							num2 = unchecked((nint)null);
							if (!flag32)
							{
								bool flag33 = _0024zKkfYy == null;
								num = 0;
								flag12 = (byte)(int)renderer != 0;
								obj4 = 0;
								enumerator = enumerator4;
								obj33 = 0;
								ex6 = (NullReferenceException)(&enumerator);
								flag25 = flag3;
								num2 = unchecked((nint)null);
								loadoutScreen = this;
								if (flag33)
								{
									goto IL_0db8;
								}
								// not recovered: Unmanaged memory load: [3CD4C28]
								object obj41 = 0;
								_0024zKkfYy.SetColor((string)obj41, (Color)0.5);
								double num4 = 1.0;
								double num5 = 0.5;
								double num6 = 0.5;
								enumerator3 = (List<System.__Canon>.Enumerator)0.5;
								text = null;
								num2 = (nint)obj41;
							}
							bool flag34 = (object)renderer == null;
							num = 0;
							flag12 = (byte)(int)renderer != 0;
							obj4 = 0;
							enumerator = enumerator4;
							obj33 = 0;
							ex6 = (NullReferenceException)(&enumerator);
							flag25 = flag3;
							loadoutScreen = this;
							if (!flag34)
							{
								renderer.SetPropertyBlock(_0024zKkfYy);
								flag12 = (byte)(int)renderer != 0;
								text = null;
								continue;
							}
							goto IL_0d9c;
						}
						goto IL_0daa;
						IL_0cec:
						NullReferenceException ex8 = new NullReferenceException();
						goto IL_0cfa;
						IL_0fcc:
						flag12 = flag10;
						text = null;
						continue;
						IL_0d1e:
						IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
						goto IL_0d2c;
					}
					// not recovered: Method not found @277284C
					// not recovered: Unmanaged memory load: [3CD7098]
					obj42 = 0;
					num = 0;
					obj4 = 0;
					enumerator = enumerator4;
					obj33 = 0;
					ex6 = (NullReferenceException)(&enumerator);
					flag25 = flag3;
					num2 = unchecked((nint)null);
					ex10 = (NullReferenceException)(&enumerator);
					obj43 = 19;
					loadoutScreen = this;
					goto IL_11a8;
				}
			}
		}
		goto IL_0d72;
		IL_0d80:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0d8e;
		IL_1185:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0d8e:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_0d9c;
		IL_11a8:
		bool flag35 = obj4 == null;
		object obj44 = !flag35;
		if (obj44 == null)
		{
			if ((nint)obj43 != 19)
			{
				bool flag36 = obj43 == null;
				object obj45 = !flag36;
				if (obj45 != null)
				{
					return;
				}
			}
			TextMeshPro textMeshPro = loadoutScreen._0024OQQuwY;
			if ((object)loadoutScreen._0024OQQuwY != null)
			{
				object obj46 = obj42;
				nint num7 = (nint)textMeshPro;
				// not recovered: Unmanaged memory load: [v1107 @ X8_v12+98]
				object obj47 = 0;
				// not recovered: Unmanaged memory load: [v215 @ X9_v4 (Il2CppClass<TMPro.TextMeshPro>)+2A8]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1109 @ X8_v13+50]
				double num5 = 0.0;
				// not recovered: Unmanaged memory load: [v1109 @ X8_v13+54]
				double num4 = 0.0;
				// not recovered: Unmanaged memory load: [v1109 @ X8_v13+48]
				List<System.__Canon>.Enumerator enumerator3 = (List<System.__Canon>.Enumerator)0;
				// not recovered: Unmanaged memory load: [v1109 @ X8_v13+4C]
				double num6 = 0.0;
				// not recovered: Indirect call: [v215 @ X9_v4 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
				loadoutScreen = (LoadoutScreen)(object)loadoutScreen._0024OQQuwY;
				if (loadoutScreen._0024YyMhdq != 2)
				{
					if (flag25)
					{
						// not recovered: Unmanaged memory load: [3CD70F8]
						object obj48 = 0;
						num2 = (nint)obj48;
					}
					else
					{
						int num8 = GearLocker._0024yOjqiO;
						string text4 = num.ToString();
						// not recovered: Unmanaged memory load: [3CD70F0]
						object obj49 = 0;
						// not recovered: Unmanaged memory load: [3CD7110]
						object obj50 = 0;
						string text = (string)obj50;
						string text5 = (string)obj49 + text4 + (string)obj50;
						num = num8;
						object obj39 = 0;
						num2 = (nint)text5;
					}
					goto IL_1168;
				}
				// not recovered: Unmanaged memory load: [3CD4C20]
				object obj51 = 0;
				object obj52 = obj51;
				// not recovered: Unmanaged memory load: [v1131 @ X8_v27+98]
				object obj53 = 0;
				if (obj53 != null)
				{
					Loadout.Kit kit = ((Loadout)obj53)._0024IVYkWz;
					if (kit != null)
					{
						num2 = (nint)kit.about;
						goto IL_1168;
					}
				}
			}
			goto IL_0d72;
		}
		goto IL_0df0;
		IL_0d9c:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_0daa;
		IL_0de2:
		ex10 = new NullReferenceException();
		goto IL_0df0;
		IL_1168:
		if ((object)loadoutScreen != null)
		{
			nint num9 = (nint)loadoutScreen;
			// not recovered: Indirect call: [v1032 @ X8_v17 (Il2CppClass<LoadoutScreen>)+530] (should have been resolved before IL gen)
			return;
		}
		goto IL_0d72;
		IL_0dd4:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_0de2;
		IL_0db8:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_0dc6;
		IL_0dc6:
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		goto IL_0dd4;
		IL_0daa:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_0db8;
		IL_0d72:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_0d80;
		IL_0df0:
		// not recovered: Method not found @186C100
		// not recovered: Unmanaged memory load: [3CD7098]
		obj42 = 0;
		object obj54;
		OutOfMemoryException ex19;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj54 = obj33;
			obj4 = 1;
		}
		else
		{
			bool flag37 = num2 != 1;
			OutOfMemoryException ex20 = default;
			ex19 = ex20;
			if (flag37)
			{
				goto IL_1185;
			}
			// not recovered: Method not found @3AE3D70
			object obj55 = default;
			obj54 = obj55;
			// not recovered: Method not found @3AE3D80
			obj33 = obj55;
		}
		// not recovered: Method not found @277284C
		bool flag38 = obj54 == null;
		object obj56 = !flag38;
		if (obj56 == null)
		{
			num2 = unchecked((nint)null);
			ex10 = ex6;
			obj43 = 0;
			goto IL_11a8;
		}
		OutOfMemoryException ex21 = new OutOfMemoryException();
		ex19 = ex21;
		num2 = unchecked((nint)null);
		goto IL_1185;
	}

	[Token(Token = "0x6000F09")]
	[Address(RVA = "0x19ED8A0", Offset = "0x19E98A0", Length = "0x4E0")]
	public unsafe bool _0024plpFXp(int _1, Vector3 _2, Vector3 _3, ref Vector3 _4)
	{
		bool flag = (object)this == null;
		double num2 = default;
		double num = num2;
		double num4 = default;
		double num3 = num4;
		Vector3 vector = _3;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		Vector3 vector4 = _2;
		int num5 = _1;
		ref Vector3 reference = ref *(Vector3*)null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj = default;
		double num6 = default;
		Vector3 vector5 = default;
		LoadoutScreen loadoutScreen = default;
		ref Vector3 reference2 = default;
		int num7 = default;
		double num8 = default;
		Vector3 vector6 = default;
		Vector3 vector7 = default;
		ref Vector3 reference3;
		double num9;
		double num12;
		double num13;
		Vector3 vector8;
		Vector3 vector9;
		object obj15;
		object obj17;
		double num26;
		double num27;
		Vector3 vector11;
		Vector3 vector12;
		object obj18 = default;
		object obj19 = default;
		IndexOutOfRangeException ex = default;
		ref Vector3 reference4 = default;
		double num35 = default;
		double num36 = default;
		Vector3 vector13 = default;
		double num37 = default;
		double num38 = default;
		Vector3 vector14 = default;
		Vector3 vector15 = default;
		ref Vector3 reference6 = default;
		object obj22 = default;
		ref Vector3 reference7;
		IndexOutOfRangeException ex2 = default;
		_0024CdMeoW[] array;
		object obj29;
		IndexOutOfRangeException ex4;
		double num46;
		Vector3 vector19;
		Vector3 vector20;
		double num47;
		Vector3 vector21;
		Vector3 vector22;
		object obj30;
		double num48;
		Vector3 vector23;
		int num49;
		int num50;
		ref Vector3 reference8;
		IndexOutOfRangeException ex3;
		if (!flag)
		{
			Transform transform = base.transform;
			bool flag2 = (object)transform == null;
			num = num2;
			num3 = num4;
			vector = _3;
			vector2 = vector3;
			vector4 = _2;
			object obj2 = default;
			obj = obj2;
			num6 = num2;
			vector5 = _3;
			loadoutScreen = this;
			reference2 = ref _4;
			num5 = 0;
			num7 = _1;
			reference = ref *(Vector3*)null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag2)
			{
				Vector3 forward = transform.forward;
				Transform transform2 = base.transform;
				bool flag3 = (object)transform2 == null;
				num = num2;
				num3 = num4;
				vector = _3;
				vector2 = vector3;
				vector4 = _2;
				num8 = num4;
				vector6 = vector3;
				vector7 = _2;
				obj = obj2;
				num6 = num2;
				vector5 = _3;
				loadoutScreen = this;
				reference2 = ref _4;
				num5 = 0;
				num7 = _1;
				reference = ref *(Vector3*)null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (!flag3)
				{
					Vector3 position = transform2.position;
					// not recovered: Unmanaged memory load: [3CD47E8]
					reference3 = ref *(Vector3*)null;
					object obj3 = _2 * _2;
					object obj4 = vector3 * vector3;
					// not recovered: Unmanaged memory load: [A1DF8C]
					num9 = 0.0;
					object obj5 = obj3 + obj4;
					double num10 = num4 * num4;
					double num11 = num10 + (double)obj5;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					bool flag4 = !(num11 > 0.0);
					num12 = 0.0;
					num13 = 0.0;
					double num14 = 0.0;
					if (!flag4)
					{
						object obj6 = 0 - _2;
						num14 = (double)obj6 / num11;
						object obj7 = 0 - vector3;
						num13 = (double)obj7 / num11;
						object obj8 = 0.0 - num4;
						num12 = (double)obj8 / num11;
					}
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag5 = !(num2 > num9);
					double num15 = 0.0;
					double num16 = 0.0;
					double num17 = 0.0;
					if (!flag5)
					{
						num17 = (double)_3 / num2;
						num15 = num2 / num2;
						num16 = (double)obj2 / num2;
					}
					double num18 = num14 * num17;
					double num19 = num13 * num15;
					// not recovered: Unmanaged memory load: [3CD4860]
					object obj9 = 0;
					object obj10 = obj9;
					double num20 = num18 + num19;
					double num21 = num12 * num16;
					// not recovered: Unmanaged memory load: [v828 @ X8_v30+98]
					object obj11 = 0;
					vector8 = (Vector3)(num20 + num21);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					double num22 = num21;
					// not recovered: Unmanaged memory load: [A1DE9C]
					double num23 = num22 * 0.0;
					// not recovered: Unmanaged memory load: [v186 @ X8_v31+4]
					vector9 = (Vector3)0;
					double num24 = num23;
					// not recovered: Unmanaged memory load: [v186 @ X8_v31+4]
					double num25 = num24 - 0.0;
					bool flag6 = num25 < 0.0;
					bool flag7 = num25 == 0.0;
					// not recovered: Unmanaged memory load: [v186 @ X8_v31+4]
					object obj12 = num23 ^ 0;
					object obj13 = num23 ^ num25;
					object obj14 = obj12 & obj13;
					bool flag8 = (nint)obj14 < 0;
					bool flag9 = flag6 == flag8;
					obj15 = !flag7;
					object obj16 = flag9 & obj15;
					obj17 = ~obj16;
					Vector3 vector10;
					if (obj17 == null)
					{
						vector10 = (Vector3)num23;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v186 @ X8_v31+4]
						vector10 = (Vector3)0;
					}
					bool flag10 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) < System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector10);
					num26 = num2;
					num27 = (double)vector10;
					vector11 = (Vector3)num14;
					vector12 = (Vector3)0;
					if (!flag10)
					{
						double num28 = (double)_2 * num14;
						double num29 = (double)vector3 * num13;
						double num30 = (double)_2 * num14;
						double num31 = (double)vector3 * num13;
						double num32 = num28 + num29;
						vector9 = (Vector3)(num30 + num31);
						double num33 = num4 * num12;
						num26 = num4 * num12;
						double num34 = num32 + num33;
						num27 = (double)vector9 + num26;
						vector12 = (Vector3)(num34 - num27);
						vector11 = vector12 / vector8;
						if (vector11 > (object)0)
						{
							Transform transform3 = base.transform;
							bool flag11 = (object)transform3 == null;
							obj18 = obj17;
							obj19 = obj15;
							ex = (IndexOutOfRangeException)10604544;
							reference4 = ref reference3;
							num = num26;
							num3 = num27;
							vector = vector9;
							num35 = num12;
							num36 = num13;
							vector13 = vector11;
							num37 = num9;
							vector2 = vector12;
							vector4 = vector8;
							num38 = num4;
							vector14 = _2;
							vector15 = vector3;
							num8 = num2;
							vector6 = _3;
							vector7 = _2;
							obj = obj2;
							num6 = num2;
							vector5 = _3;
							loadoutScreen = this;
							reference2 = ref _4;
							num5 = 0;
							num7 = _1;
							reference = ref *(Vector3*)null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							if (!flag11)
							{
								object obj20 = _3 * vector11;
								double num39 = num2 * (double)vector11;
								object obj21 = obj2 * vector11;
								Vector3 vector16 = _2 + obj20;
								double num40 = (double)vector3 + num39;
								vector6 = (Vector3)(num4 + obj21);
								Vector3 vector17 = transform3.InverseTransformPoint(vector16);
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								// not recovered: Unmanaged memory load: [A1DBC4]
								num3 = 0.0;
								// not recovered: Unmanaged memory load: [A1DBC4]
								bool flag12 = vector16 >= (object)0;
								double num41 = num40;
								if (!flag12)
								{
									// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
									// not recovered: Unmanaged memory load: [A1DA6C]
									num41 = 0.0;
									// not recovered: Unmanaged memory load: [A1DA6C]
									if (vector16 < (object)0)
									{
										_4.x = (float)vector16;
										_4.y = (float)num40;
										_4.z = (float)vector6;
									}
								}
								bool flag13 = _0024lToQXB == null;
								obj18 = obj17;
								obj19 = obj15;
								ex = (IndexOutOfRangeException)10604544;
								reference4 = ref reference3;
								num = num26;
								vector = vector3;
								num35 = num12;
								num36 = num40;
								vector13 = vector16;
								num37 = num40;
								vector2 = (Vector3)num41;
								vector4 = vector16;
								num38 = num4;
								vector14 = _2;
								vector15 = vector3;
								num8 = (double)vector16;
								vector7 = _2;
								obj = obj2;
								num6 = num2;
								vector5 = _3;
								loadoutScreen = this;
								reference2 = ref _4;
								num5 = 0;
								num7 = _1;
								reference = ref *(Vector3*)null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								if (!flag13)
								{
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024lToQXB).GetEnumerator();
									// not recovered: Unmanaged memory load: [A1E020]
									num37 = 0.0;
									ref Vector3 reference5 = ref *(Vector3*)null;
									List<System.__Canon>.Enumerator enumerator4 = default;
									List<System.__Canon>.Enumerator enumerator3 = enumerator4;
									while (true)
									{
										reference4 = ref reference5;
										vector4 = (Vector3)enumerator3;
										while (enumerator.MoveNext())
										{
											bool flag14 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference6) == null;
											obj18 = obj17;
											obj19 = obj15;
											obj22 = 0;
											reference7 = ref *(Vector3*)null;
											ex = (IndexOutOfRangeException)(&enumerator);
											reference4 = ref reference6;
											ex2 = (IndexOutOfRangeException)(&enumerator);
											num = num26;
											vector = vector3;
											num35 = num12;
											num36 = num40;
											vector13 = vector16;
											vector2 = (Vector3)num41;
											num38 = num4;
											vector14 = _2;
											vector15 = vector3;
											num8 = 0.5;
											vector7 = _2;
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											loadoutScreen = this;
											reference2 = ref reference5;
											num5 = 0;
											num7 = _1;
											reference = ref reference6;
											enumerator = enumerator4;
											if (flag14)
											{
												goto IL_1332;
											}
											// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+10]
											bool flag15 = (nint)0 == 0;
											obj18 = obj17;
											obj19 = obj15;
											obj22 = 0;
											reference7 = ref *(Vector3*)null;
											ex = (IndexOutOfRangeException)(&enumerator);
											reference4 = ref reference6;
											ex2 = (IndexOutOfRangeException)(&enumerator);
											num = num26;
											vector = vector3;
											num35 = num12;
											num36 = num40;
											vector13 = vector16;
											vector2 = (Vector3)num41;
											num38 = num4;
											vector14 = _2;
											vector15 = vector3;
											num8 = 0.5;
											vector7 = _2;
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											loadoutScreen = this;
											reference2 = ref reference5;
											num5 = 0;
											num7 = _1;
											reference = ref reference6;
											enumerator = enumerator4;
											if (flag15)
											{
												goto IL_1340;
											}
											// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+10]
											GameObject gameObject = ((Component)0).gameObject;
											bool flag16 = (object)gameObject == null;
											obj18 = obj17;
											obj19 = obj15;
											obj22 = 0;
											reference7 = ref *(Vector3*)null;
											ex = (IndexOutOfRangeException)(&enumerator);
											reference4 = ref reference6;
											ex2 = (IndexOutOfRangeException)(&enumerator);
											num = num26;
											vector = vector3;
											num35 = num12;
											num36 = num40;
											vector13 = vector16;
											vector2 = (Vector3)num41;
											num38 = num4;
											vector14 = _2;
											vector15 = vector3;
											num8 = 0.5;
											vector7 = _2;
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											loadoutScreen = this;
											reference2 = ref reference5;
											num5 = 0;
											num7 = _1;
											reference = ref reference6;
											enumerator = enumerator4;
											if (flag16)
											{
												goto IL_1324;
											}
											bool activeInHierarchy = gameObject.activeInHierarchy;
											bool flag17 = !activeInHierarchy;
											reference4 = ref reference6;
											if (flag17)
											{
												continue;
											}
											Transform transform4 = base.transform;
											// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+10]
											bool flag18 = (nint)0 == 0;
											obj18 = obj17;
											obj19 = obj15;
											obj22 = 0;
											reference7 = ref *(Vector3*)null;
											ex = (IndexOutOfRangeException)(&enumerator);
											reference4 = ref reference6;
											ex2 = (IndexOutOfRangeException)(&enumerator);
											num = num26;
											vector = vector3;
											num35 = num12;
											num36 = num40;
											vector13 = vector16;
											vector2 = (Vector3)num41;
											num38 = num4;
											vector14 = _2;
											vector15 = vector3;
											num8 = 0.5;
											vector7 = _2;
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											loadoutScreen = this;
											reference2 = ref reference5;
											num5 = 0;
											num7 = _1;
											reference = ref reference6;
											enumerator = enumerator4;
											if (!flag18)
											{
												// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+10]
												Vector3 position2 = ((Transform)0).position;
												bool flag19 = (object)transform4 == null;
												obj18 = obj17;
												obj19 = obj15;
												obj22 = 0;
												reference7 = ref *(Vector3*)null;
												ex = (IndexOutOfRangeException)(&enumerator);
												reference4 = ref reference6;
												ex2 = (IndexOutOfRangeException)(&enumerator);
												num = num26;
												vector = vector3;
												num35 = num12;
												num36 = num40;
												vector13 = vector16;
												vector2 = (Vector3)num41;
												num38 = num4;
												vector14 = _2;
												vector15 = vector3;
												num8 = 0.5;
												vector7 = _2;
												obj = obj2;
												num6 = num2;
												vector5 = _3;
												loadoutScreen = this;
												reference2 = ref reference5;
												num5 = 0;
												num7 = _1;
												reference = ref reference6;
												enumerator = enumerator4;
												if (!flag19)
												{
													Vector3 vector18 = transform4.InverseTransformPoint(vector4);
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+18]
													double num42 = 0.0 * 0.5;
													num3 = num42 + num37;
													bool flag20 = vector4 < (object)num3;
													object obj23 = !flag20;
													double num43 = (double)vector4 - num3;
													bool flag21 = num43 == 0.0;
													object obj24 = !flag21;
													object obj25 = obj23 & obj24;
													reference4 = ref reference6;
													if (obj25 == null)
													{
														// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
														// not recovered: Unmanaged memory load: [v63 @ stack_-98_v12 (UnityEngine.Vector3&)+1C]
														double num44 = 0.0 * 0.5;
														enumerator3 = (List<System.__Canon>.Enumerator)(num44 + num37);
														bool flag22 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num41) < System.Runtime.CompilerServices.Unsafe.As<List<System.__Canon>.Enumerator, UIntPtr>(ref enumerator3);
														object obj26 = !flag22;
														double num45 = num41 - (double)enumerator3;
														bool flag23 = num45 == 0.0;
														object obj27 = !flag23;
														object obj28 = obj26 & obj27;
														reference4 = ref reference6;
														vector4 = (Vector3)enumerator3;
														if (obj28 == null)
														{
															goto IL_0ced;
														}
													}
													continue;
												}
												goto IL_134e;
											}
											goto IL_135c;
										}
										break;
										IL_0ced:
										reference5 = ref reference6;
									}
									// not recovered: Method not found @277284C
									obj18 = obj17;
									obj19 = obj15;
									obj22 = 0;
									reference7 = ref *(Vector3*)null;
									ex = (IndexOutOfRangeException)(&enumerator);
									ex2 = (IndexOutOfRangeException)(&enumerator);
									num = num26;
									vector = vector3;
									num35 = num12;
									num36 = num40;
									vector13 = vector16;
									vector2 = (Vector3)num41;
									num38 = num4;
									vector14 = _2;
									vector15 = vector3;
									num8 = 0.5;
									vector7 = _2;
									ex3 = (IndexOutOfRangeException)(&enumerator);
									obj = obj2;
									num6 = num2;
									vector5 = _3;
									loadoutScreen = this;
									reference2 = ref reference5;
									num5 = 0;
									num7 = _1;
									reference = ref reference6;
									goto IL_0fa1;
								}
							}
							goto IL_130e;
						}
					}
					array = _0024VymXRe;
					bool flag24 = _0024VymXRe == null;
					obj29 = obj22;
					reference7 = ref reference6;
					ex4 = (IndexOutOfRangeException)10604544;
					num46 = num4;
					vector19 = _2;
					vector20 = vector3;
					num47 = num2;
					vector21 = _3;
					vector22 = _2;
					obj30 = obj2;
					num48 = num2;
					vector23 = _3;
					num49 = 0;
					num50 = _1;
					reference8 = ref *(Vector3*)null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj18 = obj17;
					obj19 = obj15;
					ex = (IndexOutOfRangeException)10604544;
					reference4 = ref reference3;
					num = num26;
					num3 = num27;
					vector = vector9;
					num35 = num12;
					num36 = num13;
					vector13 = vector11;
					num37 = num9;
					vector2 = vector12;
					vector4 = vector8;
					num38 = num4;
					vector14 = _2;
					vector15 = vector3;
					num8 = num2;
					vector6 = _3;
					vector7 = _2;
					obj = obj2;
					num6 = num2;
					vector5 = _3;
					loadoutScreen = this;
					reference2 = ref _4;
					num5 = 0;
					num7 = _1;
					reference = ref *(Vector3*)null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					if (!flag24)
					{
						goto IL_0e80;
					}
				}
			}
		}
		goto IL_130e;
		IL_18a0:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0e80:
		loadoutScreen = null;
		reference2 = ref *(Vector3*)null;
		goto IL_1773;
		IL_134e:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_135c;
		IL_1340:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_134e;
		IL_135c:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_136a;
		IL_1378:
		// not recovered: Method not found @186C100
		object obj31;
		OutOfMemoryException ex8;
		if (num5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			reference7 = ref *(Vector3*)1;
			obj31 = obj22;
		}
		else
		{
			bool flag25 = num5 != 1;
			OutOfMemoryException ex9 = default;
			ex8 = ex9;
			if (flag25)
			{
				goto IL_18a0;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj31 = obj32;
			// not recovered: Method not found @3AE3D80
			obj22 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag26 = obj31 == null;
		ex3 = ex2;
		num5 = 0;
		if (flag26)
		{
			goto IL_0fa1;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		ex8 = ex10;
		num5 = 0;
		goto IL_18a0;
		IL_136a:
		ex3 = new IndexOutOfRangeException();
		goto IL_1378;
		IL_1773:
		bool flag27 = array.Length < num50;
		object obj33 = !flag27;
		object obj34 = array.Length - num50;
		bool flag28 = obj34 == null;
		object obj35 = ~obj33;
		object obj36 = obj35 | flag28;
		obj18 = obj17;
		obj19 = obj15;
		obj22 = obj29;
		ex = ex4;
		reference4 = ref reference3;
		num = num26;
		num3 = num27;
		vector = vector9;
		num35 = num12;
		num36 = num13;
		vector13 = vector11;
		num37 = num9;
		vector2 = vector12;
		vector4 = vector8;
		num38 = num46;
		vector14 = vector19;
		vector15 = vector20;
		num8 = num47;
		vector6 = vector21;
		vector7 = vector22;
		obj = obj30;
		num6 = num48;
		vector5 = vector23;
		num5 = num49;
		num7 = num50;
		reference = ref reference8;
		if (obj36 == null)
		{
			object obj37 = array + num50;
			object obj38 = obj37 + 32;
			obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
			// not recovered: Method not found @1833880
			return (byte)(int)loadoutScreen != 0;
		}
		goto IL_136a;
		IL_0fa1:
		bool flag29 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference7) == null;
		object obj39 = !flag29;
		if (obj39 == null)
		{
			array = loadoutScreen._0024VymXRe;
			bool flag30 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
			nint num51 = (nint)ex;
			if (!flag30)
			{
				bool flag31 = loadoutScreen._0024VymXRe == null;
				reference6 = ref reference7;
				if (flag31)
				{
					goto IL_130e;
				}
				bool flag32 = array.Length < num7;
				object obj40 = !flag32;
				object obj41 = array.Length - num7;
				bool flag33 = obj41 == null;
				object obj42 = ~obj40;
				object obj43 = obj42 | flag33;
				if (obj43 != null)
				{
					goto IL_136a;
				}
				object obj44 = loadoutScreen._0024VymXRe + num7;
				num51 = (nint)array;
				// not recovered: Unmanaged memory load: [v67 @ X9_v11 (Il2CppClass<$CdMeoW[]>)+40]
				num49 = 0;
				ref Vector3 reference9 = ref reference2;
				// not recovered: Unmanaged memory load: [v1055 @ X8_v18+20]
				object obj45 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref reference9, 0));
				bool flag34 = obj45 == null;
				LoadoutScreen loadoutScreen2 = (LoadoutScreen)(!flag34);
				// not recovered: Method not found @1833984
				object obj46 = default;
				bool flag35 = obj46 == null;
				object obj47 = !flag35;
				obj17 = obj18;
				obj15 = obj19;
				obj29 = obj22;
				ex4 = (IndexOutOfRangeException)num51;
				reference3 = ref reference4;
				num26 = num;
				num27 = num3;
				vector9 = vector;
				num12 = num35;
				num13 = num36;
				vector11 = vector13;
				num9 = num37;
				vector12 = vector2;
				vector8 = vector4;
				num46 = num38;
				vector19 = vector14;
				vector20 = vector15;
				num47 = num8;
				vector21 = vector6;
				vector22 = vector7;
				obj30 = obj;
				num48 = num6;
				vector23 = vector5;
				loadoutScreen = loadoutScreen2;
				num50 = num7;
				reference8 = ref reference;
				if (obj47 != null)
				{
					goto IL_1773;
				}
				// not recovered: Method not found @1833D8C
				ArgumentNullException ex11 = new ArgumentNullException();
				loadoutScreen = loadoutScreen2;
				num5 = 0;
			}
			bool flag36 = array == null;
			object obj48 = !flag36;
			obj17 = obj18;
			obj15 = obj19;
			obj29 = obj22;
			ex4 = (IndexOutOfRangeException)num51;
			reference3 = ref reference4;
			num26 = num;
			num27 = num3;
			vector9 = vector;
			num12 = num35;
			num13 = num36;
			vector11 = vector13;
			num9 = num37;
			vector12 = vector2;
			vector8 = vector4;
			num46 = num38;
			vector19 = vector14;
			vector20 = vector15;
			num47 = num8;
			vector21 = vector6;
			vector22 = vector7;
			obj30 = obj;
			num48 = num6;
			vector23 = vector5;
			num49 = num5;
			num50 = num7;
			reference8 = ref reference;
			reference6 = ref reference7;
			ex = (IndexOutOfRangeException)num51;
			if (obj48 != null)
			{
				goto IL_0e80;
			}
			goto IL_130e;
		}
		goto IL_1378;
		IL_130e:
		NullReferenceException ex12 = new NullReferenceException();
		reference7 = ref reference6;
		goto IL_1324;
		IL_1332:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1340;
		IL_1324:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_1332;
	}

	[Token(Token = "0x6000F0A")]
	[Address(RVA = "0x19EDD80", Offset = "0x19E9D80", Length = "0x300")]
	public bool _0024VRPWtZ(int _1)
	{
		_0024CdMeoW[] array = _0024VymXRe;
		if (_0024VymXRe == null)
		{
			goto IL_0529;
		}
		int num = default;
		bool flag = array.Length < num;
		object obj = !flag;
		object obj2 = array.Length - num;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		GearLocker gearLocker;
		bool flag6;
		if (obj4 == null)
		{
			object obj5 = _0024VymXRe + num;
			// not recovered: Unmanaged memory load: [v183 @ X8_v6+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v183 @ X8_v6+20]
			if ((nint)0 == 0 || ~(_0024aWnQiF ? 1u : 0u) == 0)
			{
				return false;
			}
			_ = 1065353216;
			GameMenu._0024DpbNTp();
			// not recovered: Unmanaged memory load: [v75 @ X22_v3+48]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v75 @ X22_v3+48]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v75 @ X22_v3+48]
				if ((nint)0 != 3)
				{
					// not recovered: Unmanaged memory load: [3CD5DC0]
					object obj8 = 0;
					object obj9 = obj8;
					bool flag3 = _0024YyMhdq == 2;
					// not recovered: Unmanaged memory load: [v328 @ X9_v10+98]
					object obj10 = 0;
					gearLocker = (GearLocker)obj10;
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CD4C20]
						object obj11 = 0;
						object obj12 = obj11;
						// not recovered: Unmanaged memory load: [v384 @ X8_v40+98]
						object obj13 = 0;
						if (obj13 == null)
						{
							goto IL_0529;
						}
						bool flag4 = ((Loadout)obj13)._0024yOjqiO;
						bool flag5 = !flag4;
						object obj14 = !flag5;
						if (obj14 != null)
						{
							goto IL_014c;
						}
						// not recovered: Unmanaged memory load: [v75 @ X22_v3+48]
						obj7 = 0;
					}
					if ((nint)obj7 == 1)
					{
						if (_0024YyMhdq != 0)
						{
							if (obj10 != null)
							{
								// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
								num = 0;
								// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
								((GearLocker)obj10)._0024zcJxEh(0);
								goto IL_0141;
							}
						}
						else if (obj10 != null)
						{
							// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
							num = 0;
							// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
							((GearLocker)obj10)._0024XZEard(0);
							goto IL_0141;
						}
					}
					else if (_0024YyMhdq != 0)
					{
						if (_0024YyMhdq != 2)
						{
							if (obj10 != null)
							{
								// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
								flag6 = ((GearLocker)obj10)._0024JupPAd(0);
								goto IL_0391;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4C20]
							object obj15 = 0;
							object obj16 = obj15;
							// not recovered: Unmanaged memory load: [v405 @ X8_v33+98]
							object obj17 = 0;
							if (obj17 != null)
							{
								// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
								num = 0;
								// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
								bool flag7 = ((Loadout)obj17)._0024rEnTFh(0);
								goto IL_0141;
							}
						}
					}
					else if (obj10 != null)
					{
						// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
						flag6 = ((GearLocker)obj10)._0024wQudbj(0);
						goto IL_0391;
					}
					goto IL_0529;
				}
				_0024aWnQiF = true;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
				num = 0;
				// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
				_0024NbyHUU(0);
			}
			goto IL_0141;
		}
		goto IL_0537;
		IL_0537:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0529:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0537;
		IL_0141:
		_0024Ywsolz();
		goto IL_014c;
		IL_0391:
		_0024Ywsolz();
		bool flag8 = !flag6;
		object obj18 = !flag8;
		if (obj18 != null)
		{
			goto IL_014c;
		}
		GearLocker.Skin[] skins = gearLocker.skins;
		if (gearLocker.skins != null)
		{
			// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
			bool flag9 = (nint)0 < (nint)skins.Length;
			object obj19 = !flag9;
			if (obj19 != null)
			{
				goto IL_0537;
			}
			GearLocker.Skin[] skins2 = gearLocker.skins;
			// not recovered: Unmanaged memory load: [v75 @ X22_v3+4C]
			object obj20 = skins2 + 0;
			// not recovered: Unmanaged memory load: [v415 @ X8_v20+20]
			if ((nint)0 != 0)
			{
				TextMeshPro textMeshPro = _0024OQQuwY;
				int num2 = GearLocker._0024yOjqiO;
				int num3 = default;
				string text = num3.ToString();
				// not recovered: Unmanaged memory load: [3CD7120]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [3CD7118]
				object obj22 = 0;
				string text2 = (string)obj21 + text + (string)obj22;
				if ((object)_0024OQQuwY != null)
				{
					nint num4 = (nint)textMeshPro;
					// not recovered: Indirect call: [v168 @ X8_v26 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
					TextMeshPro textMeshPro2 = _0024OQQuwY;
					if ((object)_0024OQQuwY != null)
					{
						nint num5 = (nint)textMeshPro2;
						// not recovered: Indirect call: [v428 @ X8_v27 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
						goto IL_014c;
					}
				}
			}
		}
		goto IL_0529;
		IL_014c:
		return true;
	}

	[Token(Token = "0x6000F0B")]
	[Address(RVA = "0x19EE080", Offset = "0x19EA080", Length = "0x4")]
	private void Update()
	{
		_0024geXtMp();
	}

	[Token(Token = "0x6000F0C")]
	[Address(RVA = "0x19EC2E0", Offset = "0x19E82E0", Length = "0xAC")]
	private void _0024YigsTH(Renderer _1, Color _2)
	{
		_0024zKkfYy.Clear();
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		_0024zKkfYy.SetColor((string)obj, _2);
		_1.SetPropertyBlock(_0024zKkfYy);
	}

	[Token(Token = "0x6000F0D")]
	[Address(RVA = "0x19EE084", Offset = "0x19EA084", Length = "0x538")]
	private unsafe void _0024geXtMp()
	{
		bool flag = _0024lToQXB == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		UnityEngine.Object obj3 = (UnityEngine.Object)66646016;
		object obj32 = default;
		NullReferenceException ex3 = default;
		nint num18 = default;
		NullReferenceException ex13;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD7098]
			object obj4 = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024lToQXB).GetEnumerator();
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj5 = 10604544 + 1400;
			object obj6 = 0;
			object obj7 = 0;
			NullReferenceException ex = (NullReferenceException)(&enumerator);
			List<System.__Canon>.Enumerator enumerator4 = default;
			List<System.__Canon>.Enumerator enumerator3 = enumerator4;
			obj3 = (UnityEngine.Object)66646016;
			object obj31 = default;
			double num17 = default;
			object obj40 = default;
			object obj43 = default;
			while (enumerator.MoveNext())
			{
				bool flag2 = obj2 == null;
				bool flag3 = false;
				if (flag2)
				{
					goto IL_0951;
				}
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+50]
				double num = 0.0;
				float deltaTime = Time.deltaTime;
				double num2 = 0.0;
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+50]
				double num3 = num2 - 0.0;
				float num4 = deltaTime * 6f;
				float num5 = deltaTime * 6f;
				float num6 = 0f - num5;
				bool flag4 = num3 < 0.0;
				object obj8 = num3 ^ num3;
				object obj9 = num3 & obj8;
				bool flag5 = (nint)obj9 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag6 = flag4 == flag5;
				object obj10 = !flag6;
				object obj11 = ~obj10;
				if (obj11 != null)
				{
					num6 = num4;
				}
				bool flag7 = num3 < (double)num4;
				object obj12 = !flag7;
				float num7 = (float)num3 - num4;
				bool flag8 = num7 == 0f;
				float num8 = (float)num + num6;
				object obj13 = !flag8;
				object obj14 = obj12 & obj13;
				object obj15 = ~obj14;
				enumerator3 = ((obj15 != null) ? ((List<System.__Canon>.Enumerator)0) : ((List<System.__Canon>.Enumerator)num8));
				_0024CdMeoW[] array = _0024VymXRe;
				bool flag9 = _0024VymXRe == null;
				flag3 = false;
				if (flag9)
				{
					goto IL_095f;
				}
				ex = (NullReferenceException)array.Length;
				bool flag10 = array.Length == 0;
				flag3 = false;
				if (flag10)
				{
					goto IL_0943;
				}
				double num9;
				bool flag14;
				if (obj2 != array[0])
				{
					bool flag11 = array.Length == 1;
					flag3 = false;
					if (flag11)
					{
						goto IL_096d;
					}
					object obj16 = obj2 - (object)array[1];
					bool flag12 = obj16 == null;
					bool flag13 = !flag12;
					object obj17 = !flag13;
					object obj18 = ~obj17;
					num9 = ((obj18 != null) ? 0.0 : 0.5);
					flag14 = flag12;
				}
				else
				{
					flag14 = true;
					num9 = 0.5;
				}
				double num10 = num9 - (double)enumerator3;
				bool flag15 = num10 < 0.0;
				bool flag16 = num10 == 0.0;
				object obj19 = num9 ^ enumerator3;
				object obj20 = num9 ^ num10;
				object obj21 = obj19 & obj20;
				bool flag17 = (nint)obj21 < 0;
				object obj22 = obj4;
				bool flag18 = flag15 == flag17;
				object obj23 = !flag16;
				object obj24 = flag18 & obj23;
				obj15 = ~obj24;
				List<System.__Canon>.Enumerator enumerator5 = ((obj15 != null) ? enumerator3 : ((List<System.__Canon>.Enumerator)num9));
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
				object obj27;
				if ((nint)0 != 0)
				{
					bool flag19 = obj6 == null;
					object obj25 = !flag19;
					if (obj25 == null)
					{
						obj6 = 1;
					}
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					object obj26 = 0;
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					ex = (NullReferenceException)((nint)0 + (nint)40);
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					obj27 = (nint)0 + (nint)48;
				}
				else
				{
					bool flag20 = obj6 == null;
					object obj28 = !flag20;
					if (obj28 == null)
					{
						obj6 = 1;
					}
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					object obj26 = 0;
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					ex = (NullReferenceException)((nint)0 + (nint)24);
					// not recovered: Unmanaged memory load: [v976 @ X0_v67+98]
					obj27 = (nint)0 + (nint)32;
				}
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
				double num11;
				Color color;
				object obj29;
				object obj30;
				double num13;
				if ((nint)0 == 3)
				{
					bool flag21 = enumerator5 < (object)0;
					num11 = 0.0;
					if (!flag21)
					{
						bool flag22 = enumerator5 <= (object)1.0;
						num11 = (double)enumerator5;
						if (!flag22)
						{
							num11 = 1.0;
						}
					}
					color = _0024iSOPAd;
					// not recovered: Unmanaged memory load: [this @ X0 (LoadoutScreen)+58]
					obj29 = 0;
					obj30 = _0024iSOPAd * obj31;
					// not recovered: Unmanaged memory load: [this @ X0 (LoadoutScreen)+58]
					double num12 = 0.0;
					// not recovered: Unmanaged memory load: [A1DCF0]
					num13 = num12 * 0.0;
					goto IL_0f86;
				}
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
				ex = (NullReferenceException)0;
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
				if ((nint)0 == 1)
				{
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
					if ((nint)0 != 0)
					{
						bool flag23 = enumerator5 < (object)0;
						num11 = 0.0;
						if (!flag23)
						{
							bool flag24 = enumerator5 <= (object)1.0;
							num11 = (double)enumerator5;
							if (!flag24)
							{
								num11 = 1.0;
							}
						}
						// not recovered: Unmanaged memory load: [this @ X0 (LoadoutScreen)+58]
						num13 = 0.0 * 0.5;
						// not recovered: Unmanaged memory load: [this @ X0 (LoadoutScreen)+58]
						nint num14 = 0;
						// not recovered: Unmanaged memory load: [A1DF48]
						obj29 = num14 * 0;
						obj30 = _0024iSOPAd * 63;
						color = _0024iSOPAd * enumerator4;
						goto IL_0f86;
					}
				}
				double num15;
				if (ex != null)
				{
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
					if ((nint)0 == 2)
					{
						bool flag25 = enumerator5 < (object)0.75;
						num15 = 0.75;
						if (flag25)
						{
							goto IL_0d63;
						}
					}
				}
				bool flag26 = enumerator5 < (object)0;
				num15 = 0.0;
				if (!flag26)
				{
					bool flag27 = enumerator5 <= (object)1.0;
					num15 = (double)enumerator5;
					if (!flag27)
					{
						num15 = 1.0;
					}
				}
				goto IL_0d63;
				IL_09bb:
				NullReferenceException ex2 = new NullReferenceException();
				obj = 0;
				obj32 = 0;
				enumerator = enumerator4;
				ex3 = (NullReferenceException)(&enumerator);
				goto IL_09ee;
				IL_0fe7:
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+20]
				Color color2;
				_0024YigsTH((Renderer)0, color2);
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+28]
				obj3 = (UnityEngine.Object)0;
				bool flag28 = obj7 == null;
				object obj33 = !flag28;
				if (obj33 == null)
				{
					obj7 = 1;
				}
				bool flag29 = obj3;
				bool flag30 = !flag29;
				flag3 = false;
				double num16;
				if (!flag30)
				{
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+28]
					bool flag31 = (nint)0 == 0;
					num16 = 1.0;
					num3 = num17;
					num = (double)enumerator5;
					enumerator3 = (List<System.__Canon>.Enumerator)color2;
					flag3 = false;
					if (flag31)
					{
						goto IL_0989;
					}
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+28]
					GameObject gameObject = ((Component)0).gameObject;
					bool flag32 = (object)gameObject == null;
					num16 = 1.0;
					num3 = num17;
					num = (double)enumerator5;
					enumerator3 = (List<System.__Canon>.Enumerator)color2;
					flag3 = false;
					if (flag32)
					{
						goto IL_097b;
					}
					bool activeSelf = gameObject.activeSelf;
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
					bool flag33 = (nint)0 == (activeSelf ? 1 : 0);
					ex = (NullReferenceException)activeSelf;
					flag3 = false;
					if (!flag33)
					{
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+28]
						bool flag34 = (nint)0 == 0;
						num16 = 1.0;
						num3 = num17;
						num = (double)enumerator5;
						ex = (NullReferenceException)activeSelf;
						enumerator3 = (List<System.__Canon>.Enumerator)color2;
						num18 = unchecked((nint)null);
						if (flag34)
						{
							goto IL_09ad;
						}
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+28]
						GameObject gameObject2 = ((Component)0).gameObject;
						bool flag35 = (object)gameObject2 == null;
						num16 = 1.0;
						num3 = num17;
						num = (double)enumerator5;
						ex = (NullReferenceException)activeSelf;
						enumerator3 = (List<System.__Canon>.Enumerator)color2;
						num18 = unchecked((nint)null);
						if (flag35)
						{
							goto IL_09bb;
						}
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
						flag3 = false;
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
						gameObject2.SetActive(value: false);
						ex = (NullReferenceException)activeSelf;
					}
				}
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+55]
				bool flag36 = (nint)0 == 0;
				object obj34 = !flag36;
				// not recovered: Unmanaged memory load: [A1DF18]
				num = 0.0;
				if (obj34 == null)
				{
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
					object obj35;
					if ((nint)0 == 3)
					{
						obj35 = 1;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+54]
						obj35 = 0;
					}
					ex = (NullReferenceException)(obj35 | flag14);
					bool flag37 = ex == null;
					object obj36 = !flag37;
					num = 1.0;
					if (obj36 == null)
					{
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+48]
						object obj37 = -2;
						bool flag38 = obj37 == null;
						// not recovered: Unmanaged memory load: [v258 @ X25_v1+v1255 @ Z_v29 (System.Boolean)*4]
						num = 0.0;
					}
				}
				// not recovered: Unmanaged memory load: [v142 @ stack_-B8+30]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+30]
					float alpha = ((TMP_Text)0).alpha;
					bool flag39 = (double)alpha == num;
					num16 = 1.0;
					num3 = num17;
					enumerator3 = (List<System.__Canon>.Enumerator)alpha;
					if (flag39)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v142 @ stack_-B8+30]
					bool flag40 = (nint)0 == 0;
					num16 = 1.0;
					num3 = num17;
					enumerator3 = (List<System.__Canon>.Enumerator)alpha;
					flag3 = false;
					if (!flag40)
					{
						// not recovered: Unmanaged memory load: [v142 @ stack_-B8+30]
						((TMP_Text)0).alpha = (float)num;
						num16 = 1.0;
						num3 = num17;
						enumerator3 = (List<System.__Canon>.Enumerator)num;
						continue;
					}
					goto IL_0997;
				}
				NullReferenceException ex4 = new NullReferenceException();
				num16 = 1.0;
				num3 = num17;
				enumerator3 = (List<System.__Canon>.Enumerator)color2;
				goto IL_0943;
				IL_097b:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_0989;
				IL_0d63:
				// not recovered: Unmanaged memory load: [v988 @ X8_v27+40]
				num13 = 0.0 - (double)obj27;
				// not recovered: Unmanaged memory load: [v988 @ X8_v27+38]
				object obj38 = 0 - ex;
				object obj39 = obj38 * obj40;
				double num19 = num13 * num15;
				color2 = (Color)((object)ex + obj39);
				num4 = (float)obj27 + (float)num19;
				goto IL_0fe7;
				IL_09ad:
				NullReferenceException ex6 = new NullReferenceException();
				goto IL_09bb;
				IL_096d:
				IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
				goto IL_097b;
				IL_0997:
				NullReferenceException ex8 = new NullReferenceException();
				num18 = (flag3 ? 1 : 0);
				goto IL_09ad;
				IL_095f:
				NullReferenceException ex9 = new NullReferenceException();
				goto IL_096d;
				IL_0943:
				IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
				goto IL_0951;
				IL_0951:
				NullReferenceException ex11 = new NullReferenceException();
				goto IL_095f;
				IL_0f86:
				object obj41 = color - obj30;
				double num20 = (double)obj29 - num13;
				object obj42 = obj41 * obj43;
				double num21 = num20 * num11;
				color2 = (Color)(obj30 + obj42);
				double num22 = num13 + num21;
				num4 = (float)num22;
				goto IL_0fe7;
				IL_0989:
				NullReferenceException ex12 = new NullReferenceException();
				goto IL_0997;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			obj32 = 0;
			enumerator = enumerator4;
			num18 = unchecked((nint)null);
			ex3 = (NullReferenceException)(&enumerator);
			ex13 = (NullReferenceException)(&enumerator);
			goto IL_08ef;
		}
		goto IL_09ee;
		IL_0e91:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_09fc:
		// not recovered: Method not found @186C100
		object obj44;
		OutOfMemoryException ex14;
		if (num18 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj44 = obj32;
		}
		else
		{
			bool flag41 = num18 != 1;
			OutOfMemoryException ex15 = default;
			ex14 = ex15;
			if (flag41)
			{
				goto IL_0e91;
			}
			// not recovered: Method not found @3AE3D70
			object obj45 = default;
			obj44 = obj45;
			// not recovered: Method not found @3AE3D80
			obj32 = obj45;
		}
		// not recovered: Method not found @277284C
		bool flag42 = obj44 == null;
		num18 = unchecked((nint)null);
		ex13 = ex3;
		if (flag42)
		{
			goto IL_08ef;
		}
		OutOfMemoryException ex16 = new OutOfMemoryException();
		num18 = unchecked((nint)null);
		ex14 = ex16;
		goto IL_0e91;
		IL_08ef:
		bool flag43 = obj == null;
		object obj46 = !flag43;
		if (obj46 == null)
		{
			return;
		}
		goto IL_09fc;
		IL_09ee:
		ex13 = new NullReferenceException();
		goto IL_09fc;
	}

	[Token(Token = "0x6000F0E")]
	[Address(RVA = "0x19EE5BC", Offset = "0x19EA5BC", Length = "0xF0")]
	public LoadoutScreen()
	{
		// not recovered: Unmanaged memory load: [3CD7128]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7138]
		object obj3 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj4 = this + 40;
		obj4 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj5 = this + 48;
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 56;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000F0F")]
	[Address(RVA = "0x19EE6AC", Offset = "0x19EA6AC", Length = "0x2F0")]
	static LoadoutScreen()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD49B8]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v136 @ X20_v4-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD7178]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v111 @ X20_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CD7150]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [3CD7098]
					object obj13 = 0;
					object obj14 = obj4 + 48;
					obj14 = obj12;
					// not recovered: Method not found @1833880
					object obj15 = obj13;
					// not recovered: Unmanaged memory load: [v249 @ X8_v14+98]
					object obj16 = 0;
					obj16 = obj4;
					object obj17 = obj13;
					// not recovered: Method not found @1833880
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [v115 @ X0_v18+18]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD7158]
						object obj18 = 0;
						object obj20 = default;
						object obj19 = obj20 + 32;
						obj19 = obj18;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v165 @ X20_v8-8]
						object obj21 = 0 & 0xFFFFFFFEL;
						if (obj21 != null)
						{
							// not recovered: Unmanaged memory load: [3CD7168]
							object obj22 = 0;
							object obj23 = obj20 + 40;
							obj23 = obj22;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v112 @ X20_v10-10]
							bool flag3 = (nint)0 < (nint)2;
							object obj24 = !flag3;
							// not recovered: Unmanaged memory load: [v112 @ X20_v10-10]
							object obj25 = -2;
							bool flag4 = obj25 == null;
							object obj26 = ~obj24;
							object obj27 = obj26 | flag4;
							if (obj27 == null)
							{
								// not recovered: Unmanaged memory load: [3CD7140]
								object obj28 = 0;
								object obj29 = obj20 + 48;
								obj29 = obj28;
								// not recovered: Method not found @1833880
								object obj30 = obj13;
								// not recovered: Unmanaged memory load: [v276 @ X8_v26+98]
								object obj31 = 0;
								// not recovered: Unmanaged memory load: [v276 @ X8_v26+98]
								object obj32 = (nint)0 + (nint)8;
								// not recovered: Method not found @1833880
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [v116 @ X0_v29+18]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [3CD7160]
									object obj33 = 0;
									object obj35 = default;
									object obj34 = obj35 + 32;
									obj34 = obj33;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v166 @ X20_v12-8]
									object obj36 = 0 & 0xFFFFFFFEL;
									if (obj36 != null)
									{
										// not recovered: Unmanaged memory load: [3CD7170]
										object obj37 = 0;
										object obj38 = obj35 + 40;
										obj38 = obj37;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v167 @ X20_v14-10]
										bool flag5 = (nint)0 < (nint)2;
										object obj39 = !flag5;
										// not recovered: Unmanaged memory load: [v167 @ X20_v14-10]
										object obj40 = -2;
										bool flag6 = obj40 == null;
										object obj41 = ~obj39;
										object obj42 = obj41 | flag6;
										if (obj42 == null)
										{
											// not recovered: Unmanaged memory load: [3CD7148]
											object obj43 = 0;
											object obj44 = obj35 + 48;
											obj44 = obj43;
											// not recovered: Method not found @1833880
											object obj45 = obj13;
											// not recovered: Unmanaged memory load: [v297 @ X8_v37+98]
											object obj46 = 0;
											// not recovered: Unmanaged memory load: [v297 @ X8_v37+98]
											object obj47 = (nint)0 + (nint)16;
											// not recovered: Method not found @1833880
											object obj48 = obj13;
											// not recovered: Unmanaged memory load: [v301 @ X8_v39+98]
											object obj49 = 0;
											// not recovered: Unmanaged memory load: [A1F480]
											_ = 0;
											// not recovered: Unmanaged memory load: [v301 @ X8_v39+98]
											object obj50 = 0;
											// not recovered: Unmanaged memory load: [A1E0F0]
											_ = 0;
											// not recovered: Unmanaged memory load: [v301 @ X8_v39+98]
											object obj51 = 0;
											// not recovered: Unmanaged memory load: [A1E590]
											_ = 0;
											// not recovered: Unmanaged memory load: [v301 @ X8_v39+98]
											object obj52 = 0;
											// not recovered: Unmanaged memory load: [A1F050]
											_ = 0;
											return;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
