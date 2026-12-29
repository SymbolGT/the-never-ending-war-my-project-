using UnityEngine;

[ExecuteAlways]
[Token(Token = "0x2000109")]
public class RetroStyle : MonoBehaviour
{
	[Range(0f, 0.02f)]
	[Token(Token = "0x400090B")]
	[FieldOffset(Offset = "0x20")]
	public float vertexWobble;

	[Range(0f, 1f)]
	[Token(Token = "0x400090C")]
	[FieldOffset(Offset = "0x24")]
	public float textureWarp;

	[Range(0f, 64f)]
	[Token(Token = "0x400090D")]
	[FieldOffset(Offset = "0x28")]
	public int colorLevels;

	[Range(0f, 1f)]
	[Token(Token = "0x400090E")]
	[FieldOffset(Offset = "0x2C")]
	public float ditherStrength;

	[Token(Token = "0x600075D")]
	[Address(RVA = "0x1AEF9F0", Offset = "0x1AEB9F0", Length = "0x4")]
	private void OnEnable()
	{
		_0024wpptCW();
	}

	[Token(Token = "0x600075E")]
	[Address(RVA = "0x1AEFAC0", Offset = "0x1AEBAC0", Length = "0x4")]
	private void OnValidate()
	{
		_0024wpptCW();
	}

	[Token(Token = "0x600075F")]
	[Address(RVA = "0x1AEFAC4", Offset = "0x1AEBAC4", Length = "0x6C")]
	private void Update()
	{
		if (!Application.isPlaying)
		{
			_0024wpptCW();
		}
	}

	[Token(Token = "0x6000760")]
	[Address(RVA = "0x1AEFB30", Offset = "0x1AEBB30", Length = "0xBC")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD5170]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5178]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5180]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA9B8]
		object obj4 = 0;
		Shader.SetGlobalFloat((string)obj, 0f);
		Shader.SetGlobalFloat((string)obj2, 0f);
		Shader.SetGlobalFloat((string)obj3, 0f);
		Shader.SetGlobalFloat((string)obj4, 0f);
	}

	[Token(Token = "0x6000761")]
	[Address(RVA = "0x1AEF9F4", Offset = "0x1AEB9F4", Length = "0xCC")]
	private void _0024wpptCW()
	{
		// not recovered: Unmanaged memory load: [3CD5170]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5178]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5180]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA9B8]
		object obj4 = 0;
		Shader.SetGlobalFloat((string)obj, vertexWobble);
		Shader.SetGlobalFloat((string)obj2, textureWarp);
		Shader.SetGlobalFloat((string)obj3, colorLevels);
		Shader.SetGlobalFloat((string)obj4, ditherStrength);
	}

	[Token(Token = "0x6000762")]
	[Address(RVA = "0x1AEFBEC", Offset = "0x1AEBBEC", Length = "0x20")]
	public RetroStyle()
	{
		// not recovered: Unmanaged memory load: [A1D388]
		vertexWobble = 0f;
		colorLevels = 24;
		base._002Ector();
	}
}
