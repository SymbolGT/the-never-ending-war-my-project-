using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000107")]
public class PlayerColor : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40008FF")]
	private static PlayerColor _0024xJqROT;

	[Token(Token = "0x4000900")]
	public static readonly Color[] _0024PTWQea;

	[Token(Token = "0x4000901")]
	public static readonly string[] _0024QQgvGS;

	[Token(Token = "0x4000902")]
	public const int _0024jhSkYG = 8;

	[Token(Token = "0x4000903")]
	private const string _0024ppZwIv = "monke_color";

	[Token(Token = "0x4000904")]
	[FieldOffset(Offset = "0x20")]
	public GorillaBodyRig localRig;

	[Token(Token = "0x4000905")]
	[FieldOffset(Offset = "0x28")]
	public int furMaterialSlot;

	[Token(Token = "0x4000906")]
	[FieldOffset(Offset = "0x30")]
	public Renderer preview;

	[Token(Token = "0x4000907")]
	[FieldOffset(Offset = "0x38")]
	public TextMeshPro previewLabel;

	[CompilerGenerated]
	[Token(Token = "0x4000908")]
	[FieldOffset(Offset = "0x40")]
	private int _0024SVwZFV = 8;

	[Token(Token = "0x4000909")]
	private static readonly string[] _0024sTGYck;

	[Token(Token = "0x170000FA")]
	public static PlayerColor _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000749")]
		[Address(RVA = "0x1AEE45C", Offset = "0x1AEA45C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (PlayerColor)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600074A")]
		[Address(RVA = "0x1AEE4B4", Offset = "0x1AEA4B4", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000FB")]
	public int _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600074B")]
		[Address(RVA = "0x1AEE51C", Offset = "0x1AEA51C", Length = "0x8")]
		get
		{
			return _0024SVwZFV;
		}
		[CompilerGenerated]
		[Token(Token = "0x600074C")]
		[Address(RVA = "0x1AEE524", Offset = "0x1AEA524", Length = "0x8")]
		private set
		{
			_0024SVwZFV = value;
		}
	}

	[Token(Token = "0x170000FC")]
	public string _0024RNniif
	{
		[Token(Token = "0x600074D")]
		[Address(RVA = "0x1AEE52C", Offset = "0x1AEA52C", Length = "0x80")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+10]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+10]
			if ((nint)0 != 0)
			{
				int num = _0024SVwZFV;
				// not recovered: Unmanaged memory load: [v46 @ X8_v5+18]
				bool flag = (nint)num < (nint)0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v45 @ X8_v4+10]
					object obj6 = (nint)0 + (nint)_0024SVwZFV;
					// not recovered: Unmanaged memory load: [v60 @ X8_v6+20]
					return (string)0;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			return (string)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x600074E")]
	[Address(RVA = "0x1AEE5AC", Offset = "0x1AEA5AC", Length = "0xF0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CDA8E0]
		object key = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		int num = PlayerPrefs.GetInt((string)key, 8);
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X8_v9+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v76 @ X8_v10+8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v11+18]
		int num2 = (int)(-1);
		object obj8 = num - num2;
		bool flag = (nint)obj8 < 0;
		int num3 = num ^ num2;
		int num4 = num ^ obj8;
		int num5 = num3 & num4;
		bool flag2 = num5 < 0;
		bool flag3 = flag == flag2;
		object obj9 = !flag3;
		object obj10 = ~obj9;
		if (obj10 == null)
		{
			num2 = num;
		}
		bool flag4 = num < 0;
		int num6 = num ^ num;
		int num7 = num & num6;
		bool flag5 = num7 < 0;
		bool flag6 = flag4 == flag5;
		object obj11 = !flag6;
		object obj12 = ~obj11;
		if (obj12 == null)
		{
			num2 = 0;
		}
		_0024SVwZFV = num2;
	}

	[Token(Token = "0x600074F")]
	[Address(RVA = "0x1AEE69C", Offset = "0x1AEA69C", Length = "0x168")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5090]
			object obj3 = 0;
			// not recovered: Method not found @1F3AAEC
			object obj4 = default;
			if (obj4 == null)
			{
				goto IL_023a;
			}
			// not recovered: Unmanaged memory load: [v67 @ X0_v22+18]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X0_v22+18]
			if ((nint)0 >= (nint)1)
			{
				object obj6 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
					object obj7 = !flag3;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj4 + obj6;
					// not recovered: Unmanaged memory load: [v161 @ X8_v15+20]
					Behaviour behaviour = (Behaviour)0;
					// not recovered: Unmanaged memory load: [v161 @ X8_v15+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v161 @ X8_v15+20]
						if (((Behaviour)0).isActiveAndEnabled)
						{
							// not recovered: Unmanaged memory load: [v69 @ X22_v8 (UnityEngine.Behaviour)+180]
							bool flag4 = (nint)0 == 0;
							object obj9 = !flag4;
							if (obj9 != null)
							{
								// not recovered: Unmanaged memory load: [v161 @ X8_v15+20]
								obj = 0;
								// not recovered: Method not found @1833880
								goto IL_01be;
							}
						}
						// not recovered: Unmanaged memory load: [v67 @ X0_v22+18]
						obj5 = 0;
						obj6++;
						object obj10 = obj6;
						// not recovered: Unmanaged memory load: [v67 @ X0_v22+18]
						if ((nint)obj10 < 0)
						{
							continue;
						}
						goto IL_01be;
					}
					goto IL_023a;
				}
				goto IL_0248;
			}
		}
		goto IL_01be;
		IL_0248:
		throw new IndexOutOfRangeException();
		IL_023a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0248;
		IL_01be:
		if ((bool)(UnityEngine.Object)obj)
		{
			if (obj == null)
			{
				goto IL_023a;
			}
			GameObject _ = ((Component)obj).gameObject;
			_0024mNhEMZ(_, _0024SVwZFV, furMaterialSlot);
		}
		_0024RLJUVz();
	}

	[Token(Token = "0x6000750")]
	[Address(RVA = "0x1AEEA6C", Offset = "0x1AEAA6C", Length = "0x19C")]
	private void _0024RLJUVz()
	{
		if (!preview)
		{
			goto IL_015c;
		}
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		if ((object)preview != null)
		{
			preview.GetPropertyBlock(materialPropertyBlock);
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v157 @ X0_v22+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v234 @ X8_v14+8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v234 @ X8_v14+8]
			if ((nint)0 != 0)
			{
				int num = _0024SVwZFV;
				// not recovered: Unmanaged memory load: [v164 @ X8_v15+18]
				bool flag = (nint)num < (nint)0;
				object obj6 = !flag;
				if (obj6 != null)
				{
					goto IL_0202;
				}
				if (materialPropertyBlock != null)
				{
					// not recovered: Unmanaged memory load: [v234 @ X8_v14+8]
					object obj7 = (nint)0 + (nint)_0024SVwZFV;
					// not recovered: Unmanaged memory load: [3CD4C28]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v111 @ X8_v16+20]
					materialPropertyBlock.SetColor((string)obj8, (Color)0);
					if ((object)preview != null)
					{
						preview.SetPropertyBlock(materialPropertyBlock);
						goto IL_015c;
					}
				}
			}
		}
		goto IL_01f4;
		IL_015c:
		if ((bool)previewLabel)
		{
			TextMeshPro textMeshPro = previewLabel;
			string text = _0024RNniif;
			// not recovered: Unmanaged memory load: [3CDA8E8]
			object obj9 = 0;
			string text2 = (string)obj9 + text;
			if ((object)previewLabel != null)
			{
				nint num2 = (nint)textMeshPro;
				// not recovered: Indirect jump: [v216 @ X8_v10 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				return;
			}
			goto IL_01f4;
		}
		return;
		IL_0202:
		throw new IndexOutOfRangeException();
		IL_01f4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0202;
	}

	[Token(Token = "0x6000751")]
	[Address(RVA = "0x1AEEC08", Offset = "0x1AEAC08", Length = "0xE8")]
	public void _0024XHzwHJ(GorillaBodyRig _1)
	{
		object obj = this + 32;
		obj = _1;
		// not recovered: Method not found @1833880
		if ((bool)(UnityEngine.Object)obj)
		{
			GameObject _2 = ((Component)obj).gameObject;
			_0024mNhEMZ(_2, _0024SVwZFV, furMaterialSlot);
		}
	}

	[Token(Token = "0x6000752")]
	[Address(RVA = "0x1AEECF0", Offset = "0x1AEACF0", Length = "0x1CC")]
	public void _0024CakPcz(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA8E0]
		object key = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+18]
		int num = (int)(-1);
		object obj5 = _1 - num;
		bool flag = (nint)obj5 < 0;
		int num2 = _1 ^ num;
		int num3 = _1 ^ obj5;
		int num4 = num2 & num3;
		bool flag2 = num4 < 0;
		bool flag3 = flag == flag2;
		object obj6 = !flag3;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			num = _1;
		}
		bool flag4 = _1 < 0;
		int num5 = _1 ^ _1;
		int num6 = _1 & num5;
		bool flag5 = num6 < 0;
		bool flag6 = flag4 == flag5;
		object obj8 = !flag6;
		object obj9 = ~obj8;
		PlayerPrefs.SetInt((string)key, _0024SVwZFV = ((obj9 != null) ? num : 0));
		PlayerPrefs.Save();
		if ((bool)localRig)
		{
			GameObject _2 = localRig.gameObject;
			_0024mNhEMZ(_2, _0024SVwZFV, furMaterialSlot);
		}
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj10 = 0;
		_0024RLJUVz();
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v215 @ X0_v18+98]
		object obj12 = 0;
		if ((bool)(UnityEngine.Object)obj12)
		{
			object obj13 = obj10;
			// not recovered: Unmanaged memory load: [v233 @ X0_v23+98]
			object obj14 = 0;
			((PlayerNetwork)obj14)._0024fquoLd();
		}
	}

	[Token(Token = "0x6000753")]
	[Address(RVA = "0x1AEEEBC", Offset = "0x1AEAEBC", Length = "0x124")]
	private static bool _0024otejee(Material _1)
	{
		bool flag2;
		if ((bool)_1)
		{
			if ((object)_1 != null)
			{
				string text = _1.name;
				if (text != null)
				{
					string text2 = text.ToLowerInvariant();
					// not recovered: Unmanaged memory load: [3CD5158]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v213 @ X8_v8+98]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v105 @ X8_v9+18]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v105 @ X8_v9+18]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v111 @ X20_v8+18]
						if ((nint)0 >= (nint)1)
						{
							// not recovered: Unmanaged memory load: [v111 @ X20_v8+18]
							object obj5 = 0 & 0xFFFFFFFFL;
							// not recovered: Unmanaged memory load: [v105 @ X8_v9+18]
							object obj6 = (nint)0 + (nint)32;
							object obj7 = 0;
							while (true)
							{
								bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
								object obj8 = !flag;
								if (obj8 != null)
								{
									break;
								}
								if (text2 == null)
								{
									goto IL_01c4;
								}
								// not recovered: Unmanaged memory load: [v62 @ X22_v5+v109 @ X21_v8*8]
								flag2 = text2.Contains((string)0);
								bool flag3 = !flag2;
								object obj9 = !flag3;
								if (obj9 == null)
								{
									// not recovered: Unmanaged memory load: [v111 @ X20_v8+18]
									obj5 = 0;
									obj7++;
									object obj10 = obj7;
									// not recovered: Unmanaged memory load: [v111 @ X20_v8+18]
									if ((nint)obj10 < 0)
									{
										continue;
									}
								}
								goto IL_022a;
							}
							goto IL_01d2;
						}
						flag2 = false;
						goto IL_022a;
					}
				}
			}
			goto IL_01c4;
		}
		flag2 = true;
		goto IL_022a;
		IL_01d2:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_022a:
		return flag2;
		IL_01c4:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_01d2;
	}

	[Token(Token = "0x6000754")]
	[Address(RVA = "0x1AEE804", Offset = "0x1AEA804", Length = "0x268")]
	public static void _0024mNhEMZ(GameObject _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v4+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v76 @ X8_v5+18]
			int num = (int)(-1);
			object obj5 = _2 - num;
			bool flag = (nint)obj5 < 0;
			int num2 = _2 ^ num;
			int num3 = _2 ^ obj5;
			int num4 = num2 & num3;
			bool flag2 = num4 < 0;
			bool flag3 = flag == flag2;
			object obj6 = !flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				num = _2;
			}
			bool flag4 = _2 < 0;
			int num5 = _2 ^ _2;
			int num6 = _2 & num5;
			bool flag5 = num6 < 0;
			bool flag6 = flag4 == flag5;
			object obj8 = !flag6;
			object obj9 = ~obj8;
			if (obj9 == null)
			{
				num = 0;
			}
			int num7 = num;
			// not recovered: Unmanaged memory load: [v76 @ X8_v5+18]
			bool flag7 = (nint)num7 < (nint)0;
			object obj10 = !flag7;
			if (obj10 != null)
			{
				goto IL_0421;
			}
			// not recovered: Unmanaged memory load: [v75 @ X8_v4+8]
			object obj11 = (nint)0 + (nint)num;
			// not recovered: Unmanaged memory load: [3CD4988]
			object obj12 = 0;
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD8460]
				object obj13 = 0;
				// not recovered: Method not found @1E8B618
				object obj14 = default;
				if (obj14 != null)
				{
					// not recovered: Unmanaged memory load: [v202 @ X0_v11+18]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v202 @ X0_v11+18]
					if ((nint)0 < (nint)1)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD5610]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [3CD4C28]
					object obj17 = 0;
					object obj18 = 0;
					object obj19 = 0;
					UnityEngine.Object obj23 = default;
					while (true)
					{
						bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
						object obj20 = !flag8;
						if (obj20 != null)
						{
							break;
						}
						object obj21 = obj14 + obj18;
						// not recovered: Unmanaged memory load: [v221 @ X8_v14+20]
						if ((nint)0 != 0)
						{
							// not recovered: Method not found @1E45870
							bool flag9 = obj19 == null;
							object obj22 = !flag9;
							if (obj22 == null)
							{
								obj19 = 1;
							}
							bool flag10 = obj23;
							bool flag11 = !flag10;
							object obj24 = !flag11;
							if (obj24 == null)
							{
								// not recovered: Unmanaged memory load: [v221 @ X8_v14+20]
								Material[] sharedMaterials = ((Renderer)0).sharedMaterials;
								if (sharedMaterials == null)
								{
									goto IL_0413;
								}
								if (sharedMaterials.Length > _3)
								{
									// not recovered: Unmanaged memory load: [v221 @ X8_v14+20]
									Material[] sharedMaterials2 = ((Renderer)0).sharedMaterials;
									if (sharedMaterials2 == null)
									{
										goto IL_0413;
									}
									bool flag12 = sharedMaterials2.Length < _3;
									object obj25 = !flag12;
									object obj26 = sharedMaterials2.Length - _3;
									bool flag13 = obj26 == null;
									object obj27 = ~obj25;
									object obj28 = obj27 | flag13;
									if (obj28 != null)
									{
										break;
									}
									object obj29 = sharedMaterials2 + _3;
									// not recovered: Unmanaged memory load: [v224 @ X8_v20+20]
									bool flag14 = _0024otejee((Material)0);
									bool flag15 = !flag14;
									object obj30 = !flag15;
									if (obj30 == null)
									{
										// not recovered: Unmanaged memory load: [v221 @ X8_v14+20]
										((Renderer)0).GetPropertyBlock(materialPropertyBlock, _3);
										if (materialPropertyBlock == null)
										{
											goto IL_0413;
										}
										// not recovered: Unmanaged memory load: [v219 @ X8_v8+20]
										materialPropertyBlock.SetColor((string)obj17, (Color)0);
										// not recovered: Unmanaged memory load: [v221 @ X8_v14+20]
										((Renderer)0).SetPropertyBlock(materialPropertyBlock, _3);
									}
								}
							}
							// not recovered: Unmanaged memory load: [v202 @ X0_v11+18]
							obj15 = 0;
							obj18++;
							object obj31 = obj18;
							// not recovered: Unmanaged memory load: [v202 @ X0_v11+18]
							if ((nint)obj31 >= 0)
							{
								return;
							}
							continue;
						}
						goto IL_0413;
					}
					goto IL_0421;
				}
			}
		}
		goto IL_0413;
		IL_0421:
		throw new IndexOutOfRangeException();
		IL_0413:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0421;
	}

	[Token(Token = "0x6000755")]
	[Address(RVA = "0x1AEEFE0", Offset = "0x1AEAFE0", Length = "0x10")]
	public PlayerColor()
	{
	}

	[Token(Token = "0x6000756")]
	[Address(RVA = "0x1AEEFF0", Offset = "0x1AEAFF0", Length = "0x66C")]
	static PlayerColor()
	{
		// not recovered: Unmanaged memory load: [3CD6F78]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
			bool flag = (nint)0 == 1;
			// not recovered: Unmanaged memory load: [A21370]
			_ = 0;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
				bool flag2 = (nint)0 < (nint)2;
				object obj2 = !flag2;
				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
				object obj3 = -2;
				bool flag3 = obj3 == null;
				// not recovered: Unmanaged memory load: [A20690]
				_ = 0;
				object obj4 = ~obj2;
				object obj5 = obj4 | flag3;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
					bool flag4 = (nint)0 == 3;
					// not recovered: Unmanaged memory load: [A20C60]
					_ = 0;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
						bool flag5 = (nint)0 < (nint)4;
						object obj6 = !flag5;
						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
						object obj7 = -4;
						bool flag6 = obj7 == null;
						// not recovered: Unmanaged memory load: [A1FBB0]
						_ = 0;
						object obj8 = ~obj6;
						object obj9 = obj8 | flag6;
						if (obj9 == null)
						{
							// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
							bool flag7 = (nint)0 == 5;
							// not recovered: Unmanaged memory load: [A1E7B0]
							_ = 0;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
								bool flag8 = (nint)0 < (nint)6;
								object obj10 = !flag8;
								// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
								object obj11 = -6;
								bool flag9 = obj11 == null;
								// not recovered: Unmanaged memory load: [A1F9D0]
								_ = 0;
								object obj12 = ~obj10;
								object obj13 = obj12 | flag9;
								if (obj13 == null)
								{
									// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
									bool flag10 = (nint)0 == 7;
									// not recovered: Unmanaged memory load: [A1F270]
									_ = 0;
									if (!flag10)
									{
										// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
										bool flag11 = (nint)0 < (nint)8;
										object obj14 = !flag11;
										// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
										object obj15 = -8;
										bool flag12 = obj15 == null;
										// not recovered: Unmanaged memory load: [A1E410]
										_ = 0;
										object obj16 = ~obj14;
										object obj17 = obj16 | flag12;
										if (obj17 == null)
										{
											// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
											bool flag13 = (nint)0 == 9;
											_ = 0;
											if (!flag13)
											{
												// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
												bool flag14 = (nint)0 < (nint)10;
												object obj18 = !flag14;
												// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
												object obj19 = -10;
												bool flag15 = obj19 == null;
												// not recovered: Unmanaged memory load: [A1F070]
												_ = 0;
												object obj20 = ~obj18;
												object obj21 = obj20 | flag15;
												if (obj21 == null)
												{
													// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
													bool flag16 = (nint)0 == 11;
													// not recovered: Unmanaged memory load: [A1F280]
													_ = 0;
													if (!flag16)
													{
														// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
														bool flag17 = (nint)0 < (nint)12;
														object obj22 = !flag17;
														// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
														object obj23 = -12;
														bool flag18 = obj23 == null;
														// not recovered: Unmanaged memory load: [A1FD90]
														_ = 0;
														object obj24 = ~obj22;
														object obj25 = obj24 | flag18;
														if (obj25 == null)
														{
															// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
															bool flag19 = (nint)0 == 13;
															// not recovered: Unmanaged memory load: [A1F660]
															_ = 0;
															if (!flag19)
															{
																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																bool flag20 = (nint)0 < (nint)14;
																object obj26 = !flag20;
																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																object obj27 = -14;
																bool flag21 = obj27 == null;
																// not recovered: Unmanaged memory load: [A1E7C0]
																_ = 0;
																object obj28 = ~obj26;
																object obj29 = obj28 | flag21;
																if (obj29 == null)
																{
																	// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																	bool flag22 = (nint)0 == 15;
																	// not recovered: Unmanaged memory load: [A1E420]
																	_ = 0;
																	if (!flag22)
																	{
																		// not recovered: Unmanaged memory load: [3CD5158]
																		object obj30 = 0;
																		// not recovered: Unmanaged memory load: [A211F0]
																		_ = 0;
																		object obj31 = obj30;
																		// not recovered: Unmanaged memory load: [v603 @ X8_v7+98]
																		object obj32 = 0;
																		// not recovered: Unmanaged memory load: [3CD4B68]
																		object obj33 = 0;
																		// not recovered: Unmanaged memory load: [v603 @ X8_v7+98]
																		object obj34 = (nint)0 + (nint)8;
																		// not recovered: Method not found @1833880
																		// not recovered: Unknown call target operand: "SzArrayNew"
																		// not recovered: Unmanaged memory load: [v118 @ X0_v11+18]
																		if ((nint)0 != 0)
																		{
																			// not recovered: Unmanaged memory load: [3CDA988]
																			object obj35 = 0;
																			object obj37 = default;
																			object obj36 = obj37 + 32;
																			obj36 = obj35;
																			// not recovered: Method not found @1833880
																			// not recovered: Unmanaged memory load: [v486 @ X20_v6-8]
																			object obj38 = 0 & 0xFFFFFFFEL;
																			if (obj38 != null)
																			{
																				// not recovered: Unmanaged memory load: [3CDA978]
																				object obj39 = 0;
																				object obj40 = obj37 + 40;
																				obj40 = obj39;
																				// not recovered: Method not found @1833880
																				// not recovered: Unmanaged memory load: [v487 @ X20_v8-10]
																				bool flag23 = (nint)0 < (nint)2;
																				object obj41 = !flag23;
																				// not recovered: Unmanaged memory load: [v487 @ X20_v8-10]
																				object obj42 = -2;
																				bool flag24 = obj42 == null;
																				object obj43 = ~obj41;
																				object obj44 = obj43 | flag24;
																				if (obj44 == null)
																				{
																					// not recovered: Unmanaged memory load: [3CDA990]
																					object obj45 = 0;
																					object obj46 = obj37 + 48;
																					obj46 = obj45;
																					// not recovered: Method not found @1833880
																					// not recovered: Unmanaged memory load: [v488 @ X20_v10-18]
																					object obj47 = 0 & 0xFFFFFFFCL;
																					if (obj47 != null)
																					{
																						// not recovered: Unmanaged memory load: [3CDA940]
																						object obj48 = 0;
																						object obj49 = obj37 + 56;
																						obj49 = obj48;
																						// not recovered: Method not found @1833880
																						// not recovered: Unmanaged memory load: [v489 @ X20_v12-20]
																						bool flag25 = (nint)0 < (nint)4;
																						object obj50 = !flag25;
																						// not recovered: Unmanaged memory load: [v489 @ X20_v12-20]
																						object obj51 = -4;
																						bool flag26 = obj51 == null;
																						object obj52 = ~obj50;
																						object obj53 = obj52 | flag26;
																						if (obj53 == null)
																						{
																							// not recovered: Unmanaged memory load: [3CDA900]
																							object obj54 = 0;
																							object obj55 = obj37 + 64;
																							obj55 = obj54;
																							// not recovered: Method not found @1833880
																							// not recovered: Unmanaged memory load: [v490 @ X20_v14-28]
																							bool flag27 = (nint)0 < (nint)5;
																							object obj56 = !flag27;
																							// not recovered: Unmanaged memory load: [v490 @ X20_v14-28]
																							object obj57 = -5;
																							bool flag28 = obj57 == null;
																							object obj58 = ~obj56;
																							object obj59 = obj58 | flag28;
																							if (obj59 == null)
																							{
																								// not recovered: Unmanaged memory load: [3CDA950]
																								object obj60 = 0;
																								object obj61 = obj37 + 72;
																								obj61 = obj60;
																								// not recovered: Method not found @1833880
																								// not recovered: Unmanaged memory load: [v491 @ X20_v16-30]
																								bool flag29 = (nint)0 < (nint)6;
																								object obj62 = !flag29;
																								// not recovered: Unmanaged memory load: [v491 @ X20_v16-30]
																								object obj63 = -6;
																								bool flag30 = obj63 == null;
																								object obj64 = ~obj62;
																								object obj65 = obj64 | flag30;
																								if (obj65 == null)
																								{
																									// not recovered: Unmanaged memory load: [3CDA958]
																									object obj66 = 0;
																									object obj67 = obj37 + 80;
																									obj67 = obj66;
																									// not recovered: Method not found @1833880
																									// not recovered: Unmanaged memory load: [v492 @ X20_v18-38]
																									object obj68 = 0 & 0xFFFFFFF8L;
																									if (obj68 != null)
																									{
																										// not recovered: Unmanaged memory load: [3CDA918]
																										object obj69 = 0;
																										object obj70 = obj37 + 88;
																										obj70 = obj69;
																										// not recovered: Method not found @1833880
																										// not recovered: Unmanaged memory load: [v493 @ X20_v20-40]
																										bool flag31 = (nint)0 < (nint)8;
																										object obj71 = !flag31;
																										// not recovered: Unmanaged memory load: [v493 @ X20_v20-40]
																										object obj72 = -8;
																										bool flag32 = obj72 == null;
																										object obj73 = ~obj71;
																										object obj74 = obj73 | flag32;
																										if (obj74 == null)
																										{
																											// not recovered: Unmanaged memory load: [3CDA938]
																											object obj75 = 0;
																											object obj76 = obj37 + 96;
																											obj76 = obj75;
																											// not recovered: Method not found @1833880
																											// not recovered: Unmanaged memory load: [v494 @ X20_v22-48]
																											bool flag33 = (nint)0 < (nint)9;
																											object obj77 = !flag33;
																											// not recovered: Unmanaged memory load: [v494 @ X20_v22-48]
																											object obj78 = -9;
																											bool flag34 = obj78 == null;
																											object obj79 = ~obj77;
																											object obj80 = obj79 | flag34;
																											if (obj80 == null)
																											{
																												// not recovered: Unmanaged memory load: [3CDA8F0]
																												object obj81 = 0;
																												object obj82 = obj37 + 104;
																												obj82 = obj81;
																												// not recovered: Method not found @1833880
																												// not recovered: Unmanaged memory load: [v495 @ X20_v24-50]
																												bool flag35 = (nint)0 < (nint)10;
																												object obj83 = !flag35;
																												// not recovered: Unmanaged memory load: [v495 @ X20_v24-50]
																												object obj84 = -10;
																												bool flag36 = obj84 == null;
																												object obj85 = ~obj83;
																												object obj86 = obj85 | flag36;
																												if (obj86 == null)
																												{
																													// not recovered: Unmanaged memory load: [3CDA960]
																													object obj87 = 0;
																													object obj88 = obj37 + 112;
																													obj88 = obj87;
																													// not recovered: Method not found @1833880
																													// not recovered: Unmanaged memory load: [v496 @ X20_v26-58]
																													bool flag37 = (nint)0 < (nint)11;
																													object obj89 = !flag37;
																													// not recovered: Unmanaged memory load: [v496 @ X20_v26-58]
																													object obj90 = -11;
																													bool flag38 = obj90 == null;
																													object obj91 = ~obj89;
																													object obj92 = obj91 | flag38;
																													if (obj92 == null)
																													{
																														// not recovered: Unmanaged memory load: [3CDA928]
																														object obj93 = 0;
																														object obj94 = obj37 + 120;
																														obj94 = obj93;
																														// not recovered: Method not found @1833880
																														// not recovered: Unmanaged memory load: [v497 @ X20_v28-60]
																														bool flag39 = (nint)0 < (nint)12;
																														object obj95 = !flag39;
																														// not recovered: Unmanaged memory load: [v497 @ X20_v28-60]
																														object obj96 = -12;
																														bool flag40 = obj96 == null;
																														object obj97 = ~obj95;
																														object obj98 = obj97 | flag40;
																														if (obj98 == null)
																														{
																															// not recovered: Unmanaged memory load: [3CDA910]
																															object obj99 = 0;
																															object obj100 = obj37 + 128;
																															obj100 = obj99;
																															// not recovered: Method not found @1833880
																															// not recovered: Unmanaged memory load: [v498 @ X20_v30-68]
																															bool flag41 = (nint)0 < (nint)13;
																															object obj101 = !flag41;
																															// not recovered: Unmanaged memory load: [v498 @ X20_v30-68]
																															object obj102 = -13;
																															bool flag42 = obj102 == null;
																															object obj103 = ~obj101;
																															object obj104 = obj103 | flag42;
																															if (obj104 == null)
																															{
																																// not recovered: Unmanaged memory load: [3CDA8F8]
																																object obj105 = 0;
																																object obj106 = obj37 + 136;
																																obj106 = obj105;
																																// not recovered: Method not found @1833880
																																// not recovered: Unmanaged memory load: [v499 @ X20_v32-70]
																																bool flag43 = (nint)0 < (nint)14;
																																object obj107 = !flag43;
																																// not recovered: Unmanaged memory load: [v499 @ X20_v32-70]
																																object obj108 = -14;
																																bool flag44 = obj108 == null;
																																object obj109 = ~obj107;
																																object obj110 = obj109 | flag44;
																																if (obj110 == null)
																																{
																																	// not recovered: Unmanaged memory load: [3CDA980]
																																	object obj111 = 0;
																																	object obj112 = obj37 + 144;
																																	obj112 = obj111;
																																	// not recovered: Method not found @1833880
																																	// not recovered: Unmanaged memory load: [v130 @ X20_v34-78]
																																	object obj113 = 0 & 0xFFFFFFF0L;
																																	if (obj113 != null)
																																	{
																																		// not recovered: Unmanaged memory load: [3CDA970]
																																		object obj114 = 0;
																																		object obj115 = obj37 + 152;
																																		obj115 = obj114;
																																		// not recovered: Method not found @1833880
																																		object obj116 = obj30;
																																		// not recovered: Unmanaged memory load: [v709 @ X8_v57+98]
																																		object obj117 = 0;
																																		// not recovered: Unmanaged memory load: [v709 @ X8_v57+98]
																																		object obj118 = (nint)0 + (nint)16;
																																		// not recovered: Method not found @1833880
																																		// not recovered: Unknown call target operand: "SzArrayNew"
																																		// not recovered: Unmanaged memory load: [v119 @ X0_v48+18]
																																		if ((nint)0 != 0)
																																		{
																																			// not recovered: Unmanaged memory load: [3CDA968]
																																			object obj119 = 0;
																																			object obj121 = default;
																																			object obj120 = obj121 + 32;
																																			obj120 = obj119;
																																			// not recovered: Method not found @1833880
																																			// not recovered: Unmanaged memory load: [v500 @ X20_v36-8]
																																			object obj122 = 0 & 0xFFFFFFFEL;
																																			if (obj122 != null)
																																			{
																																				// not recovered: Unmanaged memory load: [3CDA948]
																																				object obj123 = 0;
																																				object obj124 = obj121 + 40;
																																				obj124 = obj123;
																																				// not recovered: Method not found @1833880
																																				// not recovered: Unmanaged memory load: [v501 @ X20_v38-10]
																																				bool flag45 = (nint)0 < (nint)2;
																																				object obj125 = !flag45;
																																				// not recovered: Unmanaged memory load: [v501 @ X20_v38-10]
																																				object obj126 = -2;
																																				bool flag46 = obj126 == null;
																																				object obj127 = ~obj125;
																																				object obj128 = obj127 | flag46;
																																				if (obj128 == null)
																																				{
																																					// not recovered: Unmanaged memory load: [3CDA908]
																																					object obj129 = 0;
																																					object obj130 = obj121 + 48;
																																					obj130 = obj129;
																																					// not recovered: Method not found @1833880
																																					// not recovered: Unmanaged memory load: [v502 @ X20_v40-18]
																																					object obj131 = 0 & 0xFFFFFFFCL;
																																					if (obj131 != null)
																																					{
																																						// not recovered: Unmanaged memory load: [3CDA930]
																																						object obj132 = 0;
																																						object obj133 = obj121 + 56;
																																						obj133 = obj132;
																																						// not recovered: Method not found @1833880
																																						// not recovered: Unmanaged memory load: [v503 @ X20_v42-20]
																																						bool flag47 = (nint)0 < (nint)4;
																																						object obj134 = !flag47;
																																						// not recovered: Unmanaged memory load: [v503 @ X20_v42-20]
																																						object obj135 = -4;
																																						bool flag48 = obj135 == null;
																																						object obj136 = ~obj134;
																																						object obj137 = obj136 | flag48;
																																						if (obj137 == null)
																																						{
																																							// not recovered: Unmanaged memory load: [3CDA920]
																																							object obj138 = 0;
																																							object obj139 = obj121 + 64;
																																							obj139 = obj138;
																																							// not recovered: Method not found @1833880
																																							object obj140 = obj30;
																																							// not recovered: Unmanaged memory load: [v740 @ X8_v74+98]
																																							object obj141 = 0;
																																							// not recovered: Unmanaged memory load: [v740 @ X8_v74+98]
																																							object obj142 = (nint)0 + (nint)24;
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
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
