using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x20000DD")]
public class SessionPanel : MonoBehaviour
{
	[Token(Token = "0x20000DE")]
	private class _0024bRKHXS
	{
		[Token(Token = "0x40007B8")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024SLVsOz;

		[Token(Token = "0x40007B9")]
		[FieldOffset(Offset = "0x18")]
		public Vector2 _0024ODghCo;

		[Token(Token = "0x40007BA")]
		[FieldOffset(Offset = "0x20")]
		public Renderer _0024OVNgyJ;

		[Token(Token = "0x40007BB")]
		[FieldOffset(Offset = "0x28")]
		public TextMeshPro _0024gzKoHw;

		[Token(Token = "0x40007BC")]
		[FieldOffset(Offset = "0x30")]
		public TextMeshPro _0024iYkSOG;

		[Token(Token = "0x40007BD")]
		[FieldOffset(Offset = "0x38")]
		public char _0024GSIWlx;

		[Token(Token = "0x40007BE")]
		[FieldOffset(Offset = "0x3A")]
		public bool _0024yYdhGb;

		[Token(Token = "0x40007BF")]
		[FieldOffset(Offset = "0x3B")]
		public bool _0024QXIfoi;

		[Token(Token = "0x40007C0")]
		[FieldOffset(Offset = "0x3C")]
		public bool _0024KhRlVv;

		[Token(Token = "0x40007C1")]
		[FieldOffset(Offset = "0x40")]
		public float _0024EpUuhw;

		[Token(Token = "0x40007C2")]
		[FieldOffset(Offset = "0x44")]
		public float _0024oJuYtH;

		[Token(Token = "0x40007C3")]
		[FieldOffset(Offset = "0x48")]
		public Color _0024KrIhEK;

		[Token(Token = "0x6000606")]
		[Address(RVA = "0x1AD0B40", Offset = "0x1ACCB40", Length = "0x8")]
		public _0024bRKHXS()
		{
		}
	}

	[Token(Token = "0x20000DF")]
	private struct _0024tFhRdz
	{
		[Token(Token = "0x40007C4")]
		[FieldOffset(Offset = "0x0")]
		public string _0024EBEeve;

		[Token(Token = "0x40007C5")]
		[FieldOffset(Offset = "0x8")]
		public char _0024bKtEIi;

		[Token(Token = "0x40007C6")]
		[FieldOffset(Offset = "0xA")]
		public bool _0024mdLGHL;

		[Token(Token = "0x6000607")]
		[Address(RVA = "0x1AD0B48", Offset = "0x1ACCB48", Length = "0x30")]
		public _0024tFhRdz(string _1, char _2, bool _3 = true)
		{
			_0024EBEeve = _1;
			// not recovered: Method not found @1833880
			_0024bKtEIi = _2;
			_0024mdLGHL = _3;
		}
	}

	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0x20")]
	public TMP_FontAsset font;

	[Token(Token = "0x4000780")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 wristOffset;

	[Token(Token = "0x4000781")]
	[FieldOffset(Offset = "0x34")]
	public float width;

	[Token(Token = "0x4000782")]
	[FieldOffset(Offset = "0x38")]
	public float rowHeight;

	[Token(Token = "0x4000783")]
	[FieldOffset(Offset = "0x3C")]
	public Color selectedColor;

	[Token(Token = "0x4000784")]
	private static readonly string[] _0024gsCZtn;

	[Token(Token = "0x4000785")]
	private static readonly char[] _0024BRkctF;

	[Token(Token = "0x4000786")]
	private static readonly Color[] _0024syTgmL;

	[Token(Token = "0x4000787")]
	private static readonly string[] _0024bBgLHe;

	[Token(Token = "0x4000788")]
	private static readonly char[] _0024PsOZsG;

	[Token(Token = "0x4000789")]
	private static readonly char[] _0024eMLoWk;

	[Token(Token = "0x400078A")]
	private static readonly string[] _0024uEUcTe;

	[Token(Token = "0x400078B")]
	private static readonly string[] _0024pkLkKA;

	[Token(Token = "0x400078C")]
	private static readonly Badge[] _0024Hwflxy;

	[Token(Token = "0x400078D")]
	private static readonly Color _0024mWSGed;

	[Token(Token = "0x400078E")]
	private static readonly Color _0024EfkErx;

	[Token(Token = "0x400078F")]
	private static readonly Color _0024pRxaBg;

	[Token(Token = "0x4000790")]
	private static readonly Color _0024urfHKz;

	[Token(Token = "0x4000791")]
	private static readonly Color _0024xeISdj;

	[Token(Token = "0x4000792")]
	private const float _0024iPkHFH = 0.036f;

	[Token(Token = "0x4000793")]
	private const float _0024NwBwqz = 0.012f;

	[Token(Token = "0x4000794")]
	private const float _0024ujKKCv = 0.009f;

	[Token(Token = "0x4000795")]
	private const float _0024tFPOYC = 0.13f;

	[Token(Token = "0x4000796")]
	private const float _0024QJmsAg = 0.05f;

	[Token(Token = "0x4000797")]
	private const float _0024omMaEh = -0.004f;

	[Token(Token = "0x4000798")]
	[FieldOffset(Offset = "0x50")]
	private Transform _0024bAtwjH;

	[Token(Token = "0x4000799")]
	[FieldOffset(Offset = "0x58")]
	private TextMeshPro _0024GYWjAC;

	[Token(Token = "0x400079A")]
	[FieldOffset(Offset = "0x60")]
	private TextMeshPro _0024psRdDz;

	[Token(Token = "0x400079B")]
	[FieldOffset(Offset = "0x68")]
	private TextMeshPro _0024nCkemR;

	[Token(Token = "0x400079C")]
	[FieldOffset(Offset = "0x70")]
	private TextMeshPro _0024XSplrk;

	[Token(Token = "0x400079D")]
	[FieldOffset(Offset = "0x78")]
	private TextMeshPro _0024DDjuHJ;

	[Token(Token = "0x400079E")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<_0024bRKHXS> _0024SOoSLI;

	[Token(Token = "0x400079F")]
	[FieldOffset(Offset = "0x88")]
	private readonly List<_0024bRKHXS> _0024wooekr;

	[Token(Token = "0x40007A0")]
	[FieldOffset(Offset = "0x90")]
	private readonly List<_0024bRKHXS> _0024MZuinI;

	[Token(Token = "0x40007A1")]
	[FieldOffset(Offset = "0x98")]
	private readonly List<_0024bRKHXS> _0024jdxzXv;

	[Token(Token = "0x40007A2")]
	[FieldOffset(Offset = "0xA0")]
	private readonly List<_0024bRKHXS> _0024CdcuLA;

	[Token(Token = "0x40007A3")]
	[FieldOffset(Offset = "0xA8")]
	private readonly List<_0024bRKHXS> _0024dtZdCT;

	[Token(Token = "0x40007A4")]
	[FieldOffset(Offset = "0xB0")]
	private readonly List<_0024bRKHXS> _0024WhXQAR;

	[Token(Token = "0x40007A5")]
	[FieldOffset(Offset = "0xB8")]
	private readonly List<_0024bRKHXS> _0024VHWBKC;

	[Token(Token = "0x40007A6")]
	[FieldOffset(Offset = "0xC0")]
	private readonly List<_0024bRKHXS> _0024iVngEM;

	[Token(Token = "0x40007A7")]
	[FieldOffset(Offset = "0xC8")]
	private Transform _0024YgbGzD;

	[Token(Token = "0x40007A8")]
	[FieldOffset(Offset = "0xD0")]
	private Transform _0024zuEXlq;

	[Token(Token = "0x40007A9")]
	[FieldOffset(Offset = "0xD8")]
	private TextMeshPro _0024uiUpFs;

	[Token(Token = "0x40007AA")]
	[FieldOffset(Offset = "0xE0")]
	private _0024bRKHXS _0024jmieAQ;

	[Token(Token = "0x40007AB")]
	[FieldOffset(Offset = "0xE8")]
	private _0024bRKHXS _0024rrDXSc;

	[Token(Token = "0x40007AC")]
	[FieldOffset(Offset = "0xF0")]
	private _0024bRKHXS _0024iKffBU;

	[Token(Token = "0x40007AD")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024rUmryt;

	[Token(Token = "0x40007AE")]
	[FieldOffset(Offset = "0xF9")]
	private bool _0024tPPVDI;

	[Token(Token = "0x40007AF")]
	[FieldOffset(Offset = "0xFC")]
	private Badge _0024bKbWqv;

	[Token(Token = "0x40007B0")]
	[FieldOffset(Offset = "0x100")]
	private MaterialPropertyBlock _0024dYUWEk;

	[Token(Token = "0x40007B1")]
	[FieldOffset(Offset = "0x108")]
	private Color _0024SjkiIv;

	[Token(Token = "0x40007B2")]
	[FieldOffset(Offset = "0x118")]
	private Color _0024tlXzYV;

	[Token(Token = "0x40007B3")]
	[FieldOffset(Offset = "0x128")]
	private int _0024ukFmpP;

	[Token(Token = "0x40007B4")]
	[FieldOffset(Offset = "0x12C")]
	private bool _0024QLhrUN;

	[Token(Token = "0x40007B5")]
	[FieldOffset(Offset = "0x12D")]
	private bool _0024DhcSRI;

	[Token(Token = "0x40007B6")]
	[FieldOffset(Offset = "0x130")]
	private float _0024SyiXfl;

	[Token(Token = "0x40007B7")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024JNIGap;

	[Token(Token = "0x60005EC")]
	[Address(RVA = "0x1ACAF68", Offset = "0x1AC6F68", Length = "0xA38")]
	private void LateUpdate()
	{
		// not recovered: Method not found @3AE3C08
	}

	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x1ACB9A0", Offset = "0x1AC79A0", Length = "0xA4")]
	private static bool _0024MLmxXw()
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		bool result = false;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v96 @ X8_v6+40]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value);
			bool flag3 = !value;
			object obj4 = !flag3;
			result = (byte)((flag2 & obj4) ? 1 : 0) != 0;
		}
		return result;
	}

