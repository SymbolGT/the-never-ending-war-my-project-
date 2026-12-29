using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.XR;

[DefaultExecutionOrder(-200)]
[Token(Token = "0x200013F")]
public class Turning : MonoBehaviour
{
	[Token(Token = "0x2000140")]
	public enum Mode
	{
		[Token(Token = "0x4000AB0")]
		Snap,
		[Token(Token = "0x4000AB1")]
		Smooth,
		[Token(Token = "0x4000AB2")]
		Off
	}

	[Token(Token = "0x4000AA0")]
	private const string _0024MQsgpe = "turn_mode";

	[Token(Token = "0x4000AA1")]
	private const string _0024iXTgrA = "turn_rate";

	[Token(Token = "0x4000AA2")]
	public const float _0024AFHhvX = 45f;

	[Token(Token = "0x4000AA3")]
	public const float _0024YFuqXG = 210f;

	[Token(Token = "0x4000AA4")]
	[FieldOffset(Offset = "0x20")]
	public float flickOn;

	[Token(Token = "0x4000AA5")]
	[FieldOffset(Offset = "0x24")]
	public float flickOff;

	[Token(Token = "0x4000AA6")]
	[FieldOffset(Offset = "0x28")]
	public float deadzone;

	[Token(Token = "0x4000AA7")]
	[FieldOffset(Offset = "0x2C")]
	public float maxVertical;

	[Token(Token = "0x4000AA8")]
	[FieldOffset(Offset = "0x30")]
	public float snapCooldown;

	[Token(Token = "0x4000AA9")]
	[FieldOffset(Offset = "0x34")]
	private bool _0024RACJsp;

	[Token(Token = "0x4000AAA")]
	[FieldOffset(Offset = "0x38")]
	private float _0024EhZFTf;

	[Token(Token = "0x4000AAB")]
	[FieldOffset(Offset = "0x3C")]
	private Mode _0024vyBVrE;

	[Token(Token = "0x4000AAC")]
	[FieldOffset(Offset = "0x40")]
	private float _0024PRQVSc;

	[Token(Token = "0x4000AAD")]
	[FieldOffset(Offset = "0x44")]
	private float _0024oSFSZA;

	[Token(Token = "0x4000AAE")]
	[FieldOffset(Offset = "0x48")]
	private InputDevice _0024PPFnpZ;

	[Token(Token = "0x1700011E")]
	public static Mode _0024ZMneaX
	{
		[Token(Token = "0x60008B0")]
		[Address(RVA = "0x1B0AA44", Offset = "0x1B06A44", Length = "0x5C")]
		get
		{
			return Mode.Snap;
		}
		[Token(Token = "0x60008B1")]
		[Address(RVA = "0x1B0AAA0", Offset = "0x1B06AA0", Length = "0x54")]
		set
		{
		}
	}

	[Token(Token = "0x1700011F")]
	public static float _0024TuhcKq
	{
		[Token(Token = "0x60008B2")]
		[Address(RVA = "0x1B0AAF4", Offset = "0x1B06AF4", Length = "0x4C")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x60008B3")]
		[Address(RVA = "0x1B0AB40", Offset = "0x1B06B40", Length = "0x70")]
		set
		{
		}
	}

	[Token(Token = "0x60008B4")]
	[Address(RVA = "0x1B0ABB0", Offset = "0x1B06BB0", Length = "0x20C")]
	public static string _0024TENVPB()
	{
		return null;
	}

	[Token(Token = "0x60008B5")]
	[Address(RVA = "0x1B0ADBC", Offset = "0x1B06DBC", Length = "0x4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008B6")]
	[Address(RVA = "0x1B0ADC0", Offset = "0x1B06DC0", Length = "0x34")]
	private void _0024nuqtXv()
	{
	}

	[Token(Token = "0x60008B7")]
	[Address(RVA = "0x1B0ADF4", Offset = "0x1B06DF4", Length = "0x2BC")]
	private void Update()
	{
	}

	[Token(Token = "0x60008B8")]
	[Address(RVA = "0x1B0B0B0", Offset = "0x1B070B0", Length = "0x24")]
	public static void _0024BcfdfY(int _1)
	{
	}

	[Token(Token = "0x60008B9")]
	[Address(RVA = "0x1B0B0D4", Offset = "0x1B070D4", Length = "0x28")]
	public Turning()
	{
	}
}
