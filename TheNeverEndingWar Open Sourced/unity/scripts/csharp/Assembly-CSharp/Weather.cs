using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000221")]
public class Weather : MonoBehaviour
{
	[Token(Token = "0x2000222")]
	public enum Kind
	{
		[Token(Token = "0x4001702")]
		Clear,
		[Token(Token = "0x4001703")]
		Rain,
		[Token(Token = "0x4001704")]
		Storm
	}

	[CompilerGenerated]
	[Token(Token = "0x40016DE")]
	private static Weather _0024mfPWrw;

	[Token(Token = "0x40016DF")]
	public const byte _0024yMATpl = 49;

	[Token(Token = "0x40016E0")]
	[FieldOffset(Offset = "0x20")]
	public int treelineMap;

	[Token(Token = "0x40016E1")]
	[FieldOffset(Offset = "0x24")]
	public int plainsMap;

	[Token(Token = "0x40016E2")]
	[FieldOffset(Offset = "0x28")]
	public int suburbsMap;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E3")]
	[FieldOffset(Offset = "0x2C")]
	public float treelineRain;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E4")]
	[FieldOffset(Offset = "0x30")]
	public float plainsStorm;

	[Range(0f, 1f)]
	[Token(Token = "0x40016E5")]
	[FieldOffset(Offset = "0x34")]
	public float suburbsStorm;

	[Token(Token = "0x40016E6")]
	[FieldOffset(Offset = "0x38")]
	public Vector2 strikeWait;

	[Token(Token = "0x40016E7")]
	[FieldOffset(Offset = "0x40")]
	public Vector2 strikeRange;

	[Token(Token = "0x40016E8")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] thunder;

	[Token(Token = "0x40016E9")]
	[FieldOffset(Offset = "0x50")]
	public Vector2 thunderPitch;

	[Range(0f, 1f)]
	[Token(Token = "0x40016EA")]
	[FieldOffset(Offset = "0x58")]
	public float thunderVolume;

	[Token(Token = "0x40016EB")]
	[FieldOffset(Offset = "0x60")]
	public Material boltMaterial;

	[Token(Token = "0x40016EC")]
	[FieldOffset(Offset = "0x68")]
	public float boltDistance;

	[CompilerGenerated]
	[Token(Token = "0x40016ED")]
	[FieldOffset(Offset = "0x6C")]
	private Kind _0024upDWSU;

	[Token(Token = "0x40016EE")]
	[FieldOffset(Offset = "0x70")]
	private readonly byte[] _0024wIWRcb;

	[Token(Token = "0x40016EF")]
	[FieldOffset(Offset = "0x78")]
	private int _0024LBQNJc;

	[Token(Token = "0x40016F0")]
	[FieldOffset(Offset = "0x7C")]
	private float _0024kAmTuj;

	[Token(Token = "0x40016F1")]
	[FieldOffset(Offset = "0x80")]
	private float _0024QuGNme;

	[Token(Token = "0x40016F2")]
	[FieldOffset(Offset = "0x84")]
	private float _0024YfiOsU;

	[Token(Token = "0x40016F3")]
	[FieldOffset(Offset = "0x88")]
	private float _0024LSIrkz;