	[Token(Token = "0x60005EE")]
	[Address(RVA = "0x1ACBA44", Offset = "0x1AC7A44", Length = "0xC40")]
	private void _0024sNXEUP(GameMenu _1)
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		Transform transform = (Transform)0;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj = this + 256;
		_0024dYUWEk = materialPropertyBlock;
		// not recovered: Method not found @1833880
		bool flag = (object)_1 == null;
		MaterialPropertyBlock materialPropertyBlock2 = materialPropertyBlock;
		double num31 = default;
		Vector2 vector5;
		if (!flag)
		{
			object obj2 = this + 264;
			obj2 = _1.buttonColor;
			Badge _2 = ((~(_0024rUmryt ? 1u : 0u) == 0) ? Badge.Owner : _0024bKbWqv);
			Color color = _0024bBlagq._0024nkHZpu(_2);
			object obj3 = this + 32;
			_ = _1.buttonColor;
			bool flag2 = (UnityEngine.Object)obj3;
			bool flag3 = !flag2;
			object obj4 = !flag3;
			if (obj4 == null)
			{
				obj3 = _1.font;
				// not recovered: Method not found @1833880
			}
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj5 = 0;
			string text = _0024heeIMv._0024GSIWlx(363);
			GameObject gameObject = new GameObject(text);
			bool flag4 = (object)gameObject == null;
			transform = (Transform)(object)text;
			materialPropertyBlock2 = (MaterialPropertyBlock)(object)gameObject;
			if (!flag4)
			{
				Transform transform2 = gameObject.transform;
				materialPropertyBlock2 = (MaterialPropertyBlock)(this + 80);
				materialPropertyBlock2 = (MaterialPropertyBlock)(object)transform2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v559 @ X21_v4 (UnityEngine.MaterialPropertyBlock)-1C]
				Vector2 vector = (Vector2)0;
				// not recovered: Unmanaged memory load: [v559 @ X21_v4 (UnityEngine.MaterialPropertyBlock)-18]
				object obj6 = 0;
				string text2 = _0024heeIMv._0024GSIWlx(364);
				bool flag5 = text2 == null;
				transform = (Transform)(object)text;
				if (!flag5)
				{
					object obj7;
					if (~(_0024tPPVDI ? 1u : 0u) == 0)
					{
						obj7 = 1;
					}
					else if (~(_0024rUmryt ? 1u : 0u) == 0)
					{
						obj7 = 5;
					}
					else
					{
						int num = _0024bBlagq._0024QIYDhP(_0024bKbWqv);
						object obj8 = num + 1;
						object obj9 = num + 2;
						bool flag6 = (nint)obj8 < 0;
						object obj10 = obj8 ^ obj8;
						object obj11 = obj8 & obj10;
						bool flag7 = (nint)obj11 < 0;
						bool flag8 = flag6 == flag7;
						object obj12 = !flag8;
						object obj13 = ~obj12;
						object obj14 = ((obj13 != null) ? ((object)(num + 1)) : obj9);
						object obj15 = obj14 >> 1;
						bool flag9 = (nint)obj15 < 2;
						object obj16 = !flag9;
						object obj17 = obj15 - 2;
						bool flag10 = (nint)obj17 < 0;
						bool flag11 = obj17 == null;
						int num2 = obj15 ^ 2;
						int num3 = obj15 ^ obj17;
						int num4 = num2 & num3;
						bool flag12 = num4 < 0;
						bool flag13 = flag10 == flag12;
						object obj18 = !flag11;
						bool flag14 = (byte)((flag13 & obj18) ? 1 : 0) != 0;
						object obj19 = !flag14;
						obj7 = ((obj19 != null) ? ((object)2) : obj15);
					}
					string text3 = _0024heeIMv._0024GSIWlx(365);
					GameObject gameObject2 = new GameObject(text3);
					bool flag15 = (object)gameObject2 == null;
					float num5 = text2._stringLength;
					transform = (Transform)(object)gameObject2;
					if (!flag15)
					{
						Transform transform3 = gameObject2.transform;
						bool flag16 = (object)transform3 == null;
						num5 = text2._stringLength;
						transform = (Transform)(object)gameObject2;
						if (!flag16)
						{
							object obj20 = obj6;
							// not recovered: Unmanaged memory load: [A1DD8C]
							object obj21 = obj20 + 0;
							// not recovered: Unmanaged memory load: [A1D7B0]
							obj6 = 0;
							object obj22 = obj21 * text2._stringLength;
							object obj23 = obj7 - 1;
							float num6 = (float)obj22;
							// not recovered: Unmanaged memory load: [A1DDC8]
							float num7 = num6 + 0f;
							float num8 = num7;
							// not recovered: Unmanaged memory load: [A1DE1C]
							float num9 = num8 + 0f;
							float num10 = num9;
							// not recovered: Unmanaged memory load: [A1DF7C]
							float num11 = num10 + 0f;
							object obj24 = obj7;
							// not recovered: Unmanaged memory load: [A1D7B0]
							object obj25 = obj24 * 0;
							float num12 = num11;
							// not recovered: Unmanaged memory load: [A1DBD0]
							float num13 = num12 + 0f;
							float num14 = num13 + (float)obj25;
							// not recovered: Unmanaged memory load: [A1DBD0]
							object obj26 = obj23 * 0;
							float num15 = num14 + (float)obj26;
							float num16 = num15;
							// not recovered: Unmanaged memory load: [A1DF98]
							float num17 = num16 + 0f;
							Vector2 vector2 = vector;
							// not recovered: Unmanaged memory load: [A1DE04]
							Vector2 vector3 = vector2 + 0;
							// not recovered: Unmanaged memory load: [3CD4A78]
							object _3 = 0;
							double num18 = (double)num17 * 0.5;
							transform3.SetParent(_0024bAtwjH, worldPositionStays: false);
							transform3.localPosition = (Vector3)0;
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj27 = 0;
							object obj28 = obj27;
							// not recovered: Unmanaged memory load: [v1144 @ X8_v44+98]
							object obj29 = 0;
							Renderer renderer = _1._0024lyNrIz(transform3, (Vector3)obj29, (Vector2)width, 0f);
							double num19 = num18;
							// not recovered: Unmanaged memory load: [A1DA1C]
							double num20 = num19 + 0.0;
							float num21 = width;
							// not recovered: Unmanaged memory load: [A1E01C]
							Vector2 _4 = (Vector2)(num21 + 0);
							Renderer renderer2 = _1._0024wMcxoM(transform3, (Vector3)0, _4);
							string _5 = _0024heeIMv._0024GSIWlx(297);
							Badge _6 = ((~(_0024rUmryt ? 1u : 0u) == 0) ? Badge.Owner : _0024bKbWqv);
							// not recovered: Unmanaged memory load: [3CDA380]
							object obj30 = 0;
							string text4 = _0024bBlagq._0024MELCFn(_6);
							string text5 = _0024heeIMv._0024GSIWlx(366);
							string _7 = text4 + text5;
							// not recovered: Unmanaged memory load: [A1DD3C]
							TextMeshPro textMeshPro = _1._0024BpZxtD(transform3, _5, _7, (Vector3)0, vector3, 0f, _0024tlXzYV, TextAlignmentOptions.Left);
							string _8 = _0024heeIMv._0024GSIWlx(367);
							// not recovered: Unmanaged memory load: [A1E018]
							num5 = 0f;
							// not recovered: Unmanaged memory load: [A1E018]
							TextMeshPro textMeshPro2 = _1._0024BpZxtD(transform3, _8, (string)_3, (Vector3)0, vector3, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Right);
							object obj31 = this + 88;
							obj31 = textMeshPro2;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [A1D850]
							object obj32 = vector3 + 0;
							double num22 = num18;
							// not recovered: Unmanaged memory load: [A1DD78]
							double num23 = num22 + 0.0;
							double num24 = (double)obj32 * 0.25;
							double num25 = num23;
							// not recovered: Unmanaged memory load: [A1D988]
							double num26 = num25 + 0.0;
							double num27 = num24;
							// not recovered: Unmanaged memory load: [A1DBD0]
							double num28 = num27 + 0.0;
							object obj33 = 0;
							Color color3 = default;
							Transform transform5 = default;
							while (true)
							{
								double num29 = (double)obj33 + -1.5;
								Vector3 _9 = (Vector3)(num28 * num29);
								// not recovered: Unmanaged memory load: [A1DDC8]
								_0024bRKHXS obj34 = _0024fBaelb(_1, transform3, _9, (Vector2)num24, 0f, TextAlignmentOptions.Center);
								bool flag17 = obj34 == null;
								// not recovered: Unmanaged memory load: [A1D850]
								object obj35 = 0;
								// not recovered: Unmanaged memory load: [A1DBD0]
								object obj36 = 0;
								Vector2 vector4 = vector3;
								// not recovered: Unmanaged memory load: [A1DEA8]
								object obj37 = 0;
								string text6 = text4;
								// not recovered: Unmanaged memory load: [A1DABC]
								object obj38 = 0;
								// not recovered: Unmanaged memory load: [A1DBB0]
								float num30 = 0f;
								// not recovered: Unmanaged memory load: [A1E01C]
								object obj39 = 0;
								num31 = num18;
								// not recovered: Unmanaged memory load: [A1DE04]
								object obj40 = 0;
								double num32 = -1.5;
								vector = (Vector2)num28;
								transform = transform3;
								if (flag17)
								{
									break;
								}
								char c = (char)(obj33 + 49);
								obj34._0024GSIWlx = c;
								List<System.__Canon> list = (List<System.__Canon>)(object)_0024MZuinI;
								bool flag18 = _0024MZuinI == null;
								// not recovered: Unmanaged memory load: [A1D850]
								obj35 = 0;
								// not recovered: Unmanaged memory load: [A1DBD0]
								obj36 = 0;
								vector4 = vector3;
								// not recovered: Unmanaged memory load: [A1DEA8]
								obj37 = 0;
								text6 = text4;
								// not recovered: Unmanaged memory load: [A1DABC]
								obj38 = 0;
								// not recovered: Unmanaged memory load: [A1DBB0]
								num30 = 0f;
								// not recovered: Unmanaged memory load: [A1E01C]
								obj39 = 0;
								num31 = num18;
								// not recovered: Unmanaged memory load: [A1DE04]
								obj40 = 0;
								num32 = -1.5;
								vector = (Vector2)num28;
								transform = transform3;
								if (flag18)
								{
									break;
								}
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								bool flag19 = list._items == null;
								// not recovered: Unmanaged memory load: [A1D850]
								obj35 = 0;
								// not recovered: Unmanaged memory load: [A1DBD0]
								obj36 = 0;
								vector4 = vector3;
								// not recovered: Unmanaged memory load: [A1DEA8]
								obj37 = 0;
								text6 = text4;
								// not recovered: Unmanaged memory load: [A1DABC]
								obj38 = 0;
								// not recovered: Unmanaged memory load: [A1DBB0]
								num30 = 0f;
								// not recovered: Unmanaged memory load: [A1E01C]
								obj39 = 0;
								num31 = num18;
								// not recovered: Unmanaged memory load: [A1DE04]
								obj40 = 0;
								num32 = -1.5;
								vector = (Vector2)num28;
								transform = transform3;
								if (flag19)
								{
									break;
								}
								bool flag20 = list._size < items.Length;
								object obj41 = !flag20;
								if (obj41 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag21 = list._size < items.Length;
									object obj42 = !flag21;
									if (obj42 != null)
									{
										goto IL_1b7b;
									}
									object obj43 = list._items + list._size;
									object obj44 = obj43 + 32;
									obj44 = obj34;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024MZuinI).AddWithResize((System.__Canon)(object)obj34);
								}
								obj33++;
								bool flag22 = (nint)obj33 < 4;
								object obj16 = !flag22;
								object obj17 = obj33 - 4;
								bool flag10 = (nint)obj17 < 0;
								bool flag11 = obj17 == null;
								int num2 = obj33 ^ 4;
								int num3 = obj33 ^ obj17;
								int num4 = num2 & num3;
								bool flag12 = num4 < 0;
								if ((nint)obj33 != 4)
								{
									continue;
								}
								double num33 = num26;
								// not recovered: Unmanaged memory load: [A1D850]
								double num34 = num33 + 0.0;
								_0024UkzrLj(_1, transform3, (float)num18);
								float _10 = (float)(0.0 - num18);
								_0024TRBqlv(_1, transform3, _10);
								_0024XhOLFe(_1, transform3, (float)num18);
								if (~(_0024rUmryt ? 1u : 0u) == 0)
								{
									_0024nzUpwQ(_1, transform3, _10);
								}
								double num35 = (double)rowHeight * -0.5;
								num32 = num34 + num35;
								string _11 = _0024heeIMv._0024GSIWlx(299);
								object obj45 = obj30;
								float num36 = rowHeight;
								// not recovered: Unmanaged memory load: [A1DD8C]
								float num37 = num36 + 0f;
								double num38 = (double)num37 * -2.5;
								double num39 = num32 + num38;
								// not recovered: Unmanaged memory load: [v1330 @ X8_v62+98]
								object obj46 = 0;
								// not recovered: Unmanaged memory load: [A1DCD0]
								nint num40 = 0;
								// not recovered: Unmanaged memory load: [v1332 @ X8_v63+88]
								TextMeshPro textMeshPro3 = _1._0024BpZxtD(transform3, _11, (string)_3, (Vector3)0, vector3, num40, (Color)0, TextAlignmentOptions.Center);
								object obj47 = this + 96;
								obj47 = textMeshPro3;
								// not recovered: Method not found @1833880
								_0024NpgdcJ(_1, transform3, (float)num32, (float)vector3);
								string text7 = _0024heeIMv._0024GSIWlx(364);
								bool flag23 = text7 == null;
								// not recovered: Unmanaged memory load: [A1D850]
								obj35 = 0;
								// not recovered: Unmanaged memory load: [A1DBD0]
								obj36 = 0;
								vector4 = vector3;
								// not recovered: Unmanaged memory load: [A1DEA8]
								obj37 = 0;
								text6 = text4;
								// not recovered: Unmanaged memory load: [A1DABC]
								obj38 = 0;
								// not recovered: Unmanaged memory load: [A1DBB0]
								num30 = 0f;
								// not recovered: Unmanaged memory load: [A1E01C]
								obj39 = 0;
								// not recovered: Unmanaged memory load: [A1D99C]
								num31 = 0.0;
								// not recovered: Unmanaged memory load: [A1DE04]
								obj40 = 0;
								vector = vector3;
								transform = transform3;
								if (flag23)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [A1D988]
								Vector2 _12 = vector3 + 0;
								Color color2 = color3;
								Transform transform4 = transform5;
								string text8 = text4;
								double num41 = num32;
								int num42 = 0;
								object obj52;
								do
								{
									bool flag24 = num42 < text7._stringLength;
									obj16 = !flag24;
									obj17 = num42 - text7._stringLength;
									flag10 = (nint)obj17 < 0;
									flag11 = obj17 == null;
									num2 = num42 ^ text7._stringLength;
									num3 = num42 ^ obj17;
									num4 = num2 & num3;
									flag12 = num4 < 0;
									bool flag14 = num42 >= text7._stringLength;
									color3 = color2;
									transform5 = transform4;
									// not recovered: Unmanaged memory load: [A1D850]
									obj35 = 0;
									// not recovered: Unmanaged memory load: [A1DBD0]
									obj36 = 0;
									vector4 = vector3;
									// not recovered: Unmanaged memory load: [A1DEA8]
									obj37 = 0;
									text6 = text8;
									// not recovered: Unmanaged memory load: [A1DABC]
									obj38 = 0;
									// not recovered: Unmanaged memory load: [A1DBB0]
									num30 = 0f;
									// not recovered: Unmanaged memory load: [A1E01C]
									obj39 = 0;
									// not recovered: Unmanaged memory load: [A1D99C]
									vector5 = (Vector2)0;
									// not recovered: Unmanaged memory load: [A1DE04]
									obj40 = 0;
									num32 = num41;
									vector = vector3;
									transform = transform3;
									if (!flag14)
									{
										_0024bRKHXS obj48 = _0024fBaelb(_1, transform3, (Vector3)0, vector3, 0.125f, TextAlignmentOptions.Left);
										bool flag25 = obj48 == null;
										color3 = color2;
										transform5 = transform4;
										// not recovered: Unmanaged memory load: [A1D850]
										obj35 = 0;
										// not recovered: Unmanaged memory load: [A1DBD0]
										obj36 = 0;
										vector4 = vector3;
										// not recovered: Unmanaged memory load: [A1DEA8]
										obj37 = 0;
										text6 = text8;
										// not recovered: Unmanaged memory load: [A1DABC]
										obj38 = 0;
										// not recovered: Unmanaged memory load: [A1DBB0]
										num30 = 0f;
										// not recovered: Unmanaged memory load: [A1E01C]
										obj39 = 0;
										// not recovered: Unmanaged memory load: [A1D99C]
										num31 = 0.0;
										// not recovered: Unmanaged memory load: [A1DE04]
										obj40 = 0;
										num32 = num41;
										vector = vector3;
										transform = transform3;
										if (flag25)
										{
											break;
										}
										transform5 = obj48._0024SLVsOz;
										string _13 = _0024heeIMv._0024GSIWlx(368);
										color3 = _1.textColor;
										Transform _14 = obj48._0024SLVsOz;
										// not recovered: Unmanaged memory load: [A1DCF4]
										TextMeshPro textMeshPro4 = _1._0024BpZxtD(_14, _13, (string)_3, (Vector3)0, _12, 0f, _1.textColor, TextAlignmentOptions.Right);
										object obj49 = obj48 + 48;
										obj49 = textMeshPro4;
										// not recovered: Method not found @1833880
										string text9 = _0024heeIMv._0024GSIWlx(364);
										bool flag26 = text9 == null;
										// not recovered: Unmanaged memory load: [A1D850]
										obj35 = 0;
										// not recovered: Unmanaged memory load: [A1DBD0]
										obj36 = 0;
										vector4 = vector3;
										// not recovered: Unmanaged memory load: [A1DEA8]
										obj37 = 0;
										text6 = (string)(object)obj48;
										// not recovered: Unmanaged memory load: [A1DABC]
										obj38 = 0;
										// not recovered: Unmanaged memory load: [A1DBB0]
										num30 = 0f;
										// not recovered: Unmanaged memory load: [A1E01C]
										obj39 = 0;
										// not recovered: Unmanaged memory load: [A1D99C]
										num31 = 0.0;
										// not recovered: Unmanaged memory load: [A1DE04]
										obj40 = 0;
										num32 = num41;
										vector = vector3;
										transform = transform3;
										if (flag26)
										{
											break;
										}
										char c2 = text9[num42];
										List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024wooekr;
										bool flag27 = _0024wooekr == null;
										// not recovered: Unmanaged memory load: [A1D850]
										obj35 = 0;
										// not recovered: Unmanaged memory load: [A1DBD0]
										obj36 = 0;
										vector4 = vector3;
										// not recovered: Unmanaged memory load: [A1DEA8]
										obj37 = 0;
										text6 = (string)(object)obj48;
										// not recovered: Unmanaged memory load: [A1DABC]
										obj38 = 0;
										// not recovered: Unmanaged memory load: [A1DBB0]
										num30 = 0f;
										// not recovered: Unmanaged memory load: [A1E01C]
										obj39 = 0;
										// not recovered: Unmanaged memory load: [A1D99C]
										num31 = 0.0;
										// not recovered: Unmanaged memory load: [A1DE04]
										obj40 = 0;
										num32 = num41;
										vector = vector3;
										transform = transform3;
										if (flag27)
										{
											break;
										}
										System.__Canon[] items2 = list2._items;
										int version2 = list2._version + 1;
										list2._version = version2;
										bool flag28 = list2._items == null;
										// not recovered: Unmanaged memory load: [A1D850]
										obj35 = 0;
										// not recovered: Unmanaged memory load: [A1DBD0]
										obj36 = 0;
										vector4 = vector3;
										// not recovered: Unmanaged memory load: [A1DEA8]
										obj37 = 0;
										text6 = (string)(object)obj48;
										// not recovered: Unmanaged memory load: [A1DABC]
										obj38 = 0;
										// not recovered: Unmanaged memory load: [A1DBB0]
										num30 = 0f;
										// not recovered: Unmanaged memory load: [A1E01C]
										obj39 = 0;
										// not recovered: Unmanaged memory load: [A1D99C]
										num31 = 0.0;
										// not recovered: Unmanaged memory load: [A1DE04]
										obj40 = 0;
										num32 = num41;
										vector = vector3;
										transform = transform3;
										if (flag28)
										{
											break;
										}
										bool flag29 = list2._size < items2.Length;
										obj16 = !flag29;
										obj17 = list2._size - items2.Length;
										flag10 = (nint)obj17 < 0;
										flag11 = obj17 == null;
										num2 = list2._size ^ items2.Length;
										num3 = list2._size ^ obj17;
										num4 = num2 & num3;
										flag12 = num4 < 0;
										if (obj16 == null)
										{
											int size2 = list2._size + 1;
											list2._size = size2;
											bool flag30 = list2._size < items2.Length;
											obj16 = !flag30;
											obj17 = list2._size - items2.Length;
											flag10 = (nint)obj17 < 0;
											flag11 = obj17 == null;
											num2 = list2._size ^ items2.Length;
											num3 = list2._size ^ obj17;
											num4 = num2 & num3;
											flag12 = num4 < 0;
											if (obj16 != null)
											{
												goto IL_1b7b;
											}
											object obj50 = list2._items + list2._size;
											object obj51 = obj50 + 32;
											obj51 = obj48;
											// not recovered: Method not found @1833880
										}
										else
										{
											((List<System.__Canon>)(object)_0024wooekr).AddWithResize((System.__Canon)(object)obj48);
										}
										num42++;
										float num43 = rowHeight;
										// not recovered: Unmanaged memory load: [A1DD8C]
										float num44 = num43 + 0f;
										num32 = num41 - (double)num44;
										text7 = _0024heeIMv._0024GSIWlx(364);
										bool flag31 = text7 == null;
										obj52 = !flag31;
										// not recovered: Unmanaged memory load: [A1D850]
										obj35 = 0;
										// not recovered: Unmanaged memory load: [A1DBD0]
										obj36 = 0;
										vector4 = vector3;
										// not recovered: Unmanaged memory load: [A1DEA8]
										obj37 = 0;
										text6 = (string)(object)obj48;
										// not recovered: Unmanaged memory load: [A1DABC]
										obj38 = 0;
										// not recovered: Unmanaged memory load: [A1DBB0]
										num30 = 0f;
										// not recovered: Unmanaged memory load: [A1E01C]
										obj39 = 0;
										// not recovered: Unmanaged memory load: [A1D99C]
										num31 = 0.0;
										// not recovered: Unmanaged memory load: [A1DE04]
										obj40 = 0;
										vector = vector3;
										transform = transform3;
										color2 = color3;
										transform4 = transform5;
										text8 = (string)(object)obj48;
										num41 = num32;
										continue;
									}
									double num45 = (double)rowHeight * 0.5;
									double num46 = num45 + (double)obj37;
									double num47 = num46 + (double)obj40;
									num32 += num47;
									Renderer _15 = _1._0024lyNrIz(transform, (Vector3)0, vector, num30);
									object obj53 = obj30;
									// not recovered: Unmanaged memory load: [v631 @ X8_v5+98]
									object obj54 = 0;
									// not recovered: Unmanaged memory load: [v634 @ X8_v6+78]
									_0024YggZrO(_15, (Color)0);
									string _16 = _0024heeIMv._0024GSIWlx(369);
									double num48 = num32;
									// not recovered: Unmanaged memory load: [A1DD0C]
									double num49 = num48 + 0.0;
									Vector2 vector6 = vector;
									// not recovered: Unmanaged memory load: [A1DEF0]
									Vector2 _17 = vector6 + 0;
									double num50 = num49;
									// not recovered: Unmanaged memory load: [A1D8E8]
									double num51 = num50 + 0.0;
									Transform _18 = transform;
									// not recovered: Unmanaged memory load: [A1D870]
									nint num52 = 0;
									// not recovered: Unmanaged memory load: [A1D880]
									TextMeshPro textMeshPro5 = _1._0024BpZxtD(_18, _16, (string)_3, (Vector3)num52, _17, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Left);
									object obj55 = this + 104;
									obj55 = textMeshPro5;
									// not recovered: Method not found @1833880
									string _19 = _0024heeIMv._0024GSIWlx(370);
									object obj56 = obj30;
									// not recovered: Unmanaged memory load: [v708 @ X9_v6+98]
									object obj57 = 0;
									double num53 = num32;
									// not recovered: Unmanaged memory load: [A1D7CC]
									double num54 = num53 + 0.0;
									// not recovered: Unmanaged memory load: [v714 @ X8_v11+88]
									color3 = (Color)0;
									Transform _20 = transform;
									// not recovered: Unmanaged memory load: [A1D870]
									nint num55 = 0;
									// not recovered: Unmanaged memory load: [A1DD74]
									nint num56 = 0;
									// not recovered: Unmanaged memory load: [v714 @ X8_v11+88]
									TextMeshPro textMeshPro6 = _1._0024BpZxtD(_20, _19, (string)_3, (Vector3)num55, _17, num56, (Color)0, TextAlignmentOptions.TopLeft);
									object obj58 = this + 112;
									obj58 = textMeshPro6;
									// not recovered: Method not found @1833880
									double num57 = (double)vector * 0.5;
									Vector3 _21 = (Vector3)(num57 + obj35);
									Transform _22 = transform;
									Vector2 _23 = vector5;
									// not recovered: Unmanaged memory load: [A1DD50]
									_0024bRKHXS obj59 = _0024fBaelb(_1, _22, _21, _23, 0f, TextAlignmentOptions.Center);
									object obj60 = this + 240;
									obj60 = obj59;
									// not recovered: Method not found @1833880
									object obj61 = obj60;
									bool flag32 = obj60 == null;
									num31 = (double)vector5;
									if (flag32)
									{
										break;
									}
									_ = 48;
									object obj62 = vector + obj39;
									double num58 = (double)obj62 * 0.5;
									// not recovered: Unmanaged memory load: [A1DE7C]
									vector = (Vector2)0;
									double num59 = num32;
									// not recovered: Unmanaged memory load: [A1DB34]
									double num60 = num59 + 0.0;
									double num61 = num58 + (double)obj36;
									text6 = null;
									while (true)
									{
										transform5 = (Transform)4294967293L;
										while (true)
										{
											object obj63 = transform5 + 2;
											List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024WhXQAR;
											double num62 = num61 * (double)obj63;
											Vector3 _24 = (Vector3)(num62 * 0.5);
											_0024bRKHXS obj64 = _0024fBaelb(_1, transform, _24, (Vector2)num58, num5, TextAlignmentOptions.Center);
											bool flag33 = _0024WhXQAR == null;
											num31 = (double)vector5;
											num32 = num58;
											if (flag33)
											{
												break;
											}
											System.__Canon[] items3 = list3._items;
											int version3 = list3._version + 1;
											list3._version = version3;
											bool flag34 = list3._items == null;
											num31 = (double)vector5;
											num32 = num58;
											if (flag34)
											{
												break;
											}
											bool flag35 = list3._size < items3.Length;
											object obj65 = !flag35;
											obj17 = list3._size - items3.Length;
											num2 = list3._size ^ items3.Length;
											num3 = list3._size ^ obj17;
											num4 = num2 & num3;
											if (obj65 == null)
											{
												int size3 = list3._size + 1;
												list3._size = size3;
												bool flag36 = list3._size < items3.Length;
												object obj66 = !flag36;
												obj17 = list3._size - items3.Length;
												num2 = list3._size ^ items3.Length;
												num3 = list3._size ^ obj17;
												num4 = num2 & num3;
												if (obj66 != null)
												{
													goto IL_1b7b;
												}
												object obj67 = list3._items + list3._size;
												object obj68 = obj67 + 32;
												obj68 = obj64;
												// not recovered: Method not found @1833880
											}
											else
											{
												((List<System.__Canon>)(object)_0024WhXQAR).AddWithResize((System.__Canon)(object)obj64);
											}
											transform5 = (Transform)(transform5 + 2);
											flag10 = (nint)transform5 < 0;
											flag11 = (object)transform5 == null;
											flag12 = false;
											obj16 = 0;
											if (flag10)
											{
												continue;
											}
											goto IL_18a1;
										}
										break;
										IL_18a1:
										List<System.__Canon> list4 = (List<System.__Canon>)(object)_0024VHWBKC;
										_0024bRKHXS obj69 = _0024fBaelb(_1, transform, (Vector3)0, vector4, num5, TextAlignmentOptions.Center);
										bool flag37 = _0024VHWBKC == null;
										num31 = (double)vector5;
										num32 = num58;
										flag12 = false;
										obj16 = 0;
										if (flag37)
										{
											break;
										}
										System.__Canon[] items4 = list4._items;
										int version4 = list4._version + 1;
										list4._version = version4;
										bool flag38 = list4._items == null;
										num31 = (double)vector5;
										num32 = num58;
										flag12 = false;
										obj16 = 0;
										if (flag38)
										{
											break;
										}
										bool flag39 = list4._size < items4.Length;
										object obj70 = !flag39;
										if (obj70 == null)
										{
											int size4 = list4._size + 1;
											list4._size = size4;
											bool flag40 = list4._size < items4.Length;
											object obj71 = !flag40;
											if (obj71 != null)
											{
												goto IL_1b7b;
											}
											object obj72 = list4._items + list4._size;
											object obj73 = obj72 + 32;
											obj73 = obj69;
											// not recovered: Method not found @1833880
										}
										else
										{
											((List<System.__Canon>)(object)_0024VHWBKC).AddWithResize((System.__Canon)(object)obj69);
										}
										num60 += (double)vector;
										text6++;
										bool flag41 = System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref text6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
										obj16 = !flag41;
										obj17 = (object)text6 - obj7;
										flag10 = (nint)obj17 < 0;
										flag11 = obj17 == null;
										num2 = (object)text6 ^ obj7;
										num3 = (object)text6 ^ obj17;
										num4 = num2 & num3;
										flag12 = num4 < 0;
										if (text6 == obj7)
										{
											bool flag42 = materialPropertyBlock2 == null;
											num31 = (double)vector5;
											num32 = num58;
											if (flag42)
											{
												break;
											}
											GameObject gameObject3 = ((Component)(object)materialPropertyBlock2).gameObject;
											bool flag43 = (object)gameObject3 == null;
											num31 = (double)vector5;
											num32 = num58;
											if (flag43)
											{
												break;
											}
											gameObject3.SetActive(value: false);
											return;
										}
									}
									break;
								}
								while (obj52 != null);
								break;
								IL_1b7b:
								throw new IndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		vector5 = (Vector2)num31;
		throw new NullReferenceException();
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x1ACF710", Offset = "0x1ACB710", Length = "0x238")]
	private unsafe Transform _0024cYZzeC(GameMenu _1, Transform _2, string _3, int _4, float _5, float _6, out TextMeshPro _7)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_3);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_2, worldPositionStays: false);
				bool flag = _5 < 0f;
				object obj2 = _5 ^ _5;
				object obj3 = _5 & obj2;
				bool flag2 = (nint)obj3 < 0;
				double num = (double)width * 0.5;
				bool flag3 = flag == flag2;
				object obj4 = !flag3;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
				}
				double num2 = num;
				// not recovered: Unmanaged memory load: [A1DE4C]
				double num3 = num2 + 0.0;
				double num4 = num3;
				// not recovered: Unmanaged memory load: [A1D92C]
				double num5 = num4 + 0.0;
				Vector3 localPosition = (Vector3)(num5 * _4);
				transform.localPosition = localPosition;
				if ((object)_1 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v228 @ X8_v8+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [3CDA380]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [A1DCD0]
					Renderer renderer = _1._0024lyNrIz(transform, (Vector3)obj8, (Vector2)0, 0f);
					string _8 = _0024heeIMv._0024GSIWlx(297);
					object obj10 = obj9;
					// not recovered: Unmanaged memory load: [v254 @ X8_v13+98]
					object obj11 = 0;
					float num6 = _6 * 0.5f;
					float num7 = num6;
					// not recovered: Unmanaged memory load: [A1DBFC]
					float num8 = num7 + 0f;
					// not recovered: Unmanaged memory load: [A1DB98]
					nint num9 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [v258 @ X8_v14+88]
					TextMeshPro textMeshPro = _1._0024BpZxtD(transform, _8, _3, (Vector3)0, (Vector2)num9, num10, (Color)0, TextAlignmentOptions.Center);
					ref TextMeshPro reference = ref *(TextMeshPro*)textMeshPro;
					// not recovered: Method not found @1833880
					return transform;
				}
			}
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1ACF948", Offset = "0x1ACB948", Length = "0xE4")]
	private _0024bRKHXS _0024pfEITz(GameMenu _1, Transform _2, float _3, int _4, float _5, string _6, char _7, bool _8, Color _9)
	{
		float num = _3 * 0.5f;
		double num2 = (double)_4 + 0.5;
		float num3 = num;
		// not recovered: Unmanaged memory load: [A1DAD4]
		float num4 = num3 + 0f;
		double num5 = num2;
		// not recovered: Unmanaged memory load: [A1DD44]
		double num6 = num5 * 0.0;
		float num7 = num4 + (float)num6;
		float num8 = num7 - _5;
		// not recovered: Unmanaged memory load: [A1DB98]
		nint num9 = 0;
		// not recovered: Unmanaged memory load: [A1E018]
		_0024bRKHXS obj = _0024fBaelb(_1, _2, (Vector3)0, (Vector2)num9, 0f, TextAlignmentOptions.Center);
		if (obj != null)
		{
			TextMeshPro textMeshPro = obj._0024gzKoHw;
			if ((object)obj._0024gzKoHw != null)
			{
				nint num10 = (nint)textMeshPro;
				// not recovered: Indirect call: [v72 @ X8_v4 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				obj._0024GSIWlx = _7;
				obj._0024yYdhGb = _8;
				obj._0024KrIhEK = _9;
				return obj;
			}
		}
		return (_0024bRKHXS)(object)new NullReferenceException();
	}

