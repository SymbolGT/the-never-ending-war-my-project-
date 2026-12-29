using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(710)]
[Token(Token = "0x20001EF")]
public class RoleCard : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x40014A4")]
	private static RoleCard _0024xGnPML;

	[Token(Token = "0x40014A5")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 offset;

	[Token(Token = "0x40014A6")]
	[FieldOffset(Offset = "0x2C")]
	public Vector2 size;

	[Token(Token = "0x40014A7")]
	[FieldOffset(Offset = "0x38")]
	public Material sheet;

	[Token(Token = "0x40014A8")]
	[FieldOffset(Offset = "0x40")]
	public float roleTime;

	[Token(Token = "0x40014A9")]
	[FieldOffset(Offset = "0x44")]
	public float fadeTime;

	[Token(Token = "0x40014AA")]
	[FieldOffset(Offset = "0x48")]
	public float follow;

	[Range(0f, 1f)]
	[Token(Token = "0x40014AB")]
	[FieldOffset(Offset = "0x4C")]
	public float backing;

	[Token(Token = "0x40014AC")]
	[FieldOffset(Offset = "0x50")]
	private Transform _0024hzMnAH;

	[Token(Token = "0x40014AD")]
	[FieldOffset(Offset = "0x58")]
	private Transform _0024EfnFfM;

	[Token(Token = "0x40014AE")]
	[FieldOffset(Offset = "0x60")]
	private TextMeshPro _0024TAVLGW;

	[Token(Token = "0x40014AF")]
	[FieldOffset(Offset = "0x68")]
	private TextMeshPro _0024wVjmfN;

	[Token(Token = "0x40014B0")]
	[FieldOffset(Offset = "0x70")]
	private Material _0024wdWYEe;

	[Token(Token = "0x40014B1")]
	[FieldOffset(Offset = "0x78")]
	private Material _0024rTIBJG;

	[Token(Token = "0x40014B2")]
	[FieldOffset(Offset = "0x80")]
	private float _0024iLgbgY;

	[Token(Token = "0x40014B3")]
	[FieldOffset(Offset = "0x84")]
	private float _0024JyByGK;

	[Token(Token = "0x40014B4")]
	[FieldOffset(Offset = "0x88")]
	private string _0024tGRIYX;

	[Token(Token = "0x40014B5")]
	[FieldOffset(Offset = "0x90")]
	private string _0024eBnqdW;

	[Token(Token = "0x40014B6")]
	[FieldOffset(Offset = "0x98")]
	private Color _0024jJANJW;

	[Token(Token = "0x40014B7")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024umyBha;

	[Token(Token = "0x40014B8")]
	[FieldOffset(Offset = "0xAC")]
	private Traitors.Role _0024ecSXnT;

	[Token(Token = "0x40014B9")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024gjCyuk;

	[Token(Token = "0x40014BA")]
	[FieldOffset(Offset = "0xB4")]
	private bool _0024HSIdck;

	[Token(Token = "0x40014BB")]
	[FieldOffset(Offset = "0xB8")]
	private int _0024PltINH;

	[Token(Token = "0x40014BC")]
	[FieldOffset(Offset = "0xBC")]
	private bool _0024PdSIoR;

	[Token(Token = "0x40014BD")]
	[FieldOffset(Offset = "0xC0")]
	private Vector3 _0024KPFwxt;

	[Token(Token = "0x1700022C")]
	public static RoleCard _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001042")]
		[Address(RVA = "0x1A07F3C", Offset = "0x1A03F3C", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6578]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (RoleCard)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001043")]
		[Address(RVA = "0x1A07F84", Offset = "0x1A03F84", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD6578]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001044")]
	[Address(RVA = "0x1A07FDC", Offset = "0x1A03FDC", Length = "0x58")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD6578]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v36 @ X9_v1+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001045")]
	[Address(RVA = "0x1A08034", Offset = "0x1A04034", Length = "0xF8")]
	public void _0024KfTBlU(string _1, string _2, Color _3, float _4)
	{
		object obj = this + 136;
		obj = _1;
		// not recovered: Method not found @1833880
		object obj2 = this + 144;
		obj2 = _2;
		// not recovered: Method not found @1833880
		float time = Time.time;
		float num = time + _4;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DCDC]
		GunHands._0024HuNPDX(0, num2, 0f);
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1DCDC]
		GunHands._0024HuNPDX(1, num3, 0f);
	}

	[Token(Token = "0x6001046")]
	[Address(RVA = "0x1A0812C", Offset = "0x1A0412C", Length = "0x450")]
	private bool _0024xptQjG()
	{
		object obj = this + 88;
		if ((bool)(UnityEngine.Object)obj)
		{
			goto IL_002f;
		}
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v256 @ X0_v11+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		if ((bool)(UnityEngine.Object)obj4)
		{
			if (obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v129 @ X21_v7 (UnityEngine.Object)+28]
				if (!(UnityEngine.Object)0 || !sheet)
				{
					goto IL_04c9;
				}
				// not recovered: Unmanaged memory load: [3CD4810]
				object obj6 = 0;
				Material material = new Material(sheet);
				if ((object)material != null)
				{
					material.renderQueue = 2998;
					object obj7 = this + 112;
					obj7 = material;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v327 @ X23_v6-38]
					Material material2 = new Material((Material)0);
					if ((object)material2 != null)
					{
						material2.renderQueue = 2999;
						object obj8 = this + 120;
						obj8 = material2;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4940]
						object obj9 = 0;
						object obj10 = default;
						GameObject gameObject = new GameObject((string)obj10);
						// not recovered: Unmanaged memory load: [3CD7708]
						obj10 = 0;
						if ((object)gameObject != null)
						{
							Transform transform = gameObject.transform;
							_0024EfnFfM = transform;
							// not recovered: Method not found @1833880
							Transform parent = base.transform;
							if ((object)_0024EfnFfM != null)
							{
								_0024EfnFfM.SetParent(parent, worldPositionStays: false);
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj11 = 0;
								object obj12 = obj11;
								// not recovered: Unmanaged memory load: [v359 @ X8_v17+98]
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [3CD70A0]
								object _ = 0;
								Renderer renderer = ((GameMenu)obj4)._0024UxJvNS(_0024EfnFfM, (string)_, (Vector3)obj13, size, _0024wdWYEe);
								// not recovered: Unmanaged memory load: [3CD7700]
								object _2 = 0;
								Renderer renderer2 = ((GameMenu)obj4)._0024UxJvNS(_0024EfnFfM, (string)_2, (Vector3)0, size, _0024rTIBJG);
								// not recovered: Unmanaged memory load: [3CD76F8]
								object _3 = 0;
								Vector2 vector = size;
								// not recovered: Unmanaged memory load: [A1DAD4]
								Vector2 _4 = vector + 0;
								// not recovered: Unmanaged memory load: [3CD4A78]
								object _5 = 0;
								Transform _6 = _0024EfnFfM;
								// not recovered: Unmanaged memory load: [A1DB70]
								TextMeshPro textMeshPro = ((GameMenu)obj4)._0024BpZxtD(_6, (string)_3, (string)_5, (Vector3)0, _4, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Center);
								object obj14 = this + 96;
								obj14 = textMeshPro;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD5D90]
								object _7 = 0;
								Vector2 vector2 = size;
								// not recovered: Unmanaged memory load: [A1DAD4]
								Vector2 _8 = vector2 + 0;
								Transform _9 = _0024EfnFfM;
								// not recovered: Unmanaged memory load: [A1D8E0]
								TextMeshPro textMeshPro2 = ((GameMenu)obj4)._0024BpZxtD(_9, (string)_7, (string)_5, (Vector3)0, _8, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Center);
								object obj15 = this + 104;
								obj15 = textMeshPro2;
								// not recovered: Method not found @1833880
								if (obj14 != null)
								{
									((TMP_Text)obj14).textWrappingMode = TextWrappingModes.NoWrap;
									if (obj15 != null)
									{
										((TMP_Text)obj15).textWrappingMode = TextWrappingModes.Normal;
										if (obj != null)
										{
											GameObject gameObject2 = ((Component)obj).gameObject;
											if ((object)gameObject2 != null)
											{
												gameObject2.SetActive(value: false);
												goto IL_002f;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_04c9;
		IL_04c9:
		return false;
		IL_002f:
		return true;
	}

	[Token(Token = "0x6001047")]
	[Address(RVA = "0x1A0857C", Offset = "0x1A0457C", Length = "0x344")]
	private void _0024TMvBEE(Traitors _1)
	{
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		// not recovered: Unmanaged memory load: [3CD6200]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v80 @ X8_v12+98]
		object obj7 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
		if (!(UnityEngine.Object)obj3 || !(UnityEngine.Object)obj7)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v147 @ X0_v15+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v269 @ X8_v19+10]
		object obj12 = 0 & 0x80000000L;
		bool flag = obj12 == null;
		object obj13 = !flag;
		if (obj13 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v65 @ X22_v1 (UnityEngine.Object)+110]
		if ((nint)0 == _0024PltINH)
		{
			bool flag2 = (byte)(~(_0024PdSIoR ? 1u : 0u)) != 0;
			object obj14 = !flag2;
			if (obj14 == null)
			{
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v65 @ X22_v1 (UnityEngine.Object)+110]
			_0024PltINH = 0;
			_0024PdSIoR = true;
		}
		if (TeleportFade._0024ZMneaX)
		{
			return;
		}
		_0024PdSIoR = false;
		float _2;
		Color _3;
		string _4;
		string _5;
		if (_0024PltINH == 1)
		{
			bool flag3 = Traitors._0024RNniif;
			bool flag4 = !flag3;
			object obj15 = !flag4;
			if (obj15 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+84]
			string text = ((GameModes)obj7)._0024rmuYvm(0);
			// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+84]
			string text2 = ((GameModes)obj7)._0024hPjZeE(0);
			_2 = 5f;
			_3 = (Color)1.0;
			_4 = text2;
			_5 = text;
		}
		else
		{
			if (!((GameModes)obj7)._0024rBVOZE)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+84]
			if ((nint)0 == 2)
			{
				string text3 = ((GameModes)obj7)._0024lQxBLT();
				_4 = _1._0024Jjwszv;
				// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+88]
				object obj16 = (((nint)0 != 1) ? ((object)(_1 + 64)) : ((object)(_1 + 80)));
				_3 = (Color)obj16;
				_2 = 7f;
				_5 = text3;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+88]
				object obj17 = 0 & 0x80000000L;
				bool flag5 = obj17 == null;
				object obj18 = !flag5;
				if (obj18 == null)
				{
					// not recovered: Method not found @19B713C
					string text4 = ((GameModes)obj7)._0024YeKBhk();
					// not recovered: Unmanaged memory load: [v83 @ X21_v5 (UnityEngine.Object)+88]
					object obj19 = default;
					object obj20;
					if (0 == (nint)obj19)
					{
						// not recovered: Unmanaged memory load: [3CD7710]
						obj20 = 0;
						_3 = _1.innocentColor;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD7718]
						obj20 = 0;
						_3 = _1.traitorColor;
					}
					_5 = (string)obj20;
					_2 = 6f;
					_4 = text4;
				}
				else
				{
					string text5 = ((GameModes)obj7)._0024YeKBhk();
					// not recovered: Unmanaged memory load: [3CD6308]
					object obj21 = 0;
					_5 = (string)obj21;
					_2 = 6f;
					_3 = (Color)1.0;
					_4 = text5;
				}
			}
		}
		_0024KfTBlU(_5, _4, _3, _2);
	}

	[Token(Token = "0x6001048")]
	[Address(RVA = "0x1A088C0", Offset = "0x1A048C0", Length = "0x148")]
	private unsafe static string _0024BDEzDM(Traitors _1, Traitors.Role _2)
	{
		object obj = _2 & (Traitors.Role)0xFF;
		if ((nint)obj != 3)
		{
			if ((nint)obj != 2)
			{
				// not recovered: Unmanaged memory load: [3CD7720]
				return (string)0;
			}
			if ((object)_1 != null)
			{
				string text = _1._0024WkMttg();
				if (text != null)
				{
					// not recovered: Unmanaged memory load: [3CD7738]
					object obj2 = 0;
					string text3;
					if (text._stringLength > 0)
					{
						// not recovered: Unmanaged memory load: [3CD7730]
						object obj3 = 0;
						string text2 = (string)obj3 + text;
						text3 = text2;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD7748]
						object obj4 = 0;
						text3 = (string)obj4;
					}
					return (string)obj2 + text3;
				}
			}
		}
		else if ((object)_1 != null)
		{
			int num = _1 + 48;
			string text4 = ((int*)num)->ToString();
			// not recovered: Unmanaged memory load: [3CD7728]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD7740]
			object obj6 = 0;
			return (string)obj5 + text4 + (string)obj6;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001049")]
	[Address(RVA = "0x1A08A08", Offset = "0x1A04A08", Length = "0x7AC")]
	private void LateUpdate()
	{
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6238]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v112 @ X0_v7+98]
		object obj7 = 0;
		object obj8 = this + 80;
		UnityEngine.Object obj9 = (UnityEngine.Object)obj7;
		bool flag = (UnityEngine.Object)obj8;
		bool flag2 = !flag;
		object obj10 = !flag2;
		if (obj10 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				Transform transform = main2.transform;
				obj8 = transform;
				// not recovered: Method not found @1833880
			}
		}
		if (!(UnityEngine.Object)obj4 || !(UnityEngine.Object)obj8 || !_0024xptQjG())
		{
			return;
		}
		_0024TMvBEE((Traitors)obj4);
		Traitors.Role role;
		if (Traitors._0024RNniif)
		{
			role = ((Traitors)obj4)._0024RDPaOs;
			object obj11 = role & (Traitors.Role)0xFF;
			if (obj11 != null)
			{
				if (_0024ecSXnT == role)
				{
					int num = _0024gjCyuk;
					// not recovered: Unmanaged memory load: [v81 @ X20_v3 (UnityEngine.Object)+90]
					if ((nint)num == 0)
					{
						goto IL_02a2;
					}
				}
				bool flag3 = TeleportFade._0024ZMneaX;
				bool flag4 = !flag3;
				object obj12 = !flag4;
				if (obj12 == null)
				{
					_0024ecSXnT = role;
					_0024umyBha = 0f;
					// not recovered: Unmanaged memory load: [v81 @ X20_v3 (UnityEngine.Object)+90]
					_0024gjCyuk = 0;
					float time = Time.time;
					float num2 = time + roleTime;
					_0024JyByGK = num2;
					// not recovered: Unmanaged memory load: [A1DC98]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					GunHands._0024HuNPDX(0, num3, 0f);
					// not recovered: Unmanaged memory load: [A1DC98]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					GunHands._0024HuNPDX(1, num4, 0f);
				}
				goto IL_02a2;
			}
		}
		_0024ecSXnT = Traitors.Role.None;
		float num5 = Time.time;
		float num6 = _0024umyBha;
		float num7 = num5 - _0024umyBha;
		bool flag5 = num7 < 0f;
		bool flag6 = false;
		bool flag7 = flag5;
		Traitors.Role role2 = Traitors.Role.None;
		goto IL_0c9f;
		IL_07fc:
		GameObject gameObject = _0024EfnFfM.gameObject;
		bool flag8 = _0024iLgbgY < 0f;
		bool flag9 = _0024iLgbgY == 0f;
		object obj13 = _0024iLgbgY ^ _0024iLgbgY;
		object obj14 = _0024iLgbgY & obj13;
		bool flag10 = (nint)obj14 < 0;
		bool flag11 = flag8 == flag10;
		object obj15 = !flag9;
		object obj16 = flag11 & obj15;
		bool activeSelf = gameObject.activeSelf;
		object obj20;
		if ((nint)obj16 != (activeSelf ? 1 : 0))
		{
			GameObject gameObject2 = _0024EfnFfM.gameObject;
			bool flag12 = _0024iLgbgY < 0f;
			bool flag13 = _0024iLgbgY == 0f;
			object obj17 = _0024iLgbgY ^ _0024iLgbgY;
			object obj18 = _0024iLgbgY & obj17;
			bool flag14 = (nint)obj18 < 0;
			bool flag15 = flag12 == flag14;
			object obj19 = !flag13;
			bool active = (byte)((flag15 & obj19) ? 1 : 0) != 0;
			gameObject2.SetActive(active);
			obj20 = 0;
		}
		if (_0024iLgbgY > 0f)
		{
			TextMeshPro textMeshPro = _0024TAVLGW;
			nint num8 = (nint)textMeshPro;
			// not recovered: Indirect call: [v565 @ X8_v19 (Il2CppClass<TMPro.TextMeshPro>)+290] (should have been resolved before IL gen)
			_0024TAVLGW.alpha = _0024iLgbgY;
			float num9 = _0024iLgbgY;
			// not recovered: Unmanaged memory load: [A1D990]
			float alpha = num9 * 0f;
			_0024wVjmfN.alpha = alpha;
			_0024rTIBJG.color = (Color)num5;
			float num10 = _0024iLgbgY * backing;
			_0024wdWYEe.color = (Color)0;
			Vector3 vector = _0024hzMnAH.TransformPoint(offset);
			bool flag16 = (byte)(~(_0024HSIdck ? 1u : 0u)) != 0;
			// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+28]
			double num11 = 0.0;
			Vector3 vector2 = offset;
			// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+24]
			double num12 = 0.0;
			if (!flag16)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C8]
				double num13 = 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+28]
				double num14 = num13 - 0.0;
				object obj21 = _0024KPFwxt - offset;
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C4]
				double num15 = 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+24]
				double num16 = num15 - 0.0;
				object obj22 = obj21 * obj21;
				double num17 = num16 * num16;
				double num18 = (double)obj22 + num17;
				double num19 = num14 * num14;
				double num20 = num18 + num19;
				bool flag17 = !(num20 < 4.0);
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+28]
				num11 = 0.0;
				vector2 = offset;
				// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+24]
				num12 = 0.0;
				if (!flag17)
				{
					float deltaTime = Time.deltaTime;
					float num21 = follow * deltaTime;
					object obj23 = 0f - num21;
					// not recovered: Method not found @3AE3DA0
					double num22 = 1.0 - (double)obj23;
					bool flag18 = num22 < 0.0;
					double num23 = 0.0;
					if (!flag18)
					{
						bool flag19 = !(num22 > 1.0);
						num23 = num22;
						if (!flag19)
						{
							num23 = 1.0;
						}
					}
					object obj24 = offset - _0024KPFwxt;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+24]
					double num24 = 0.0;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C4]
					double num25 = num24 - 0.0;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+28]
					double num26 = 0.0;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C8]
					double num27 = num26 - 0.0;
					double num28 = (double)obj24 * num23;
					double num29 = num25 * num23;
					double num30 = num27 * num23;
					vector2 = _0024KPFwxt + num28;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C4]
					num12 = 0.0 + num29;
					// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+C8]
					num11 = 0.0 + num30;
				}
			}
			_0024KPFwxt = vector2;
			_0024HSIdck = true;
			_0024EfnFfM.position = vector2;
			Vector3 position = _0024hzMnAH.position;
			Vector3 up = _0024hzMnAH.up;
			Vector3 forward = default;
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
			_0024EfnFfM.rotation = (Quaternion)vector2;
		}
		else
		{
			_0024HSIdck = false;
		}
		return;
		IL_0e42:
		// not recovered: Indirect call: v758 @ X9_v6 (should have been resolved before IL gen)
		goto IL_07fc;
		IL_02a2:
		float time2 = Time.time;
		float num31 = time2 - _0024umyBha;
		bool flag20 = num31 < 0f;
		num5 = Time.time;
		num6 = _0024JyByGK;
		float num32 = num5 - _0024JyByGK;
		bool flag21 = num32 < 0f;
		flag6 = flag21;
		flag7 = flag20;
		role2 = role;
		goto IL_0c9f;
		IL_0c9f:
		object obj25;
		if (TeleportFade._0024ZMneaX)
		{
			obj25 = 1;
		}
		else if ((bool)(UnityEngine.Object)obj7)
		{
			// not recovered: Unmanaged memory load: [v120 @ X21_v3 (UnityEngine.Object)+E0]
			obj25 = 0;
		}
		else
		{
			obj25 = 0;
		}
		TextMeshPro textMeshPro3;
		float num33;
		object obj29;
		object obj30;
		double num34;
		if (!(UnityEngine.Object)obj7 || !((WarNet)obj7)._0024qpRVuG || TeleportFade._0024ZMneaX)
		{
			if (obj25 != null)
			{
				_0024iLgbgY = 0f;
			}
			else
			{
				object obj26 = flag7 | flag6;
				if ((nint)obj26 == 1)
				{
					_0024iLgbgY = 1f;
					TextMeshPro _;
					string _2;
					if (flag7)
					{
						_0024FjcXqb(_0024TAVLGW, _0024tGRIYX);
						_ = _0024wVjmfN;
						_2 = _0024eBnqdW;
					}
					else
					{
						string _3 = Traitors._0024uwqcCi(role2);
						_0024FjcXqb(_0024TAVLGW, _3);
						_ = _0024wVjmfN;
						string text = _0024BDEzDM((Traitors)obj4, role2);
						_2 = text;
					}
					_0024FjcXqb(_, _2);
					bool flag22 = !flag7;
					// not recovered: Unmanaged memory load: [A1DB70]
					num5 = 0f;
					// not recovered: Unmanaged memory load: [A1DC34]
					num6 = 0f;
					object obj27 = !flag22;
					object obj28 = ~obj27;
					if (obj28 == null)
					{
						// not recovered: Unmanaged memory load: [A1DC34]
						num5 = 0f;
					}
					_0024TAVLGW.fontSize = num5;
					TextMeshPro textMeshPro2 = _0024TAVLGW;
					if (flag7)
					{
						num5 = (float)_0024jJANJW;
						// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+9C]
						num6 = 0f;
						// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+A0]
						num33 = 0f;
						// not recovered: Unmanaged memory load: [this @ X0 (RoleCard)+A4]
						num34 = 0.0;
					}
					else
					{
						Color color = ((Traitors)obj4)._0024lLWtUp(role2);
						obj20 = 0;
					}
					nint num35 = (nint)textMeshPro2;
					// not recovered: Unmanaged memory load: [v925 @ X8_v27 (Il2CppClass<TMPro.TextMeshPro>)+2A0]
					obj29 = 0;
					// not recovered: Unmanaged memory load: [v925 @ X8_v27 (Il2CppClass<TMPro.TextMeshPro>)+2A8]
					obj30 = 0;
					textMeshPro3 = textMeshPro2;
					goto IL_0e42;
				}
				float deltaTime2 = Time.deltaTime;
				float num36 = fadeTime;
				float num37 = fadeTime;
				// not recovered: Unmanaged memory load: [A1DBBC]
				if (num37 < 0f)
				{
					// not recovered: Unmanaged memory load: [A1DBBC]
					num36 = 0f;
				}
				float num38 = deltaTime2 / num36;
				float num39 = 0f - _0024iLgbgY;
				bool flag23 = num39 < 0f;
				object obj31 = num39 ^ num39;
				object obj32 = num39 & obj31;
				bool flag24 = (nint)obj32 < 0;
				num34 = 0f - num38;
				bool flag25 = flag23 == flag24;
				object obj33 = !flag25;
				object obj34 = ~obj33;
				float num40 = ((obj34 != null) ? num38 : ((float)num34));
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				num33 = _0024iLgbgY + num40;
				bool flag26 = num34 < (double)num38;
				object obj35 = !flag26;
				float num41 = (float)num34 - num38;
				bool flag27 = num41 == 0f;
				object obj36 = !flag27;
				object obj37 = obj35 & obj36;
				object obj38 = ~obj37;
				num5 = (_0024iLgbgY = ((obj38 != null) ? 0f : num33));
				num6 = 0f;
			}
			goto IL_07fc;
		}
		_0024iLgbgY = 1f;
		int num42 = ((WarNet)obj7)._0024eBNpgR;
		int num43 = default;
		string text2 = num43.ToString();
		// not recovered: Unmanaged memory load: [3CD7758]
		object obj39 = 0;
		string _4 = (string)obj39 + text2;
		_0024FjcXqb(_0024TAVLGW, _4);
		bool flag28 = ((WarNet)obj7)._0024vnTxuA;
		bool flag29 = !flag28;
		// not recovered: Unmanaged memory load: [3CD7750]
		object _5 = 0;
		object obj40 = !flag29;
		object obj41 = ~obj40;
		if (obj41 != null)
		{
			// not recovered: Unmanaged memory load: [3CD7760]
			_5 = 0;
		}
		_0024FjcXqb(_0024wVjmfN, (string)_5);
		TextMeshPro textMeshPro4 = _0024TAVLGW;
		// not recovered: Unmanaged memory load: [A1DE08]
		textMeshPro4.fontSize = 0f;
		textMeshPro3 = _0024TAVLGW;
		nint num44 = (nint)textMeshPro3;
		// not recovered: Unmanaged memory load: [A1DC98]
		num33 = 0f;
		// not recovered: Unmanaged memory load: [v938 @ X8_v36 (Il2CppClass<TMPro.TextMeshPro>)+2A0]
		obj29 = 0;
		// not recovered: Unmanaged memory load: [v938 @ X8_v36 (Il2CppClass<TMPro.TextMeshPro>)+2A8]
		obj30 = 0;
		// not recovered: Unmanaged memory load: [A1DF18]
		num6 = 0f;
		num34 = 1.0;
		obj20 = 0;
		num5 = 1f;
		goto IL_0e42;
	}

	[Token(Token = "0x600104A")]
	[Address(RVA = "0x1A091B4", Offset = "0x1A051B4", Length = "0x64")]
	private static void _0024FjcXqb(TextMeshPro _1, string _2)
	{
		nint num = (nint)_1;
		// not recovered: Indirect call: [v8 @ X8_v1 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
		string text = default;
		if (text != _2)
		{
			nint num2 = (nint)_1;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<TMPro.TextMeshPro>)+538]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v35 @ X8_v2 (Il2CppClass<TMPro.TextMeshPro>)+530]
			object obj2 = 0;
			// not recovered: Indirect jump: v41 @ X3_v1 (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x600104B")]
	[Address(RVA = "0x1A09218", Offset = "0x1A05218", Length = "0x40")]
	public RoleCard()
	{
		// not recovered: Unmanaged memory load: [A1C658]
		offset = (Vector3)0;
		_ = 1058977874;
		// not recovered: Unmanaged memory load: [A1C790]
		size = (Vector2)0;
		_0024gjCyuk = -1;
		// not recovered: Unmanaged memory load: [A1FB90]
		roleTime = 0f;
		base._002Ector();
	}
}
