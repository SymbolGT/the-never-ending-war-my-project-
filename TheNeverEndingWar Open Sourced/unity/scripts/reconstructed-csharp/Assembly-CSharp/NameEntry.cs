using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[Token(Token = "0x200010E")]
public class NameEntry : MonoBehaviour
{
	[Token(Token = "0x200010F")]
	private class _0024YldjNB
	{
		[Token(Token = "0x400094D")]
		[FieldOffset(Offset = "0x10")]
		public string _0024vOVxwk;

		[Token(Token = "0x400094E")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024fsxwFB;

		[Token(Token = "0x400094F")]
		[FieldOffset(Offset = "0x20")]
		public Vector2 _0024mGMrTn;

		[Token(Token = "0x4000950")]
		[FieldOffset(Offset = "0x28")]
		public Renderer _0024hmhedp;

		[Token(Token = "0x4000951")]
		[FieldOffset(Offset = "0x30")]
		public TextMeshPro _0024FUkwtE;

		[Token(Token = "0x4000952")]
		[FieldOffset(Offset = "0x38")]
		public float _0024ugAsPR;

		[Token(Token = "0x6000789")]
		[Address(RVA = "0x1AF2400", Offset = "0x1AEE400", Length = "0x8")]
		public _0024YldjNB()
		{
		}
	}

	[Token(Token = "0x400093F")]
	private const string _0024rsQLCk = "name_asked";

	[Token(Token = "0x4000940")]
	private static readonly string[] _0024PqcOFC;

	[Token(Token = "0x4000941")]
	private static readonly string[] _0024ACtank;

	[Token(Token = "0x4000942")]
	private static readonly string[] _0024ePoOmH;

	[CompilerGenerated]
	[Token(Token = "0x4000943")]
	[FieldOffset(Offset = "0x20")]
	private bool _0024AcVcAU;

	[Token(Token = "0x4000944")]
	[FieldOffset(Offset = "0x28")]
	private readonly List<_0024YldjNB> _0024ANKixx;

	[Token(Token = "0x4000945")]
	[FieldOffset(Offset = "0x30")]
	private readonly _0024YldjNB[] _0024gpaetr;

	[Token(Token = "0x4000946")]
	[FieldOffset(Offset = "0x38")]
	private MaterialPropertyBlock _0024ayERmw;

	[Token(Token = "0x4000947")]
	[FieldOffset(Offset = "0x40")]
	private TextMeshPro _0024dBxbHK;

	[Token(Token = "0x4000948")]
	[FieldOffset(Offset = "0x48")]
	private TextMeshPro _0024uSSuId;

	[Token(Token = "0x4000949")]
	[FieldOffset(Offset = "0x50")]
	private _0024YldjNB _0024GXbzdt;

	[Token(Token = "0x400094A")]
	[FieldOffset(Offset = "0x58")]
	private Color _0024aztxPy;

	[Token(Token = "0x400094B")]
	[FieldOffset(Offset = "0x68")]
	private string _0024OBavyh;

	[Token(Token = "0x400094C")]
	[FieldOffset(Offset = "0x70")]
	private string _0024FRonDu;

	[Token(Token = "0x170000FD")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x1AF1A84", Offset = "0x1AEDA84", Length = "0x8")]
		get
		{
			return _0024AcVcAU;
		}
		[CompilerGenerated]
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x1AF1A8C", Offset = "0x1AEDA8C", Length = "0x8")]
		private set
		{
			_0024AcVcAU = value;
		}
	}

	[Token(Token = "0x170000FE")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x600077E")]
		[Address(RVA = "0x1AF1A94", Offset = "0x1AEDA94", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDA9D8]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 0);
			bool flag = num == 1;
			bool result = false;
			if (!flag)
			{
				string text = PlayerStats._0024JjvyOM();
				if (text == null)
				{
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				if (text._stringLength == 9)
				{
					// not recovered: Unmanaged memory load: [3CD99D0]
					object value = 0;
					if (text.StartsWith((string)value))
					{
						string s = text.Substring(5);
						result = int.TryParse(s, out var _);
						goto IL_011f;
					}
				}
				result = false;
			}
			goto IL_011f;
			IL_011f:
			return result;
		}
	}