	[Token(Token = "0x60005F1")]
	[Address(RVA = "0x1ACE8AC", Offset = "0x1ACA8AC", Length = "0x298")]
	private unsafe void _0024UkzrLj(GameMenu _1, Transform _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CDA380]
		object obj = 0;
		object obj2;
		float num;
		object obj3;
		if (~(_0024tPPVDI ? 1u : 0u) == 0)
		{
			obj2 = 3;
			num = 0f;
			obj3 = 0;
		}
		else
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v121 @ X0_v29+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 == null)
			{
				goto IL_0477;
			}
			// not recovered: Unmanaged memory load: [v125 @ X8_v23+18]
			obj2 = 0;
			if (!_0024tPPVDI)
			{
				// not recovered: Unmanaged memory load: [A1DED4]
				num = 0f;
				obj3 = 1;
			}
			else
			{
				num = 0f;
				obj3 = 1;
			}
		}
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [A1DBBC]
		object obj8 = obj7 * 0;
		// not recovered: Unmanaged memory load: [A1DFD8]
		object obj9 = obj8 + 0;
		float num2 = (float)obj9 + num;
		string _4 = _0024heeIMv._0024GSIWlx(371);
		Transform _5 = _0024cYZzeC(_1, _2, _4, 1, _3, num2, out *(TextMeshPro*)(this + 120));
		if ((nint)obj2 < 1)
		{
			return;
		}
		object obj10 = 0;
		int num3 = 0;
		while (true)
		{
			List<System.__Canon> list = (List<System.__Canon>)(object)_0024jdxzXv;
			object obj11 = obj;
			bool flag = obj3 == null;
			object obj12 = !flag;
			if (obj12 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v475 @ X0_v20+98]
			object obj13 = 0;
			object obj14 = obj13;
			if (obj13 == null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v270 @ X8_v13+18]
			object obj15 = -2;
			object obj16 = num3 - obj15;
			bool flag2 = (nint)obj16 < 0;
			int num4 = num3 ^ obj15;
			int num5 = num3 ^ obj16;
			int num6 = num4 & num5;
			bool flag3 = num6 < 0;
			bool flag4 = flag2 == flag3;
			object obj17 = !flag4;
			object obj18 = ~obj17;
			float _6 = ((obj18 != null) ? num : 0f);
			int num7 = num3;
			// not recovered: Unmanaged memory load: [v270 @ X8_v13+18]
			bool flag5 = (nint)num7 < (nint)0;
			object obj19 = !flag5;
			if (obj19 == null)
			{
				// not recovered: Unmanaged memory load: [v248 @ X9_v4+8]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v248 @ X9_v4+8]
				if ((nint)0 == 0)
				{
					break;
				}
				int num8 = num3;
				// not recovered: Unmanaged memory load: [v243 @ X10_v5+18]
				bool flag6 = (nint)num8 < (nint)0;
				object obj21 = !flag6;
				if (obj21 == null)
				{
					// not recovered: Unmanaged memory load: [v248 @ X9_v4+10]
					object obj22 = 0;
					// not recovered: Unmanaged memory load: [v248 @ X9_v4+10]
					if ((nint)0 == 0)
					{
						break;
					}
					int num9 = num3;
					// not recovered: Unmanaged memory load: [v249 @ X9_v5+18]
					bool flag7 = (nint)num9 < (nint)0;
					object obj23 = !flag7;
					if (obj23 == null)
					{
						object obj24 = obj13 + num3;
						// not recovered: Unmanaged memory load: [v248 @ X9_v4+8]
						object obj25 = (nint)0 + (nint)num3;
						// not recovered: Unmanaged memory load: [v248 @ X9_v4+10]
						object obj26 = 0 + obj10;
						int _7 = num3;
						// not recovered: Unmanaged memory load: [v271 @ X8_v14+20]
						nint num10 = 0;
						// not recovered: Unmanaged memory load: [v244 @ X10_v6+20]
						nint num11 = 0;
						// not recovered: Unmanaged memory load: [v250 @ X9_v6+20]
						_0024bRKHXS obj27 = _0024pfEITz(_1, _5, num2, _7, _6, (string)num10, (char)num11, _8: true, (Color)0);
						if (_0024jdxzXv == null)
						{
							break;
						}
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items == null)
						{
							break;
						}
						bool flag8 = list._size < items.Length;
						object obj28 = !flag8;
						if (obj28 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag9 = list._size < items.Length;
							object obj29 = !flag9;
							if (obj29 != null)
							{
								goto IL_0485;
							}
							object obj30 = list._items + list._size;
							object obj31 = obj30 + 32;
							obj31 = obj27;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)_0024jdxzXv).AddWithResize((System.__Canon)(object)obj27);
						}
						num3++;
						obj10 += 16;
						if ((nint)obj2 == num3)
						{
							return;
						}
						continue;
					}
				}
			}
			goto IL_0485;
		}
		goto IL_0477;
		IL_0485:
		throw new IndexOutOfRangeException();
		IL_0477:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0485;
	}

	[Token(Token = "0x60005F2")]
	[Address(RVA = "0x1ACEC9C", Offset = "0x1ACAC9C", Length = "0x288")]
	private void _0024XhOLFe(GameMenu _1, Transform _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CDA380]
		object obj = 0;
		object obj2 = obj;
		object obj3;
		if (~(_0024tPPVDI ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [v81 @ X0_v27+98]
			obj3 = (nint)0 + (nint)40;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v81 @ X0_v27+98]
			obj3 = (nint)0 + (nint)32;
		}
		object obj4 = obj3;
		if (obj3 == null)
		{
			goto IL_03e3;
		}
		// not recovered: Unmanaged memory load: [v90 @ X25_v1+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		object obj5 = num * 0;
		float num2 = (float)obj5;
		// not recovered: Unmanaged memory load: [A1DFD8]
		float num3 = num2 + 0f;
		string _4 = _0024heeIMv._0024GSIWlx(372);
		Transform _5 = _0024cYZzeC(_1, _2, _4, -1, _3, num3, out var _);
		// not recovered: Unmanaged memory load: [v90 @ X25_v1+18]
		if ((nint)0 < (nint)1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v90 @ X25_v1+18]
		object obj6 = 0 & 0xFFFFFFFFL;
		object obj7 = obj3 + 32;
		int num4 = 0;
		while (true)
		{
			bool flag = num4 < (nint)obj6;
			object obj8 = !flag;
			if (obj8 != null)
			{
				break;
			}
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v435 @ X8_v15+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v436 @ X8_v16+20]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X28_v5+v228 @ X22_v7 (System.Int32)*2]
			int num6 = Array.IndexOf((char[])num5, '\0');
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v438 @ X8_v17+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v225 @ X8_v18+18]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v225 @ X8_v18+18]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v208 @ X9_v7+18]
				bool flag2 = (nint)num6 < (nint)0;
				object obj14 = !flag2;
				if (obj14 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v225 @ X8_v18+20]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v225 @ X8_v18+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v134 @ X10_v6+18]
					bool flag3 = (nint)num6 < (nint)0;
					object obj16 = !flag3;
					if (obj16 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v225 @ X8_v18+18]
					object obj17 = (nint)0 + (nint)num6;
					// not recovered: Unmanaged memory load: [v225 @ X8_v18+20]
					object obj18 = (nint)0 + (nint)num6;
					bool flag4;
					if (num6 >= 2)
					{
						object obj19 = num6 - 6;
						flag4 = obj19 == null;
					}
					else
					{
						flag4 = true;
					}
					List<System.__Canon> list = (List<System.__Canon>)(object)_0024CdcuLA;
					int _7 = num4;
					// not recovered: Unmanaged memory load: [v209 @ X9_v8+20]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v135 @ X10_v7+20]
					nint num8 = 0;
					bool _8 = flag4;
					// not recovered: Unmanaged memory load: [v225 @ X8_v18+48]
					_0024bRKHXS obj20 = _0024pfEITz(_1, _5, num3, _7, 0f, (string)num7, (char)num8, _8, (Color)0);
					if (_0024CdcuLA != null)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items != null)
						{
							bool flag5 = list._size < items.Length;
							object obj21 = !flag5;
							if (obj21 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag6 = list._size < items.Length;
								object obj22 = !flag6;
								if (obj22 != null)
								{
									break;
								}
								object obj23 = list._items + list._size;
								object obj24 = obj23 + 32;
								obj24 = obj20;
								// not recovered: Method not found @1833880
							}
							else
							{
								((List<System.__Canon>)(object)_0024CdcuLA).AddWithResize((System.__Canon)(object)obj20);
							}
							// not recovered: Unmanaged memory load: [v90 @ X25_v1+18]
							obj6 = 0;
							num4++;
							int num9 = num4;
							// not recovered: Unmanaged memory load: [v90 @ X25_v1+18]
							if ((nint)num9 >= (nint)0)
							{
								return;
							}
							continue;
						}
					}
				}
			}
			goto IL_03e3;
		}
		goto IL_03f1;
		IL_03f1:
		throw new IndexOutOfRangeException();
		IL_03e3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03f1;
	}

	[Token(Token = "0x60005F3")]
	[Address(RVA = "0x1ACF184", Offset = "0x1ACB184", Length = "0x4C0")]
	private void _0024NpgdcJ(GameMenu _1, Transform _2, float _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(373);
		GameObject gameObject = new GameObject(text);
		object obj2;
		object obj3;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			obj2 = this + 208;
			obj2 = transform;
			// not recovered: Method not found @1833880
			if (obj2 != null)
			{
				((Transform)obj2).SetParent(_2, false);
				if ((object)_1 != null)
				{
					// not recovered: Unmanaged memory load: [3CDA380]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD4A78]
					string _5 = (string)0;
					Transform _6 = _0024zuEXlq;
					// not recovered: Unmanaged memory load: [A1DBB0]
					Renderer _7 = _1._0024lyNrIz(_6, (Vector3)0, (Vector2)_4, 0f);
					object obj4 = obj3;
					// not recovered: Unmanaged memory load: [v488 @ X8_v9+98]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v490 @ X8_v10+78]
					_0024YggZrO(_7, (Color)0);
					string _8 = _0024heeIMv._0024GSIWlx(374);
					// not recovered: Unmanaged memory load: [A1D968]
					Vector2 _9 = (Vector2)(_4 + 0);
					Transform _10 = _0024zuEXlq;
					// not recovered: Unmanaged memory load: [A1D9F4]
					TextMeshPro textMeshPro = _1._0024BpZxtD(_10, _8, _5, (Vector3)0, _9, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Left);
					object obj6 = this + 216;
					obj6 = textMeshPro;
					// not recovered: Method not found @1833880
					object obj7 = obj3;
					// not recovered: Unmanaged memory load: [v323 @ X8_v20+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v509 @ X9_v5+30]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v509 @ X9_v5+30]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v235 @ X9_v9+18]
						if ((nint)0 < (nint)1)
						{
							goto IL_0510;
						}
						float num = _4;
						// not recovered: Unmanaged memory load: [A1DCB8]
						float num2 = num + 0f;
						float num3 = num2 / 10f;
						float num4 = num3;
						// not recovered: Unmanaged memory load: [A1E020]
						float num5 = num4 + 0f;
						char c = '\0';
						object obj10 = 0;
						object obj11 = 0;
						while (true)
						{
							int num6 = 0;
							while (true)
							{
								object obj12 = obj11;
								// not recovered: Unmanaged memory load: [v235 @ X9_v9+18]
								bool flag = (nint)obj12 < 0;
								object obj13 = !flag;
								if (obj13 != null)
								{
									break;
								}
								object obj14 = obj9 + obj11;
								// not recovered: Unmanaged memory load: [v638 @ X10_v12+20]
								object obj15 = 0;
								// not recovered: Unmanaged memory load: [v638 @ X10_v12+20]
								if ((nint)0 != 0)
								{
									int num7 = num6;
									// not recovered: Unmanaged memory load: [v227 @ X10_v13+10]
									if ((nint)num7 >= (nint)0)
									{
										goto IL_04de;
									}
									// not recovered: Unmanaged memory load: [v323 @ X8_v20+98]
									object obj16 = 0;
									// not recovered: Unmanaged memory load: [v641 @ X8_v21+30]
									object obj17 = 0;
									// not recovered: Unmanaged memory load: [v641 @ X8_v21+30]
									if ((nint)0 != 0)
									{
										object obj18 = obj11;
										// not recovered: Unmanaged memory load: [v324 @ X8_v22+18]
										bool flag2 = (nint)obj18 < 0;
										object obj19 = !flag2;
										if (obj19 != null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v641 @ X8_v21+30]
										object obj20 = 0 + obj11;
										// not recovered: Unmanaged memory load: [v325 @ X8_v23+20]
										string text2 = (string)0;
										// not recovered: Unmanaged memory load: [v325 @ X8_v23+20]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v325 @ X8_v23+20]
											char c2 = ((string)0)[num6];
											bool flag3 = obj10 == null;
											object obj21 = !flag3;
											if (obj21 == null)
											{
												obj10 = 1;
											}
											string _11 = c.ToString();
											object obj22 = obj3;
											// not recovered: Unmanaged memory load: [v661 @ X8_v25+98]
											object obj23 = 0;
											// not recovered: Unmanaged memory load: [v662 @ X8_v26+30]
											object obj24 = 0;
											// not recovered: Unmanaged memory load: [v662 @ X8_v26+30]
											if ((nint)0 != 0)
											{
												object obj25 = obj11;
												// not recovered: Unmanaged memory load: [v326 @ X8_v27+18]
												bool flag4 = (nint)obj25 < 0;
												object obj26 = !flag4;
												if (obj26 != null)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [v662 @ X8_v26+30]
												object obj27 = 0 + obj11;
												// not recovered: Unmanaged memory load: [v327 @ X8_v28+20]
												if ((nint)0 != 0)
												{
													object obj28 = text2._stringLength - 1;
													double num8 = (double)obj28 * -0.5;
													double num9 = (double)num6 + num8;
													float num10 = num5 * (float)num9;
													// not recovered: Unmanaged memory load: [v327 @ X8_v28+20]
													char _12 = ((string)0)[num6];
													_0024bRKHXS obj29 = _0024mdMezj(_1, (Vector3)num10, (Vector2)num3, _11, _12);
													obj7 = obj3;
													num6++;
													// not recovered: Unmanaged memory load: [v323 @ X8_v20+98]
													object obj30 = 0;
													// not recovered: Unmanaged memory load: [v673 @ X9_v12+30]
													obj9 = 0;
													// not recovered: Unmanaged memory load: [v673 @ X9_v12+30]
													bool flag5 = (nint)0 == 0;
													object obj31 = !flag5;
													c = c2;
													if (obj31 != null)
													{
														continue;
													}
												}
											}
										}
									}
								}
								goto IL_067e;
							}
							break;
							IL_04de:
							obj11++;
							object obj32 = obj11;
							// not recovered: Unmanaged memory load: [v235 @ X9_v9+18]
							if ((nint)obj32 < 0)
							{
								continue;
							}
							goto IL_0510;
						}
						goto IL_068c;
					}
				}
			}
		}
		goto IL_067e;
		IL_0510:
		float num11 = _4;
		// not recovered: Unmanaged memory load: [A1E01C]
		float num12 = num11 + 0f;
		float num13 = num12 * 0.5f;
		float num14 = num13;
		// not recovered: Unmanaged memory load: [A1DBD0]
		float num15 = num14 + 0f;
		float num16 = num15 * -0.5f;
		string _13 = _0024heeIMv._0024GSIWlx(375);
		_0024bRKHXS obj33 = _0024mdMezj(_1, (Vector3)num16, (Vector2)num13, _13, '<');
		float num17 = num15 * 0.5f;
		string _14 = _0024heeIMv._0024GSIWlx(376);
		_0024bRKHXS obj34 = _0024mdMezj(_1, (Vector3)num17, (Vector2)num13, _14, '>');
		if (obj34 != null)
		{
			object obj35 = obj3;
			// not recovered: Unmanaged memory load: [v644 @ X8_v17+98]
			object obj36 = 0;
			// not recovered: Unmanaged memory load: [v330 @ X8_v18+58]
			obj34._0024KrIhEK = (Color)0;
			if (obj2 != null)
			{
				GameObject gameObject2 = ((Component)obj2).gameObject;
				if ((object)gameObject2 != null)
				{
					gameObject2.SetActive(value: false);
					return;
				}
			}
		}
		goto IL_067e;
		IL_068c:
		throw new IndexOutOfRangeException();
		IL_067e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_068c;
	}

	[Token(Token = "0x60005F4")]
	[Address(RVA = "0x1ACFA2C", Offset = "0x1ACBA2C", Length = "0x154")]
	private _0024bRKHXS _0024mdMezj(GameMenu _1, Vector3 _2, Vector2 _3, string _4, char _5)
	{
		Transform _6 = _0024zuEXlq;
		// not recovered: Unmanaged memory load: [A1D880]
		_0024bRKHXS obj = _0024fBaelb(_1, _6, _2, _3, 0f, TextAlignmentOptions.Center);
		if (obj != null)
		{
			TextMeshPro textMeshPro = obj._0024gzKoHw;
			if ((object)obj._0024gzKoHw != null)
			{
				nint num = (nint)textMeshPro;
				// not recovered: Indirect call: [v95 @ X8_v6 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				obj._0024GSIWlx = _5;
				obj._0024QXIfoi = true;
				List<System.__Canon> list = (List<System.__Canon>)(object)_0024iVngEM;
				if (_0024iVngEM != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag = list._size < items.Length;
						object obj2 = !flag;
						if (obj2 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag2 = list._size < items.Length;
							object obj3 = !flag2;
							if (obj3 != null)
							{
								goto IL_01bb;
							}
							object obj4 = list._items + list._size;
							object obj5 = obj4 + 32;
							obj5 = obj;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)_0024iVngEM).AddWithResize((System.__Canon)(object)obj);
						}
						return obj;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01bb;
		IL_01bb:
		return (_0024bRKHXS)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60005F5")]
	[Address(RVA = "0x1ACEB44", Offset = "0x1ACAB44", Length = "0x158")]
	private void _0024TRBqlv(GameMenu _1, Transform _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object _4 = 0;
		string _5 = _0024heeIMv._0024GSIWlx(377);
		// not recovered: Unmanaged memory load: [A1DA2C]
		Transform _6 = _0024cYZzeC(_1, _2, _5, 1, _3, 0f, out var _);
		// not recovered: Unmanaged memory load: [A1DA2C]
		_0024bRKHXS obj = _0024pfEITz(_1, _6, 0f, 0, 0f, (string)_4, 'A', _8: false, _0024SjkiIv);
		object obj2 = this + 232;
		obj2 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1DA2C]
		_0024bRKHXS obj3 = _0024pfEITz(_1, _6, 0f, 1, 0f, (string)_4, 'G', _8: false, _0024SjkiIv);
		object obj4 = this + 224;
		obj4 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60005F6")]
	[Address(RVA = "0x1ACEF24", Offset = "0x1ACAF24", Length = "0x260")]
	private void _0024nzUpwQ(GameMenu _1, Transform _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CDA380]
		object obj = 0;
		string _4 = _0024heeIMv._0024GSIWlx(378);
		// not recovered: Unmanaged memory load: [A1DA2C]
		Transform transform = _0024cYZzeC(_1, _2, _4, -1, _3, 0f, out var _);
		object obj2 = this + 200;
		obj2 = transform;
		// not recovered: Method not found @1833880
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj;
			bool flag = obj3 == null;
			object obj6 = !flag;
			if (obj6 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v187 @ X0_v26+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v190 @ X8_v10+38]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v190 @ X8_v10+38]
			if ((nint)0 != 0)
			{
				object obj9 = obj4;
				// not recovered: Unmanaged memory load: [v191 @ X8_v11+18]
				if ((nint)obj9 >= 0)
				{
					return;
				}
				object obj10 = obj4 >> 1;
				object obj11 = obj4 & 1;
				double num = (double)obj10 + 0.5;
				double num2 = (double)obj11 + -0.5;
				double num3 = num;
				// not recovered: Unmanaged memory load: [A1DD44]
				double num4 = num3 * 0.0;
				// not recovered: Unmanaged memory load: [A1D8B8]
				Vector3 _6 = (Vector3)(num2 * 0);
				double num5 = num4;
				// not recovered: Unmanaged memory load: [A1DC4C]
				double num6 = num5 + 0.0;
				Transform _7 = _0024YgbGzD;
				// not recovered: Unmanaged memory load: [A1D8A0]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [A1DDC8]
				_0024bRKHXS obj12 = _0024fBaelb(_1, _7, _6, (Vector2)num7, 0f, TextAlignmentOptions.Center);
				if (obj12 != null)
				{
					char c = (char)(obj4 + 53);
					object obj13 = obj;
					obj12._0024yYdhGb = true;
					obj12._0024GSIWlx = c;
					// not recovered: Unmanaged memory load: [v221 @ X9_v6+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v239 @ X8_v18+68]
					obj12._0024KrIhEK = (Color)0;
					List<System.__Canon> list = (List<System.__Canon>)(object)_0024dtZdCT;
					if (_0024dtZdCT != null)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items != null)
						{
							bool flag2 = list._size < items.Length;
							object obj15 = !flag2;
							if (obj15 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag3 = list._size < items.Length;
								object obj16 = !flag3;
								if (obj16 != null)
								{
									break;
								}
								object obj17 = list._items + list._size;
								object obj18 = obj17 + 32;
								obj18 = obj12;
								// not recovered: Method not found @1833880
							}
							else
							{
								((List<System.__Canon>)(object)_0024dtZdCT).AddWithResize((System.__Canon)(object)obj12);
							}
							obj4++;
							continue;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x1ACE5E0", Offset = "0x1ACA5E0", Length = "0x2CC")]
	private _0024bRKHXS _0024fBaelb(GameMenu _1, Transform _2, Vector3 _3, Vector2 _4, float _5, TextAlignmentOptions _6)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(379);
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CDA3B8]
				object obj2 = 0;
				transform.SetParent(_2, worldPositionStays: false);
				transform.localPosition = _3;
				_0024bRKHXS obj3 = new _0024bRKHXS();
				if (obj3 != null)
				{
					object obj4 = obj3 + 16;
					obj4 = transform;
					// not recovered: Method not found @1833880
					object obj5 = this + 264;
					if ((object)_1 != null)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v303 @ X8_v10+98]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [3CD4A78]
						object _7 = 0;
						Renderer renderer = _1._0024lyNrIz(transform, (Vector3)obj8, _4, 0f);
						object obj9 = obj3 + 32;
						obj9 = renderer;
						// not recovered: Method not found @1833880
						string _8 = _0024heeIMv._0024GSIWlx(308);
						// not recovered: Unmanaged memory load: [A1D8E8]
						Vector2 _9 = _4 + 0;
						TextMeshPro textMeshPro = _1._0024BpZxtD(transform, _8, (string)_7, (Vector3)0, _9, _5, _1.textColor, _6);
						object obj10 = obj3 + 40;
						obj10 = textMeshPro;
						// not recovered: Method not found @1833880
						List<System.__Canon> list = (List<System.__Canon>)(object)_0024SOoSLI;
						if (_0024SOoSLI != null)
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
									if (obj12 != null)
									{
										goto IL_0374;
									}
									object obj13 = list._items + list._size;
									object obj14 = obj13 + 32;
									obj14 = obj3;
									// not recovered: Method not found @1833880
								}
								else
								{
									((List<System.__Canon>)(object)_0024SOoSLI).AddWithResize((System.__Canon)(object)obj3);
								}
								return obj3;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0374;
		IL_0374:
		return (_0024bRKHXS)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60005F8")]
	[Address(RVA = "0x1ACF644", Offset = "0x1ACB644", Length = "0xCC")]
	private void _0024YggZrO(Renderer _1, Color _2)
	{
		_1.GetPropertyBlock(_0024dYUWEk);
		string text = _0024heeIMv._0024GSIWlx(311);
		_0024dYUWEk.SetColor(text, _2);
		_1.SetPropertyBlock(_0024dYUWEk);
	}

	[Token(Token = "0x60005F9")]
	[Address(RVA = "0x1ACFB80", Offset = "0x1ACBB80", Length = "0x64")]
	private static void _0024rZQRfi(TextMeshPro _1, string _2)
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

	[Token(Token = "0x60005FA")]
	[Address(RVA = "0x1ACFBE4", Offset = "0x1ACBBE4", Length = "0x6C")]
	private static void _0024WgleKw(Transform _1, bool _2)
	{
		GameObject gameObject = _1.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (activeSelf != _2)
		{
			GameObject gameObject2 = _1.gameObject;
			gameObject2.SetActive(_2);
		}
	}

	[Token(Token = "0x60005FB")]
	[Address(RVA = "0x1ACFC50", Offset = "0x1ACBC50", Length = "0x7C")]
	private static string _0024UKbGWK(string _1, bool _2)
	{
		bool flag = !_2;
		object obj = !flag;
		object obj2 = ~obj;
		int _3 = ((obj2 != null) ? 380 : (380 + 1));
		string text = _0024heeIMv._0024GSIWlx(_3);
		return _1 + text;
	}

	[Token(Token = "0x60005FC")]
	[Address(RVA = "0x1ACFCCC", Offset = "0x1ACBCCC", Length = "0x134")]
	private void _0024qIqkxK(params _0024tFhRdz[] _1)
	{
		List<System.__Canon> list = default;
		if (_1 != null)
		{
			object obj = 0;
			object obj2 = 0;
			object obj3 = 1;
			while (true)
			{
				list = (List<System.__Canon>)(object)_0024WhXQAR;
				if (_0024WhXQAR == null)
				{
					break;
				}
				int index = obj2 | _0024ukFmpP;
				System.__Canon _2 = ((List<System.__Canon>)(object)_0024WhXQAR)[index];
				bool flag = _1.Length != 2;
				_0024tFhRdz _3 = (_0024tFhRdz)0;
				if (!flag)
				{
					bool flag2 = (nint)obj2 < _1.Length;
					object obj4 = !flag2;
					if (obj4 != null)
					{
						throw new IndexOutOfRangeException();
					}
					object obj5 = (object)_1 + obj2;
					// not recovered: Unmanaged memory load: [v234 @ X8_v16+20]
					_3 = (_0024tFhRdz)0;
				}
				bool flag3 = obj == null;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					obj = 1;
				}
				_0024bCBIFm((_0024bRKHXS)(object)_2, _3);
				object obj7 = obj3 & 1;
				bool flag4 = obj7 == null;
				object obj8 = !flag4;
				obj2 = 1;
				obj3 = 0;
				if (obj8 == null)
				{
					if (_0024VHWBKC == null)
					{
						break;
					}
					System.__Canon _4 = ((List<System.__Canon>)(object)_0024VHWBKC)[_0024ukFmpP];
					bool flag5 = _1.Length != 1;
					_0024tFhRdz _5 = (_0024tFhRdz)0;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [_1 @ X1 ($tFhRdz[])+20]
						_5 = (_0024tFhRdz)0;
					}
					_0024bCBIFm((_0024bRKHXS)(object)_4, _5);
					int num = _0024ukFmpP + 1;
					_0024ukFmpP = num;
					return;
				}
			}
		}
		throw list;
	}

	[Token(Token = "0x60005FD")]
	[Address(RVA = "0x1ACFE00", Offset = "0x1ACBE00", Length = "0x98")]
	private static void _0024bCBIFm(_0024bRKHXS _1, _0024tFhRdz _2)
	{
		bool flag = _2 == (_0024tFhRdz)(object)0;
		bool _3 = !flag;
		_0024WgleKw(_1._0024SLVsOz, _3);
		if (_2 != (_0024tFhRdz)(object)0)
		{
			_0024rZQRfi(_1._0024gzKoHw, (string)_2);
			nint num = default;
			object obj = num >> 16;
			bool flag2 = (byte)(obj & 1) != 0;
			_1._0024GSIWlx = (char)num;
			_1._0024yYdhGb = flag2;
		}
	}

	[Token(Token = "0x60005FE")]
	[Address(RVA = "0x1ACC684", Offset = "0x1AC8684", Length = "0x1760")]
	private unsafe void _0024eNwMRL(SessionRules _1)
	{
		// not recovered: Unmanaged memory load: [3CDA380]
		string text = (string)0;
		int num = (int)(_1._0024isYYhB & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		string text3;
		int num2 = default;
		if (obj == null)
		{
			string text2 = num2.ToString();
			num2 = _1._0024isYYhB;
			text3 = text2;
		}
		else
		{
			string text4 = _0024heeIMv._0024GSIWlx(382);
			num2 = 0;
			text3 = text4;
		}
		string text5 = _0024heeIMv._0024GSIWlx(383);
		string _2 = text3 + text5;
		_0024rZQRfi(_0024GYWjAC, _2);
		System.__Canon _Canon = ((List<System.__Canon>)(object)_0024MZuinI)[0];
		string _3 = _0024heeIMv._0024GSIWlx(384);
		// not recovered: Unmanaged memory load: [v719 @ X0_v13 (System.__Canon)+28]
		_0024rZQRfi((TextMeshPro)0, _3);
		System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024MZuinI)[1];
		int num3 = _1._0024FWzkhM;
		string _4;
		if (num3 > 0)
		{
			string text6 = _0024heeIMv._0024GSIWlx(386);
			int num4 = _1._0024FWzkhM;
			string text7 = num2.ToString();
			_4 = text6 + text7;
			num2 = num4;
		}
		else
		{
			_4 = _0024heeIMv._0024GSIWlx(385);
		}
		// not recovered: Unmanaged memory load: [v721 @ X0_v18 (System.__Canon)+28]
		_0024rZQRfi((TextMeshPro)0, _4);
		System.__Canon _Canon3 = ((List<System.__Canon>)(object)_0024MZuinI)[2];
		string _5 = _0024heeIMv._0024GSIWlx(387);
		// not recovered: Unmanaged memory load: [v723 @ X0_v24 (System.__Canon)+28]
		_0024rZQRfi((TextMeshPro)0, _5);
		System.__Canon _Canon4 = ((List<System.__Canon>)(object)_0024MZuinI)[3];
		int num5 = _1._0024GIXhmU;
		string _6;
		string text10;
		if (num5 > 0)
		{
			string text8 = _0024heeIMv._0024GSIWlx(389);
			int num6 = _1._0024GIXhmU;
			string text9 = num2.ToString();
			_6 = text8 + text9;
			text10 = null;
			num2 = num6;
		}
		else
		{
			_6 = _0024heeIMv._0024GSIWlx(388);
			text10 = null;
		}
		// not recovered: Unmanaged memory load: [v725 @ X0_v29 (System.__Canon)+28]
		_0024rZQRfi((TextMeshPro)0, _6);
		List<System.__Canon> list = (List<System.__Canon>)(object)_0024wooekr;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA398]
		int num7 = 0;
		int num8 = 0;
		string[] array = default;
		double num15 = default;
		object obj20 = default;
		OutOfMemoryException ex2 = default;
		object obj21 = default;
		_0024tFhRdz obj23 = default;
		string[] array2 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		string text37 = default;
		int num28 = default;
		int num29 = default;
		string text17 = default;
		_0024tFhRdz[] array3 = default;
		SessionRules sessionRules2 = default;
		SessionRules sessionRules3 = default;
		SessionRules sessionRules4 = default;
		string text48 = default;
		SessionRules sessionRules6 = default;
		_0024tFhRdz[] array4 = default;
		_0024tFhRdz[] _32 = default;
		_0024tFhRdz[] _33 = default;
		_0024tFhRdz[] _34 = default;
		_0024tFhRdz[] _35 = default;
		string text52 = default;
		_0024tFhRdz[] array5 = default;
		_0024tFhRdz[] _36 = default;
		_0024tFhRdz[] _38 = default;
		_0024tFhRdz[] _41 = default;
		_0024tFhRdz[] array6 = default;
		_0024tFhRdz[] array7 = default;
		SessionRules sessionRules7 = default;
		while (true)
		{
			List<System.__Canon>.Enumerator enumerator;
			SessionRules sessionRules;
			int num12;
			string _8;
			if (num8 < list._size)
			{
				List<SessionRules._0024HMoClb> listed = _1.Listed;
				System.__Canon _Canon5 = list[num8];
				object obj3 = num8 - listed._size;
				bool flag2 = (nint)obj3 < 0;
				int num9 = num8 ^ listed._size;
				int num10 = num8 ^ obj3;
				int num11 = num9 & num10;
				bool flag3 = num11 < 0;
				bool flag4 = flag2 == flag3;
				bool _7 = !flag4;
				// not recovered: Unmanaged memory load: [v728 @ X0_v432 (System.__Canon)+10]
				_0024WgleKw((Transform)0, _7);
				bool flag5 = num8 >= listed._size;
				text10 = null;
				if (flag5)
				{
					goto IL_07b8;
				}
				System.__Canon _Canon6 = ((List<System.__Canon>)(object)_1.Listed)[num8];
				System.__Canon _Canon7 = ((List<System.__Canon>)(object)_0024wooekr)[num8];
				// not recovered: Unmanaged memory load: [v731 @ X0_v439 (System.__Canon)+28]
				_8 = (string)0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool flag6 = array.Length == 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text10 = null;
				num12 = 5;
				sessionRules = _1;
				if (!flag6)
				{
					string text11 = (string)(array + 32);
					// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+20]
					text11 = (string)0;
					// not recovered: Method not found @1833880
					string text12 = _0024heeIMv._0024GSIWlx(390);
					// not recovered: Unmanaged memory load: [v2741 @ X26_v23 (System.String)-8]
					object obj4 = 0 & 0xFFFFFFFEL;
					bool flag7 = obj4 == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					text10 = null;
					num12 = 0;
					sessionRules = _1;
					if (!flag7)
					{
						text11 = (string)(array + 40);
						text11 = text12;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v2741 @ X26_v23 (System.String)-10]
						bool flag8 = (nint)0 < (nint)2;
						object obj5 = !flag8;
						// not recovered: Unmanaged memory load: [v2741 @ X26_v23 (System.String)-10]
						object obj6 = -2;
						bool flag9 = obj6 == null;
						object obj7 = ~obj5;
						object obj8 = obj7 | flag9;
						enumerator = (List<System.__Canon>.Enumerator)0;
						text10 = null;
						num12 = (int)text12;
						sessionRules = _1;
						if (obj8 == null)
						{
							text11 = (string)(array + 48);
							// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+28]
							text11 = (string)0;
							// not recovered: Method not found @1833880
							string text13 = _0024heeIMv._0024GSIWlx(310);
							// not recovered: Unmanaged memory load: [v2741 @ X26_v23 (System.String)-18]
							object obj9 = 0 & 0xFFFFFFFCL;
							bool flag10 = obj9 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							text10 = null;
							num12 = 0;
							sessionRules = _1;
							if (!flag10)
							{
								object obj10 = array + 56;
								obj10 = text13;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+38]
								object obj11 = 0;
								// not recovered: Unmanaged memory load: [v850 @ X8_v219+10]
								if ((nint)0 > (nint)0)
								{
									string text14 = _0024heeIMv._0024GSIWlx(391);
									// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+38]
									text11 = (string)0;
									string text15 = _0024heeIMv._0024GSIWlx(310);
									// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+38]
									string text16 = text14 + (string)0 + text15;
									text17 = null;
									string text18 = text14;
									text10 = text15;
									num12 = (int)text16;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD4A78]
									object obj12 = 0;
									num12 = (int)obj12;
									text10 = null;
								}
								bool flag11 = array.Length < 4;
								object obj13 = !flag11;
								object obj14 = array.Length - 4;
								bool flag12 = obj14 == null;
								object obj15 = ~obj13;
								object obj16 = obj15 | flag12;
								enumerator = (List<System.__Canon>.Enumerator)0;
								sessionRules = _1;
								if (obj16 == null)
								{
									object obj17 = array + 64;
									obj17 = num12;
									// not recovered: Method not found @1833880
									string _9 = string.Concat(array);
									_0024rZQRfi((TextMeshPro)(object)_8, _9);
									System.__Canon _Canon8 = ((List<System.__Canon>)(object)_0024wooekr)[num8];
									// not recovered: Unmanaged memory load: [v735 @ X0_v463 (System.__Canon)+30]
									nint num13 = 0;
									// not recovered: Unmanaged memory load: [v730 @ X0_v437 (System.__Canon)+30]
									_0024rZQRfi((TextMeshPro)num13, (string)0);
									text10 = null;
									goto IL_07b8;
								}
							}
						}
					}
				}
				goto IL_2aaa;
			}
			_0024WgleKw(_0024zuEXlq, _1._0024SehLLw);
			string text19 = _1._0024TeAxne;
			string text20;
			string text21;
			float num14;
			if (text19._stringLength > 0)
			{
				text20 = _0024heeIMv._0024GSIWlx(393);
				float time = Time.time;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num14 = time - (float)num15;
				if (num14 < 0f)
				{
					goto IL_0909;
				}
				bool flag13 = (double)num14 > 1.0;
				double num16 = 1.0;
				if (!flag13)
				{
					bool flag14 = !((double)num14 < 0.5);
					num15 = 0.5;
					num16 = 0.5;
					if (!flag14)
					{
						goto IL_0909;
					}
				}
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj18 = 0;
				text21 = (string)obj18;
				num15 = num16;
				goto IL_2ccc;
			}
			string _10 = _0024heeIMv._0024GSIWlx(392);
			goto IL_095c;
			IL_33d6:
			// not recovered: Method not found @1833880
			string text22;
			text10 = text22;
			_0024tFhRdz[] _11 = (_0024tFhRdz[])(object)sessionRules;
			goto IL_2a08;
			IL_2aea:
			// not recovered: Method not found @186C100
			string text23;
			object obj19;
			OutOfMemoryException ex;
			if (num12 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				text23 = (string)1;
				obj19 = obj20;
			}
			else
			{
				bool flag15 = num12 != 1;
				ex = ex2;
				if (flag15)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj19 = obj21;
				// not recovered: Method not found @3AE3D80
				obj20 = obj21;
			}
			// not recovered: Method not found @277284C
			bool flag16 = obj19 == null;
			object obj22 = !flag16;
			object obj24;
			NullReferenceException ex3;
			if (obj22 == null)
			{
				num12 = 0;
				ex3 = (NullReferenceException)obj23;
				obj24 = 0;
				goto IL_3329;
			}
			OutOfMemoryException ex4 = new OutOfMemoryException();
			num12 = 0;
			ex = ex4;
			break;
			IL_2ac0:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_2ace;
			IL_2a08:
			_0024qIqkxK(_11);
			goto IL_2a17;
			IL_0a90:
			int _12 = 396;
			goto IL_2d4d;
			IL_2a17:
			List<_0024bRKHXS> list2 = _0024VHWBKC;
			// not recovered: Unmanaged memory load: [3CDA390]
			object obj25 = 0;
			object obj30;
			do
			{
				if (_0024ukFmpP < list2._size)
				{
					object obj26 = obj25;
					// not recovered: Unmanaged memory load: [v884 @ X20_v13+38]
					object obj27 = 0;
					// not recovered: Unmanaged memory load: [v884 @ X20_v13+38]
					bool flag17 = (nint)0 == 0;
					object obj28 = !flag17;
					if (obj28 == null)
					{
						throw new ArgumentNullException();
					}
					object obj29 = obj27;
					// not recovered: Unmanaged memory load: [v2638 @ X0_v71+98]
					object _13 = 0;
					_0024qIqkxK((_0024tFhRdz[])_13);
					list2 = _0024VHWBKC;
					bool flag18 = _0024VHWBKC == null;
					obj30 = !flag18;
					continue;
				}
				return;
			}
			while (obj30 != null);
			goto IL_2a9e;
			IL_0aba:
			string _14;
			_0024rZQRfi(_0024psRdDz, _14);
			_0024bRKHXS obj31 = _0024iKffBU;
			int num17 = _1._0024lcpame;
			object obj32 = num17 - 1;
			bool flag19 = (nint)obj32 < 0;
			bool flag20 = obj32 == null;
			int num18 = num17 ^ 1;
			int num19 = num17 ^ obj32;
			int num20 = num18 & num19;
			bool flag21 = num20 < 0;
			bool flag22 = flag19 == flag21;
			object obj33 = !flag20;
			bool _15 = (byte)((flag22 & obj33) ? 1 : 0) != 0;
			_0024WgleKw(obj31._0024SLVsOz, _15);
			_0024bRKHXS obj34 = _0024iKffBU;
			num8 = (int)obj34._0024gzKoHw;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string text24 = _0024heeIMv._0024GSIWlx(400);
			bool flag23 = array2.Length == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num12 = 0;
			sessionRules = _1;
			if (!flag23)
			{
				_8 = (string)(array2 + 32);
				_8 = text24;
				// not recovered: Method not found @1833880
				int num21 = _1._0024annIjO + 1;
				string text25 = num2.ToString();
				// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-8]
				object obj35 = 0 & 0xFFFFFFFEL;
				bool flag24 = obj35 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num2 = num21;
				num12 = 0;
				sessionRules = _1;
				if (!flag24)
				{
					_8 = (string)(array2 + 40);
					_8 = text25;
					// not recovered: Method not found @1833880
					string text26 = _0024heeIMv._0024GSIWlx(401);
					// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-10]
					bool flag25 = (nint)0 < (nint)2;
					object obj36 = !flag25;
					// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-10]
					object obj37 = -2;
					bool flag26 = obj37 == null;
					object obj38 = ~obj36;
					object obj39 = obj38 | flag26;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num2 = num21;
					num12 = 0;
					sessionRules = _1;
					if (obj39 == null)
					{
						_8 = (string)(array2 + 48);
						_8 = text26;
						// not recovered: Method not found @1833880
						int num22 = _1._0024lcpame;
						string text27 = num2.ToString();
						// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-18]
						object obj40 = 0 & 0xFFFFFFFCL;
						bool flag27 = obj40 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						num2 = num22;
						num12 = 0;
						sessionRules = _1;
						if (!flag27)
						{
							_8 = (string)(array2 + 56);
							_8 = text27;
							// not recovered: Method not found @1833880
							string text28 = _0024heeIMv._0024GSIWlx(402);
							// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-20]
							bool flag28 = (nint)0 < (nint)4;
							object obj41 = !flag28;
							// not recovered: Unmanaged memory load: [v251 @ X24_v5 (System.String)-20]
							object obj42 = -4;
							bool flag29 = obj42 == null;
							object obj43 = ~obj41;
							object obj44 = obj43 | flag29;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num2 = num22;
							num12 = 0;
							sessionRules = _1;
							if (obj44 == null)
							{
								object obj45 = array2 + 64;
								obj45 = text28;
								// not recovered: Method not found @1833880
								string _16 = string.Concat(array2);
								_0024rZQRfi(obj34._0024gzKoHw, _16);
								int num23 = _1._0024nlBMfZ;
								int num24 = (int)(num23 & 0x80000000L);
								bool flag30 = num24 == 0;
								object obj46 = !flag30;
								int num25;
								string _19;
								TextMeshPro _18;
								if (obj46 == null)
								{
									System.__Canon _Canon9 = ((List<System.__Canon>)(object)_1.Listed)[num23];
									// not recovered: Unmanaged memory load: [v744 @ X0_v408 (System.__Canon)+18]
									num25 = 0;
									string text29 = _1._0024cXcAKT();
									System.__Canon _Canon10 = ((List<System.__Canon>)(object)_1.Listed)[num23];
									TextMeshPro _17 = _0024nCkemR;
									// not recovered: Unmanaged memory load: [v746 @ X0_v412 (System.__Canon)+20]
									_0024rZQRfi(_17, (string)0);
									_18 = _0024XSplrk;
									_19 = text29;
									text10 = null;
								}
								else
								{
									string text30 = _1._0024cXcAKT();
									bool flag31 = text30._stringLength == 0;
									obj33 = !flag31;
									bool flag32 = text30._stringLength > 0;
									string _20 = text30;
									if (!flag32)
									{
										bool flag33 = !_1._0024SehLLw;
										object obj47 = !flag33;
										int _21 = (((int)(~obj47) != 0) ? 403 : (403 + 1));
										string text31 = _0024heeIMv._0024GSIWlx(_21);
										_20 = text31;
									}
									_0024rZQRfi(_0024nCkemR, _20);
									_18 = _0024XSplrk;
									if (text30._stringLength > 0)
									{
										// not recovered: Unmanaged memory load: [3CD4A78]
										object obj48 = 0;
										_19 = (string)obj48;
									}
									else
									{
										string text32 = _0024BbpzJf(_1._0024VPdItf);
										_19 = text32;
									}
									num25 = 0;
								}
								_0024rZQRfi(_18, _19);
								List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024jdxzXv;
								_8 = null;
								while ((nint)_8 < list3._size)
								{
									System.__Canon _Canon11 = list3[(int)_8];
									// not recovered: Unmanaged memory load: [v749 @ X0_v386 (System.__Canon)+28]
									_18 = (TextMeshPro)0;
									char c = _1._0024WGppCI;
									System.__Canon _Canon12 = ((List<System.__Canon>)(object)_0024jdxzXv)[(int)_8];
									// not recovered: Unmanaged memory load: [v751 @ X0_v390 (System.__Canon)+38]
									string _22;
									string text11;
									if ((nint)0 == (int)c)
									{
										string text33 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
										_22 = text33;
									}
									else
									{
										nint num26 = (nint)text;
										// not recovered: Unmanaged memory load: [v2801 @ X8_v195 (Il2CppClass<System.String>)+98]
										object obj49 = 0;
										object obj50 = obj49;
										string text34 = _8;
										// not recovered: Unmanaged memory load: [v863 @ X8_v197+18]
										bool flag34 = (nint)text34 < 0;
										object obj51 = !flag34;
										enumerator = (List<System.__Canon>.Enumerator)0;
										text11 = (string)c;
										text10 = null;
										num2 = num22;
										num12 = (int)_8;
										num8 = num25;
										sessionRules = _1;
										if (obj51 != null)
										{
											goto IL_2aaa;
										}
										object obj52 = obj50 + _8;
										// not recovered: Unmanaged memory load: [v2836 @ X8_v198+20]
										_22 = (string)0;
									}
									_0024rZQRfi(_18, _22);
									list3 = (List<System.__Canon>)(object)_0024jdxzXv;
									_8++;
									bool flag35 = _0024jdxzXv == null;
									object obj53 = !flag35;
									text11 = (string)c;
									text10 = null;
									if (obj53 != null)
									{
										continue;
									}
									goto IL_2a9e;
								}
								List<System.__Canon> list4 = (List<System.__Canon>)(object)_0024dtZdCT;
								_8 = null;
								while ((nint)_8 < list4._size)
								{
									System.__Canon _Canon13 = list4[(int)_8];
									// not recovered: Unmanaged memory load: [v754 @ X0_v376 (System.__Canon)+28]
									_18 = (TextMeshPro)0;
									char c2 = _1._0024WGppCI;
									System.__Canon _Canon14 = ((List<System.__Canon>)(object)_0024dtZdCT)[(int)_8];
									// not recovered: Unmanaged memory load: [v756 @ X0_v380 (System.__Canon)+38]
									string _23;
									string text11;
									if ((nint)0 == (int)c2)
									{
										string text35 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
										_23 = text35;
									}
									else
									{
										nint num27 = (nint)text;
										// not recovered: Unmanaged memory load: [v2849 @ X8_v188 (Il2CppClass<System.String>)+98]
										object obj54 = 0;
										// not recovered: Unmanaged memory load: [v2850 @ X8_v189+38]
										object obj55 = 0;
										string text36 = _8;
										// not recovered: Unmanaged memory load: [v867 @ X8_v190+18]
										bool flag36 = (nint)text36 < 0;
										object obj56 = !flag36;
										enumerator = (List<System.__Canon>.Enumerator)0;
										text11 = (string)c2;
										text10 = null;
										num2 = num22;
										num12 = (int)_8;
										num8 = num25;
										sessionRules = _1;
										if (obj56 != null)
										{
											goto IL_2aaa;
										}
										object obj57 = obj55 + _8;
										// not recovered: Unmanaged memory load: [v2879 @ X8_v191+20]
										_23 = (string)0;
									}
									_0024rZQRfi(_18, _23);
									list4 = (List<System.__Canon>)(object)_0024dtZdCT;
									_8++;
									bool flag37 = _0024dtZdCT == null;
									object obj58 = !flag37;
									text11 = (string)c2;
									text10 = null;
									if (obj58 != null)
									{
										continue;
									}
									goto IL_2a9e;
								}
								List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024CdcuLA).GetEnumerator();
								num14 = (float)enumerator3;
								string text18 = null;
								object obj59 = 0;
								while (enumerator.MoveNext())
								{
									bool flag38 = text37 == null;
									text23 = null;
									enumerator = enumerator3;
									obj20 = 0;
									obj23 = (_0024tFhRdz)(&enumerator);
									num28 = num23;
									num29 = num25;
									_8 = text37;
									num2 = num22;
									num12 = 0;
									num8 = 88;
									sessionRules = _1;
									if (flag38)
									{
										goto IL_2ac0;
									}
									nint num30 = (nint)text;
									text10 = (string)((int*)num7)->m_value;
									// not recovered: Unmanaged memory load: [v2840 @ X8_v121 (Il2CppClass<System.String>)+98]
									object obj60 = 0;
									// not recovered: Unmanaged memory load: [v2778 @ X8_v122+20]
									nint num31 = 0;
									// not recovered: Unmanaged memory load: [v1418 @ stack_-B0_v11 (System.String)+38]
									int num32 = Array.IndexOf((char[])num31, '\0');
									bool flag39 = num32 < 2;
									_8 = text37;
									if (flag39)
									{
										continue;
									}
									bool flag40 = num32 == 6;
									_8 = text37;
									if (flag40)
									{
										continue;
									}
									if (num32 == 5)
									{
										nint num33 = (nint)text;
										// not recovered: Unmanaged memory load: [v2898 @ X8_v179 (Il2CppClass<System.String>)+98]
										object obj61 = (nint)0 + (nint)88;
										// not recovered: Unmanaged memory load: [v2898 @ X8_v179 (Il2CppClass<System.String>)+98]
										object obj62 = (nint)0 + (nint)72;
										if (_1._0024VPdItf == SessionRules.Tab.Look)
										{
											obj62 = obj61;
										}
										num14 = (float)obj62;
										goto IL_3395;
									}
									object obj63 = num32 - 6;
									bool flag41 = obj63 == null;
									obj33 = !flag41;
									object obj67;
									bool flag44;
									if (num32 <= 6)
									{
										if (num32 != 2)
										{
											if (num32 != 3)
											{
												goto IL_1608;
											}
											// not recovered: Unmanaged memory load: [3CD4908]
											object obj64 = 0;
											object obj65 = obj64;
											// not recovered: Unmanaged memory load: [v3066 @ X8_v175+98]
											object obj66 = 0;
											// not recovered: Unmanaged memory load: [v3067 @ X8_v176+8]
											obj67 = 0;
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CD4908]
											object obj68 = 0;
											object obj69 = obj68;
											// not recovered: Unmanaged memory load: [v3032 @ X8_v166+98]
											object obj70 = 0;
											// not recovered: Unmanaged memory load: [v3033 @ X8_v167+9]
											obj67 = 0;
										}
									}
									else
									{
										if (num32 == 7)
										{
											bool flag42 = obj59 == null;
											object obj71 = !flag42;
											if (obj71 == null)
											{
												obj59 = 1;
											}
											bool flag43 = _0024lVcnGK._0024TuhcKq;
											flag44 = flag43;
											goto IL_303c;
										}
										if (num32 != 8)
										{
											goto IL_1608;
										}
										// not recovered: Unmanaged memory load: [3CD4908]
										object obj72 = 0;
										object obj73 = obj72;
										// not recovered: Unmanaged memory load: [v3125 @ X8_v157+98]
										object obj74 = 0;
										// not recovered: Unmanaged memory load: [v3126 @ X8_v158+A]
										obj67 = 0;
									}
									goto IL_3351;
									IL_303c:
									nint num34 = (nint)text;
									// not recovered: Unmanaged memory load: [v3144 @ X8_v126 (Il2CppClass<System.String>)+98]
									object obj75 = 0;
									// not recovered: Unmanaged memory load: [v3145 @ X8_v127+18]
									object obj76 = 0;
									// not recovered: Unmanaged memory load: [v3145 @ X8_v127+18]
									bool flag45 = (nint)0 == 0;
									text23 = null;
									enumerator = enumerator3;
									obj20 = 0;
									obj23 = (_0024tFhRdz)(&enumerator);
									num28 = num23;
									num29 = num25;
									string text11 = (string)flag44;
									_8 = text37;
									num2 = num22;
									// not recovered: Unmanaged memory load: [v1418 @ stack_-B0_v11 (System.String)+38]
									num12 = 0;
									num8 = 88;
									sessionRules = _1;
									if (flag45)
									{
										goto IL_2adc;
									}
									// not recovered: Unmanaged memory load: [v1784 @ X8_v128+18]
									bool flag46 = (nint)num32 < (nint)0;
									object obj77 = !flag46;
									text23 = null;
									enumerator = enumerator3;
									obj20 = 0;
									obj23 = (_0024tFhRdz)(&enumerator);
									num28 = num23;
									num29 = num25;
									text11 = (string)flag44;
									_8 = text37;
									num2 = num22;
									// not recovered: Unmanaged memory load: [v1418 @ stack_-B0_v11 (System.String)+38]
									num12 = 0;
									num8 = 88;
									sessionRules = _1;
									if (obj77 != null)
									{
										goto IL_2ace;
									}
									// not recovered: Unmanaged memory load: [v3145 @ X8_v127+18]
									object obj78 = (nint)0 + (nint)num32;
									// not recovered: Unmanaged memory load: [v3165 @ X8_v129+20]
									string _24 = _0024UKbGWK((string)0, flag44);
									// not recovered: Unmanaged memory load: [v1418 @ stack_-B0_v11 (System.String)+28]
									_0024rZQRfi((TextMeshPro)0, _24);
									nint num35 = (nint)text;
									bool flag47 = !flag44;
									object obj79 = !flag47;
									if ((int)(~obj79) == 0)
									{
										int num36 = 88;
									}
									else
									{
										int num36 = 72;
									}
									// not recovered: Unmanaged memory load: [v3180 @ X8_v130 (Il2CppClass<System.String>)+98]
									object obj80 = 0;
									// not recovered: Unmanaged memory load: [v3006 @ X8_v131+v3002 @ X9_v34 (System.Int32)]
									num14 = 0f;
									text11 = (string)flag44;
									goto IL_3395;
									IL_1608:
									bool flag48 = text18 == null;
									object obj81 = !flag48;
									if (obj81 == null)
									{
										text18 = (string)1;
									}
									// not recovered: Unmanaged memory load: [3CD5540]
									object obj82 = 0;
									object obj83 = obj82;
									// not recovered: Unmanaged memory load: [v3100 @ X0_v349+98]
									object obj84 = 0;
									// not recovered: Unmanaged memory load: [v3155 @ X8_v140+14]
									obj67 = 0;
									goto IL_3351;
									IL_3395:
									_8 = text37;
									continue;
									IL_3351:
									bool flag49 = obj67 == null;
									bool flag50 = !flag49;
									flag44 = flag50;
									goto IL_303c;
								}
								// not recovered: Method not found @277284C
								text23 = null;
								enumerator = enumerator3;
								obj20 = 0;
								obj23 = (_0024tFhRdz)(&enumerator);
								num28 = num23;
								num29 = num25;
								num2 = num22;
								num12 = 0;
								num8 = 88;
								ex3 = (NullReferenceException)(&enumerator);
								obj24 = 53;
								sessionRules = _1;
								goto IL_3329;
							}
						}
					}
				}
			}
			goto IL_2aaa;
			IL_31b3:
			_0024tFhRdz obj85;
			string _25;
			char _26;
			bool _27;
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)obj85, new _0024tFhRdz(_25, _26, _27));
			// not recovered: Method not found @15D59E8
			text10 = null;
			goto IL_2a08;
			IL_2d4d:
			_14 = _0024heeIMv._0024GSIWlx(_12);
			goto IL_0aba;
			IL_3277:
			object obj86 = sessionRules + 32;
			_0024tFhRdz obj87;
			obj86 = obj87;
			num14 = (float)obj87;
			bool flag51;
			text17 = (string)flag51;
			char c3;
			text22 = (string)c3;
			goto IL_33d6;
			IL_07b8:
			list = (List<System.__Canon>)(object)_0024wooekr;
			num8++;
			bool flag52 = _0024wooekr == null;
			object obj88 = !flag52;
			if (obj88 != null)
			{
				continue;
			}
			goto IL_2a9e;
			IL_318a:
			_0024tFhRdz obj89;
			string text38;
			System.Runtime.CompilerServices.Unsafe.Write((void*)(nint)obj89, new _0024tFhRdz(text38, c3));
			bool flag53 = ((MonoBehaviour)sessionRules).m_CancellationTokenSource == null;
			text37 = text23;
			object obj90 = 0;
			text17 = (string)1;
			text10 = (string)c3;
			num12 = (int)text38;
			if (flag53)
			{
				goto IL_2aaa;
			}
			obj90 = 0;
			obj87 = obj23;
			flag51 = true;
			goto IL_3277;
			IL_1dfa:
			int num37 = (int)(num28 & 0x80000000L);
			bool flag54 = num37 == 0;
			object obj91 = !flag54;
			if (obj91 == null)
			{
				bool flag55 = (byte)(~(_0024tPPVDI ? 1u : 0u)) != 0;
				object obj92 = !flag55;
				if (obj92 == null)
				{
					System.__Canon _Canon15 = ((List<System.__Canon>)(object)sessionRules.Listed)[num28];
					// not recovered: Unmanaged memory load: [v763 @ X0_v173 (System.__Canon)+41]
					bool flag56 = (nint)0 == 0;
					text10 = null;
					if (!flag56)
					{
						// not recovered: Unmanaged memory load: [3CDA3A0]
						object obj93 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						string text39 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
						object obj94 = 0;
						_26 = 'N';
						_25 = text39;
						obj85 = (_0024tFhRdz)(&obj23);
						_11 = array3;
						goto IL_31a5;
					}
				}
			}
			goto IL_2a17;
			IL_2aaa:
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			text23 = text37;
			goto IL_2ac0;
			IL_2adc:
			ex3 = new NullReferenceException();
			goto IL_2aea;
			IL_2ace:
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			goto IL_2adc;
			IL_0909:
			string text40 = _0024heeIMv._0024GSIWlx(394);
			text21 = text40;
			goto IL_2ccc;
			IL_2ccc:
			string text41 = _0024heeIMv._0024GSIWlx(395);
			_10 = text20 + _1._0024TeAxne + text21 + text41;
			obj90 = 0;
			text17 = text41;
			_8 = text20;
			text10 = text21;
			goto IL_095c;
			IL_2a9e:
			throw new NullReferenceException();
			IL_095c:
			_0024rZQRfi(_0024uiUpFs, _10);
			Transform _28 = _0024psRdDz.transform;
			List<SessionRules._0024HMoClb> listed2 = _1.Listed;
			bool _29;
			if (listed2._size != 0)
			{
				_29 = false;
			}
			else
			{
				bool flag57 = !_1._0024SehLLw;
				_29 = flag57;
			}
			_0024WgleKw(_28, _29);
			if (_1._0024VPdItf <= SessionRules.Tab.Reports)
			{
				if (_1._0024VPdItf != SessionRules.Tab.Players)
				{
					if (_1._0024VPdItf != SessionRules.Tab.Reports)
					{
						goto IL_0a90;
					}
					_12 = 398;
				}
				else
				{
					_12 = 399;
				}
			}
			else
			{
				if (_1._0024VPdItf != SessionRules.Tab.Bans)
				{
					if (_1._0024VPdItf != SessionRules.Tab.Look)
					{
						goto IL_0a90;
					}
					_14 = _1._0024JUAOow;
					goto IL_0aba;
				}
				_12 = 397;
			}
			goto IL_2d4d;
			IL_19f7:
			_0024bRKHXS obj95;
			string _30;
			_0024rZQRfi(obj95._0024gzKoHw, _30);
			_0024ukFmpP = 0;
			bool flag58 = sessionRules._0024PrXNTc;
			bool flag59 = !flag58;
			object obj96 = !flag59;
			int _31 = (((int)(~obj96) != 0) ? 409 : (409 + 1));
			string text42 = _0024heeIMv._0024GSIWlx(_31);
			string text43;
			if (num29 != 0)
			{
				Badge badge = _0024bBlagq._0024YSajSS((string)num29);
				_8 = (string)badge;
				text43 = null;
			}
			else
			{
				_8 = null;
				text43 = null;
			}
			bool flag60 = (byte)(~(_0024rUmryt ? 1u : 0u)) != 0;
			string text44 = _8;
			if (!flag60)
			{
				bool flag61 = sessionRules._0024upEjhp((string)num29);
				bool flag62 = !flag61;
				text10 = null;
				text43 = (string)num29;
				text44 = _8;
				if (!flag62)
				{
					Badge badge2 = sessionRules._0024Mzvdqy((string)num29);
					text10 = null;
					text43 = (string)num29;
					text44 = (string)badge2;
				}
			}
			object obj97 = sessionRules._0024VPdItf - 1;
			bool flag63 = obj97 == null;
			obj33 = !flag63;
			int num39;
			HashSet<string> hashSet;
			if (sessionRules._0024VPdItf <= SessionRules.Tab.Reports)
			{
				if (sessionRules._0024VPdItf != SessionRules.Tab.Players)
				{
					if (sessionRules._0024VPdItf != SessionRules.Tab.Reports)
					{
						goto IL_1efe;
					}
					// not recovered: Unmanaged memory load: [3CDA3A0]
					num8 = 0;
					if (~(_0024tPPVDI ? 1u : 0u) == 0)
					{
						// not recovered: Unknown call target operand: "SzArrayNew"
						obj20 = 0;
						obj23 = (_0024tFhRdz)0;
						c3 = 'F';
						text38 = text42;
						obj89 = (_0024tFhRdz)(&obj23);
						sessionRules = sessionRules2;
						goto IL_318a;
					}
					// not recovered: Unknown call target operand: "SzArrayNew"
					obj23 = new _0024tFhRdz(text42, 'F');
					bool flag64 = ((MonoBehaviour)sessionRules3).m_CancellationTokenSource == null;
					text37 = text23;
					obj20 = 0;
					obj23 = (_0024tFhRdz)0;
					obj90 = 0;
					text17 = (string)1;
					text10 = (string)70;
					num12 = (int)text42;
					sessionRules = sessionRules3;
					if (!flag64)
					{
						object obj98 = sessionRules3 + 32;
						obj98 = 0;
						// not recovered: Method not found @1833880
						string text45 = _0024heeIMv._0024GSIWlx(411);
						_0024tFhRdz obj99 = new _0024tFhRdz(text45, '\0');
						// not recovered: Unmanaged memory load: [v908 @ X21_v32-8]
						object obj100 = 0 & 0xFFFFFFFEL;
						bool flag65 = obj100 == null;
						obj99 = (_0024tFhRdz)0;
						text37 = text23;
						obj20 = 0;
						obj23 = (_0024tFhRdz)0;
						obj90 = 0;
						num14 = 0f;
						text17 = (string)1;
						text10 = (string)0;
						num12 = (int)text45;
						sessionRules = sessionRules3;
						if (!flag65)
						{
							object obj101 = sessionRules3 + 48;
							obj101 = 0;
							// not recovered: Method not found @1833880
							_0024qIqkxK((_0024tFhRdz[])(object)sessionRules3);
							// not recovered: Unknown call target operand: "SzArrayNew"
							string text46 = _0024heeIMv._0024GSIWlx(412);
							_0024tFhRdz obj102 = new _0024tFhRdz(text46, '#', _3: false);
							bool flag66 = ((MonoBehaviour)sessionRules4).m_CancellationTokenSource == null;
							obj102 = (_0024tFhRdz)0;
							obj99 = (_0024tFhRdz)0;
							text37 = text23;
							obj20 = 0;
							obj23 = (_0024tFhRdz)0;
							obj90 = 0;
							num14 = 0f;
							text17 = null;
							text10 = (string)35;
							num12 = (int)text46;
							sessionRules = sessionRules4;
							if (!flag66)
							{
								obj90 = 0;
								obj87 = (_0024tFhRdz)0;
								flag51 = false;
								c3 = '#';
								sessionRules = sessionRules4;
								goto IL_3277;
							}
						}
					}
				}
				else
				{
					nint num38 = (nint)text;
					// not recovered: Unmanaged memory load: [v2298 @ X8_v58 (Il2CppClass<System.String>)+98]
					object obj103 = 0;
					// not recovered: Unmanaged memory load: [v874 @ X8_v59+40]
					string text18 = (string)0;
					// not recovered: Unmanaged memory load: [v1743 @ X27_v19 (System.String)+18]
					object obj104 = 0;
					// not recovered: Unmanaged memory load: [v1743 @ X27_v19 (System.String)+18]
					if ((nint)0 < (nint)1)
					{
						hashSet = null;
						text22 = text10;
						num2 = 0;
						text = null;
						goto IL_2a17;
					}
					string text47 = (string)num29;
					num7 = 0;
					num39 = 0;
					num2 = 0;
					num12 = (int)text43;
					text = null;
					while (true)
					{
						bool flag67 = num39 < (nint)obj104;
						object obj105 = !flag67;
						text37 = text23;
						if (obj105 != null)
						{
							break;
						}
						object obj106 = text18 + num39;
						SessionRules sessionRules5 = sessionRules;
						// not recovered: Unmanaged memory load: [v2556 @ X8_v66+20]
						bool flag68 = sessionRules5._0024oaMVOp(Badge.None);
						bool flag69 = !flag68;
						// not recovered: Unmanaged memory load: [v2556 @ X8_v66+20]
						num12 = 0;
						// not recovered: Unmanaged memory load: [v2556 @ X8_v66+20]
						num8 = 0;
						if (!flag69)
						{
							// not recovered: Unmanaged memory load: [v2556 @ X8_v66+20]
							Badge badge3 = (((nint)0 != 2) ? ((Badge)text44) : ((Badge)_8));
							// not recovered: Unmanaged memory load: [v2556 @ X8_v66+20]
							_0024tFhRdz obj107 = _0024pEpNff(Badge.None, badge3);
							bool flag70 = text == null;
							text47 = (string)obj107;
							num12 = (int)badge3;
							num8 = (int)badge3;
							if (!flag70)
							{
								// not recovered: Unmanaged memory load: [3CDA3A0]
								object obj108 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [v769 @ X0_v204 (System.String)+18]
								bool flag71 = (nint)0 == 0;
								text37 = text23;
								text10 = null;
								num12 = 2;
								num8 = (int)badge3;
								if (flag71)
								{
									break;
								}
								string text11 = text48 + 32;
								text11 = text;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v2741 @ X26_v23 (System.String)-8]
								object obj109 = 0 & 0xFFFFFFFEL;
								bool flag72 = obj109 == null;
								text37 = text23;
								text10 = null;
								num12 = 0;
								num8 = (int)badge3;
								if (flag72)
								{
									break;
								}
								object obj110 = text48 + 48;
								obj110 = obj107;
								// not recovered: Method not found @1833880
								_0024qIqkxK((_0024tFhRdz[])(object)text48);
								text47 = null;
								num12 = (int)text48;
								num8 = 0;
							}
							num7 = num8;
							text = text47;
						}
						// not recovered: Unmanaged memory load: [v1743 @ X27_v19 (System.String)+18]
						obj104 = 0;
						num39 = num2 + 1;
						int num40 = num39;
						// not recovered: Unmanaged memory load: [v1743 @ X27_v19 (System.String)+18]
						bool flag73 = (nint)num40 < (nint)0;
						text10 = null;
						if (flag73)
						{
							continue;
						}
						goto IL_236b;
					}
				}
			}
			else
			{
				if (sessionRules._0024VPdItf == SessionRules.Tab.Bans)
				{
					bool flag74 = (byte)(~(_0024tPPVDI ? 1u : 0u)) != 0;
					object obj111 = !flag74;
					if (obj111 != null)
					{
						goto IL_2a17;
					}
					// not recovered: Unmanaged memory load: [3CDA3A0]
					object obj112 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					string text49 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
					obj20 = 0;
					c3 = 'N';
					text38 = text49;
					obj89 = (_0024tFhRdz)(&obj23);
					sessionRules = sessionRules6;
					goto IL_318a;
				}
				if (sessionRules._0024VPdItf != SessionRules.Tab.Look)
				{
					goto IL_1efe;
				}
				bool flag75 = (byte)(~(sessionRules._0024SehLLw ? 1u : 0u)) != 0;
				object obj113 = !flag75;
				bool flag76 = (byte)(int)text17 != 0;
				if (obj113 != null)
				{
					goto IL_1dfa;
				}
				// not recovered: Unmanaged memory load: [3CDA3A0]
				object obj114 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				obj23 = new _0024tFhRdz(text42, 'F');
				bool flag77 = array4.Length == 0;
				text37 = text23;
				obj20 = 0;
				obj23 = (_0024tFhRdz)0;
				obj90 = 0;
				text17 = (string)1;
				text10 = (string)70;
				num12 = (int)text42;
				if (!flag77)
				{
					object obj115 = array4 + 32;
					obj115 = 0;
					// not recovered: Method not found @1833880
					string text50 = _0024heeIMv._0024GSIWlx(414);
					_0024tFhRdz obj99 = new _0024tFhRdz(text50, '?', _3: false);
					// not recovered: Unmanaged memory load: [v1449 @ X23_v14-8]
					object obj116 = 0 & 0xFFFFFFFEL;
					bool flag78 = obj116 == null;
					obj99 = (_0024tFhRdz)0;
					text37 = text23;
					obj20 = 0;
					obj23 = (_0024tFhRdz)0;
					obj90 = 0;
					num14 = 0f;
					text17 = null;
					text10 = (string)63;
					num12 = (int)text50;
					if (!flag78)
					{
						object obj117 = array4 + 48;
						obj117 = 0;
						// not recovered: Method not found @1833880
						_0024qIqkxK(array4);
						obj23 = (_0024tFhRdz)0;
						obj90 = 0;
						num14 = 0f;
						flag76 = false;
						text10 = (string)63;
						goto IL_1dfa;
					}
				}
			}
			goto IL_2aaa;
			IL_1efe:
			if (~(_0024rUmryt ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CDA3A0]
				object obj118 = 0;
				object obj94;
				if (~(sessionRules._0024iFLoyJ ? 1u : 0u) == 0)
				{
					// not recovered: Unknown call target operand: "SzArrayNew"
					_0024tFhRdz obj119 = _0024pEpNff(Badge.Trial, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024tFhRdz obj120 = _0024pEpNff(Badge.Mod, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024qIqkxK(_32);
					// not recovered: Unknown call target operand: "SzArrayNew"
					_0024tFhRdz obj121 = _0024pEpNff(Badge.HeadMod, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024tFhRdz obj122 = _0024pEpNff(Badge.Admin, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024qIqkxK(_33);
					// not recovered: Unknown call target operand: "SzArrayNew"
					_0024tFhRdz obj123 = _0024pEpNff(Badge.HeadAdmin, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024tFhRdz obj124 = _0024pEpNff(Badge.Manager, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024qIqkxK(_34);
					// not recovered: Unknown call target operand: "SzArrayNew"
					_0024tFhRdz obj125 = _0024pEpNff(Badge.Dev, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024tFhRdz obj126 = _0024pEpNff(Badge.CoOwner, (Badge)text44);
					// not recovered: Method not found @15D59E8
					_0024qIqkxK(_35);
					// not recovered: Unknown call target operand: "SzArrayNew"
					string text51 = _0024heeIMv._0024GSIWlx(415);
					obj94 = 0;
					_27 = false;
					_26 = '=';
					_25 = text51;
					obj85 = (_0024tFhRdz)(&text52);
					_11 = array5;
					goto IL_31b3;
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				obj23 = new _0024tFhRdz(text42, 'F');
				// not recovered: Method not found @15D59E8
				_0024qIqkxK(_36);
				// not recovered: Unknown call target operand: "SzArrayNew"
				string _37 = _0024heeIMv._0024GSIWlx(416);
				_0024tFhRdz obj99 = new _0024tFhRdz(_37, '=');
				// not recovered: Method not found @15D59E8
				_0024qIqkxK(_38);
				// not recovered: Unknown call target operand: "SzArrayNew"
				bool flag79 = sessionRules._0024wffNvM((string)num29);
				bool flag80 = !flag79;
				object obj127 = !flag80;
				object obj128 = ~obj127;
				int _39 = ((obj128 != null) ? 417 : (417 + 1));
				string _40 = _0024heeIMv._0024GSIWlx(_39);
				obj23 = new _0024tFhRdz(_40, 'D');
				// not recovered: Method not found @15D59E8
				_0024qIqkxK(_41);
				bool flag81 = sessionRules._0024KJGWkx((string)num29);
				bool flag82 = !flag81;
				string text53 = null;
				if (!flag82)
				{
					bool flag83 = sessionRules._0024wffNvM((string)num29);
					bool flag84 = !flag83;
					text53 = null;
					text10 = null;
					if (flag84)
					{
						goto IL_2a17;
					}
				}
				// not recovered: Unknown call target operand: "SzArrayNew"
				string text54 = _0024heeIMv._0024GSIWlx(419);
				obj94 = 0;
				_26 = '+';
				_25 = text54;
				obj85 = (_0024tFhRdz)(&text52);
				_11 = array6;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDA3A0]
				object obj129 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj94 = 0;
				_26 = 'F';
				_25 = text42;
				obj85 = (_0024tFhRdz)(&text52);
				_11 = array7;
			}
			goto IL_31a5;
			IL_31a5:
			_27 = true;
			goto IL_31b3;
			IL_236b:
			bool flag85 = text == null;
			object obj130 = !flag85;
			hashSet = (HashSet<string>)num7;
			text22 = null;
			num2 = num39;
			if (obj130 == null)
			{
				text10 = null;
				goto IL_2a17;
			}
			// not recovered: Unmanaged memory load: [3CDA3A0]
			object obj131 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag86 = ((MonoBehaviour)sessionRules7).m_CancellationTokenSource == null;
			text37 = text23;
			num7 = (int)hashSet;
			text10 = text22;
			num12 = 1;
			sessionRules = sessionRules7;
			if (flag86)
			{
				goto IL_2aaa;
			}
			sessionRules7._0024iRpqIZ = hashSet;
			obj86 = sessionRules7 + 32;
			obj86 = text;
			sessionRules = sessionRules7;
			goto IL_33d6;
			IL_3329:
			bool flag87 = text23 == null;
			object obj132 = !flag87;
			if (obj132 == null)
			{
				if ((nint)obj24 != 53)
				{
					bool flag88 = obj24 == null;
					object obj133 = !flag88;
					if (obj133 != null)
					{
						return;
					}
				}
				if ((bool)_0024YgbGzD)
				{
					bool _42 = sessionRules._0024VPdItf == SessionRules.Tab.Players;
					_0024WgleKw(_0024YgbGzD, _42);
				}
				_0024bRKHXS obj134 = _0024rrDXSc;
				string _43 = _0024heeIMv._0024GSIWlx(406);
				bool _44 = sessionRules._0024jOehAC;
				string _45 = _0024UKbGWK(_43, _44);
				_0024rZQRfi(obj134._0024gzKoHw, _45);
				obj95 = _0024jmieAQ;
				string _46;
				if (~(_0024rUmryt ? 1u : 0u) == 0)
				{
					Badge badge4 = _0024bBlagq._0024ZMneaX;
					if (badge4 != Badge.Owner)
					{
						_30 = _0024heeIMv._0024GSIWlx(408);
						goto IL_19f7;
					}
					string text55 = _0024heeIMv._0024GSIWlx(407);
					_46 = text55;
				}
				else
				{
					string text56 = _0024heeIMv._0024GSIWlx(407);
					_46 = text56;
				}
				bool flag89 = _0024bBlagq._0024yOjqiO;
				object obj135 = !flag89;
				bool _47 = (byte)(1 & obj135) != 0;
				_30 = _0024UKbGWK(_46, _47);
				goto IL_19f7;
			}
			goto IL_2aea;
		}
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60005FF")]
	[Address(RVA = "0x1ACFFD4", Offset = "0x1ACBFD4", Length = "0x108")]
	private static _0024tFhRdz _0024pEpNff(Badge _1, Badge _2)
	{
		int _3 = ((_2 != _1) ? 420 : (420 + 1));
		string text = _0024heeIMv._0024GSIWlx(_3);
		string text2 = _0024bBlagq._0024MELCFn(_1);
		string _4 = text + text2;
		string text3 = _0024heeIMv._0024GSIWlx(422);
		if (text3 != null)
		{
			char _5 = text3[(int)_1];
			_0024tFhRdz obj = new _0024tFhRdz(_4, _5);
			return (_0024tFhRdz)0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (_0024tFhRdz)ex;
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x1ACFE98", Offset = "0x1ACBE98", Length = "0x13C")]
	private static string _0024BbpzJf(SessionRules.Tab _1)
	{
		int _2;
		switch (_1)
		{
		case SessionRules.Tab.Reports:
		{
			string text = _0024heeIMv._0024GSIWlx(425);
			string text2 = _0024WicZmy._0024TuhcKq;
			if (text2 != null)
			{
				string text6;
				if (text2._stringLength > 0)
				{
					string text3 = _0024heeIMv._0024GSIWlx(139);
					string text4 = _0024WicZmy._0024TuhcKq;
					string text5 = text3 + text4;
					text6 = text5;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj = 0;
					text6 = (string)obj;
				}
				return text + text6;
			}
			return (string)(object)new NullReferenceException();
		}
		case SessionRules.Tab.Look:
			_2 = 427;
			break;
		default:
			_2 = 423;
			break;
		case SessionRules.Tab.Players:
			_2 = 426;
			break;
		case SessionRules.Tab.Bans:
			_2 = 424;
			break;
		}
		return _0024heeIMv._0024GSIWlx(_2);
	}

	[Token(Token = "0x6000601")]
	[Address(RVA = "0x1ACDDE4", Offset = "0x1AC9DE4", Length = "0x4B8")]
	private unsafe void _0024INLnIz(SessionRules _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag = (UnityEngine.Object)obj3;
		bool flag2 = !flag;
		UnityEngine.Object obj5 = null;
		float num2 = default;
		_0024bRKHXS obj6;
		_0024bRKHXS obj7 = default;
		List<System.__Canon>.Enumerator enumerator;
		float num4 = default;
		Vector3 vector2 = default;
		float num;
		Transform transform;
		float num3;
		Vector3 vector;
		if (!flag2)
		{
			bool flag3 = obj3 == null;
			num = num2;
			obj6 = obj7;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num3 = num4;
			vector = vector2;
			obj5 = null;
			transform = null;
			if (flag3)
			{
				goto IL_080a;
			}
			// not recovered: Unmanaged memory load: [v86 @ X21_v4 (UnityEngine.Object)+38]
			obj5 = (UnityEngine.Object)0;
		}
		if (!obj5)
		{
			return;
		}
		Vector3 vector3 = GorillaBodyRig._0024MDzDwd(1, (Transform)obj5);
		bool flag4 = (object)_0024bAtwjH == null;
		num = num2;
		obj6 = obj7;
		enumerator = (List<System.__Canon>.Enumerator)0;
		num3 = num4;
		vector = vector2;
		nint num5 = unchecked((nint)null);
		transform = (Transform)obj5;
		bool flag6 = default;
		float num7 = default;
		object obj29 = default;
		NullReferenceException ex4 = default;
		object obj30;
		NullReferenceException ex5;
		if (!flag4)
		{
			Vector3 vector4 = _0024bAtwjH.InverseTransformPoint(vector2);
			bool flag5 = (byte)(~(_0024JNIGap ? 1u : 0u)) != 0;
			num3 = num4;
			vector = vector2;
			flag6 = false;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [A1DEA8]
				vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [A1DEA8]
				bool flag7 = num2 < 0f;
				num3 = num4;
				flag6 = false;
				if (!flag7)
				{
					float time = Time.time;
					num3 = _0024SyiXfl;
					float num6 = time - _0024SyiXfl;
					bool flag8 = num6 < 0f;
					object obj8 = time ^ _0024SyiXfl;
					object obj9 = time ^ num6;
					object obj10 = obj8 & obj9;
					bool flag9 = (nint)obj10 < 0;
					bool flag10 = flag8 == flag9;
					vector = (Vector3)time;
					flag6 = flag10;
				}
			}
			bool flag11 = _0024SOoSLI == null;
			num = num2;
			obj6 = obj7;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num7 = num2;
			num5 = unchecked((nint)null);
			transform = null;
			if (!flag11)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024SOoSLI).GetEnumerator();
				num = num2;
				object obj11 = 0;
				List<System.__Canon>.Enumerator enumerator4 = default;
				List<System.__Canon>.Enumerator enumerator3 = enumerator4;
				obj5 = null;
				while (enumerator.MoveNext())
				{
					bool flag12 = obj7 == null;
					transform = null;
					if (!flag12)
					{
						float deltaTime = Time.deltaTime;
						num3 = 0f - obj7._0024oJuYtH;
						num = deltaTime * 5f;
						float num8 = deltaTime * 5f;
						float num9 = 0f - num8;
						bool flag13 = num3 < 0f;
						object obj12 = num3 ^ num3;
						object obj13 = num3 & obj12;
						bool flag14 = (nint)obj13 < 0;
						// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
						bool flag15 = flag13 == flag14;
						object obj14 = !flag15;
						object obj15 = ~obj14;
						if (obj15 != null)
						{
							num9 = num;
						}
						bool flag16 = num3 < num;
						object obj16 = !flag16;
						float num10 = num3 - num;
						bool flag17 = num10 == 0f;
						float num11 = obj7._0024oJuYtH + num9;
						object obj17 = !flag17;
						object obj18 = obj16 & obj17;
						enumerator3 = (((int)(~obj18) != 0) ? ((List<System.__Canon>.Enumerator)0) : ((List<System.__Canon>.Enumerator)num11));
						obj7._0024oJuYtH = (float)enumerator3;
						bool flag18 = (object)obj7._0024SLVsOz == null;
						vector = (Vector3)enumerator3;
						transform = null;
						if (flag18)
						{
							goto IL_07cf;
						}
						GameObject gameObject = obj7._0024SLVsOz.gameObject;
						if ((object)gameObject != null)
						{
							bool flag26;
							if (gameObject.activeInHierarchy)
							{
								bool flag19 = obj11 == null;
								object obj19 = !flag19;
								if (obj19 == null)
								{
									obj11 = 1;
								}
								bool flag20 = _0024lOlcpa(obj7, vector2);
								float num12 = num2;
								// not recovered: Unmanaged memory load: [A1DA08]
								float num13 = num12 - 0f;
								bool flag21 = num13 < 0f;
								bool flag22 = num13 == 0f;
								// not recovered: Unmanaged memory load: [A1DA08]
								object obj20 = num2 ^ 0;
								object obj21 = num2 ^ num13;
								object obj22 = obj20 & obj21;
								bool flag23 = (nint)obj22 < 0;
								bool flag24 = flag21 == flag23;
								object obj23 = !flag22;
								object obj24 = flag24 & obj23;
								float num14 = num2;
								// not recovered: Unmanaged memory load: [A1DE44]
								float num15 = num14 - 0f;
								bool flag25 = num15 < 0f;
								flag26 = (byte)((flag20 & obj24) ? 1 : 0) != 0;
								object obj25 = !flag25;
								object obj26 = ~obj25;
								if (obj26 == null)
								{
									flag26 = false;
								}
								num = num2;
								num3 = num4;
								enumerator3 = (List<System.__Canon>.Enumerator)vector2;
							}
							else
							{
								flag26 = false;
							}
							object obj27 = (flag26 ? 1 : 0) ^ 1;
							obj7._0024KhRlVv = flag26;
							// not recovered: Unmanaged memory load: [A1DEA8]
							if (num2 < 0f)
							{
								obj27 = 1;
							}
							bool flag27 = obj27 == null;
							object obj28 = !flag27;
							if ((int)(~obj28) != 0)
							{
								obj5 = (UnityEngine.Object)(object)obj7;
							}
							continue;
						}
						NullReferenceException ex = new NullReferenceException();
						transform = null;
					}
					NullReferenceException ex2 = new NullReferenceException();
					vector = (Vector3)enumerator3;
					goto IL_07cf;
					IL_07cf:
					NullReferenceException ex3 = new NullReferenceException();
					obj6 = null;
					enumerator = enumerator4;
					obj29 = 0;
					ex4 = (NullReferenceException)(&enumerator);
					num7 = num2;
					num5 = unchecked((nint)null);
					goto IL_080a;
				}
				// not recovered: Method not found @277284C
				obj6 = null;
				enumerator = enumerator4;
				obj29 = 0;
				ex4 = (NullReferenceException)(&enumerator);
				vector = (Vector3)enumerator3;
				num7 = num2;
				num5 = unchecked((nint)null);
				transform = null;
				ex5 = (NullReferenceException)(&enumerator);
				obj30 = 11;
				goto IL_0c1e;
			}
		}
		goto IL_080a;
		IL_0818:
		// not recovered: Method not found @186C100
		object obj31;
		OutOfMemoryException ex6;
		if ((nint)transform == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = (_0024bRKHXS)1;
			obj31 = obj29;
		}
		else
		{
			bool flag28 = (nint)transform != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag28)
			{
				goto IL_0bfb;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj31 = obj32;
			// not recovered: Method not found @3AE3D80
			obj29 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag29 = obj31 == null;
		object obj33 = !flag29;
		if (obj33 == null)
		{
			transform = null;
			ex5 = ex4;
			obj30 = 0;
			goto IL_0c1e;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		transform = null;
		ex6 = ex8;
		goto IL_0bfb;
		IL_0bbb:
		bool flag30 = (object)obj5 != null && flag6;
		if (!flag30)
		{
			return;
		}
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+40]
		num3 = 0f;
		// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+40]
		if (time2 < 0f)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+3A]
		if ((nint)0 != 0)
		{
			bool flag31 = (object)_1 == null;
			vector = (Vector3)time2;
			if (flag31)
			{
				goto IL_080a;
			}
			int num16 = _1._0024nlBMfZ;
			int num17 = (int)(num16 & 0x80000000L);
			bool flag32 = num17 == 0;
			object obj34 = !flag32;
			transform = null;
			if (obj34 != null)
			{
				return;
			}
		}
		float time3 = Time.time;
		float num18 = time3;
		// not recovered: Unmanaged memory load: [A1DE08]
		float num19 = num18 + 0f;
		float time4 = Time.time;
		// not recovered: Unmanaged memory load: [A1DAC0]
		num3 = 0f;
		// not recovered: Unmanaged memory load: [A1DAC0]
		vector = (Vector3)(time4 + 0);
		_0024SyiXfl = (float)vector;
		_ = 1065353216;
		// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+3B]
		if ((nint)0 != 0)
		{
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+38]
				_1._0024wibmLs('\0');
				goto IL_073f;
			}
		}
		else if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+38]
			_1._0024WwTiYo('\0');
			goto IL_073f;
		}
		goto IL_080a;
		IL_0c1e:
		bool flag33 = obj6 == null;
		object obj35 = !flag33;
		if (obj35 != null)
		{
			goto IL_0818;
		}
		if ((nint)obj30 != 11)
		{
			bool flag34 = obj30 == null;
			object obj36 = !flag34;
			if (obj36 != null)
			{
				return;
			}
		}
		float num20 = num7;
		// not recovered: Unmanaged memory load: [A1E01C]
		if (!(num20 < 0f))
		{
			float num21 = num7;
			// not recovered: Unmanaged memory load: [A1DEA8]
			if (num21 < 0f)
			{
				goto IL_0bbb;
			}
		}
		float num22 = num7;
		// not recovered: Unmanaged memory load: [A1E01C]
		float num23 = num22 - 0f;
		bool flag35 = num23 < 0f;
		_0024JNIGap = flag35;
		goto IL_0bbb;
		IL_080a:
		ex5 = new NullReferenceException();
		goto IL_0818;
		IL_0bfb:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_073f:
		GameMenu._0024DpbNTp();
		object obj37 = 10600448 + 2072;
		// not recovered: Unmanaged memory load: [v623 @ X22_v7 (UnityEngine.Object)+3A]
		bool flag36 = (nint)0 == 0;
		object obj38 = 10600448 + 2568;
		// not recovered: Unmanaged memory load: [v889 @ X9_v8+v375 @ Z_v8 (System.Boolean)*4]
		nint num24 = 0;
		// not recovered: Unmanaged memory load: [v334 @ X10_v2+v375 @ Z_v8 (System.Boolean)*4]
		GunHands._0024HuNPDX(1, num24, 0f);
	}

	[Token(Token = "0x6000602")]
	[Address(RVA = "0x1AD00DC", Offset = "0x1ACC0DC", Length = "0x6C")]
	private static bool _0024lOlcpa(_0024bRKHXS _1, Vector3 _2)
	{
		if (_1 != null && (object)_1._0024SLVsOz != null)
		{
			Vector3 vector = _1._0024SLVsOz.InverseTransformPoint(_2);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			double num = (double)_1._0024ODghCo * 0.5;
			double num2 = num;
			// not recovered: Unmanaged memory load: [A1DFD4]
			double num3 = num2 + 0.0;
			bool flag = _2 < (object)num3;
			object obj = !flag;
			double num4 = (double)_2 - num3;
			bool flag2 = num4 == 0.0;
			object obj2 = ~obj;
			object obj3 = obj2 | flag2;
			if (obj3 == null)
			{
				return false;
			}
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Unmanaged memory load: [_1 @ X0 (SessionPanel+$bRKHXS)+1C]
			double num5 = 0.0 * 0.5;
			double num6 = num5;
			// not recovered: Unmanaged memory load: [A1DFD4]
			double num7 = num6 + 0.0;
			object obj4 = default;
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7);
			object obj5 = !flag3;
			double num8 = (double)obj4 - num7;
			bool flag4 = num8 == 0.0;
			object obj6 = ~obj5;
			return (byte)((obj6 | flag4) ? 1 : 0) != 0;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000603")]
	[Address(RVA = "0x1ACE29C", Offset = "0x1ACA29C", Length = "0x344")]
	private void _0024UXrqDj(_0024bRKHXS _1, SessionRules _2)
	{
		if (!_1._0024OVNgyJ)
		{
			return;
		}
		int num = ((List<System.__Canon>)(object)_0024wooekr).IndexOf((System.__Canon)(object)_1);
		int num2 = ((List<System.__Canon>)(object)_0024MZuinI).IndexOf((System.__Canon)(object)_1);
		int num5;
		int num7;
		if (~(_1._0024yYdhGb ? 1u : 0u) == 0)
		{
			int num3 = _2._0024nlBMfZ;
			int num4 = ~num3;
			num5 = num4 >> 31;
			int num6 = (int)(num2 & 0x80000000L);
			bool flag = num6 == 0;
			object obj = !flag;
			num7 = num5;
			if (obj == null)
			{
				goto IL_00e8;
			}
		}
		else
		{
			int num8 = (int)(num2 & 0x80000000L);
			bool flag2 = num8 == 0;
			num5 = 1;
			num7 = 1;
			if (flag2)
			{
				goto IL_00e8;
			}
		}
		object obj2 = 1;
		double num9 = 1.0;
		goto IL_05cc;
		IL_00e8:
		object obj3 = num2 - _2._0024VPdItf;
		bool flag3 = obj3 == null;
		object obj4 = !flag3;
		object obj5 = ~obj4;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [A1DF48]
			num9 = 0.0;
		}
		else
		{
			num9 = 1.0;
		}
		object obj6 = !flag3;
		obj2 = obj6;
		num7 = num5;
		goto IL_05cc;
		IL_05cc:
		double num10 = (double)_1._0024KrIhEK;
		int num11 = (int)(num & 0x80000000L);
		bool flag4 = num11 == 0;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			int num12 = _2._0024nlBMfZ;
			if (num == num12)
			{
				num10 = (double)selectedColor;
				goto IL_0416;
			}
		}
		object obj8 = obj2 & 1;
		if (obj8 != null)
		{
			if (~(_1._0024yYdhGb ? 1u : 0u) == 0)
			{
				char c = _2._0024WGppCI;
				if (_1._0024GSIWlx == c)
				{
					bool flag5 = ((List<System.__Canon>)(object)_0024jdxzXv).Contains((System.__Canon)(object)_1);
					bool flag6 = !flag5;
					object obj9 = !flag6;
					if (obj9 == null)
					{
					}
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					object obj10 = !flag6;
					object obj11 = ~obj10;
					if (obj11 == null)
					{
					}
					// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF48]
					num10 = 0.0;
					goto IL_0416;
				}
			}
			int num13 = num7 & 1;
			bool flag7 = num13 == 0;
			object obj12 = !flag7;
			if (obj12 == null)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				double num14 = (double)_0024SjkiIv * 1.0;
				double num15 = (double)_1._0024KrIhEK - num14;
				double num16 = num15 * 0.0;
				num10 = num14 + num16;
			}
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			num10 = (double)_0024tlXzYV * 1.0;
		}
		goto IL_0416;
		IL_0416:
		// not recovered: Unmanaged memory load: [A1DE08]
		float num17 = 0f;
		if (!_1._0024KhRlVv)
		{
			num17 = 0f;
		}
		float num18 = _1._0024oJuYtH - num17;
		bool flag8 = num18 < 0f;
		bool flag9 = num18 == 0f;
		object obj13 = _1._0024oJuYtH ^ num17;
		object obj14 = _1._0024oJuYtH ^ num18;
		object obj15 = obj13 & obj14;
		bool flag10 = (nint)obj15 < 0;
		bool flag11 = flag8 == flag10;
		object obj16 = !flag9;
		object obj17 = flag11 & obj16;
		object obj18 = ~obj17;
		if (obj18 == null)
		{
			num17 = _1._0024oJuYtH;
		}
		if (num17 < 0f || !((double)num17 > 1.0))
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			double num19 = (double)num17 - num10;
			object obj19 = default;
			double num20 = num19 * (double)obj19;
			Color _3 = (Color)(num10 + num20);
			_0024YggZrO(_1._0024OVNgyJ, _3);
			bool flag12 = num7 == 0;
			object obj20 = !flag12;
			object obj21 = ~obj20;
			if (obj21 != null)
			{
				// not recovered: Unmanaged memory load: [A1DC98]
				num9 = 0.0;
			}
		}
		float alpha = _1._0024gzKoHw.alpha;
		if ((double)alpha != num9)
		{
			_1._0024gzKoHw.alpha = (float)num9;
		}
	}

	[Token(Token = "0x6000604")]
	[Address(RVA = "0x1AD0148", Offset = "0x1ACC148", Length = "0x1DC")]
	public SessionPanel()
	{
		// not recovered: Unmanaged memory load: [3CDA3C0]
		object obj = 0;
		object obj2 = this + 264;
		_ = 1065353216;
		// not recovered: Unmanaged memory load: [A1F800]
		wristOffset = (Vector3)0;
		// not recovered: Unmanaged memory load: [A20840]
		rowHeight = 0f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 128;
		obj3 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj4 = this + 136;
		obj4 = list2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj5 = this + 144;
		obj5 = list3;
		// not recovered: Method not found @1833880
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj6 = this + 152;
		obj6 = list4;
		// not recovered: Method not found @1833880
		List<System.__Canon> list5 = new List<System.__Canon>();
		object obj7 = this + 160;
		obj7 = list5;
		// not recovered: Method not found @1833880
		List<System.__Canon> list6 = new List<System.__Canon>();
		object obj8 = this + 168;
		obj8 = list6;
		// not recovered: Method not found @1833880
		List<System.__Canon> list7 = new List<System.__Canon>();
		object obj9 = this + 176;
		obj9 = list7;
		// not recovered: Method not found @1833880
		List<System.__Canon> list8 = new List<System.__Canon>();
		object obj10 = this + 184;
		obj10 = list8;
		// not recovered: Method not found @1833880
		List<System.__Canon> list9 = new List<System.__Canon>();
		object obj11 = this + 192;
		obj11 = list9;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1E7A0]
		obj2 = 0;
		_ = 0;
		base._002Ector();
	}

	[Token(Token = "0x6000605")]
	[Address(RVA = "0x1AD0324", Offset = "0x1ACC324", Length = "0x81C")]
	static SessionPanel()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string text = _0024heeIMv._0024GSIWlx(428);
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = 0;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v46 @ X0_v3+18]
			bool flag2 = (nint)0 == 0;
			obj3 = 0;
			if (!flag2)
			{
				object obj4 = obj2 + 32;
				obj4 = text;
				// not recovered: Method not found @1833880
				string text2 = _0024heeIMv._0024GSIWlx(429);
				// not recovered: Unmanaged memory load: [v196 @ X20_v7-8]
				object obj5 = 0 & 0xFFFFFFFEL;
				bool flag3 = obj5 == null;
				obj3 = 0;
				if (!flag3)
				{
					object obj6 = obj2 + 40;
					obj6 = text2;
					// not recovered: Method not found @1833880
					string text3 = _0024heeIMv._0024GSIWlx(430);
					// not recovered: Unmanaged memory load: [v433 @ X20_v9-10]
					bool flag4 = (nint)0 < (nint)2;
					object obj7 = !flag4;
					// not recovered: Unmanaged memory load: [v433 @ X20_v9-10]
					object obj8 = -2;
					bool flag5 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag5;
					obj3 = 0;
					if (obj10 == null)
					{
						object obj11 = obj2 + 48;
						obj11 = text3;
						// not recovered: Method not found @1833880
						string text4 = _0024heeIMv._0024GSIWlx(431);
						// not recovered: Unmanaged memory load: [v434 @ X20_v11-18]
						object obj12 = 0 & 0xFFFFFFFCL;
						bool flag6 = obj12 == null;
						obj3 = 0;
						if (!flag6)
						{
							object obj13 = obj2 + 56;
							obj13 = text4;
							// not recovered: Method not found @1833880
							string text5 = _0024heeIMv._0024GSIWlx(432);
							// not recovered: Unmanaged memory load: [v435 @ X20_v13-20]
							bool flag7 = (nint)0 < (nint)4;
							object obj14 = !flag7;
							// not recovered: Unmanaged memory load: [v435 @ X20_v13-20]
							object obj15 = -4;
							bool flag8 = obj15 == null;
							object obj16 = ~obj14;
							object obj17 = obj16 | flag8;
							obj3 = 0;
							if (obj17 == null)
							{
								object obj18 = obj2 + 64;
								obj18 = text5;
								// not recovered: Method not found @1833880
								string text6 = _0024heeIMv._0024GSIWlx(433);
								// not recovered: Unmanaged memory load: [v436 @ X20_v15-28]
								bool flag9 = (nint)0 < (nint)5;
								object obj19 = !flag9;
								// not recovered: Unmanaged memory load: [v436 @ X20_v15-28]
								object obj20 = -5;
								bool flag10 = obj20 == null;
								object obj21 = ~obj19;
								object obj22 = obj21 | flag10;
								obj3 = 0;
								if (obj22 == null)
								{
									// not recovered: Unmanaged memory load: [3CDA380]
									object obj23 = 0;
									// not recovered: Unmanaged memory load: [3CD5F70]
									object obj24 = 0;
									object obj25 = obj2 + 72;
									obj25 = text6;
									// not recovered: Method not found @1833880
									object obj26 = obj23;
									// not recovered: Unmanaged memory load: [v631 @ X8_v14+98]
									object obj27 = 0;
									obj27 = obj2;
									object obj28 = obj23;
									// not recovered: Method not found @1833880
									// not recovered: Unknown call target operand: "SzArrayNew"
									object obj29 = default;
									bool flag11 = obj29 == null;
									obj3 = 6;
									if (flag11)
									{
										goto IL_151c;
									}
									object obj30 = obj29;
									// not recovered: Unmanaged memory load: [v481 @ X0_v43+18]
									nint num = 0;
									// not recovered: Unmanaged memory load: [v637 @ X8_v17+FC]
									object obj31 = num * 0;
									bool flag12 = (nint)obj31 < 13;
									object obj32 = !flag12;
									if (obj32 != null)
									{
										goto IL_153a;
									}
									object obj33 = obj29 + 32;
									// not recovered: Unmanaged memory load: [3CDA3D0]
									object obj34 = 0;
									// not recovered: Unmanaged memory load: [3CD6F78]
									object obj35 = 0;
									// not recovered: Method not found @3AE3D60
									object obj36 = obj23;
									// not recovered: Unmanaged memory load: [v660 @ X8_v22+98]
									object obj37 = 0;
									// not recovered: Unmanaged memory load: [v660 @ X8_v22+98]
									object obj38 = (nint)0 + (nint)8;
									// not recovered: Method not found @1833880
									// not recovered: Unknown call target operand: "SzArrayNew"
									object obj39 = default;
									bool flag13 = obj39 == null;
									obj3 = 6;
									if (flag13)
									{
										goto IL_1511;
									}
									// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
									bool flag14 = (nint)0 == 0;
									obj3 = obj39;
									if (!flag14)
									{
										// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
										bool flag15 = (nint)0 == 1;
										// not recovered: Unmanaged memory load: [A20040]
										object obj40 = 0;
										// not recovered: Unmanaged memory load: [A20040]
										_ = 0;
										obj3 = obj39;
										if (!flag15)
										{
											// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
											bool flag16 = (nint)0 < (nint)2;
											object obj41 = !flag16;
											// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
											object obj42 = -2;
											bool flag17 = obj42 == null;
											// not recovered: Unmanaged memory load: [A1EEA0]
											obj40 = 0;
											// not recovered: Unmanaged memory load: [A1EEA0]
											_ = 0;
											object obj43 = ~obj41;
											object obj44 = obj43 | flag17;
											obj3 = obj39;
											if (obj44 == null)
											{
												// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
												bool flag18 = (nint)0 == 3;
												// not recovered: Unmanaged memory load: [A1EC10]
												obj40 = 0;
												// not recovered: Unmanaged memory load: [A1EC10]
												_ = 0;
												obj3 = obj39;
												if (!flag18)
												{
													// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
													bool flag19 = (nint)0 < (nint)4;
													object obj45 = !flag19;
													// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
													object obj46 = -4;
													bool flag20 = obj46 == null;
													// not recovered: Unmanaged memory load: [A1F4A0]
													obj40 = 0;
													// not recovered: Unmanaged memory load: [A1F4A0]
													_ = 0;
													object obj47 = ~obj45;
													object obj48 = obj47 | flag20;
													obj3 = obj39;
													if (obj48 == null)
													{
														// not recovered: Unmanaged memory load: [v163 @ X0_v53+18]
														bool flag21 = (nint)0 == 5;
														// not recovered: Unmanaged memory load: [A21060]
														obj40 = 0;
														// not recovered: Unmanaged memory load: [A21060]
														_ = 0;
														obj3 = obj39;
														if (!flag21)
														{
															// not recovered: Unmanaged memory load: [A20360]
															obj40 = 0;
															// not recovered: Unmanaged memory load: [A20360]
															_ = 0;
															object obj49 = obj23;
															// not recovered: Unmanaged memory load: [v673 @ X8_v26+98]
															object obj50 = 0;
															// not recovered: Unmanaged memory load: [v673 @ X8_v26+98]
															object obj51 = (nint)0 + (nint)16;
															// not recovered: Method not found @1833880
															// not recovered: Unknown call target operand: "SzArrayNew"
															string text7 = _0024heeIMv._0024GSIWlx(434);
															object obj52 = default;
															bool flag22 = obj52 == null;
															obj3 = 0;
															if (flag22)
															{
																goto IL_1511;
															}
															// not recovered: Unmanaged memory load: [v678 @ X0_v57+18]
															bool flag23 = (nint)0 == 0;
															obj3 = 0;
															if (!flag23)
															{
																object obj53 = obj52 + 32;
																obj53 = text7;
																// not recovered: Method not found @1833880
																string text8 = _0024heeIMv._0024GSIWlx(435);
																// not recovered: Unmanaged memory load: [v437 @ X20_v20-8]
																object obj54 = 0 & 0xFFFFFFFEL;
																bool flag24 = obj54 == null;
																obj3 = 0;
																if (!flag24)
																{
																	object obj55 = obj52 + 40;
																	obj55 = text8;
																	// not recovered: Method not found @1833880
																	string text9 = _0024heeIMv._0024GSIWlx(436);
																	// not recovered: Unmanaged memory load: [v438 @ X20_v22-10]
																	bool flag25 = (nint)0 < (nint)2;
																	object obj56 = !flag25;
																	// not recovered: Unmanaged memory load: [v438 @ X20_v22-10]
																	object obj57 = -2;
																	bool flag26 = obj57 == null;
																	object obj58 = ~obj56;
																	object obj59 = obj58 | flag26;
																	obj3 = 0;
																	if (obj59 == null)
																	{
																		object obj60 = obj52 + 48;
																		obj60 = text9;
																		// not recovered: Method not found @1833880
																		string text10 = _0024heeIMv._0024GSIWlx(437);
																		// not recovered: Unmanaged memory load: [v439 @ X20_v24-18]
																		object obj61 = 0 & 0xFFFFFFFCL;
																		bool flag27 = obj61 == null;
																		obj3 = 0;
																		if (!flag27)
																		{
																			object obj62 = obj52 + 56;
																			obj62 = text10;
																			// not recovered: Method not found @1833880
																			string text11 = _0024heeIMv._0024GSIWlx(438);
																			// not recovered: Unmanaged memory load: [v440 @ X20_v26-20]
																			bool flag28 = (nint)0 < (nint)4;
																			object obj63 = !flag28;
																			// not recovered: Unmanaged memory load: [v440 @ X20_v26-20]
																			object obj64 = -4;
																			bool flag29 = obj64 == null;
																			object obj65 = ~obj63;
																			object obj66 = obj65 | flag29;
																			obj3 = 0;
																			if (obj66 == null)
																			{
																				object obj67 = obj52 + 64;
																				obj67 = text11;
																				// not recovered: Method not found @1833880
																				string text12 = _0024heeIMv._0024GSIWlx(439);
																				// not recovered: Unmanaged memory load: [v441 @ X20_v28-28]
																				bool flag30 = (nint)0 < (nint)5;
																				object obj68 = !flag30;
																				// not recovered: Unmanaged memory load: [v441 @ X20_v28-28]
																				object obj69 = -5;
																				bool flag31 = obj69 == null;
																				object obj70 = ~obj68;
																				object obj71 = obj70 | flag31;
																				obj3 = 0;
																				if (obj71 == null)
																				{
																					object obj72 = obj52 + 72;
																					obj72 = text12;
																					// not recovered: Method not found @1833880
																					string text13 = _0024heeIMv._0024GSIWlx(440);
																					// not recovered: Unmanaged memory load: [v442 @ X20_v30-30]
																					bool flag32 = (nint)0 < (nint)6;
																					object obj73 = !flag32;
																					// not recovered: Unmanaged memory load: [v442 @ X20_v30-30]
																					object obj74 = -6;
																					bool flag33 = obj74 == null;
																					object obj75 = ~obj73;
																					object obj76 = obj75 | flag33;
																					obj3 = 0;
																					if (obj76 == null)
																					{
																						object obj77 = obj52 + 80;
																						obj77 = text13;
																						// not recovered: Method not found @1833880
																						string text14 = _0024heeIMv._0024GSIWlx(441);
																						// not recovered: Unmanaged memory load: [v443 @ X20_v32-38]
																						object obj78 = 0 & 0xFFFFFFF8L;
																						bool flag34 = obj78 == null;
																						obj3 = 0;
																						if (!flag34)
																						{
																							object obj79 = obj52 + 88;
																							obj79 = text14;
																							// not recovered: Method not found @1833880
																							string text15 = _0024heeIMv._0024GSIWlx(442);
																							// not recovered: Unmanaged memory load: [v188 @ X20_v34-40]
																							bool flag35 = (nint)0 < (nint)8;
																							object obj80 = !flag35;
																							// not recovered: Unmanaged memory load: [v188 @ X20_v34-40]
																							object obj81 = -8;
																							bool flag36 = obj81 == null;
																							object obj82 = ~obj80;
																							object obj83 = obj82 | flag36;
																							obj3 = 0;
																							if (obj83 == null)
																							{
																								object obj84 = obj52 + 96;
																								obj84 = text15;
																								// not recovered: Method not found @1833880
																								object obj85 = obj23;
																								// not recovered: Unmanaged memory load: [v734 @ X8_v37+98]
																								object obj86 = 0;
																								// not recovered: Unmanaged memory load: [v734 @ X8_v37+98]
																								object obj87 = (nint)0 + (nint)24;
																								// not recovered: Method not found @1833880
																								// not recovered: Unknown call target operand: "SzArrayNew"
																								object obj88 = default;
																								bool flag37 = obj88 == null;
																								obj3 = 9;
																								if (flag37)
																								{
																									goto IL_151c;
																								}
																								object obj89 = obj88;
																								// not recovered: Unmanaged memory load: [v482 @ X0_v98+18]
																								nint num2 = 0;
																								// not recovered: Unmanaged memory load: [v739 @ X8_v39+FC]
																								obj31 = num2 * 0;
																								bool flag38 = (nint)obj31 < 19;
																								object obj90 = !flag38;
																								if (obj90 == null)
																								{
																									object obj91 = obj88 + 32;
																									// not recovered: Unmanaged memory load: [3CDA3D8]
																									object obj92 = 0;
																									// not recovered: Method not found @3AE3D60
																									object obj93 = obj23;
																									// not recovered: Unmanaged memory load: [v746 @ X8_v43+98]
																									object obj94 = 0;
																									// not recovered: Unmanaged memory load: [v746 @ X8_v43+98]
																									object obj95 = (nint)0 + (nint)32;
																									// not recovered: Method not found @1833880
																									// not recovered: Unknown call target operand: "SzArrayNew"
																									object obj96 = default;
																									bool flag39 = obj96 == null;
																									obj3 = 6;
																									if (flag39)
																									{
																										goto IL_151c;
																									}
																									object obj97 = obj96;
																									// not recovered: Unmanaged memory load: [v483 @ X0_v104+18]
																									nint num3 = 0;
																									// not recovered: Unmanaged memory load: [v751 @ X8_v45+FC]
																									obj31 = num3 * 0;
																									bool flag40 = (nint)obj31 < 13;
																									object obj98 = !flag40;
																									if (obj98 == null)
																									{
																										object obj99 = obj96 + 32;
																										// not recovered: Unmanaged memory load: [3CDA3E0]
																										object obj100 = 0;
																										// not recovered: Method not found @3AE3D60
																										object obj101 = obj23;
																										// not recovered: Unmanaged memory load: [v758 @ X8_v49+98]
																										object obj102 = 0;
																										// not recovered: Unmanaged memory load: [v758 @ X8_v49+98]
																										object obj103 = (nint)0 + (nint)40;
																										// not recovered: Method not found @1833880
																										// not recovered: Unknown call target operand: "SzArrayNew"
																										string text16 = _0024heeIMv._0024GSIWlx(443);
																										object obj104 = default;
																										bool flag41 = obj104 == null;
																										obj3 = 0;
																										if (!flag41)
																										{
																											// not recovered: Unmanaged memory load: [v764 @ X0_v110+18]
																											bool flag42 = (nint)0 == 0;
																											obj3 = 0;
																											if (!flag42)
																											{
																												object obj105 = obj104 + 32;
																												obj105 = text16;
																												// not recovered: Method not found @1833880
																												string text17 = _0024heeIMv._0024GSIWlx(444);
																												// not recovered: Unmanaged memory load: [v444 @ X20_v36-8]
																												object obj106 = 0 & 0xFFFFFFFEL;
																												bool flag43 = obj106 == null;
																												obj3 = 0;
																												if (!flag43)
																												{
																													object obj107 = obj104 + 40;
																													obj107 = text17;
																													// not recovered: Method not found @1833880
																													string text18 = _0024heeIMv._0024GSIWlx(445);
																													// not recovered: Unmanaged memory load: [v445 @ X20_v38-10]
																													bool flag44 = (nint)0 < (nint)2;
																													object obj108 = !flag44;
																													// not recovered: Unmanaged memory load: [v445 @ X20_v38-10]
																													object obj109 = -2;
																													bool flag45 = obj109 == null;
																													object obj110 = ~obj108;
																													object obj111 = obj110 | flag45;
																													obj3 = 0;
																													if (obj111 == null)
																													{
																														object obj112 = obj104 + 48;
																														obj112 = text18;
																														// not recovered: Method not found @1833880
																														string text19 = _0024heeIMv._0024GSIWlx(446);
																														// not recovered: Unmanaged memory load: [v189 @ X20_v40-18]
																														object obj113 = 0 & 0xFFFFFFFCL;
																														bool flag46 = obj113 == null;
																														obj3 = 0;
																														if (!flag46)
																														{
																															object obj114 = obj104 + 56;
																															obj114 = text19;
																															// not recovered: Method not found @1833880
																															object obj115 = obj23;
																															// not recovered: Unmanaged memory load: [v787 @ X8_v55+98]
																															object obj116 = 0;
																															// not recovered: Unmanaged memory load: [v787 @ X8_v55+98]
																															object obj117 = (nint)0 + (nint)48;
																															// not recovered: Method not found @1833880
																															// not recovered: Unknown call target operand: "SzArrayNew"
																															string text20 = _0024heeIMv._0024GSIWlx(447);
																															object obj118 = default;
																															bool flag47 = obj118 == null;
																															obj3 = 0;
																															if (flag47)
																															{
																																goto IL_1511;
																															}
																															// not recovered: Unmanaged memory load: [v793 @ X0_v131+18]
																															bool flag48 = (nint)0 == 0;
																															obj3 = 0;
																															if (!flag48)
																															{
																																object obj119 = obj118 + 32;
																																obj119 = text20;
																																// not recovered: Method not found @1833880
																																string text21 = _0024heeIMv._0024GSIWlx(448);
																																// not recovered: Unmanaged memory load: [v446 @ X20_v42-8]
																																object obj120 = 0 & 0xFFFFFFFEL;
																																bool flag49 = obj120 == null;
																																obj3 = 0;
																																if (!flag49)
																																{
																																	object obj121 = obj118 + 40;
																																	obj121 = text21;
																																	// not recovered: Method not found @1833880
																																	string text22 = _0024heeIMv._0024GSIWlx(449);
																																	// not recovered: Unmanaged memory load: [v447 @ X20_v44-10]
																																	bool flag50 = (nint)0 < (nint)2;
																																	object obj122 = !flag50;
																																	// not recovered: Unmanaged memory load: [v447 @ X20_v44-10]
																																	object obj123 = -2;
																																	bool flag51 = obj123 == null;
																																	object obj124 = ~obj122;
																																	object obj125 = obj124 | flag51;
																																	obj3 = 0;
																																	if (obj125 == null)
																																	{
																																		object obj126 = obj118 + 48;
																																		obj126 = text22;
																																		// not recovered: Method not found @1833880
																																		string text23 = _0024heeIMv._0024GSIWlx(450);
																																		// not recovered: Unmanaged memory load: [v448 @ X20_v46-18]
																																		object obj127 = 0 & 0xFFFFFFFCL;
																																		bool flag52 = obj127 == null;
																																		obj3 = 0;
																																		if (!flag52)
																																		{
																																			// not recovered: Unmanaged memory load: [3CD7DF0]
																																			object obj128 = 0;
																																			object obj129 = obj118 + 56;
																																			obj129 = text23;
																																			// not recovered: Method not found @1833880
																																			object obj130 = obj23;
																																			// not recovered: Unmanaged memory load: [v817 @ X8_v61+98]
																																			object obj131 = 0;
																																			// not recovered: Unmanaged memory load: [v817 @ X8_v61+98]
																																			object obj132 = (nint)0 + (nint)56;
																																			// not recovered: Method not found @1833880
																																			// not recovered: Unknown call target operand: "SzArrayNew"
																																			object obj133 = default;
																																			bool flag53 = obj133 == null;
																																			obj3 = 9;
																																			if (flag53)
																																			{
																																				goto IL_151c;
																																			}
																																			object obj134 = obj133;
																																			// not recovered: Unmanaged memory load: [v484 @ X0_v152+18]
																																			nint num4 = 0;
																																			// not recovered: Unmanaged memory load: [v822 @ X8_v63+FC]
																																			obj31 = num4 * 0;
																																			bool flag54 = (nint)obj31 < 37;
																																			object obj135 = !flag54;
																																			if (obj135 == null)
																																			{
																																				object obj136 = obj133 + 32;
																																				// not recovered: Unmanaged memory load: [3CDA3E8]
																																				object obj137 = 0;
																																				// not recovered: Method not found @3AE3D60
																																				object obj138 = obj23;
																																				// not recovered: Unmanaged memory load: [v829 @ X8_v67+98]
																																				object obj139 = 0;
																																				// not recovered: Unmanaged memory load: [v829 @ X8_v67+98]
																																				object obj140 = (nint)0 + (nint)64;
																																				// not recovered: Method not found @1833880
																																				object obj141 = obj23;
																																				// not recovered: Unmanaged memory load: [v833 @ X8_v69+98]
																																				object obj142 = 0;
																																				// not recovered: Unmanaged memory load: [A1E400]
																																				_ = 0;
																																				// not recovered: Unmanaged memory load: [v833 @ X8_v69+98]
																																				object obj143 = 0;
																																				// not recovered: Unmanaged memory load: [A1EC20]
																																				_ = 0;
																																				// not recovered: Unmanaged memory load: [v833 @ X8_v69+98]
																																				object obj144 = 0;
																																				// not recovered: Unmanaged memory load: [A20530]
																																				_ = 0;
																																				// not recovered: Unmanaged memory load: [v833 @ X8_v69+98]
																																				object obj145 = 0;
																																				// not recovered: Unmanaged memory load: [A1F260]
																																				_ = 0;
																																				// not recovered: Unmanaged memory load: [v833 @ X8_v69+98]
																																				object obj146 = 0;
																																				// not recovered: Unmanaged memory load: [A1E5B0]
																																				_ = 0;
																																				return;
																																			}
																																			goto IL_153a;
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																											goto IL_1503;
																										}
																										goto IL_1511;
																									}
																								}
																								goto IL_153a;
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
			goto IL_1503;
		}
		goto IL_1511;
		IL_1511:
		throw new NullReferenceException();
		IL_153a:
		object obj147 = 10653696 + 1401;
		object obj148 = 10645504 + 675;
		// not recovered: Method not found @1833D84
		goto IL_1567;
		IL_151c:
		object obj149 = 10809344 + 1;
		// not recovered: Method not found @1833D88
		goto IL_1567;
		IL_1567:
		throw new ArgumentNullException();
		IL_1503:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_1511;
	}
}
