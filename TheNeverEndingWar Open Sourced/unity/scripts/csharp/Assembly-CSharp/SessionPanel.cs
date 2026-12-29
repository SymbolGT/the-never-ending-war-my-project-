using System.Collections.Generic;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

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
	private struct _0024tFhRdz(string _1, char _2, bool _3 = true)
	{
		[Token(Token = "0x40007C4")]
		[FieldOffset(Offset = "0x0")]
		public string _0024EBEeve = null;

		[Token(Token = "0x40007C5")]
		[FieldOffset(Offset = "0x8")]
		public char _0024bKtEIi = '\0';

		[Token(Token = "0x40007C6")]
		[FieldOffset(Offset = "0xA")]
		public bool _0024mdLGHL = false;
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
	}

	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x1ACB9A0", Offset = "0x1AC79A0", Length = "0xA4")]
	private static bool _0024MLmxXw()
	{
		return false;
	}

	[Token(Token = "0x60005EE")]
	[Address(RVA = "0x1ACBA44", Offset = "0x1AC7A44", Length = "0xC40")]
	private void _0024sNXEUP(GameMenu _1)
	{
	}

	[Token(Token = "0x60005EF")]
	[Address(RVA = "0x1ACF710", Offset = "0x1ACB710", Length = "0x238")]
	private Transform _0024cYZzeC(GameMenu _1, Transform _2, string _3, int _4, float _5, float _6, out TextMeshPro _7)
	{
		_7 = null;
		return null;
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x1ACF948", Offset = "0x1ACB948", Length = "0xE4")]
	private _0024bRKHXS _0024pfEITz(GameMenu _1, Transform _2, float _3, int _4, float _5, string _6, char _7, bool _8, Color _9)
	{
		return null;
	}

	[Token(Token = "0x60005F1")]
	[Address(RVA = "0x1ACE8AC", Offset = "0x1ACA8AC", Length = "0x298")]
	private void _0024UkzrLj(GameMenu _1, Transform _2, float _3)
	{
	}

	[Token(Token = "0x60005F2")]
	[Address(RVA = "0x1ACEC9C", Offset = "0x1ACAC9C", Length = "0x288")]
	private void _0024XhOLFe(GameMenu _1, Transform _2, float _3)
	{
	}

	[Token(Token = "0x60005F3")]
	[Address(RVA = "0x1ACF184", Offset = "0x1ACB184", Length = "0x4C0")]
	private void _0024NpgdcJ(GameMenu _1, Transform _2, float _3, float _4)
	{
	}

	[Token(Token = "0x60005F4")]
	[Address(RVA = "0x1ACFA2C", Offset = "0x1ACBA2C", Length = "0x154")]
	private _0024bRKHXS _0024mdMezj(GameMenu _1, Vector3 _2, Vector2 _3, string _4, char _5)
	{
		return null;
	}

	[Token(Token = "0x60005F5")]
	[Address(RVA = "0x1ACEB44", Offset = "0x1ACAB44", Length = "0x158")]
	private void _0024TRBqlv(GameMenu _1, Transform _2, float _3)
	{
	}

	[Token(Token = "0x60005F6")]
	[Address(RVA = "0x1ACEF24", Offset = "0x1ACAF24", Length = "0x260")]
	private void _0024nzUpwQ(GameMenu _1, Transform _2, float _3)
	{
	}

	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x1ACE5E0", Offset = "0x1ACA5E0", Length = "0x2CC")]
	private _0024bRKHXS _0024fBaelb(GameMenu _1, Transform _2, Vector3 _3, Vector2 _4, float _5, TextAlignmentOptions _6)
	{
		return null;
	}

	[Token(Token = "0x60005F8")]
	[Address(RVA = "0x1ACF644", Offset = "0x1ACB644", Length = "0xCC")]
	private void _0024YggZrO(Renderer _1, Color _2)
	{
	}

	[Token(Token = "0x60005F9")]
	[Address(RVA = "0x1ACFB80", Offset = "0x1ACBB80", Length = "0x64")]
	private static void _0024rZQRfi(TextMeshPro _1, string _2)
	{
	}

	[Token(Token = "0x60005FA")]
	[Address(RVA = "0x1ACFBE4", Offset = "0x1ACBBE4", Length = "0x6C")]
	private static void _0024WgleKw(Transform _1, bool _2)
	{
	}

	[Token(Token = "0x60005FB")]
	[Address(RVA = "0x1ACFC50", Offset = "0x1ACBC50", Length = "0x7C")]
	private static string _0024UKbGWK(string _1, bool _2)
	{
		return null;
	}

	[Token(Token = "0x60005FC")]
	[Address(RVA = "0x1ACFCCC", Offset = "0x1ACBCCC", Length = "0x134")]
	private void _0024qIqkxK(params _0024tFhRdz[] _1)
	{
	}

	[Token(Token = "0x60005FD")]
	[Address(RVA = "0x1ACFE00", Offset = "0x1ACBE00", Length = "0x98")]
	private static void _0024bCBIFm(_0024bRKHXS _1, _0024tFhRdz _2)
	{
	}

	[Token(Token = "0x60005FE")]
	[Address(RVA = "0x1ACC684", Offset = "0x1AC8684", Length = "0x1760")]
	private void _0024eNwMRL(SessionRules _1)
	{
	}

	[Token(Token = "0x60005FF")]
	[Address(RVA = "0x1ACFFD4", Offset = "0x1ACBFD4", Length = "0x108")]
	private static _0024tFhRdz _0024pEpNff(Badge _1, Badge _2)
	{
		return default;
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x1ACFE98", Offset = "0x1ACBE98", Length = "0x13C")]
	private static string _0024BbpzJf(SessionRules.Tab _1)
	{
		return null;
	}

	[Token(Token = "0x6000601")]
	[Address(RVA = "0x1ACDDE4", Offset = "0x1AC9DE4", Length = "0x4B8")]
	private void _0024INLnIz(SessionRules _1)
	{
	}

	[Token(Token = "0x6000602")]
	[Address(RVA = "0x1AD00DC", Offset = "0x1ACC0DC", Length = "0x6C")]
	private static bool _0024lOlcpa(_0024bRKHXS _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000603")]
	[Address(RVA = "0x1ACE29C", Offset = "0x1ACA29C", Length = "0x344")]
	private void _0024UXrqDj(_0024bRKHXS _1, SessionRules _2)
	{
	}

	[Token(Token = "0x6000604")]
	[Address(RVA = "0x1AD0148", Offset = "0x1ACC148", Length = "0x1DC")]
	public SessionPanel()
	{
	}
}