	[Token(Token = "0x40016F4")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024sDIfqC;

	[Token(Token = "0x40016F5")]
	[FieldOffset(Offset = "0x90")]
	private float _0024jwIBkF;

	[Token(Token = "0x40016F6")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 _0024Eezaix;

	[Token(Token = "0x40016F7")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024bjMRHI;

	[Token(Token = "0x40016F8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024qNDMlH;

	[Token(Token = "0x40016F9")]
	[FieldOffset(Offset = "0xA8")]
	private readonly AudioSource[] _0024QBFxxl;

	[Token(Token = "0x40016FA")]
	[FieldOffset(Offset = "0xB0")]
	private readonly AudioLowPassFilter[] _0024oHmIev;

	[Token(Token = "0x40016FB")]
	[FieldOffset(Offset = "0xB8")]
	private readonly Vector3[] _0024BJsFyT;

	[Token(Token = "0x40016FC")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024uiSQPF;

	[Token(Token = "0x40016FD")]
	[FieldOffset(Offset = "0xC4")]
	private int _0024QEvtyq;

	[Token(Token = "0x40016FE")]
	[FieldOffset(Offset = "0xC8")]
	private LineRenderer _0024JEicVT;

	[Token(Token = "0x40016FF")]
	[FieldOffset(Offset = "0xD0")]
	private LineRenderer _0024yuSxIb;

	[Token(Token = "0x4001700")]
	[FieldOffset(Offset = "0xD8")]
	private LineRenderer _0024MVBIxG;

	[Token(Token = "0x17000268")]
	public static Weather _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x1A595DC", Offset = "0x1A555DC", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x1A59624", Offset = "0x1A55624", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000269")]
	public Kind _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600123F")]
		[Address(RVA = "0x1A5967C", Offset = "0x1A5567C", Length = "0x8")]
		get
		{
			return Kind.Clear;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001240")]
		[Address(RVA = "0x1A59684", Offset = "0x1A55684", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700026A")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x6001241")]
		[Address(RVA = "0x1A5968C", Offset = "0x1A5568C", Length = "0xD4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700026B")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x6001242")]
		[Address(RVA = "0x1A59760", Offset = "0x1A55760", Length = "0xD4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700026C")]
	public static float _0024RDPaOs
	{
		[Token(Token = "0x6001243")]
		[Address(RVA = "0x1A59834", Offset = "0x1A55834", Length = "0xC8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700026D")]
	public static Vector3 _0024yOjqiO
	{
		[Token(Token = "0x6001244")]
		[Address(RVA = "0x1A598FC", Offset = "0x1A558FC", Length = "0xF8")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001245")]
	[Address(RVA = "0x1A599F4", Offset = "0x1A559F4", Length = "0x2E0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001246")]
	[Address(RVA = "0x1A59CD4", Offset = "0x1A55CD4", Length = "0x140")]
	private LineRenderer _0024DOWDCx(string _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6001247")]
	[Address(RVA = "0x1A59E14", Offset = "0x1A55E14", Length = "0x200")]
	private void Update()
	{
	}

	[Token(Token = "0x6001248")]
	[Address(RVA = "0x1A5A014", Offset = "0x1A56014", Length = "0x80")]
	private Kind _0024BFtLtT(int _1)
	{
		return Kind.Clear;
	}

	[Token(Token = "0x6001249")]
	[Address(RVA = "0x1A5A094", Offset = "0x1A56094", Length = "0x18C")]
	private void _0024NRrXYv(byte _1, byte _2, bool _3)
	{
	}

	[Token(Token = "0x600124A")]
	[Address(RVA = "0x1A5AC08", Offset = "0x1A56C08", Length = "0x3C")]
	private bool _0024PqxNer(Kind _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x600124B")]
	[Address(RVA = "0x1A5AC44", Offset = "0x1A56C44", Length = "0x1CC")]
	public void _0024nQQeuE(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x600124C")]
	[Address(RVA = "0x1A5A220", Offset = "0x1A56220", Length = "0x23C")]
	public void _0024bEpeKx(byte _1, byte _2)
	{
	}

	[Token(Token = "0x600124D")]
	[Address(RVA = "0x1A5AF9C", Offset = "0x1A56F9C", Length = "0x88C")]
	private void _0024cvGoXg(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x600124E")]
	[Address(RVA = "0x1A5A45C", Offset = "0x1A5645C", Length = "0x370")]
	private void _0024LIIKuO()
	{
	}

	[Token(Token = "0x600124F")]
	[Address(RVA = "0x1A5A7CC", Offset = "0x1A567CC", Length = "0x43C")]
	private void _0024AvJPvy()
	{
	}

	[Token(Token = "0x6001250")]
	[Address(RVA = "0x1A5B828", Offset = "0x1A57828", Length = "0x194")]
	public Weather()
	{
	}
}