	[Token(Token = "0x600077F")]
	[Address(RVA = "0x1AF1B60", Offset = "0x1AEDB60", Length = "0x114")]
	public static NameEntry _0024VPdItf(Transform _1, Vector3 _2, GameMenu _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA9E0]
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
					// not recovered: Unmanaged memory load: [3CDA9E8]
					object obj3 = 0;
					transform2.localPosition = _2;
					// not recovered: Method not found @1E8AC94
					NameEntry nameEntry = default;
					if ((object)nameEntry != null)
					{
						nameEntry._0024annIjO(_3);
						return nameEntry;
					}
				}
			}
		}
		return (NameEntry)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000780")]
	[Address(RVA = "0x1AF1C74", Offset = "0x1AEDC74", Length = "0x468")]
	private void _0024annIjO(GameMenu _1)
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 56;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5DD8]
			object _2 = 0;
			// not recovered: Unmanaged memory load: [3CDA9F0]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [3CD70D0]
			object _4 = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object _5 = 0;
			// not recovered: Unmanaged memory load: [3CDA9F8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7548]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDAA08]
			object obj5 = 0;
			_0024aztxPy = _1.buttonColor;
			Transform _6 = transform;
			// not recovered: Unmanaged memory load: [A1D79C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D71C]
			TextMeshPro textMeshPro = _1._0024BpZxtD(_6, (string)_2, (string)_3, (Vector3)0, (Vector2)num, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Center);
			object obj6 = this + 64;
			obj6 = textMeshPro;
			// not recovered: Method not found @1833880
			Transform _7 = transform;
			// not recovered: Unmanaged memory load: [A1DCDC]
			float num2 = 0f;
			// not recovered: Unmanaged memory load: [A1D79C]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [A1DBC4]
			TextMeshPro textMeshPro2 = _1._0024BpZxtD(_7, (string)_4, (string)_5, (Vector3)0, (Vector2)num3, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Center);
			object obj7 = this + 72;
			obj7 = textMeshPro2;
			// not recovered: Method not found @1833880
			string text = (string)obj3;
			_0024UGkRVt((string)obj3, _2: false);
			object obj8 = obj4;
			char c = '\0';
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [A1D79C]
			Vector2 vector = (Vector2)0;
			bool flag = false;
			// not recovered: Unmanaged memory load: [A1D9F8]
			Vector2 vector2 = (Vector2)0;
			Vector2 vector3 = (Vector2)0;
			object obj10 = 0;
			c = '\0';
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [A1DCDC]
			float num4 = 0f;
			// not recovered: Unmanaged memory load: [A1D79C]
			Vector2 vector4 = (Vector2)0;
			bool flag2 = false;
			// not recovered: Unmanaged memory load: [A1D9F8]
			Vector2 vector5 = (Vector2)0;
			Vector2 vector6 = (Vector2)0;
			object obj12 = 0;
			object obj13 = 0;
			string text2 = (string)obj3;
			object obj14 = obj4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v251 @ X0_v29+98]
				object obj15 = 0;
				object obj16 = obj15;
				if (obj15 == null)
				{
					break;
				}
				object obj17 = obj11;
				// not recovered: Unmanaged memory load: [v342 @ X8_v17+18]
				if ((nint)obj17 < 0)
				{
					object obj18 = 0 - obj11;
					// not recovered: Unmanaged memory load: [A1D728]
					Vector2 vector7 = (Vector2)(obj18 * 0);
					int num5 = 0;
					while (true)
					{
						object obj19 = obj11;
						// not recovered: Unmanaged memory load: [v342 @ X8_v17+18]
						bool flag3 = (nint)obj19 < 0;
						object obj20 = !flag3;
						if (obj20 != null)
						{
							break;
						}
						object obj21 = obj16 + obj11;
						// not recovered: Unmanaged memory load: [v513 @ X8_v18+20]
						string text3 = (string)0;
						// not recovered: Unmanaged memory load: [v513 @ X8_v18+20]
						if ((nint)0 == 0)
						{
							goto end_IL_060b;
						}
						if (num5 < text3._stringLength)
						{
							// not recovered: Unmanaged memory load: [v513 @ X8_v18+20]
							char c2 = ((string)0)[num5];
							bool flag4 = obj12 == null;
							object obj22 = !flag4;
							if (obj22 == null)
							{
								obj12 = 1;
							}
							string text4 = c.ToString();
							object obj23 = obj4;
							// not recovered: Unmanaged memory load: [v532 @ X8_v21+98]
							object obj24 = 0;
							object obj25 = obj24;
							if (obj24 == null)
							{
								goto end_IL_060b;
							}
							object obj26 = obj11;
							// not recovered: Unmanaged memory load: [v263 @ X8_v23+18]
							bool flag5 = (nint)obj26 < 0;
							object obj27 = !flag5;
							if (obj27 != null)
							{
								break;
							}
							object obj28 = obj24 + obj11;
							// not recovered: Unmanaged memory load: [v535 @ X8_v24+20]
							object obj29 = 0;
							// not recovered: Unmanaged memory load: [v535 @ X8_v24+20]
							if ((nint)0 == 0)
							{
								goto end_IL_060b;
							}
							// not recovered: Unmanaged memory load: [v264 @ X8_v25+10]
							object obj30 = -1;
							double num6 = (double)obj30 * -0.5;
							double num7 = (double)num5 + num6;
							// not recovered: Unmanaged memory load: [A1DF80]
							Vector2 _8 = (Vector2)(num7 * 0);
							// not recovered: Unmanaged memory load: [A1D8A8]
							nint num8 = 0;
							// not recovered: Unmanaged memory load: [A1DB18]
							_0024YldjNB obj31 = _0024yUhhkf(_1, text4, _8, (Vector2)num8, 0f);
							obj14 = obj4;
							num5++;
							// not recovered: Unmanaged memory load: [v251 @ X0_v29+98]
							object obj32 = 0;
							obj16 = obj32;
							bool flag6 = obj32 == null;
							object obj33 = !flag6;
							c = c2;
							// not recovered: Unmanaged memory load: [A1DB18]
							num4 = 0f;
							// not recovered: Unmanaged memory load: [A1D9F8]
							vector4 = (Vector2)0;
							flag2 = (byte)(int)text4 != 0;
							vector5 = vector7;
							// not recovered: Unmanaged memory load: [A1D8A8]
							vector6 = (Vector2)0;
							text2 = (string)(object)_1;
							if (obj33 == null)
							{
								goto end_IL_060b;
							}
							continue;
						}
						goto IL_053c;
					}
					goto IL_05d8;
				}
				// not recovered: Method not found @3AE3A70
				return;
				IL_053c:
				obj11++;
				bool flag7 = obj13 == null;
				object obj34 = !flag7;
				if (obj34 == null)
				{
					obj9 = obj11;
					num2 = num4;
					vector = vector4;
					flag = flag2;
					vector2 = vector5;
					vector3 = vector6;
					obj10 = obj12;
					text = text2;
					obj8 = obj14;
					obj11 = obj9;
					num4 = num2;
					vector4 = vector;
					flag2 = flag;
					vector5 = vector2;
					vector6 = vector3;
					obj12 = obj10;
					obj13 = 1;
					text2 = text;
					obj14 = obj8;
				}
				continue;
				end_IL_060b:
				break;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_05d8;
		IL_05d8:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000781")]
	[Address(RVA = "0x1AF2154", Offset = "0x1AEE154", Length = "0x2AC")]
	private _0024YldjNB _0024yUhhkf(GameMenu _1, string _2, Vector2 _3, Vector2 _4, float _5)
	{
		// not recovered: Unmanaged memory load: [3CDAA18]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		string text = (string)obj + _2;
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CDAA28]
					object obj3 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					transform.localPosition = _3;
					object obj4 = new object();
					if (obj4 != null)
					{
						object obj5 = obj4 + 16;
						obj5 = _2;
						// not recovered: Method not found @1833880
						object obj6 = obj4 + 24;
						obj6 = transform;
						// not recovered: Method not found @1833880
						if ((object)_1 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj7 = 0;
							object obj8 = obj7;
							// not recovered: Unmanaged memory load: [v294 @ X8_v8+98]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [3CD4AA0]
							object _6 = 0;
							Renderer renderer = _1._0024lyNrIz(transform, (Vector3)obj9, _4, 0f);
							object obj10 = obj4 + 40;
							obj10 = renderer;
							// not recovered: Method not found @1833880
							TextMeshPro textMeshPro = _1._0024BpZxtD(transform, (string)_6, _2, (Vector3)0, _4, _5, (Color)4575657222473777152L, TextAlignmentOptions.Center);
							object obj11 = obj4 + 48;
							obj11 = textMeshPro;
							// not recovered: Method not found @1833880
							List<System.__Canon> list = (List<System.__Canon>)(object)_0024ANKixx;
							if (_0024ANKixx != null)
							{
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag = list._size < items.Length;
									object obj12 = !flag;
									if (obj12 == null)
									{
										int size = list._size + 1;
										list._size = size;
										bool flag2 = list._size < items.Length;
										object obj13 = !flag2;
										if (obj13 != null)
										{
											goto IL_038a;
										}
										object obj14 = list._items + list._size;
										object obj15 = obj14 + 32;
										obj15 = obj4;
										// not recovered: Method not found @1833880
									}
									else
									{
										((List<System.__Canon>)(object)_0024ANKixx).AddWithResize((System.__Canon)obj4);
									}
									return (_0024YldjNB)obj4;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_038a;
		IL_038a:
		return (_0024YldjNB)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000782")]
	[Address(RVA = "0x1AF2408", Offset = "0x1AEE408", Length = "0x474")]
	public unsafe bool _0024UPDycz(int _1, Vector3 _2, Vector3 _3, ref Vector3 _4)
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
		NameEntry nameEntry = default;
		ref Vector3 reference2 = default;
		int num7 = default;
		double num8 = default;
		Vector3 vector6 = default;
		Vector3 vector7 = default;
		object obj3;
		double num9;
		double num12;
		double num13;
		Vector3 vector8;
		Vector3 vector9;
		object obj16;
		object obj18;
		double num26;
		double num27;
		Vector3 vector11;
		Vector3 vector12;
		object obj19 = default;
		object obj20 = default;
		object obj21 = default;
		IndexOutOfRangeException ex = default;
		double num35 = default;
		double num36 = default;
		Vector3 vector13 = default;
		double num37 = default;
		double num38 = default;
		Vector3 vector14 = default;
		Vector3 vector15 = default;
		ref Vector3 reference4 = default;
		object obj24 = default;
		ref Vector3 reference5;
		IndexOutOfRangeException ex2 = default;
		_0024YldjNB[] array;
		object obj31;
		nint num46;
		double num47;
		Vector3 vector18;
		Vector3 vector19;
		double num48;
		Vector3 vector20;
		Vector3 vector21;
		object obj32;
		double num49;
		Vector3 vector22;
		int num50;
		int num51;
		ref Vector3 reference6;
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
			nameEntry = this;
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
				nameEntry = this;
				reference2 = ref _4;
				num5 = 0;
				num7 = _1;
				reference = ref *(Vector3*)null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (!flag3)
				{
					Vector3 position = transform2.position;
					// not recovered: Unmanaged memory load: [3CD47E8]
					obj3 = 0;
					object obj4 = _2 * _2;
					object obj5 = vector3 * vector3;
					// not recovered: Unmanaged memory load: [A1DF8C]
					num9 = 0.0;
					object obj6 = obj4 + obj5;
					double num10 = num4 * num4;
					double num11 = num10 + (double)obj6;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					bool flag4 = !(num11 > 0.0);
					num12 = 0.0;
					num13 = 0.0;
					double num14 = 0.0;
					if (!flag4)
					{
						object obj7 = 0 - _2;
						num14 = (double)obj7 / num11;
						object obj8 = 0 - vector3;
						num13 = (double)obj8 / num11;
						object obj9 = 0.0 - num4;
						num12 = (double)obj9 / num11;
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
					object obj10 = 0;
					object obj11 = obj10;
					double num20 = num18 + num19;
					double num21 = num12 * num16;
					// not recovered: Unmanaged memory load: [v692 @ X8_v27+98]
					object obj12 = 0;
					vector8 = (Vector3)(num20 + num21);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					double num22 = num21;
					// not recovered: Unmanaged memory load: [A1DE9C]
					double num23 = num22 * 0.0;
					// not recovered: Unmanaged memory load: [v186 @ X8_v28+4]
					vector9 = (Vector3)0;
					double num24 = num23;
					// not recovered: Unmanaged memory load: [v186 @ X8_v28+4]
					double num25 = num24 - 0.0;
					bool flag6 = num25 < 0.0;
					bool flag7 = num25 == 0.0;
					// not recovered: Unmanaged memory load: [v186 @ X8_v28+4]
					object obj13 = num23 ^ 0;
					object obj14 = num23 ^ num25;
					object obj15 = obj13 & obj14;
					bool flag8 = (nint)obj15 < 0;
					bool flag9 = flag6 == flag8;
					obj16 = !flag7;
					object obj17 = flag9 & obj16;
					obj18 = ~obj17;
					Vector3 vector10;
					if (obj18 == null)
					{
						vector10 = (Vector3)num23;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v186 @ X8_v28+4]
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
							obj19 = obj18;
							obj20 = obj16;
							obj21 = obj3;
							ex = (IndexOutOfRangeException)10604544;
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
							nameEntry = this;
							reference2 = ref _4;
							num5 = 0;
							num7 = _1;
							reference = ref *(Vector3*)null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							if (!flag11)
							{
								object obj22 = _3 * vector11;
								double num39 = num2 * (double)vector11;
								object obj23 = obj2 * vector11;
								Vector3 vector16 = _2 + obj22;
								double num40 = (double)vector3 + num39;
								vector6 = (Vector3)(num4 + obj23);
								Vector3 vector17 = transform3.InverseTransformPoint(vector16);
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								// not recovered: Unmanaged memory load: [A1DE3C]
								num3 = 0.0;
								// not recovered: Unmanaged memory load: [A1DE3C]
								bool flag12 = vector16 >= (object)0;
								double num41 = num40;
								if (!flag12)
								{
									// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
									bool flag13 = vector16 >= (object)0.75;
									num41 = 0.75;
									if (!flag13)
									{
										_4.x = (float)vector16;
										_4.y = (float)num40;
										_4.z = (float)vector6;
										num41 = 0.75;
									}
								}
								bool flag14 = _0024ANKixx == null;
								obj19 = obj18;
								obj20 = obj16;
								obj21 = obj3;
								ex = (IndexOutOfRangeException)10604544;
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
								nameEntry = this;
								reference2 = ref _4;
								num5 = 0;
								num7 = _1;
								reference = ref *(Vector3*)null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								if (!flag14)
								{
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024ANKixx).GetEnumerator();
									// not recovered: Unmanaged memory load: [A1DA40]
									num37 = 0.0;
									List<System.__Canon>.Enumerator enumerator4 = default;
									List<System.__Canon>.Enumerator enumerator3 = enumerator4;
									ref Vector3 reference3 = ref *(Vector3*)null;
									while (true)
									{
										vector4 = (Vector3)enumerator3;
										while (enumerator.MoveNext())
										{
											bool flag15 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) == null;
											obj19 = obj18;
											obj20 = obj16;
											obj21 = obj3;
											obj24 = 0;
											reference5 = ref *(Vector3*)null;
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
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											nameEntry = this;
											reference2 = ref reference3;
											num5 = 0;
											num7 = _1;
											reference = ref reference4;
											enumerator = enumerator4;
											if (flag15)
											{
												goto IL_0fe6;
											}
											// not recovered: Unmanaged memory load: [v66 @ stack_-98_v9 (UnityEngine.Vector3&)+18]
											bool flag16 = (nint)0 == 0;
											obj19 = obj18;
											obj20 = obj16;
											obj21 = obj3;
											obj24 = 0;
											reference5 = ref *(Vector3*)null;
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
											obj = obj2;
											num6 = num2;
											vector5 = _3;
											nameEntry = this;
											reference2 = ref reference3;
											num5 = 0;
											num7 = _1;
											reference = ref reference4;
											enumerator = enumerator4;
											if (!flag16)
											{
												// not recovered: Unmanaged memory load: [v66 @ stack_-98_v9 (UnityEngine.Vector3&)+18]
												Vector3 localPosition = ((Transform)0).localPosition;
												// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
												// not recovered: Unmanaged memory load: [v66 @ stack_-98_v9 (UnityEngine.Vector3&)+20]
												double num42 = 0.0 * 0.5;
												num3 = num42 + num37;
												bool flag17 = vector4 < (object)num3;
												object obj25 = !flag17;
												double num43 = (double)vector4 - num3;
												bool flag18 = num43 == 0.0;
												object obj26 = !flag18;
												object obj27 = obj25 & obj26;
												if (obj27 == null)
												{
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													// not recovered: Unmanaged memory load: [v66 @ stack_-98_v9 (UnityEngine.Vector3&)+24]
													double num44 = 0.0 * 0.5;
													enumerator3 = (List<System.__Canon>.Enumerator)(num44 + num37);
													bool flag19 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num41) < System.Runtime.CompilerServices.Unsafe.As<List<System.__Canon>.Enumerator, UIntPtr>(ref enumerator3);
													object obj28 = !flag19;
													double num45 = num41 - (double)enumerator3;
													bool flag20 = num45 == 0.0;
													object obj29 = !flag20;
													object obj30 = obj28 & obj29;
													vector4 = (Vector3)enumerator3;
													if (obj30 == null)
													{
														goto IL_0998;
													}
												}
												continue;
											}
											goto IL_0ff4;
										}
										break;
										IL_0998:
										reference3 = ref reference4;
									}
									// not recovered: Method not found @277284C
									obj19 = obj18;
									obj20 = obj16;
									obj21 = obj3;
									obj24 = 0;
									reference5 = ref *(Vector3*)null;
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
									nameEntry = this;
									reference2 = ref reference3;
									num5 = 0;
									num7 = _1;
									reference = ref reference4;
									goto IL_0c54;
								}
							}
							goto IL_0fd0;
						}
					}
					array = _0024gpaetr;
					bool flag21 = _0024gpaetr == null;
					obj31 = obj24;
					reference5 = ref reference4;
					num46 = 10604544;
					num47 = num4;
					vector18 = _2;
					vector19 = vector3;
					num48 = num2;
					vector20 = _3;
					vector21 = _2;
					obj32 = obj2;
					num49 = num2;
					vector22 = _3;
					num50 = 0;
					num51 = _1;
					reference6 = ref *(Vector3*)null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj19 = obj18;
					obj20 = obj16;
					obj21 = obj3;
					ex = (IndexOutOfRangeException)10604544;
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
					nameEntry = this;
					reference2 = ref _4;
					num5 = 0;
					num7 = _1;
					reference = ref *(Vector3*)null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					if (!flag21)
					{
						goto IL_0b2b;
					}
				}
			}
		}
		goto IL_0fd0;
		IL_0ff4:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1002;
		IL_0c54:
		bool flag22 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5) == null;
		object obj33 = !flag22;
		if (obj33 == null)
		{
			_0024YldjNB[] array2 = nameEntry._0024gpaetr;
			bool flag23 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
			num46 = (nint)ex;
			if (!flag23)
			{
				bool flag24 = nameEntry._0024gpaetr == null;
				reference4 = ref reference5;
				if (flag24)
				{
					goto IL_0fd0;
				}
				bool flag25 = array2.Length < num7;
				object obj34 = !flag25;
				object obj35 = array2.Length - num7;
				bool flag26 = obj35 == null;
				object obj36 = ~obj34;
				object obj37 = obj36 | flag26;
				if (obj37 != null)
				{
					goto IL_1002;
				}
				object obj38 = nameEntry._0024gpaetr + num7;
				num46 = (nint)array2;
				// not recovered: Unmanaged memory load: [v394 @ X9_v1 (Il2CppClass<$YldjNB[]>)+40]
				num50 = 0;
				ref Vector3 reference7 = ref reference2;
				// not recovered: Unmanaged memory load: [v873 @ X8_v15+20]
				object obj39 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref reference7, 0));
				bool flag27 = obj39 == null;
				NameEntry nameEntry2 = (NameEntry)(!flag27);
				// not recovered: Method not found @1833984
				object obj40 = default;
				bool flag28 = obj40 == null;
				object obj41 = !flag28;
				obj18 = obj19;
				obj16 = obj20;
				obj3 = obj21;
				obj31 = obj24;
				num26 = num;
				num27 = num3;
				vector9 = vector;
				num12 = num35;
				num13 = num36;
				vector11 = vector13;
				num9 = num37;
				vector12 = vector2;
				vector8 = vector4;
				num47 = num38;
				vector18 = vector14;
				vector19 = vector15;
				array = nameEntry._0024gpaetr;
				num48 = num8;
				vector20 = vector6;
				vector21 = vector7;
				obj32 = obj;
				num49 = num6;
				vector22 = vector5;
				nameEntry = nameEntry2;
				num51 = num7;
				reference6 = ref reference;
				if (obj41 != null)
				{
					goto IL_1403;
				}
				// not recovered: Method not found @1833D8C
				ArgumentNullException ex5 = new ArgumentNullException();
				nameEntry = nameEntry2;
				num5 = 0;
			}
			bool flag29 = nameEntry._0024gpaetr == null;
			object obj42 = !flag29;
			obj18 = obj19;
			obj16 = obj20;
			obj3 = obj21;
			obj31 = obj24;
			num26 = num;
			num27 = num3;
			vector9 = vector;
			num12 = num35;
			num13 = num36;
			vector11 = vector13;
			num9 = num37;
			vector12 = vector2;
			vector8 = vector4;
			num47 = num38;
			vector18 = vector14;
			vector19 = vector15;
			array = nameEntry._0024gpaetr;
			num48 = num8;
			vector20 = vector6;
			vector21 = vector7;
			obj32 = obj;
			num49 = num6;
			vector22 = vector5;
			num50 = num5;
			num51 = num7;
			reference6 = ref reference;
			reference4 = ref reference5;
			ex = (IndexOutOfRangeException)num46;
			if (obj42 != null)
			{
				goto IL_0b2b;
			}
			goto IL_0fd0;
		}
		goto IL_1010;
		IL_0b2b:
		nameEntry = null;
		reference2 = ref *(Vector3*)null;
		goto IL_1403;
		IL_1530:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_0fe6:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0ff4;
		IL_1010:
		// not recovered: Method not found @186C100
		object obj43;
		OutOfMemoryException ex7;
		if (num5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			reference5 = ref *(Vector3*)1;
			obj43 = obj24;
		}
		else
		{
			bool flag30 = num5 != 1;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag30)
			{
				goto IL_1530;
			}
			// not recovered: Method not found @3AE3D70
			object obj44 = default;
			obj43 = obj44;
			// not recovered: Method not found @3AE3D80
			obj24 = obj44;
		}
		// not recovered: Method not found @277284C
		bool flag31 = obj43 == null;
		ex3 = ex2;
		num5 = 0;
		if (flag31)
		{
			goto IL_0c54;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		ex7 = ex9;
		num5 = 0;
		goto IL_1530;
		IL_1002:
		ex3 = new IndexOutOfRangeException();
		goto IL_1010;
		IL_0fd0:
		NullReferenceException ex10 = new NullReferenceException();
		reference5 = ref reference4;
		goto IL_0fe6;
		IL_1403:
		bool flag32 = array.Length < num51;
		object obj45 = !flag32;
		object obj46 = array.Length - num51;
		bool flag33 = obj46 == null;
		object obj47 = ~obj45;
		object obj48 = obj47 | flag33;
		obj19 = obj18;
		obj20 = obj16;
		obj21 = obj3;
		obj24 = obj31;
		ex = (IndexOutOfRangeException)num46;
		num = num26;
		num3 = num27;
		vector = vector9;
		num35 = num12;
		num36 = num13;
		vector13 = vector11;
		num37 = num9;
		vector2 = vector12;
		vector4 = vector8;
		num38 = num47;
		vector14 = vector18;
		vector15 = vector19;
		num8 = num48;
		vector6 = vector20;
		vector7 = vector21;
		obj = obj32;
		num6 = num49;
		vector5 = vector22;
		num5 = num50;
		num7 = num51;
		reference = ref reference6;
		if (obj48 == null)
		{
			object obj49 = array + num51;
			object obj50 = obj49 + 32;
			obj50 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
			// not recovered: Method not found @1833880
			return (byte)(int)nameEntry != 0;
		}
		goto IL_1002;
	}

	[Token(Token = "0x6000783")]
	[Address(RVA = "0x1AF287C", Offset = "0x1AEE87C", Length = "0x26C")]
	public bool _0024EiVgFn(int _1)
	{
		_0024YldjNB[] array = _0024gpaetr;
		object obj8;
		object obj23;
		if (_0024gpaetr != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_049b;
			}
			object obj5 = _0024gpaetr + _1;
			// not recovered: Unmanaged memory load: [v131 @ X8_v6+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v131 @ X8_v6+20]
			if ((nint)0 == 0 || ~(_0024AcVcAU ? 1u : 0u) == 0)
			{
				return false;
			}
			_ = 1065353216;
			GameMenu._0024DpbNTp();
			// not recovered: Unmanaged memory load: [3CDA9F8]
			object _2 = 0;
			_0024UGkRVt((string)_2, _2: false);
			// not recovered: Unmanaged memory load: [v131 @ X8_v6+20]
			if (0 == (nint)_0024GXbzdt)
			{
				_0024SJKeVH();
				goto IL_03be;
			}
			// not recovered: Unmanaged memory load: [3CDAA08]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v125 @ X21_v4+10]
			if ((string)0 == (string)obj7)
			{
				obj8 = this + 104;
				string text = (string)obj8;
				if (obj8 != null)
				{
					int length = text._stringLength - 1;
					if (text._stringLength < 1)
					{
						goto IL_03be;
					}
					string text2 = ((string)obj8).Substring(0, length);
					obj8 = text2;
					string text3 = text2;
					goto IL_04d7;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDAA10]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v125 @ X21_v4+10]
				if ((string)0 == (string)obj9)
				{
					// not recovered: Unmanaged memory load: [3CD7548]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v108 @ X0_v27+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v118 @ X8_v27+8]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v118 @ X8_v27+8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v126 @ X21_v10+18]
						int num = UnityEngine.Random.Range(0, 0);
						// not recovered: Unmanaged memory load: [v126 @ X21_v10+18]
						bool flag3 = (nint)num < (nint)0;
						object obj14 = !flag3;
						if (obj14 == null)
						{
							object obj15 = obj10;
							// not recovered: Unmanaged memory load: [v370 @ X8_v29+98]
							object obj16 = 0;
							// not recovered: Unmanaged memory load: [v116 @ X8_v30+10]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v116 @ X8_v30+10]
							if ((nint)0 == 0)
							{
								goto IL_048d;
							}
							// not recovered: Unmanaged memory load: [v118 @ X8_v27+8]
							object obj18 = (nint)0 + (nint)num;
							// not recovered: Unmanaged memory load: [v58 @ X22_v8+18]
							int num2 = UnityEngine.Random.Range(0, 0);
							// not recovered: Unmanaged memory load: [v58 @ X22_v8+18]
							bool flag4 = (nint)num2 < (nint)0;
							object obj19 = !flag4;
							if (obj19 == null)
							{
								// not recovered: Unmanaged memory load: [v116 @ X8_v30+10]
								object obj20 = (nint)0 + (nint)num2;
								// not recovered: Unmanaged memory load: [v371 @ X8_v31+20]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v355 @ X8_v33+20]
								string text4 = (string)num3 + (string)0;
								obj8 = this + 104;
								obj8 = text4;
								string text3 = text4;
								int length = 0;
								goto IL_04d7;
							}
						}
						goto IL_049b;
					}
				}
				else
				{
					object obj21 = this + 104;
					string text5 = (string)obj21;
					if (obj21 != null)
					{
						if (text5._stringLength > 11)
						{
							// not recovered: Unmanaged memory load: [3CDAA30]
							object _3 = 0;
							_0024UGkRVt((string)_3, _2: true);
							return true;
						}
						object obj22 = obj21;
						// not recovered: Unmanaged memory load: [v125 @ X21_v4+10]
						string text6 = (string)obj22 + (string)0;
						obj21 = text6;
						string text3 = text6;
						int length = 0;
						obj23 = obj21;
						goto IL_0529;
					}
				}
			}
		}
		goto IL_048d;
		IL_03be:
		return true;
		IL_04d7:
		obj23 = obj8;
		goto IL_0529;
		IL_0529:
		// not recovered: Method not found @1833880
		goto IL_03be;
		IL_048d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_049b;
		IL_049b:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000784")]
	[Address(RVA = "0x1AF2AE8", Offset = "0x1AEEAE8", Length = "0x28C")]
	private void _0024SJKeVH()
	{
		string text = _0024OBavyh;
		if (text._stringLength >= 1)
		{
			string text2 = _0024JiuSZU._0024bENowp(text);
			object _;
			if (text2._stringLength > 1)
			{
				if (_0024JiuSZU._0024szMEvd(text2))
				{
					PlayerStats._0024AGbrAn(text2);
					// not recovered: Unmanaged memory load: [3CD4C08]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v230 @ X9_v3+98]
					object obj3 = 0;
					if ((bool)(UnityEngine.Object)obj3)
					{
						object obj4 = obj;
						// not recovered: Unmanaged memory load: [v266 @ X8_v36+98]
						object obj5 = 0;
						bool flag = string.IsNullOrEmpty(text2);
						bool flag2 = !flag;
						object obj6 = !flag2;
						if (obj6 == null)
						{
							object obj7 = obj5 + 96;
							obj7 = text2;
							// not recovered: Method not found @1833880
						}
					}
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj8 = 0;
					object obj9 = obj8;
					// not recovered: Unmanaged memory load: [v286 @ X0_v26+98]
					object obj10 = 0;
					if ((bool)(UnityEngine.Object)obj10)
					{
						object obj11 = obj8;
						// not recovered: Unmanaged memory load: [v305 @ X0_v31+98]
						object obj12 = 0;
						((PlayerNetwork)obj12)._0024fquoLd();
					}
					goto IL_0151;
				}
				// not recovered: Unmanaged memory load: [3CDAA38]
				_ = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDAA40]
				_ = 0;
			}
			_0024UGkRVt((string)_, _2: true);
			return;
		}
		goto IL_0151;
		IL_0151:
		// not recovered: Unmanaged memory load: [3CDA9D8]
		object key = 0;
		PlayerPrefs.SetInt((string)key, 1);
		PlayerPrefs.Save();
		_0024AcVcAU = true;
	}

	[Token(Token = "0x6000785")]
	[Address(RVA = "0x1AF20DC", Offset = "0x1AEE0DC", Length = "0x78")]
	private void _0024UGkRVt(string _1, bool _2)
	{
		TextMeshPro textMeshPro = _0024uSSuId;
		nint num = (nint)textMeshPro;
		// not recovered: Indirect call: [v10 @ X8_v2 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		TextMeshPro textMeshPro2 = _0024uSSuId;
		// not recovered: Unmanaged memory load: [A1DF18]
		double num2 = 0.0;
		bool flag = !_2;
		// not recovered: Unmanaged memory load: [A1DF48]
		double num3 = 0.0;
		nint num4 = (nint)textMeshPro2;
		// not recovered: Unmanaged memory load: [A1D980]
		double num5 = 0.0;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 != null)
		{
			num2 = 1.0;
		}
		// not recovered: Unmanaged memory load: [v52 @ X8_v5 (Il2CppClass<TMPro.TextMeshPro>)+2A8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5 (Il2CppClass<TMPro.TextMeshPro>)+2A0]
		object obj4 = 0;
		object obj5 = !flag;
		object obj6 = ~obj5;
		if (obj6 != null)
		{
			num5 = 1.0;
		}
		object obj7 = !flag;
		object obj8 = ~obj7;
		if (obj8 == null)
		{
			num3 = 1.0;
		}
		// not recovered: Indirect jump: v86 @ X2_v3 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000786")]
	[Address(RVA = "0x1AF2DB8", Offset = "0x1AEEDB8", Length = "0x450")]
	private unsafe void Update()
	{
		string text = _0024OBavyh;
		bool flag = _0024OBavyh == null;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		IntPtr intPtr = default;
		string text2 = (string)(nint)intPtr;
		if (!flag)
		{
			object obj3 = text._stringLength - 11;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			NullReferenceException ex2;
			if (text._stringLength <= 11)
			{
				float time = Time.time;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				// not recovered: Unmanaged memory load: [3CDAA48]
				NullReferenceException ex = (NullReferenceException)0;
				object obj5 = time & 1;
				bool flag3 = obj5 == null;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [3CDA9F0]
					ex2 = (NullReferenceException)0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDAA48]
					ex2 = (NullReferenceException)0;
				}
				Color color = (Color)time;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				ex2 = (NullReferenceException)0;
			}
			string text3 = text + (string)(object)ex2;
			object obj7 = this + 112;
			text2 = (string)obj7;
			bool flag4 = text3 != (string)obj7;
			bool flag5 = !flag4;
			object obj8 = 0;
			if (!flag5)
			{
				_0024FRonDu = text3;
				// not recovered: Method not found @1833880
				TextMeshPro textMeshPro = _0024dBxbHK;
				bool flag6 = (object)_0024dBxbHK == null;
				obj = obj2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text2 = text3;
				obj8 = 0;
				text = text3;
				if (flag6)
				{
					goto IL_0909;
				}
				nint num = (nint)textMeshPro;
				// not recovered: Unmanaged memory load: [v393 @ X8_v36 (Il2CppClass<TMPro.TextMeshPro>)+530]
				NullReferenceException ex = (NullReferenceException)0;
				// not recovered: Unmanaged memory load: [v393 @ X8_v36 (Il2CppClass<TMPro.TextMeshPro>)+538]
				obj8 = 0;
				// not recovered: Indirect call: [v393 @ X8_v36 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				text2 = text3;
			}
			string text4 = _0024OBavyh;
			bool flag7 = _0024OBavyh == null;
			obj = obj2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			text = text3;
			if (!flag7)
			{
				_0024YldjNB obj9 = _0024GXbzdt;
				bool flag8 = text4._stringLength < 0;
				bool flag9 = text4._stringLength == 0;
				int num2 = text4._stringLength ^ text4._stringLength;
				int num3 = text4._stringLength & num2;
				bool flag10 = num3 < 0;
				bool flag11 = flag8 == flag10;
				obj4 = !flag9;
				object obj10 = flag11 & obj4;
				object obj6 = ~obj10;
				_0024YldjNB obj11;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [3CDAA50]
					obj11 = (_0024YldjNB)0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDAA00]
					obj11 = (_0024YldjNB)0;
				}
				bool flag12 = _0024GXbzdt == null;
				obj = obj2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				NullReferenceException ex = (NullReferenceException)(object)_0024GXbzdt;
				text = text3;
				if (!flag12)
				{
					TextMeshPro textMeshPro2 = obj9._0024FUkwtE;
					bool flag13 = (object)obj9._0024FUkwtE == null;
					obj = obj2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex = (NullReferenceException)(object)_0024GXbzdt;
					text = text3;
					if (!flag13)
					{
						ex = (NullReferenceException)(object)textMeshPro2;
						text = (string)(object)obj11;
						// not recovered: Indirect call: [v132 @ X9_v11 (System.NullReferenceException)+520] (should have been resolved before IL gen)
						string text5 = default;
						bool flag14 = text5 != (string)(object)obj11;
						bool flag15 = !flag14;
						text2 = (string)(object)obj11;
						obj8 = 0;
						if (flag15)
						{
							goto IL_0af7;
						}
						_0024YldjNB obj12 = _0024GXbzdt;
						bool flag16 = _0024GXbzdt == null;
						obj = obj2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						text2 = (string)(object)obj11;
						obj8 = 0;
						if (!flag16)
						{
							TextMeshPro textMeshPro3 = obj12._0024FUkwtE;
							bool flag17 = (object)obj12._0024FUkwtE == null;
							obj = obj2;
							enumerator = (List<System.__Canon>.Enumerator)0;
							text2 = (string)(object)obj11;
							obj8 = 0;
							if (!flag17)
							{
								nint num4 = (nint)textMeshPro3;
								// not recovered: Unmanaged memory load: [v540 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+530]
								ex = (NullReferenceException)0;
								// not recovered: Unmanaged memory load: [v540 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+538]
								obj8 = 0;
								// not recovered: Indirect call: [v540 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
								text2 = (string)(object)obj11;
								goto IL_0af7;
							}
						}
					}
				}
			}
		}
		goto IL_0909;
		IL_0847:
		bool flag18 = obj == null;
		object obj13 = !flag18;
		if (obj13 == null)
		{
			return;
		}
		goto IL_0917;
		IL_0af7:
		bool flag19 = _0024ANKixx == null;
		obj = obj2;
		enumerator = (List<System.__Canon>.Enumerator)0;
		object obj21 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex11;
		if (!flag19)
		{
			// not recovered: Unmanaged memory load: [3CD4C28]
			text = (string)0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024ANKixx).GetEnumerator();
			NullReferenceException ex = (NullReferenceException)(&enumerator);
			Color color = (Color)0;
			List<System.__Canon>.Enumerator enumerator3 = default;
			object obj29 = default;
			object obj31 = default;
			float num11 = default;
			Color color5 = default;
			while (enumerator.MoveNext())
			{
				bool flag20 = obj2 == null;
				MaterialPropertyBlock materialPropertyBlock = null;
				if (flag20)
				{
					goto IL_08a3;
				}
				// not recovered: Unmanaged memory load: [v82 @ stack_-88+38]
				Color color2 = (Color)0;
				float deltaTime = Time.deltaTime;
				// not recovered: Unmanaged memory load: [v82 @ stack_-88+38]
				Color color3 = (Color)(-0);
				float num5 = deltaTime * 6f;
				float num6 = deltaTime * 6f;
				float num7 = 0f - num6;
				bool flag21 = color3 < (object)0;
				object obj14 = color3 ^ color3;
				object obj15 = color3 & obj14;
				bool flag22 = (nint)obj15 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag23 = flag21 == flag22;
				object obj16 = !flag23;
				object obj17 = ~obj16;
				if (obj17 != null)
				{
					num7 = num5;
				}
				bool flag24 = color3 < (object)num5;
				object obj18 = !flag24;
				float num8 = (float)color3 - num5;
				bool flag25 = num8 == 0f;
				float num9 = (float)color2 + num7;
				object obj19 = !flag25;
				object obj20 = obj18 & obj19;
				object obj6 = ~obj20;
				if (obj6 == null)
				{
					color = (Color)num9;
				}
				else
				{
					color = (Color)0;
				}
				_0024YldjNB[] array = _0024gpaetr;
				bool flag26 = _0024gpaetr == null;
				text2 = null;
				if (flag26)
				{
					goto IL_08b9;
				}
				bool flag27 = array.Length == 0;
				materialPropertyBlock = null;
				if (flag27)
				{
					goto IL_0887;
				}
				if (obj2 != array[0])
				{
					bool flag28 = array.Length == 1;
					text2 = null;
					if (flag28)
					{
						goto IL_08d5;
					}
					bool flag29 = obj2 != array[1];
					// not recovered: Unmanaged memory load: [A1DCDC]
					color2 = (Color)0;
					if (flag29)
					{
						goto IL_0bd1;
					}
				}
				// not recovered: Unmanaged memory load: [A1DC98]
				color2 = (Color)0;
				goto IL_0bd1;
				IL_08d5:
				IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
				obj = 0;
				obj21 = 0;
				enumerator = enumerator3;
				ex4 = (NullReferenceException)(&enumerator);
				goto IL_0909;
				IL_08c7:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_08d5;
				IL_08a3:
				NullReferenceException ex6 = new NullReferenceException();
				text2 = (string)(object)materialPropertyBlock;
				goto IL_08b9;
				IL_0895:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_08a3;
				IL_0bd1:
				// not recovered: Unmanaged memory load: [v82 @ stack_-88+28]
				bool flag30 = (nint)0 == 0;
				materialPropertyBlock = null;
				if (flag30)
				{
					goto IL_0895;
				}
				materialPropertyBlock = _0024ayERmw;
				// not recovered: Unmanaged memory load: [v82 @ stack_-88+28]
				((Renderer)0).GetPropertyBlock(_0024ayERmw);
				// not recovered: Unmanaged memory load: [v82 @ stack_-88+38]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [A1D90C]
				Color color4 = (Color)(num10 * 0);
				object obj22 = color2 - color4;
				bool flag31 = (nint)obj22 < 0;
				bool flag32 = obj22 == null;
				object obj23 = color2 ^ color4;
				object obj24 = color2 ^ obj22;
				object obj25 = obj23 & obj24;
				bool flag33 = (nint)obj25 < 0;
				bool flag34 = flag31 == flag33;
				object obj4 = !flag32;
				object obj26 = flag34 & obj4;
				obj6 = ~obj26;
				color3 = ((obj6 != null) ? color4 : color2);
				bool flag35 = color3 < (object)0;
				color = (Color)0;
				if (!flag35)
				{
					bool flag36 = color3 <= (object)1.0;
					color = color3;
					if (!flag36)
					{
						color = (Color)1.0;
					}
				}
				object obj8;
				if (_0024ayERmw != null)
				{
					text2 = text;
					object obj27 = 0 - _0024aztxPy;
					object obj28 = obj27 * obj29;
					color = _0024aztxPy + obj28;
					_0024ayERmw.SetColor(text, color);
					// not recovered: Unmanaged memory load: [v82 @ stack_-88+28]
					bool flag37 = (nint)0 == 0;
					object obj30 = obj31;
					num5 = num11;
					color3 = color5;
					obj8 = 0;
					if (!flag37)
					{
						// not recovered: Unmanaged memory load: [v82 @ stack_-88+28]
						((Renderer)0).SetPropertyBlock(_0024ayERmw);
						obj30 = obj31;
						num5 = num11;
						color3 = color5;
						obj8 = 0;
						continue;
					}
					goto IL_08c7;
				}
				NullReferenceException ex8 = new NullReferenceException();
				obj8 = 0;
				goto IL_0887;
				IL_0887:
				IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
				goto IL_0895;
				IL_08b9:
				NullReferenceException ex10 = new NullReferenceException();
				goto IL_08c7;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			obj21 = 0;
			enumerator = enumerator3;
			ex4 = (NullReferenceException)(&enumerator);
			text2 = null;
			ex11 = (NullReferenceException)(&enumerator);
			goto IL_0847;
		}
		goto IL_0909;
		IL_0917:
		// not recovered: Method not found @186C100
		object obj32;
		OutOfMemoryException ex12;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj32 = obj21;
		}
		else
		{
			bool flag38 = (nint)text2 != 1;
			OutOfMemoryException ex13 = default;
			ex12 = ex13;
			if (flag38)
			{
				goto IL_0c6a;
			}
			// not recovered: Method not found @3AE3D70
			object obj33 = default;
			obj32 = obj33;
			// not recovered: Method not found @3AE3D80
			obj21 = obj33;
		}
		// not recovered: Method not found @277284C
		bool flag39 = obj32 == null;
		text2 = null;
		ex11 = ex4;
		if (flag39)
		{
			goto IL_0847;
		}
		OutOfMemoryException ex14 = new OutOfMemoryException();
		text2 = null;
		ex12 = ex14;
		goto IL_0c6a;
		IL_0909:
		ex11 = new NullReferenceException();
		goto IL_0917;
		IL_0c6a:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000787")]
	[Address(RVA = "0x1AF3208", Offset = "0x1AEF208", Length = "0xE4")]
	public NameEntry()
	{
		// not recovered: Unmanaged memory load: [3CDAA58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDAA68]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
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
		object obj7 = this + 104;
		obj7 = obj3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000788")]
	[Address(RVA = "0x1AF32EC", Offset = "0x1AEF2EC", Length = "0x414")]
	static NameEntry()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CDAAB0]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v136 @ X20_v4-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CDAAC8]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v215 @ X20_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v215 @ X20_v6-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CDAA90]
					object obj12 = 0;
					object obj13 = obj4 + 48;
					obj13 = obj12;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v111 @ X20_v8-18]
					object obj14 = 0 & 0xFFFFFFFCL;
					if (obj14 != null)
					{
						// not recovered: Unmanaged memory load: [3CDAAE0]
						object obj15 = 0;
						// not recovered: Unmanaged memory load: [3CD7548]
						object obj16 = 0;
						object obj17 = obj4 + 56;
						obj17 = obj15;
						// not recovered: Method not found @1833880
						object obj18 = obj16;
						// not recovered: Unmanaged memory load: [v329 @ X8_v17+98]
						object obj19 = 0;
						obj19 = obj4;
						object obj20 = obj16;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [v115 @ X0_v20+18]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [3CDAAC0]
							object obj21 = 0;
							object obj23 = default;
							object obj22 = obj23 + 32;
							obj22 = obj21;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v216 @ X20_v10-8]
							object obj24 = 0 & 0xFFFFFFFEL;
							if (obj24 != null)
							{
								// not recovered: Unmanaged memory load: [3CDAAD8]
								object obj25 = 0;
								object obj26 = obj23 + 40;
								obj26 = obj25;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v217 @ X20_v12-10]
								bool flag3 = (nint)0 < (nint)2;
								object obj27 = !flag3;
								// not recovered: Unmanaged memory load: [v217 @ X20_v12-10]
								object obj28 = -2;
								bool flag4 = obj28 == null;
								object obj29 = ~obj27;
								object obj30 = obj29 | flag4;
								if (obj30 == null)
								{
									// not recovered: Unmanaged memory load: [3CDAAA8]
									object obj31 = 0;
									object obj32 = obj23 + 48;
									obj32 = obj31;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v218 @ X20_v14-18]
									object obj33 = 0 & 0xFFFFFFFCL;
									if (obj33 != null)
									{
										// not recovered: Unmanaged memory load: [3CDAAA0]
										object obj34 = 0;
										object obj35 = obj23 + 56;
										obj35 = obj34;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v219 @ X20_v16-20]
										bool flag5 = (nint)0 < (nint)4;
										object obj36 = !flag5;
										// not recovered: Unmanaged memory load: [v219 @ X20_v16-20]
										object obj37 = -4;
										bool flag6 = obj37 == null;
										object obj38 = ~obj36;
										object obj39 = obj38 | flag6;
										if (obj39 == null)
										{
											// not recovered: Unmanaged memory load: [3CDAA80]
											object obj40 = 0;
											object obj41 = obj23 + 64;
											obj41 = obj40;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v220 @ X20_v18-28]
											bool flag7 = (nint)0 < (nint)5;
											object obj42 = !flag7;
											// not recovered: Unmanaged memory load: [v220 @ X20_v18-28]
											object obj43 = -5;
											bool flag8 = obj43 == null;
											object obj44 = ~obj42;
											object obj45 = obj44 | flag8;
											if (obj45 == null)
											{
												// not recovered: Unmanaged memory load: [3CDAA88]
												object obj46 = 0;
												object obj47 = obj23 + 72;
												obj47 = obj46;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v221 @ X20_v20-30]
												bool flag9 = (nint)0 < (nint)6;
												object obj48 = !flag9;
												// not recovered: Unmanaged memory load: [v221 @ X20_v20-30]
												object obj49 = -6;
												bool flag10 = obj49 == null;
												object obj50 = ~obj48;
												object obj51 = obj50 | flag10;
												if (obj51 == null)
												{
													// not recovered: Unmanaged memory load: [3CDAA70]
													object obj52 = 0;
													object obj53 = obj23 + 80;
													obj53 = obj52;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v112 @ X20_v22-38]
													object obj54 = 0 & 0xFFFFFFF8L;
													if (obj54 != null)
													{
														// not recovered: Unmanaged memory load: [3CDAAB8]
														object obj55 = 0;
														object obj56 = obj23 + 88;
														obj56 = obj55;
														// not recovered: Method not found @1833880
														object obj57 = obj16;
														// not recovered: Unmanaged memory load: [v397 @ X8_v44+98]
														object obj58 = 0;
														// not recovered: Unmanaged memory load: [v397 @ X8_v44+98]
														object obj59 = (nint)0 + (nint)8;
														// not recovered: Method not found @1833880
														// not recovered: Unknown call target operand: "SzArrayNew"
														// not recovered: Unmanaged memory load: [v116 @ X0_v41+18]
														if ((nint)0 != 0)
														{
															// not recovered: Unmanaged memory load: [3CDAAD0]
															object obj60 = 0;
															object obj62 = default;
															object obj61 = obj62 + 32;
															obj61 = obj60;
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [v222 @ X20_v24-8]
															object obj63 = 0 & 0xFFFFFFFEL;
															if (obj63 != null)
															{
																// not recovered: Unmanaged memory load: [3CDAA78]
																object obj64 = 0;
																object obj65 = obj62 + 40;
																obj65 = obj64;
																// not recovered: Method not found @1833880
																// not recovered: Unmanaged memory load: [v223 @ X20_v26-10]
																bool flag11 = (nint)0 < (nint)2;
																object obj66 = !flag11;
																// not recovered: Unmanaged memory load: [v223 @ X20_v26-10]
																object obj67 = -2;
																bool flag12 = obj67 == null;
																object obj68 = ~obj66;
																object obj69 = obj68 | flag12;
																if (obj69 == null)
																{
																	// not recovered: Unmanaged memory load: [3CD99D0]
																	object obj70 = 0;
																	object obj71 = obj62 + 48;
																	obj71 = obj70;
																	// not recovered: Method not found @1833880
																	// not recovered: Unmanaged memory load: [v224 @ X20_v28-18]
																	object obj72 = 0 & 0xFFFFFFFCL;
																	if (obj72 != null)
																	{
																		// not recovered: Unmanaged memory load: [3CDAA98]
																		object obj73 = 0;
																		object obj74 = obj62 + 56;
																		obj74 = obj73;
																		// not recovered: Method not found @1833880
																		object obj75 = obj16;
																		// not recovered: Unmanaged memory load: [v422 @ X8_v58+98]
																		object obj76 = 0;
																		// not recovered: Unmanaged memory load: [v422 @ X8_v58+98]
																		object obj77 = (nint)0 + (nint)16;
																		// not recovered: Method not found @1833880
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
