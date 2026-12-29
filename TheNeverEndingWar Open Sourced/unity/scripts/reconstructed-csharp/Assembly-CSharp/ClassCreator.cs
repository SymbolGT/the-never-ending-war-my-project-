using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[Token(Token = "0x200016B")]
public class ClassCreator : MonoBehaviour
{
	[Token(Token = "0x200016C")]
	private class _0024EeepjW
	{
		[Token(Token = "0x4000DD9")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024jtsSfy;

		[Token(Token = "0x4000DDA")]
		[FieldOffset(Offset = "0x18")]
		public Vector3 _0024vNvTqs;

		[Token(Token = "0x4000DDB")]
		[FieldOffset(Offset = "0x28")]
		public Renderer _0024uzOcGG;

		[Token(Token = "0x4000DDC")]
		[FieldOffset(Offset = "0x30")]
		public TextMeshPro _0024VfYQfi;

		[Token(Token = "0x4000DDD")]
		[FieldOffset(Offset = "0x38")]
		public TextMeshPro _0024NdfVvM;

		[Token(Token = "0x4000DDE")]
		[FieldOffset(Offset = "0x40")]
		public Vector2 _0024KhuAhM;

		[Token(Token = "0x4000DDF")]
		[FieldOffset(Offset = "0x48")]
		public bool _0024tHdztJ;

		[Token(Token = "0x4000DE0")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024ShfDgI;

		[Token(Token = "0x6000B24")]
		[Address(RVA = "0x198FF40", Offset = "0x198BF40", Length = "0x8")]
		public _0024EeepjW()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000DC9")]
	private static ClassCreator _0024qQkqzt;

	[Token(Token = "0x4000DCA")]
	[FieldOffset(Offset = "0x20")]
	public float gap;

	[Token(Token = "0x4000DCB")]
	[FieldOffset(Offset = "0x24")]
	public float width;

	[Token(Token = "0x4000DCC")]
	[FieldOffset(Offset = "0x28")]
	public float rowHeight;

	[Token(Token = "0x4000DCD")]
	[FieldOffset(Offset = "0x2C")]
	public Color pickedColor;

	[Token(Token = "0x4000DCE")]
	[FieldOffset(Offset = "0x40")]
	private readonly List<_0024EeepjW> _0024vAXoGm;

	[Token(Token = "0x4000DCF")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024KVQWef;

	[Token(Token = "0x4000DD0")]
	[FieldOffset(Offset = "0x50")]
	private Transform _0024lcAupU;

	[Token(Token = "0x4000DD1")]
	[FieldOffset(Offset = "0x58")]
	private GameObject _0024fqBpSw;

	[Token(Token = "0x4000DD2")]
	[FieldOffset(Offset = "0x60")]
	private TextMeshPro _0024mqMOzy;

	[Token(Token = "0x4000DD3")]
	[FieldOffset(Offset = "0x68")]
	private TextMeshPro _0024IXnskD;

	[Token(Token = "0x4000DD4")]
	[FieldOffset(Offset = "0x70")]
	private MaterialPropertyBlock _0024DGyoOY;

	[Token(Token = "0x4000DD5")]
	[FieldOffset(Offset = "0x78")]
	private Color _0024biOWFT;

	[Token(Token = "0x4000DD6")]
	[FieldOffset(Offset = "0x88")]
	private float _0024SSeWKq;

	[Token(Token = "0x4000DD7")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024pjJEtw;

	[Token(Token = "0x4000DD8")]
	[FieldOffset(Offset = "0x90")]
	private bool _0024dGSFdj;

	[Token(Token = "0x17000169")]
	public static ClassCreator _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B15")]
		[Address(RVA = "0x198E820", Offset = "0x198A820", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4CB0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (ClassCreator)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B16")]
		[Address(RVA = "0x198E868", Offset = "0x198A868", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4CB0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700016A")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x6000B17")]
		[Address(RVA = "0x198E8C0", Offset = "0x198A8C0", Length = "0x8")]
		get
		{
			return _0024dGSFdj;
		}
	}

	[Token(Token = "0x6000B18")]
	[Address(RVA = "0x198E8C8", Offset = "0x198A8C8", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4CB0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000B19")]
	[Address(RVA = "0x198E920", Offset = "0x198A920", Length = "0x10")]
	public void _0024QmioTd()
	{
		if (~(_0024dGSFdj ? 1u : 0u) == 0)
		{
			_0024ymEqkV();
		}
		else
		{
			_0024PCtzcZ();
		}
	}

	[Token(Token = "0x6000B1A")]
	[Address(RVA = "0x198E9C4", Offset = "0x198A9C4", Length = "0x3C0")]
	public unsafe void _0024PCtzcZ()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v95 @ X8_v11+98]
		object obj7 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		bool flag = obj3 == null;
		object obj9 = default;
		object obj8 = obj9;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Loadout loadout = null;
		Vector3 euler = default;
		object obj12 = default;
		float num12 = default;
		object obj16;
		object obj11;
		float num2;
		bool flag4;
		NullReferenceException ex;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v83 @ X21_v3 (UnityEngine.Object)+B8]
			if (!(UnityEngine.Object)0 || !(UnityEngine.Object)obj7)
			{
				return;
			}
			bool flag2 = _0024KVQWef;
			bool flag3 = !flag2;
			object obj10 = !flag3;
			loadout = null;
			if (obj10 == null)
			{
				_0024AcgqmM((GameMenu)obj3, (Loadout)obj7);
				flag4 = (byte)(int)obj7 != 0;
				loadout = (Loadout)obj3;
			}
			bool flag5 = (object)_0024KVQWef == null;
			obj8 = obj9;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag5)
			{
				Transform transform = _0024KVQWef;
				// not recovered: Unmanaged memory load: [v83 @ X21_v3 (UnityEngine.Object)+B8]
				transform.SetParent((Transform)0, worldPositionStays: false);
				float num = ((GameMenu)obj3)._0024RDPaOs;
				num2 = ((GameMenu)obj3)._0024yOjqiO;
				bool flag6 = (object)_0024KVQWef == null;
				obj8 = obj9;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj11 = 0;
				flag4 = false;
				loadout = null;
				if (!flag6)
				{
					float num3 = num2 - _0024SSeWKq;
					double num4 = (double)width * 0.5;
					float num5 = num * 0.5f;
					double num6 = (double)num3 * 0.5;
					float num7 = num5 + gap;
					double num8 = num4;
					// not recovered: Unmanaged memory load: [A1D97C]
					double num9 = num8 * 0.0;
					double num10 = num4;
					// not recovered: Unmanaged memory load: [A1DD64]
					double num11 = num10 * 0.0;
					Vector3 localPosition = (Vector3)(num9 + (double)num7);
					_0024KVQWef.localPosition = localPosition;
					Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
					bool flag7 = (object)_0024KVQWef == null;
					obj8 = obj9;
					enumerator = (List<System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [A1D690]
					euler = (Vector3)0;
					obj12 = 0;
					// not recovered: Unmanaged memory load: [A1D690]
					num2 = 0f;
					obj11 = 0;
					flag4 = false;
					loadout = null;
					if (!flag7)
					{
						Transform transform2 = _0024KVQWef;
						// not recovered: Unmanaged memory load: [A1D690]
						transform2.localRotation = (Quaternion)0;
						bool flag8 = (object)_0024KVQWef == null;
						obj8 = obj9;
						enumerator = (List<System.__Canon>.Enumerator)0;
						// not recovered: Unmanaged memory load: [A1D690]
						euler = (Vector3)0;
						obj12 = 0;
						// not recovered: Unmanaged memory load: [A1D690]
						num2 = 0f;
						obj11 = 0;
						flag4 = false;
						loadout = null;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj13 = 0;
							object obj14 = obj13;
							// not recovered: Unmanaged memory load: [v500 @ X8_v29+98]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v294 @ X8_v30+10]
							num6 = 0.0;
							// not recovered: Unmanaged memory load: [v294 @ X8_v30+14]
							num11 = 0.0;
							Transform transform3 = _0024KVQWef;
							// not recovered: Unmanaged memory load: [v294 @ X8_v30+C]
							transform3.localScale = (Vector3)0;
							bool flag9 = _0024vAXoGm == null;
							obj8 = obj9;
							enumerator = (List<System.__Canon>.Enumerator)0;
							// not recovered: Unmanaged memory load: [A1D690]
							euler = (Vector3)0;
							obj12 = 0;
							// not recovered: Unmanaged memory load: [v294 @ X8_v30+C]
							num2 = 0f;
							obj11 = 0;
							flag4 = false;
							loadout = null;
							if (!flag9)
							{
								List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024vAXoGm).GetEnumerator();
								while (enumerator.MoveNext())
								{
									if (obj9 != null)
									{
										_ = 1;
										continue;
									}
									goto IL_0679;
								}
								// not recovered: Method not found @277284C
								obj8 = 0;
								enumerator = (List<System.__Canon>.Enumerator)num12;
								euler = (Vector3)(&enumerator);
								obj12 = 0;
								num2 = num12;
								obj11 = 0;
								flag4 = false;
								loadout = null;
								ex = (NullReferenceException)(&enumerator);
								obj16 = 7;
								goto IL_0880;
							}
						}
					}
				}
			}
		}
		goto IL_06c8;
		IL_0679:
		NullReferenceException ex2 = new NullReferenceException();
		obj8 = 0;
		enumerator = (List<System.__Canon>.Enumerator)num12;
		euler = (Vector3)(&enumerator);
		obj12 = 0;
		num2 = num12;
		obj11 = 0;
		flag4 = false;
		loadout = null;
		goto IL_06c8;
		IL_06d6:
		// not recovered: Method not found @186C100
		object obj17;
		OutOfMemoryException ex3;
		if ((nint)loadout == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj8 = 1;
			obj17 = obj12;
		}
		else
		{
			bool flag10 = (nint)loadout != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag10)
			{
				goto IL_085d;
			}
			// not recovered: Method not found @3AE3D70
			object obj18 = default;
			obj17 = obj18;
			// not recovered: Method not found @3AE3D80
			obj12 = obj18;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj17 == null;
		object obj19 = !flag11;
		if (obj19 == null)
		{
			loadout = null;
			ex = (NullReferenceException)euler;
			obj16 = 0;
			goto IL_0880;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		loadout = null;
		ex3 = ex5;
		goto IL_085d;
		IL_085d:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0880:
		bool flag12 = obj8 == null;
		object obj20 = !flag12;
		if (obj20 == null)
		{
			if ((nint)obj16 != 7)
			{
				bool flag13 = obj16 == null;
				object obj21 = !flag13;
				if (obj21 != null)
				{
					return;
				}
			}
			float time = Time.time;
			TextMeshPro textMeshPro = _0024IXnskD;
			num2 = time + 0.25f;
			_0024pjJEtw = num2;
			bool flag14 = (object)_0024IXnskD == null;
			double num6 = 0.25;
			if (!flag14)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj22 = 0;
				nint num13 = (nint)textMeshPro;
				// not recovered: Unmanaged memory load: [v144 @ X9_v6 (Il2CppClass<TMPro.TextMeshPro>)+538]
				flag4 = false;
				// not recovered: Indirect call: [v144 @ X9_v6 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				_0024epadHu((Loadout)obj7);
				bool flag15 = (object)_0024KVQWef == null;
				num6 = 0.25;
				loadout = (Loadout)obj7;
				if (!flag15)
				{
					GameObject gameObject = _0024KVQWef.gameObject;
					bool flag16 = (object)gameObject == null;
					num6 = 0.25;
					loadout = null;
					if (!flag16)
					{
						gameObject.SetActive(value: true);
						_0024dGSFdj = true;
						return;
					}
				}
			}
			goto IL_06c8;
		}
		goto IL_06d6;
		IL_06c8:
		ex = new NullReferenceException();
		goto IL_06d6;
	}

	[Token(Token = "0x6000B1B")]
	[Address(RVA = "0x198E930", Offset = "0x198A930", Length = "0x94")]
	public void _0024ymEqkV()
	{
		_0024dGSFdj = false;
		if ((bool)_0024KVQWef)
		{
			GameObject gameObject = _0024KVQWef.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	[Token(Token = "0x6000B1C")]
	[Address(RVA = "0x198ED84", Offset = "0x198AD84", Length = "0x5CC")]
	private void _0024AcgqmM(GameMenu _1, Loadout _2)
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 112;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		_0024biOWFT = _1.buttonColor;
		Loadout.Kit[] kits = _2.kits;
		object obj3 = kits.Length + 2;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD5D78]
		object obj5 = 0;
		float num = rowHeight;
		// not recovered: Unmanaged memory load: [A1DA40]
		float num2 = num + 0f;
		float num3 = num2 * (float)obj3;
		float num4 = num3;
		// not recovered: Unmanaged memory load: [A1D8C4]
		float num5 = num4 + 0f;
		float num6 = num5;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num7 = num6 + 0f;
		float num8 = num7;
		// not recovered: Unmanaged memory load: [A1DFD8]
		float num9 = num8 + 0f;
		_0024SSeWKq = num9;
		GameObject gameObject = new GameObject((string)obj5);
		// not recovered: Unmanaged memory load: [3CD49F8]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD5D68]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CD5D88]
		object obj6 = 0;
		Transform transform = gameObject.transform;
		object obj7 = this + 72;
		obj7 = transform;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj8 = 0;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [v302 @ X22_v8+40]
		double num10 = 0.0 * 0.5;
		// not recovered: Unmanaged memory load: [v459 @ X8_v12+98]
		object obj10 = 0;
		object _5 = obj7;
		// not recovered: Unmanaged memory load: [v302 @ X22_v8-24]
		Renderer renderer = _1._0024lyNrIz((Transform)_5, (Vector3)obj10, (Vector2)0, 0f);
		double num11 = num10;
		// not recovered: Unmanaged memory load: [A1DC6C]
		double num12 = num11 + 0.0;
		// not recovered: Unmanaged memory load: [v302 @ X22_v8-24]
		nint num13 = 0;
		// not recovered: Unmanaged memory load: [A1E01C]
		Vector2 _6 = (Vector2)(num13 + 0);
		Renderer renderer2 = _1._0024wMcxoM((Transform)obj7, (Vector3)0, _6);
		// not recovered: Unmanaged memory load: [v302 @ X22_v8-24]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [A1DAD4]
		Vector2 _7 = (Vector2)(num14 + 0);
		object _8 = obj7;
		// not recovered: Unmanaged memory load: [A1D9F4]
		TextMeshPro textMeshPro = _1._0024BpZxtD((Transform)_8, (string)_3, (string)_4, (Vector3)0, _7, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Left);
		GameObject gameObject2 = new GameObject((string)obj6);
		Transform transform2 = gameObject2.transform;
		object obj11 = this + 80;
		obj11 = transform2;
		// not recovered: Method not found @1833880
		((Transform)obj11).SetParent((Transform)obj7, false);
		// not recovered: Unmanaged memory load: [3CD5D90]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj13 = 0;
		double num15 = num10;
		// not recovered: Unmanaged memory load: [A1D91C]
		double num16 = num15 + 0.0;
		((Transform)obj11).localPosition = (Vector3)0;
		string text = (string)obj12;
		string text2 = (string)obj13;
		double num17 = num16;
		// not recovered: Unmanaged memory load: [A1DE18]
		double num18 = num17 + 0.0;
		float num19 = width;
		// not recovered: Unmanaged memory load: [A1DAD4]
		Vector2 _9 = (Vector2)(num19 + 0);
		double num20 = num18;
		// not recovered: Unmanaged memory load: [A1E01C]
		double num21 = num20 + 0.0;
		Transform _10 = _0024KVQWef;
		// not recovered: Unmanaged memory load: [A1DCF4]
		TextMeshPro textMeshPro2 = _1._0024BpZxtD(_10, (string)obj12, (string)obj13, (Vector3)0, _9, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Center);
		object obj14 = this + 96;
		obj14 = textMeshPro2;
		// not recovered: Method not found @1833880
		Loadout.Kit[] kits2 = _2.kits;
		float num22 = width;
		double num23 = num18;
		// not recovered: Unmanaged memory load: [A1DAD4]
		double num24 = num23 + 0.0;
		object obj15 = kits2.Length;
		double num25 = (double)rowHeight * -0.5;
		float num26 = width;
		// not recovered: Unmanaged memory load: [A1DAD4]
		Vector2 vector = (Vector2)(num26 + 0);
		double num27 = num24 + num25;
		bool flag = kits2.Length < 1;
		Vector2 vector2 = (Vector2)num24;
		if (flag)
		{
			goto IL_04f4;
		}
		object obj16 = kits2 + 32;
		object obj17 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
			object obj18 = !flag2;
			if (obj18 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v217 @ X26_v7+v212 @ X24_v10*8]
			object obj19 = (nint)0 + (nint)24;
			bool flag3 = string.IsNullOrEmpty((string)obj19);
			bool flag4 = !flag3;
			object obj20 = !flag4;
			object obj21 = ~obj20;
			object obj22;
			if (obj21 == null)
			{
				// not recovered: Unmanaged memory load: [3CD5D60]
				obj22 = 0;
			}
			else
			{
				obj22 = obj19;
			}
			text2 = (string)obj22;
			// not recovered: Unmanaged memory load: [v538 @ X27_v7-8]
			_0024gECCLF(_1, (string)0, (string)obj22, (float)num27, vector);
			obj15 = kits2.Length;
			obj17++;
			double num28 = rowHeight;
			// not recovered: Unmanaged memory load: [A1DA40]
			num25 = num28 + 0.0;
			num27 -= num25;
			bool flag5 = (nint)obj17 < kits2.Length;
			num22 = rowHeight;
			// not recovered: Unmanaged memory load: [v538 @ X27_v7-8]
			text = (string)0;
			vector2 = vector;
			if (flag5)
			{
				continue;
			}
			goto IL_04f4;
		}
		goto IL_0769;
		IL_04f4:
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj23 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v271 @ X0_v38+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD5D58]
			object obj24 = 0;
			object obj26 = default;
			object obj25 = obj26 + 32;
			obj25 = obj24;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v608 @ X22_v14-8]
			object obj27 = 0 & 0xFFFFFFFEL;
			if (obj27 != null)
			{
				// not recovered: Unmanaged memory load: [3CD5D80]
				object obj28 = 0;
				object obj29 = obj26 + 40;
				obj29 = obj28;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v629 @ X22_v16-10]
				if ((nint)0 < (nint)1)
				{
					goto IL_06cd;
				}
				// not recovered: Unmanaged memory load: [v629 @ X22_v16-10]
				object obj30 = 0 & 0xFFFFFFFFL;
				object obj31 = obj26 + 32;
				double num29 = num27;
				// not recovered: Unmanaged memory load: [A1D890]
				double num30 = num29 + 0.0;
				object obj32 = 0;
				while (true)
				{
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30);
					object obj33 = !flag6;
					if (obj33 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v593 @ X24_v8+v609 @ X22_v20*8]
					_0024gECCLF(_1, (string)0, (string)obj13, (float)num30, vector);
					// not recovered: Unmanaged memory load: [v271 @ X0_v38+18]
					obj30 = 0;
					obj32++;
					float num31 = rowHeight;
					// not recovered: Unmanaged memory load: [A1DA40]
					float num32 = num31 + 0f;
					num30 -= (double)num32;
					object obj34 = obj32;
					// not recovered: Unmanaged memory load: [v271 @ X0_v38+18]
					if ((nint)obj34 < 0)
					{
						continue;
					}
					goto IL_06cd;
				}
			}
		}
		goto IL_0769;
		IL_0769:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_06cd:
		// not recovered: Unmanaged memory load: [3CD5D70]
		object _11 = 0;
		float num33 = width;
		// not recovered: Unmanaged memory load: [A1DAD4]
		Vector2 _12 = (Vector2)(num33 + 0);
		// not recovered: Unmanaged memory load: [A1DC30]
		double num34 = 0.0 - num10;
		Transform _13 = _0024KVQWef;
		// not recovered: Unmanaged memory load: [A1DCF4]
		TextMeshPro textMeshPro3 = _1._0024BpZxtD(_13, (string)_11, (string)obj13, (Vector3)0, _12, 0f, pickedColor, TextAlignmentOptions.Center);
		object obj35 = this + 104;
		obj35 = textMeshPro3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000B1D")]
	[Address(RVA = "0x198FC3C", Offset = "0x198BC3C", Length = "0x304")]
	private void _0024gECCLF(GameMenu _1, string _2, string _3, float _4, Vector2 _5)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD5DD0]
				object obj2 = 0;
				transform.SetParent(_0024KVQWef, worldPositionStays: false);
				transform.localPosition = (Vector3)0;
				object obj3 = new object();
				if (obj3 != null)
				{
					object obj4 = obj3 + 16;
					obj4 = transform;
					// not recovered: Method not found @1833880
					Vector3 localPosition = transform.localPosition;
					_ = 0;
					// not recovered: Unmanaged memory load: [A1DEA4]
					_ = 0;
					if ((object)_1 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj5 = 0;
						object obj6 = obj5;
						// not recovered: Unmanaged memory load: [3CD5DD8]
						object _6 = 0;
						// not recovered: Unmanaged memory load: [v301 @ X8_v8+98]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [3CD5DE0]
						object _7 = 0;
						Renderer renderer = _1._0024lyNrIz(transform, (Vector3)obj7, _5, 0f);
						object obj8 = obj3 + 40;
						obj8 = renderer;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [A1DC6C]
						Vector2 _8 = _5 + 0;
						// not recovered: Unmanaged memory load: [A1DCD0]
						TextMeshPro textMeshPro = _1._0024BpZxtD(transform, (string)_6, _2, (Vector3)0, _8, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Left);
						object obj9 = obj3 + 48;
						obj9 = textMeshPro;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [A1DDC8]
						TextMeshPro textMeshPro2 = _1._0024BpZxtD(transform, (string)_7, _3, (Vector3)0, _8, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Right);
						object obj10 = obj3 + 56;
						obj10 = textMeshPro2;
						// not recovered: Method not found @1833880
						List<System.__Canon> list = (List<System.__Canon>)(object)_0024vAXoGm;
						if (_0024vAXoGm != null)
						{
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag = list._size < items.Length;
								object obj11 = !flag;
								if (obj11 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag2 = list._size < items.Length;
									object obj12 = !flag2;
									if (obj12 == null)
									{
										object obj13 = list._items + list._size;
										object obj14 = obj13 + 32;
										obj14 = obj3;
										// not recovered: Method not found @1833880
										return;
									}
									goto IL_03c2;
								}
								((List<System.__Canon>)(object)_0024vAXoGm).AddWithResize((System.__Canon)obj3);
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_03c2;
		IL_03c2:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000B1E")]
	[Address(RVA = "0x198F350", Offset = "0x198B350", Length = "0x8EC")]
	private unsafe void _0024epadHu(Loadout _1)
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v85 @ X0_v3+DC]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v86 @ X8_v7+98]
		Loadout.Kit[] array = (Loadout.Kit[])0;
		UnityEngine.Object obj5;
		Loadout loadout;
		nint num2 = default;
		if ((bool)(UnityEngine.Object)(object)array)
		{
			bool flag = (object)_1 == null;
			obj5 = (UnityEngine.Object)66646016;
			loadout = _1;
			if (!flag)
			{
				array = _1.kits;
				bool flag2 = _1.kits == null;
				obj5 = (UnityEngine.Object)66646016;
				loadout = _1;
				if (!flag2)
				{
					bool flag3 = _0024vAXoGm == null;
					obj5 = (UnityEngine.Object)66646016;
					loadout = _1;
					if (!flag3)
					{
						System.__Canon _Canon = ((List<System.__Canon>)(object)_0024vAXoGm)[array.Length];
						bool flag4 = _Canon == null;
						obj5 = (UnityEngine.Object)66646016;
						num2 = unchecked((nint)null);
						loadout = _1;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v605 @ X0_v100 (System.__Canon)+38]
							obj5 = (UnityEngine.Object)0;
							if (_1._0024yOjqiO)
							{
								// not recovered: Unmanaged memory load: [3CD5DB8]
								array = (Loadout.Kit[])0;
								string text = (string)(object)array;
							}
							else
							{
								bool flag5 = array == null;
								num2 = unchecked((nint)null);
								loadout = _1;
								if (flag5)
								{
									goto IL_0b85;
								}
								string text2 = ((GearLocker)(object)array)._0024WGppCI;
								string text = text2;
							}
							bool flag6 = (object)obj5 == null;
							num2 = unchecked((nint)null);
							loadout = _1;
							if (!flag6)
							{
								nint num3 = (nint)obj5;
								// not recovered: Unmanaged memory load: [v801 @ X8_v71 (Il2CppClass<UnityEngine.Object>)+530]
								num = 0;
								// not recovered: Unmanaged memory load: [v801 @ X8_v71 (Il2CppClass<UnityEngine.Object>)+538]
								num2 = 0;
								// not recovered: Indirect call: [v801 @ X8_v71 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
								array = _1.kits;
								bool flag7 = _1.kits == null;
								loadout = _1;
								if (!flag7)
								{
									bool flag8 = _0024vAXoGm == null;
									loadout = _1;
									if (!flag8)
									{
										array = (Loadout.Kit[])array.Length;
										int index = array.Length + 1;
										System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024vAXoGm)[index];
										bool flag9 = _Canon2 == null;
										num2 = unchecked((nint)null);
										loadout = _1;
										if (!flag9)
										{
											// not recovered: Unmanaged memory load: [v609 @ X0_v107 (System.__Canon)+38]
											obj5 = (UnityEngine.Object)0;
											if (_1._0024yOjqiO)
											{
												// not recovered: Unmanaged memory load: [3CD5DA8]
												array = (Loadout.Kit[])0;
												string text3 = (string)(object)array;
											}
											else
											{
												bool flag10 = array == null;
												num2 = unchecked((nint)null);
												loadout = _1;
												if (flag10)
												{
													goto IL_0b85;
												}
												string text4 = ((GearLocker)(object)array)._0024OrCBuW;
												string text3 = text4;
											}
											bool flag11 = (object)obj5 == null;
											num2 = unchecked((nint)null);
											loadout = _1;
											if (!flag11)
											{
												nint num4 = (nint)obj5;
												// not recovered: Unmanaged memory load: [v739 @ X8_v75 (Il2CppClass<UnityEngine.Object>)+530]
												num = 0;
												// not recovered: Unmanaged memory load: [v739 @ X8_v75 (Il2CppClass<UnityEngine.Object>)+538]
												num2 = 0;
												// not recovered: Indirect call: [v739 @ X8_v75 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
												goto IL_18fa;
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
		else
		{
			bool flag12 = (object)_1 == null;
			object obj6 = !flag12;
			obj5 = (UnityEngine.Object)66646016;
			if (obj6 != null)
			{
				goto IL_18fa;
			}
			obj5 = (UnityEngine.Object)66646016;
			loadout = _1;
		}
		goto IL_0b85;
		IL_18fa:
		array = _1.kits;
		bool flag13 = _1.kits == null;
		loadout = _1;
		if (!flag13)
		{
			// not recovered: Unmanaged memory load: [A1DEB8]
			double num5 = 0.0;
			// not recovered: Unmanaged memory load: [3CD5D60]
			Loadout.Kit[] array2 = (Loadout.Kit[])0;
			Vector3 vector2 = default;
			Vector3 vector = vector2;
			double num7 = default;
			double num6 = num7;
			double num9 = default;
			double num8 = num9;
			double num11 = default;
			double num10 = num11;
			int num13 = default;
			int num12 = num13;
			nint num14 = 10604544;
			UnityEngine.Object obj7 = obj5;
			nint num15 = num2;
			Loadout.Kit[] kits = _1.kits;
			int num16 = 0;
			Vector3 euler = default;
			Loadout loadout2 = default;
			UnityEngine.Object obj28 = default;
			double num28 = default;
			Vector3 vector4 = default;
			double num29 = default;
			double num30 = default;
			object obj29 = default;
			object obj30 = default;
			double num38 = default;
			object obj39 = default;
			double num42 = default;
			object obj40 = default;
			object obj42 = default;
			object obj44 = default;
			double num45 = default;
			object obj45 = default;
			object obj47 = default;
			object obj48 = default;
			object obj49 = default;
			object obj50 = default;
			double num58 = default;
			while (true)
			{
				array = (Loadout.Kit[])kits.Length;
				bool flag14 = num16 < kits.Length;
				object obj8 = !flag14;
				bool flag15 = num16 >= kits.Length;
				vector2 = vector;
				num7 = num6;
				num9 = num8;
				num11 = num10;
				num13 = num12;
				num = num14;
				obj5 = obj7;
				num2 = num15;
				loadout = _1;
				if (!flag15)
				{
					bool flag16 = _0024vAXoGm == null;
					vector2 = vector;
					num7 = num6;
					num9 = num8;
					num11 = num10;
					num13 = num12;
					num = num14;
					obj5 = obj7;
					num2 = num15;
					loadout = _1;
					if (flag16)
					{
						break;
					}
					num13 = _1._0024szBRKX;
					System.__Canon _Canon3 = ((List<System.__Canon>)(object)_0024vAXoGm)[num16];
					bool flag17 = _Canon3 == null;
					vector2 = vector;
					num7 = num6;
					num9 = num8;
					num11 = num10;
					num = num14;
					obj5 = obj7;
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag17)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v612 @ X0_v10 (System.__Canon)+38]
					obj5 = (UnityEngine.Object)0;
					bool flag18 = _1._0024elugrl(num16);
					bool flag19 = !flag18;
					object obj9 = !flag19;
					// not recovered: Unmanaged memory load: [3CD5DB0]
					array = (Loadout.Kit[])0;
					if (obj9 == null)
					{
						array = _1.kits;
						bool flag20 = _1.kits == null;
						vector2 = vector;
						num7 = num6;
						num9 = num8;
						num11 = num10;
						num = num14;
						num2 = unchecked((nint)null);
						loadout = _1;
						if (flag20)
						{
							break;
						}
						num = array.Length;
						bool flag21 = num16 < array.Length;
						obj8 = !flag21;
						if (obj8 != null)
						{
							goto IL_18b4;
						}
						object obj10 = _1.kits + num16;
						// not recovered: Unmanaged memory load: [v1021 @ X8_v20+20]
						array = (Loadout.Kit[])0;
						// not recovered: Unmanaged memory load: [v1021 @ X8_v20+20]
						bool flag22 = (nint)0 == 0;
						vector2 = vector;
						num7 = num6;
						num9 = num8;
						num11 = num10;
						num2 = unchecked((nint)null);
						loadout = _1;
						if (flag22)
						{
							break;
						}
						bool flag23 = string.IsNullOrEmpty((string)array.Length);
						bool flag24 = !flag23;
						object obj11 = !flag24;
						num14 = array.Length;
						array = array2;
						if (obj11 == null)
						{
							array = _1.kits;
							bool flag25 = _1.kits == null;
							vector2 = vector;
							num7 = num6;
							num9 = num8;
							num11 = num10;
							num2 = unchecked((nint)null);
							loadout = _1;
							if (flag25)
							{
								break;
							}
							num = array.Length;
							bool flag26 = num16 < array.Length;
							obj8 = !flag26;
							if (obj8 != null)
							{
								goto IL_18b4;
							}
							object obj12 = _1.kits + num16;
							// not recovered: Unmanaged memory load: [v1204 @ X8_v24+20]
							array = (Loadout.Kit[])0;
							// not recovered: Unmanaged memory load: [v1204 @ X8_v24+20]
							bool flag27 = (nint)0 == 0;
							vector2 = vector;
							num7 = num6;
							num9 = num8;
							num11 = num10;
							num2 = unchecked((nint)null);
							loadout = _1;
							if (flag27)
							{
								break;
							}
							array = (Loadout.Kit[])(array + 24);
							num14 = array.Length;
						}
					}
					bool flag28 = (object)obj5 == null;
					vector2 = vector;
					num7 = num6;
					num9 = num8;
					num11 = num10;
					num = num14;
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag28)
					{
						break;
					}
					num = (nint)obj5;
					// not recovered: Unmanaged memory load: [v976 @ X9_v17 (Il2CppClass<UnityEngine.Object>)+530]
					array = (Loadout.Kit[])0;
					// not recovered: Unmanaged memory load: [v976 @ X9_v17 (Il2CppClass<UnityEngine.Object>)+538]
					num2 = 0;
					// not recovered: Indirect call: [v976 @ X9_v17 (Il2CppClass<UnityEngine.Object>)+530] (should have been resolved before IL gen)
					bool flag29 = _0024vAXoGm == null;
					vector2 = vector;
					num7 = num6;
					num9 = num8;
					num11 = num10;
					loadout = _1;
					if (flag29)
					{
						break;
					}
					System.__Canon _Canon4 = ((List<System.__Canon>)(object)_0024vAXoGm)[num16];
					bool flag30 = _Canon4 == null;
					vector2 = vector;
					num7 = num6;
					num9 = num8;
					num11 = num10;
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag30)
					{
						break;
					}
					bool flag31 = num16 < num13;
					obj8 = !flag31;
					flag15 = num16 != num13;
					vector2 = (Vector3)1.0;
					num7 = 1.0;
					num9 = 1.0;
					num11 = 1.0;
					if (!flag15)
					{
						vector2 = (Vector3)pickedColor;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+30]
						num7 = 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+34]
						num9 = 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+38]
						num11 = 0.0;
					}
					// not recovered: Unmanaged memory load: [v616 @ X0_v17 (System.__Canon)+30]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v616 @ X0_v17 (System.__Canon)+30]
					bool flag32 = (nint)0 == 0;
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag32)
					{
						break;
					}
					array = (Loadout.Kit[])obj13;
					// not recovered: Indirect call: v709[80] (should have been resolved before IL gen)
					bool flag33 = _0024vAXoGm == null;
					num = (nint)array[80];
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag33)
					{
						break;
					}
					System.__Canon _Canon5 = ((List<System.__Canon>)(object)_0024vAXoGm)[num16];
					bool flag34 = _Canon5 == null;
					num = (nint)array[80];
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag34)
					{
						break;
					}
					bool flag35 = num16 < num13;
					obj8 = !flag35;
					flag15 = num16 != num13;
					vector2 = (Vector3)1.0;
					num7 = 1.0;
					num9 = 1.0;
					num11 = num5;
					if (!flag15)
					{
						vector2 = (Vector3)pickedColor;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+30]
						num7 = 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+34]
						num9 = 0.0;
						// not recovered: Unmanaged memory load: [this @ X0 (ClassCreator)+38]
						num11 = 0.0;
					}
					// not recovered: Unmanaged memory load: [v618 @ X0_v21 (System.__Canon)+38]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v618 @ X0_v21 (System.__Canon)+38]
					bool flag36 = (nint)0 == 0;
					num = (nint)array[80];
					num2 = unchecked((nint)null);
					loadout = _1;
					if (flag36)
					{
						break;
					}
					object obj15 = obj14;
					// not recovered: Unmanaged memory load: [v1221 @ X8_v17+2A0]
					num = 0;
					// not recovered: Indirect call: [v1221 @ X8_v17+2A0] (should have been resolved before IL gen)
					array = _1.kits;
					num16++;
					bool flag37 = _1.kits == null;
					object obj16 = !flag37;
					num2 = unchecked((nint)null);
					loadout = _1;
					vector = vector2;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = num13;
					// not recovered: Unmanaged memory load: [v1221 @ X8_v17+2A0]
					num14 = 0;
					obj7 = obj5;
					num15 = unchecked((nint)null);
					kits = _1.kits;
					if (obj16 == null)
					{
						break;
					}
					continue;
				}
				TextMeshPro textMeshPro = _0024mqMOzy;
				Loadout.Kit kit = loadout._0024IVYkWz;
				if (kit == null || (object)_0024mqMOzy == null)
				{
					break;
				}
				nint num17 = (nint)textMeshPro;
				// not recovered: Unmanaged memory load: [v765 @ X8_v29 (Il2CppClass<TMPro.TextMeshPro>)+530]
				num = 0;
				// not recovered: Unmanaged memory load: [v765 @ X8_v29 (Il2CppClass<TMPro.TextMeshPro>)+538]
				num2 = 0;
				// not recovered: Indirect call: [v765 @ X8_v29 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				object obj17 = this + 88;
				if ((bool)(UnityEngine.Object)obj17)
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)obj17);
				}
				obj17 = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD52E0]
				object obj18 = 0;
				object obj19 = obj18;
				// not recovered: Unmanaged memory load: [v812 @ X8_v34+98]
				array = (Loadout.Kit[])0;
				if (!(UnityEngine.Object)(object)array)
				{
					return;
				}
				Loadout.Kit kit2 = loadout._0024IVYkWz;
				if (kit2 == null)
				{
					break;
				}
				bool flag38 = string.IsNullOrEmpty(kit2.primary);
				bool flag39 = !flag38;
				object obj20 = !flag39;
				if (obj20 != null)
				{
					return;
				}
				Loadout.Kit kit3 = loadout._0024IVYkWz;
				if (kit3 == null || array == null)
				{
					break;
				}
				int num18 = ((Armory)(object)array)._0024FSEhaq(kit3.primary);
				int num19 = (int)(num18 & 0x80000000L);
				bool flag40 = num19 == 0;
				object obj21 = !flag40;
				if (obj21 != null)
				{
					return;
				}
				GameObject gameObject = ((Armory)(object)array)._0024sjBZFZ(num18);
				obj17 = gameObject;
				// not recovered: Method not found @1833880
				if (!(UnityEngine.Object)obj17)
				{
					return;
				}
				bool flag41 = obj17 == null;
				num2 = unchecked((nint)null);
				if (flag41)
				{
					break;
				}
				Transform transform = ((GameObject)obj17).transform;
				bool flag42 = (object)transform == null;
				num2 = unchecked((nint)null);
				if (flag42)
				{
					break;
				}
				transform.SetParent(_0024lcAupU, worldPositionStays: false);
				bool flag43 = (object)_0024fqBpSw == null;
				object obj22 = 0;
				num2 = unchecked((nint)null);
				if (flag43)
				{
					break;
				}
				Transform transform2 = _0024fqBpSw.transform;
				bool flag44 = (object)transform2 == null;
				obj22 = 0;
				num2 = unchecked((nint)null);
				if (flag44)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD4870]
				array2 = (Loadout.Kit[])0;
				nint num20 = (nint)array2;
				// not recovered: Unmanaged memory load: [v1229 @ X8_v37 (Il2CppClass<Kit[]>)+98]
				array = (Loadout.Kit[])0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+4]
				num7 = 0.0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+8]
				num9 = 0.0;
				vector2 = (Vector3)array;
				transform2.localPosition = (Vector3)array;
				bool flag45 = obj17 == null;
				obj22 = 0;
				num2 = unchecked((nint)null);
				if (flag45)
				{
					break;
				}
				Transform transform3 = ((GameObject)obj17).transform;
				bool flag46 = (object)transform3 == null;
				obj22 = 0;
				num2 = unchecked((nint)null);
				if (flag46)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD4D50]
				object obj23 = 0;
				object obj24 = obj23;
				// not recovered: Unmanaged memory load: [v1232 @ X8_v41+98]
				array = (Loadout.Kit[])0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+8]
				num9 = 0.0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+C]
				num11 = 0.0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+4]
				num7 = 0.0;
				transform3.localRotation = (Quaternion)array;
				bool flag47 = obj17 == null;
				obj22 = 0;
				vector2 = (Vector3)array;
				num2 = unchecked((nint)null);
				if (flag47)
				{
					break;
				}
				Transform transform4 = ((GameObject)obj17).transform;
				bool flag48 = (object)transform4 == null;
				obj22 = 0;
				vector2 = (Vector3)array;
				num2 = unchecked((nint)null);
				if (flag48)
				{
					break;
				}
				nint num21 = (nint)array2;
				// not recovered: Unmanaged memory load: [v1233 @ X8_v43 (Il2CppClass<Kit[]>)+98]
				array = (Loadout.Kit[])0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+10]
				num7 = 0.0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+14]
				num9 = 0.0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+C]
				vector2 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v709 @ X8_v28 (Kit[])+C]
				transform4.localScale = (Vector3)0;
				bool flag49 = (object)_0024lcAupU == null;
				obj22 = 0;
				num2 = unchecked((nint)null);
				if (flag49)
				{
					break;
				}
				nint num22 = (nint)array2;
				// not recovered: Unmanaged memory load: [v1234 @ X8_v45 (Il2CppClass<Kit[]>)+98]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v1236 @ X8_v46+10]
				num7 = 0.0;
				// not recovered: Unmanaged memory load: [v1236 @ X8_v46+14]
				num9 = 0.0;
				Transform transform5 = _0024lcAupU;
				// not recovered: Unmanaged memory load: [v1236 @ X8_v46+C]
				transform5.localScale = (Vector3)0;
				loadout = (Loadout)(object)_0024lcAupU;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
				bool flag50 = (object)_0024lcAupU == null;
				// not recovered: Unmanaged memory load: [A1C788]
				euler = (Vector3)0;
				obj22 = 0;
				// not recovered: Unmanaged memory load: [A1C788]
				vector2 = (Vector3)0;
				num2 = unchecked((nint)null);
				array = (Loadout.Kit[])10600448;
				if (flag50)
				{
					break;
				}
				Transform transform6 = _0024lcAupU;
				// not recovered: Unmanaged memory load: [A1C788]
				transform6.localRotation = (Quaternion)0;
				bool flag51 = obj17 == null;
				// not recovered: Unmanaged memory load: [A1C788]
				euler = (Vector3)0;
				obj22 = 0;
				// not recovered: Unmanaged memory load: [A1C788]
				vector2 = (Vector3)0;
				num2 = unchecked((nint)null);
				array = (Loadout.Kit[])10600448;
				if (flag51)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD5DA0]
				array = (Loadout.Kit[])0;
				// not recovered: Method not found @1E8B59C
				bool flag52 = (object)loadout2 == null;
				// not recovered: Unmanaged memory load: [A1C788]
				euler = (Vector3)0;
				obj22 = 0;
				// not recovered: Unmanaged memory load: [A1C788]
				vector2 = (Vector3)0;
				num2 = unchecked((nint)null);
				if (flag52)
				{
					break;
				}
				CancellationTokenSource cancellationTokenSource = ((MonoBehaviour)loadout2).m_CancellationTokenSource;
				bool flag53 = (nint)((MonoBehaviour)loadout2).m_CancellationTokenSource < 1;
				obj8 = !flag53;
				object obj27;
				double num24;
				double num26;
				if ((nint)((MonoBehaviour)loadout2).m_CancellationTokenSource >= 1)
				{
					// not recovered: Unmanaged memory load: [3CD5D98]
					object obj26 = 0;
					obj27 = 0;
					double num23 = 0.0;
					num24 = 0.0;
					double num25 = 0.0;
					num26 = 0.0;
					// not recovered: Unmanaged memory load: [A1C788]
					euler = (Vector3)0;
					// not recovered: Unmanaged memory load: [A1C788]
					vector2 = (Vector3)0;
					num13 = 0;
					num2 = unchecked((nint)null);
					while (true)
					{
						bool flag54 = num13 < (nint)cancellationTokenSource;
						obj8 = !flag54;
						if (obj8 != null)
						{
							break;
						}
						array = (Loadout.Kit[])(loadout2 + num13);
						bool flag55 = array[0] == null;
						obj22 = 0;
						loadout = loadout2;
						if (flag55)
						{
							goto end_IL_1a43;
						}
						((Renderer)(object)array[0]).shadowCastingMode = ShadowCastingMode.Off;
						// not recovered: Method not found @1E45870
						bool flag56 = obj28;
						bool flag57 = !flag56;
						num2 = unchecked((nint)null);
						if (!flag57)
						{
							bool flag58 = (object)obj28 == null;
							obj22 = 0;
							num2 = unchecked((nint)null);
							loadout = loadout2;
							if (flag58)
							{
								goto end_IL_1a43;
							}
							Mesh sharedMesh = ((MeshFilter)obj28).sharedMesh;
							bool flag59 = sharedMesh;
							bool flag60 = !flag59;
							num2 = unchecked((nint)null);
							if (!flag60)
							{
								bool flag61 = (object)_0024lcAupU == null;
								obj22 = 0;
								num2 = unchecked((nint)null);
								loadout = loadout2;
								if (flag61)
								{
									goto end_IL_1a43;
								}
								Matrix4x4 worldToLocalMatrix = _0024lcAupU.worldToLocalMatrix;
								Transform transform7 = ((Component)(object)array[0]).transform;
								bool flag62 = (object)transform7 == null;
								obj22 = 0;
								num2 = unchecked((nint)null);
								array = (Loadout.Kit[])(&euler);
								loadout = loadout2;
								if (flag62)
								{
									goto end_IL_1a43;
								}
								Matrix4x4 localToWorldMatrix = transform7.localToWorldMatrix;
								// not recovered: Method not found @198C7C0
								Mesh sharedMesh2 = ((MeshFilter)obj28).sharedMesh;
								bool flag63 = (object)sharedMesh2 == null;
								double num27 = num28;
								Vector3 vector3 = euler;
								obj22 = 0;
								vector2 = vector4;
								num7 = num28;
								num9 = num29;
								num5 = num30;
								num2 = unchecked((nint)null);
								array = (Loadout.Kit[])(&vector4);
								loadout = loadout2;
								if (flag63)
								{
									goto end_IL_1a43;
								}
								Bounds bounds = sharedMesh2.bounds;
								nint num31 = (nint)array2;
								obj29 = obj29;
								obj30 = obj30;
								double num32 = num26;
								double num33 = num24;
								object obj31 = obj27;
								double num34 = num23;
								double num35 = num25;
								nint num36 = unchecked((nint)null);
								object obj32 = 0;
								bool flag68;
								do
								{
									object obj33 = obj32 & 2;
									object obj34 = num36 & 2;
									object obj35 = obj33 - 1;
									object obj36 = obj34 - 1;
									object obj37 = num36 & 4;
									double num37 = num38 * (double)obj35;
									object obj38 = obj39 * obj36;
									double num39 = (double)obj37 + -1.0;
									double num40 = (double)vector4 + num37;
									double num41 = num42 + (double)obj38;
									double num43 = (double)obj40 * num39;
									object obj41 = vector4 * obj42;
									object obj43 = obj39 * obj44;
									double num44 = num45 * num40;
									double num46 = num45 + num43;
									double num47 = (double)obj45 * num41;
									object obj46 = obj43 + obj41;
									double num48 = num30 * (double)obj47;
									double num49 = num47 + num44;
									double num50 = (double)obj48 * num46;
									double num51 = num48 + (double)obj46;
									double num52 = num50 + num49;
									num26 = (double)obj49 + num51;
									num24 = (double)obj50 + num52;
									object obj51 = obj31 & 1;
									if (obj51 != null)
									{
										num52 = num33 - num35;
										num50 = num32 - num34;
										double num53 = num34 + num32;
										double num54 = num35 + num33;
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
										if (!(num52 < num24))
										{
											num52 = num24;
										}
										double num55 = num54 - num24;
										bool flag64 = num55 < 0.0;
										bool flag65 = num55 == 0.0;
										object obj52 = num54 ^ num24;
										object obj53 = num54 ^ num55;
										object obj54 = obj52 & obj53;
										bool flag66 = (nint)obj54 < 0;
										// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
										// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
										bool flag67 = flag64 == flag66;
										obj29 = !flag65;
										object obj55 = flag67 & obj29;
										obj30 = ~obj55;
										if (obj30 != null)
										{
											num54 = num24;
										}
										double num56 = num53 - num50;
										double num57 = num54 - num52;
										num23 = num56 * 63.0;
										num25 = num57 * 0.5;
										num26 = num50 + num23;
										num24 = num52 + num25;
									}
									else
									{
										// not recovered: Unmanaged memory load: [v864 @ X10_v6 (Il2CppClass<Kit[]>)+98]
										obj37 = 0;
										num23 = (double)obj37 * 63.0;
										// not recovered: Unmanaged memory load: [v836 @ X11_v6+8]
										num25 = 0.0 * 0.5;
									}
									num = num36 + 1;
									obj32 += 2;
									flag68 = num != 8;
									num27 = num28;
									vector3 = euler;
									obj27 = 1;
									vector2 = vector4;
									num7 = num42;
									num9 = num45;
									num11 = num38;
									num5 = num30;
									num2 = unchecked((nint)null);
									num32 = num26;
									num33 = num24;
									obj31 = 1;
									num34 = num23;
									num35 = num25;
									num36 = num;
								}
								while (flag68);
							}
						}
						cancellationTokenSource = ((MonoBehaviour)loadout2).m_CancellationTokenSource;
						num13++;
						bool flag69 = num13 < (nint)((MonoBehaviour)loadout2).m_CancellationTokenSource;
						obj8 = !flag69;
						if (num13 < (nint)((MonoBehaviour)loadout2).m_CancellationTokenSource)
						{
							continue;
						}
						num5 = num25 + num25;
						object obj56 = obj27 & 1;
						bool flag70 = obj56 == null;
						object obj57 = !flag70;
						array = (Loadout.Kit[])(object)((MonoBehaviour)loadout2).m_CancellationTokenSource;
						if (obj57 != null)
						{
							bool flag71 = obj17 == null;
							obj22 = 0;
							loadout = loadout2;
							if (flag71)
							{
								goto end_IL_1a43;
							}
							Transform transform8 = ((GameObject)obj17).transform;
							bool flag72 = (object)transform8 == null;
							obj22 = 0;
							loadout = loadout2;
							if (flag72)
							{
								goto end_IL_1a43;
							}
							// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
							num9 = 0.0 - num24;
							transform8.localPosition = vector2;
							bool flag73 = (object)_0024lcAupU == null;
							obj22 = 0;
							num7 = num58;
							loadout = loadout2;
							if (flag73)
							{
								goto end_IL_1a43;
							}
							// not recovered: Unmanaged memory load: [A1DDC8]
							double num59 = 0.0;
							nint num60 = (nint)array2;
							// not recovered: Unmanaged memory load: [v1276 @ X8_v54 (Il2CppClass<Kit[]>)+98]
							object obj58 = 0;
							double num61 = num5;
							// not recovered: Unmanaged memory load: [A1DDC8]
							if (!(num61 < 0.0))
							{
								num59 = num5;
							}
							// not recovered: Unmanaged memory load: [A1DB10]
							double num62 = 0.0 / num59;
							// not recovered: Unmanaged memory load: [v998 @ X8_v55+C]
							Vector3 localScale = (Vector3)(num62 * 0);
							_0024lcAupU.localScale = localScale;
						}
						return;
					}
					goto IL_18b4;
				}
				obj27 = 0;
				num24 = 0.0;
				num26 = 0.0;
				// not recovered: Unmanaged memory load: [A1C788]
				euler = (Vector3)0;
				// not recovered: Unmanaged memory load: [A1C788]
				vector2 = (Vector3)0;
				num5 = 0.0;
				num2 = unchecked((nint)null);
				array = (Loadout.Kit[])(object)((MonoBehaviour)loadout2).m_CancellationTokenSource;
				return;
				IL_18b4:
				throw new IndexOutOfRangeException();
				continue;
				end_IL_1a43:
				break;
			}
		}
		goto IL_0b85;
		IL_0b85:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000B1F")]
	[Address(RVA = "0x198FF48", Offset = "0x198BF48", Length = "0x428")]
	private unsafe void LateUpdate()
	{
		if (~(_0024dGSFdj ? 1u : 0u) != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD47C0]
		UnityEngine.Object obj3 = (UnityEngine.Object)0;
		nint num = (nint)obj3;
		// not recovered: Unmanaged memory load: [v277 @ X0_v7+98]
		NullReferenceException ex = (NullReferenceException)0;
		// not recovered: Unmanaged memory load: [v279 @ X8_v9 (Il2CppClass<UnityEngine.Object>)+DC]
		nint num2 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)(object)ex;
		if (!(UnityEngine.Object)(object)ex)
		{
			goto IL_059e;
		}
		bool flag = ex == null;
		TextMeshPro textMeshPro2 = default;
		TextMeshPro textMeshPro = textMeshPro2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		string text = null;
		object obj30 = default;
		NullReferenceException ex7 = default;
		NullReferenceException ex8;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v150 @ X20_v6 (UnityEngine.Object)+172]
			if ((nint)0 == 0)
			{
				goto IL_059e;
			}
			// not recovered: Unmanaged memory load: [3CD4C20]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v420 @ X8_v23+98]
			object obj7 = 0;
			obj3 = (UnityEngine.Object)obj7;
			bool flag2 = (UnityEngine.Object)obj7;
			bool flag3 = !flag2;
			text = null;
			if (!flag3)
			{
				TextMeshPro textMeshPro3 = _0024IXnskD;
				bool flag4 = (object)_0024IXnskD == null;
				textMeshPro = textMeshPro2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text = null;
				if (flag4)
				{
					goto IL_068d;
				}
				nint num3 = (nint)textMeshPro3;
				// not recovered: Unmanaged memory load: [v467 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+520]
				ex = (NullReferenceException)0;
				// not recovered: Indirect call: [v467 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CD5DF0]
				object obj8 = 0;
				text = (string)obj8;
				string text2 = default;
				bool flag5 = text2 == (string)obj8;
				bool flag6 = !flag5;
				object obj9 = 0;
				if (!flag6)
				{
					bool flag7 = obj7 == null;
					textMeshPro = textMeshPro2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj9 = 0;
					if (flag7)
					{
						goto IL_068d;
					}
					bool flag8 = ((Loadout)obj7)._0024TuhcKq;
					bool flag9 = !flag8;
					object obj10 = !flag9;
					obj9 = 0;
					text = null;
					if (obj10 == null)
					{
						TextMeshPro textMeshPro4 = _0024IXnskD;
						bool flag10 = Loadout._0024WGppCI;
						bool flag11 = (object)_0024IXnskD == null;
						textMeshPro = textMeshPro2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						obj9 = 0;
						text = null;
						if (flag11)
						{
							goto IL_068d;
						}
						bool flag12 = !flag10;
						// not recovered: Unmanaged memory load: [3CD5DE8]
						NullReferenceException ex2 = (NullReferenceException)0;
						num2 = (nint)textMeshPro4;
						object obj11 = !flag12;
						object obj12 = ~obj11;
						if (obj12 != null)
						{
							// not recovered: Unmanaged memory load: [3CD5DF8]
							ex2 = (NullReferenceException)0;
						}
						// not recovered: Unmanaged memory load: [v116 @ X10_v5 (Il2CppClass<TMPro.TextMeshPro>)+538]
						obj9 = 0;
						// not recovered: Indirect call: [v116 @ X10_v5 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
						_0024epadHu((Loadout)obj3);
						text = (string)(object)obj3;
					}
				}
			}
			_0024FXoORy();
			bool flag13 = _0024vAXoGm == null;
			textMeshPro = textMeshPro2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag13)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024vAXoGm).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD4C28]
				obj3 = (UnityEngine.Object)0;
				List<System.__Canon>.Enumerator enumerator4 = default;
				List<System.__Canon>.Enumerator enumerator3 = enumerator4;
				object obj27 = default;
				object obj29 = default;
				float num13 = default;
				double num14 = default;
				while (enumerator.MoveNext())
				{
					bool flag14 = (object)textMeshPro2 == null;
					text = null;
					if (!flag14)
					{
						float deltaTime = Time.deltaTime;
						double num4 = 0.0;
						// not recovered: Unmanaged memory load: [v88 @ stack_-78 (TMPro.TextMeshPro)+4C]
						double num5 = num4 - 0.0;
						float num6 = deltaTime * 4f;
						float num7 = deltaTime * 4f;
						float num8 = 0f - num7;
						bool flag15 = num5 < 0.0;
						object obj13 = num5 ^ num5;
						object obj14 = num5 & obj13;
						bool flag16 = (nint)obj14 < 0;
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						bool flag17 = flag15 == flag16;
						object obj15 = !flag17;
						object obj16 = ~obj15;
						if (obj16 != null)
						{
							num8 = num6;
						}
						bool flag18 = num5 < (double)num6;
						object obj17 = !flag18;
						float num9 = (float)num5 - num6;
						bool flag19 = num9 == 0f;
						// not recovered: Unmanaged memory load: [v88 @ stack_-78 (TMPro.TextMeshPro)+4C]
						float num10 = 0f + num8;
						object obj18 = !flag19;
						object obj19 = obj17 & obj18;
						object obj12 = ~obj19;
						if (obj12 == null)
						{
							enumerator3 = (List<System.__Canon>.Enumerator)num10;
						}
						else
						{
							enumerator3 = (List<System.__Canon>.Enumerator)0;
						}
						bool flag20 = ((Graphic)textMeshPro2).m_Color == (Color)(object)0;
						text = null;
						if (flag20)
						{
							goto IL_0656;
						}
						MaterialPropertyBlock materialPropertyBlock = _0024DGyoOY;
						((Renderer)((Graphic)textMeshPro2).m_Color).GetPropertyBlock(_0024DGyoOY);
						// not recovered: Unmanaged memory load: [v88 @ stack_-78 (TMPro.TextMeshPro)+4C]
						num6 = 0f;
						// not recovered: Unmanaged memory load: [v88 @ stack_-78 (TMPro.TextMeshPro)+48]
						if ((nint)0 == 0)
						{
							num5 = 0.0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1DC98]
							num5 = 0.0;
						}
						double num11 = (double)num6 - num5;
						bool flag21 = num11 < 0.0;
						bool flag22 = num11 == 0.0;
						object obj20 = (double)num6 ^ num5;
						object obj21 = (double)num6 ^ num11;
						object obj22 = obj20 & obj21;
						bool flag23 = (nint)obj22 < 0;
						bool flag24 = flag21 == flag23;
						object obj23 = !flag22;
						object obj24 = flag24 & obj23;
						obj12 = ~obj24;
						if (obj12 == null)
						{
							num5 = num6;
						}
						bool flag25 = num5 < 0.0;
						double num12 = 0.0;
						if (!flag25)
						{
							bool flag26 = !(num5 > 1.0);
							num12 = num5;
							if (!flag26)
							{
								num12 = 1.0;
							}
						}
						if (_0024DGyoOY != null)
						{
							// not recovered: Unmanaged memory load: [v150 @ X20_v6 (UnityEngine.Object)+98]
							object obj25 = 0 - _0024biOWFT;
							object obj26 = obj25 * obj27;
							Color color = _0024biOWFT + obj26;
							_0024DGyoOY.SetColor((string)(object)obj3, color);
							bool flag27 = ((Graphic)textMeshPro2).m_Color == (Color)(object)0;
							object obj28 = obj29;
							num6 = num13;
							num5 = num14;
							enumerator3 = (List<System.__Canon>.Enumerator)color;
							object obj9 = 0;
							materialPropertyBlock = (MaterialPropertyBlock)(object)obj3;
							if (!flag27)
							{
								((Renderer)((Graphic)textMeshPro2).m_Color).SetPropertyBlock(_0024DGyoOY);
								obj28 = obj29;
								num6 = num13;
								num5 = num14;
								enumerator3 = (List<System.__Canon>.Enumerator)color;
								obj9 = 0;
								continue;
							}
						}
						else
						{
							NullReferenceException ex3 = new NullReferenceException();
							enumerator3 = (List<System.__Canon>.Enumerator)num12;
							object obj9 = 0;
						}
						NullReferenceException ex4 = new NullReferenceException();
						text = (string)(object)materialPropertyBlock;
					}
					NullReferenceException ex5 = new NullReferenceException();
					goto IL_0656;
					IL_0656:
					NullReferenceException ex6 = new NullReferenceException();
					textMeshPro = null;
					enumerator = enumerator4;
					obj30 = 0;
					ex7 = (NullReferenceException)(&enumerator);
					ex = (NullReferenceException)(&enumerator);
					goto IL_068d;
				}
				// not recovered: Method not found @277284C
				textMeshPro = null;
				enumerator = enumerator4;
				obj30 = 0;
				ex7 = (NullReferenceException)(&enumerator);
				ex = (NullReferenceException)(&enumerator);
				text = null;
				ex8 = (NullReferenceException)(&enumerator);
				goto IL_05ea;
			}
		}
		goto IL_068d;
		IL_068d:
		ex8 = new NullReferenceException();
		goto IL_069b;
		IL_069b:
		// not recovered: Method not found @186C100
		object obj31;
		OutOfMemoryException ex9;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			textMeshPro = (TextMeshPro)1;
			obj31 = obj30;
		}
		else
		{
			bool flag28 = (nint)text != 1;
			OutOfMemoryException ex10 = default;
			ex9 = ex10;
			if (flag28)
			{
				goto IL_0a21;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj31 = obj32;
			// not recovered: Method not found @3AE3D80
			obj30 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag29 = obj31 == null;
		text = null;
		ex8 = ex7;
		if (flag29)
		{
			goto IL_05ea;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		text = null;
		ex9 = ex11;
		goto IL_0a21;
		IL_05ea:
		bool flag30 = (object)textMeshPro == null;
		object obj33 = !flag30;
		if (obj33 == null)
		{
			return;
		}
		goto IL_069b;
		IL_059e:
		_0024ymEqkV();
		return;
		IL_0a21:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000B20")]
	[Address(RVA = "0x1990370", Offset = "0x198C370", Length = "0x280")]
	private void _0024FXoORy()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v85 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v88 @ X20_v4 (UnityEngine.Object)+30]
		Vector3 vector = GorillaBodyRig._0024MDzDwd(0, (Transform)0);
		// not recovered: Unmanaged memory load: [v88 @ X20_v4 (UnityEngine.Object)+38]
		Vector3 vector2 = GorillaBodyRig._0024MDzDwd(1, (Transform)0);
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024vAXoGm;
		object obj5 = 0;
		object obj6 = 0;
		int num = 0;
		Vector3 _ = default;
		while (num < list._size)
		{
			System.__Canon _Canon = list[num];
			int num2;
			object obj11;
			if (_0024hnvwHn((_0024EeepjW)(object)_Canon, _))
			{
				bool flag = _Canon == null;
				object obj7 = !flag;
				num2 = 1;
				if (obj7 == null)
				{
					goto IL_0272;
				}
			}
			else
			{
				bool flag2 = _0024hnvwHn((_0024EeepjW)(object)_Canon, _);
				object obj8 = !flag2;
				object obj9 = obj8 & 1;
				bool flag3 = obj9 == null;
				object obj10 = !flag3;
				if (obj10 != null)
				{
					obj11 = 0;
					goto IL_02e0;
				}
				object obj12 = !flag2;
				num2 = 1 & obj12;
			}
			// not recovered: Unmanaged memory load: [v308 @ X0_v16 (System.__Canon)+48]
			bool flag4 = (nint)0 == 0;
			object obj13 = !flag4;
			if (obj13 == null)
			{
				float time = Time.time;
				if (!(time < _0024pjJEtw))
				{
					float time2 = Time.time;
					float num3 = time2;
					// not recovered: Unmanaged memory load: [A1DB10]
					float num4 = num3 + 0f;
					_0024pjJEtw = num4;
					int num6 = 1065353216;
					bool flag5 = obj5 == null;
					object obj14 = !flag5;
					if (obj14 == null)
					{
						obj5 = 1;
					}
					GameMenu._0024DpbNTp();
					bool flag6 = obj6 == null;
					object obj15 = !flag6;
					if (obj15 == null)
					{
						obj6 = 1;
					}
					int _2 = num2;
					// not recovered: Unmanaged memory load: [A1DE08]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [A1E014]
					GunHands._0024HuNPDX(_2, num5, 0f);
					_0024tBdniA(num);
				}
			}
			obj11 = 1;
			goto IL_02e0;
			IL_0272:
			throw new NullReferenceException();
			IL_02e0:
			num++;
			list = (List<System.__Canon>)(object)_0024vAXoGm;
			bool flag7 = _0024vAXoGm == null;
			object obj16 = !flag7;
			if (obj16 != null)
			{
				continue;
			}
			goto IL_0272;
		}
	}

	[Token(Token = "0x6000B21")]
	[Address(RVA = "0x19905F0", Offset = "0x198C5F0", Length = "0x94")]
	private static bool _0024hnvwHn(_0024EeepjW _1, Vector3 _2)
	{
		if (_1 != null && (object)_1._0024jtsSfy != null)
		{
			Vector3 vector = _1._0024jtsSfy.InverseTransformPoint(_2);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			double num = (double)_1._0024KhuAhM * 0.5;
			double num2 = num;
			// not recovered: Unmanaged memory load: [A1E020]
			double num3 = num2 + 0.0;
			bool flag = _2 < (object)num3;
			object obj = !flag;
			double num4 = (double)_2 - num3;
			bool flag2 = num4 == 0.0;
			object obj2 = !flag2;
			object obj3 = obj & obj2;
			if (obj3 == null)
			{
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				// not recovered: Unmanaged memory load: [_1 @ X0 (ClassCreator+$EeepjW)+44]
				double num5 = 0.0 * 0.5;
				double num6 = num5;
				// not recovered: Unmanaged memory load: [A1DA8C]
				double num7 = num6 + 0.0;
				object obj4 = default;
				bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7);
				object obj5 = !flag3;
				double num8 = (double)obj4 - num7;
				bool flag4 = num8 == 0.0;
				object obj6 = ~obj5;
				object obj7 = obj6 | flag4;
				if (obj7 != null)
				{
					// not recovered: Unmanaged memory load: [A1DE44]
					object obj8 = default;
					bool flag5 = (nint)obj8 < 0;
					object obj9 = !flag5;
					// not recovered: Unmanaged memory load: [A1DE44]
					object obj10 = obj8 - 0;
					bool flag6 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag6;
					object obj13 = ~obj12;
					bool flag7;
					bool flag8;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [A1D748]
						object obj14 = obj8 - 0;
						flag7 = (nint)obj14 < 0;
						// not recovered: Unmanaged memory load: [A1D748]
						object obj15 = obj8 ^ 0;
						object obj16 = obj8 ^ obj14;
						object obj17 = obj15 & obj16;
						flag8 = (nint)obj17 < 0;
					}
					else
					{
						flag8 = false;
						flag7 = true;
					}
					return flag7 == flag8;
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000B22")]
	[Address(RVA = "0x1990684", Offset = "0x198C684", Length = "0x334")]
	private void _0024tBdniA(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		object obj7;
		if ((bool)(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [v65 @ X20_v4 (UnityEngine.Object)+20]
			object obj5 = 0;
			object obj6 = 66646016;
			// not recovered: Unmanaged memory load: [v109 @ X8_v11+18]
			obj7 = (nint)_1 - (nint)0;
			// not recovered: Unmanaged memory load: [3F8F49C]
			if ((nint)0 == 0)
			{
				goto IL_016c;
			}
			object obj8 = obj7 & 0x80000000L;
			bool flag = obj8 == null;
			object obj9 = !flag;
			if (obj9 == null)
			{
				goto IL_00c1;
			}
			goto IL_01a1;
		}
		return;
		IL_016c:
		_ = 1;
		object obj10 = obj7 & 0x80000000L;
		if (obj10 == null)
		{
			goto IL_00c1;
		}
		goto IL_01a1;
		IL_050c:
		// not recovered: Indirect call: v224 @ X8_v13 (should have been resolved before IL gen)
		_0024epadHu((Loadout)obj3);
		return;
		IL_00c1:
		// not recovered: Unmanaged memory load: [3CD5DC0]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v258 @ X8_v33+98]
		object obj13 = 0;
		if (((Loadout)obj3)._0024yOjqiO)
		{
			TextMeshPro textMeshPro = _0024IXnskD;
			// not recovered: Unmanaged memory load: [3CD5E18]
			object obj14 = 0;
			nint num = (nint)textMeshPro;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [v204 @ X9_v8 (Il2CppClass<TMPro.TextMeshPro>)+538]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v204 @ X9_v8 (Il2CppClass<TMPro.TextMeshPro>)+530]
			object obj17 = 0;
			// not recovered: Indirect jump: v199 @ X3_v1 (should have been resolved before IL gen)
			goto IL_016c;
		}
		if (!(UnityEngine.Object)obj13)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v109 @ X8_v11+18]
		if ((nint)_1 == 0)
		{
			((GearLocker)obj13)._0024dxNxKD();
			object obj18 = 0;
		}
		else
		{
			((GearLocker)obj13)._0024YipiAY();
			object obj18 = 0;
		}
		object obj22;
		if (Loadout._0024hsXKQI() && Teams._0024UkJxAf())
		{
			bool flag2 = Traitors._0024RNniif;
			bool flag3 = !flag2;
			object obj19 = !flag3;
			if (obj19 == null)
			{
				// not recovered: Method not found @19A2EBC
				object obj21 = default;
				object obj20 = obj21 & 1;
				if (obj20 == null)
				{
					((GearLocker)obj13)._0024sRzGFs();
					// not recovered: Unmanaged memory load: [3CD5E10]
					obj22 = 0;
					goto IL_04c8;
				}
			}
		}
		// not recovered: Unmanaged memory load: [3CD5E00]
		obj22 = 0;
		goto IL_04c8;
		IL_01a1:
		TextMeshPro textMeshPro2;
		if (((Loadout)obj3)._0024elugrl(_1))
		{
			textMeshPro2 = _0024IXnskD;
			// not recovered: Unmanaged memory load: [3CD5E08]
			obj22 = 0;
			goto IL_0436;
		}
		bool flag4 = ((Loadout)obj3)._0024rEnTFh(_1);
		TextMeshPro textMeshPro3 = _0024IXnskD;
		object obj24;
		object obj25;
		object obj26;
		if (flag4)
		{
			// not recovered: Unmanaged memory load: [3CD5DE8]
			object obj23 = 0;
			nint num2 = (nint)textMeshPro3;
			obj24 = obj23;
			// not recovered: Unmanaged memory load: [v318 @ X9_v7 (Il2CppClass<TMPro.TextMeshPro>)+530]
			obj25 = 0;
			// not recovered: Unmanaged memory load: [v318 @ X9_v7 (Il2CppClass<TMPro.TextMeshPro>)+538]
			obj26 = 0;
		}
		else
		{
			bool flag5 = ((Loadout)obj3)._0024TuhcKq;
			bool flag6 = !flag5;
			// not recovered: Unmanaged memory load: [3CD5DF0]
			object obj27 = 0;
			nint num3 = (nint)textMeshPro3;
			object obj28 = !flag6;
			object obj29 = ~obj28;
			if (obj29 != null)
			{
				// not recovered: Unmanaged memory load: [3CD5E00]
				obj27 = 0;
			}
			// not recovered: Unmanaged memory load: [v327 @ X10_v3 (Il2CppClass<TMPro.TextMeshPro>)+538]
			obj26 = 0;
			obj24 = obj27;
			// not recovered: Unmanaged memory load: [v327 @ X10_v3 (Il2CppClass<TMPro.TextMeshPro>)+530]
			obj25 = 0;
		}
		textMeshPro2 = textMeshPro3;
		goto IL_050c;
		IL_0436:
		nint num4 = (nint)textMeshPro2;
		obj24 = obj22;
		// not recovered: Unmanaged memory load: [v293 @ X9_v3 (Il2CppClass<TMPro.TextMeshPro>)+530]
		obj25 = 0;
		// not recovered: Unmanaged memory load: [v293 @ X9_v3 (Il2CppClass<TMPro.TextMeshPro>)+538]
		obj26 = 0;
		goto IL_050c;
		IL_04c8:
		textMeshPro2 = _0024IXnskD;
		goto IL_0436;
	}

	[Token(Token = "0x6000B23")]
	[Address(RVA = "0x19909B8", Offset = "0x198C9B8", Length = "0xA8")]
	public ClassCreator()
	{
		// not recovered: Unmanaged memory load: [3CD5E20]
		object obj = 0;
		_ = 1065353216;
		// not recovered: Unmanaged memory load: [A21190]
		gap = 0f;
		// not recovered: Unmanaged memory load: [A1D570]
		_ = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 64;
		obj2 = list;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
