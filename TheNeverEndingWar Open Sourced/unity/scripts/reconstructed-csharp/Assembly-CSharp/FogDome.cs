using UnityEngine;

[Token(Token = "0x200018F")]
public class FogDome : MonoBehaviour
{
	[Token(Token = "0x4000F98")]
	[FieldOffset(Offset = "0x20")]
	public DayNightAtmosphere atmosphere;

	[Token(Token = "0x4000F99")]
	[FieldOffset(Offset = "0x28")]
	public WarZone zone;

	[Token(Token = "0x4000F9A")]
	[FieldOffset(Offset = "0x30")]
	private Renderer _0024TfsarM;

	[Token(Token = "0x4000F9B")]
	[FieldOffset(Offset = "0x38")]
	private Transform _0024cqjEoc;

	[Token(Token = "0x4000F9C")]
	[FieldOffset(Offset = "0x40")]
	private MaterialPropertyBlock _0024GvxjQV;

	[Token(Token = "0x4000F9D")]
	private static readonly int _0024JnWSGJ;

	[Token(Token = "0x4000F9E")]
	private static readonly int _0024NsTuFb;

	[Token(Token = "0x4000F9F")]
	private static readonly int _0024nqmRyl;

	[Token(Token = "0x6000C5B")]
	[Address(RVA = "0x19A3DF4", Offset = "0x199FDF4", Length = "0xB0")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 48;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj4 = 0;
		((Renderer)obj2).enabled = false;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj5 = this + 64;
		obj5 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000C5C")]
	[Address(RVA = "0x19A3EA4", Offset = "0x199FEA4", Length = "0x2CC")]
	private void LateUpdate()
	{
		object obj = this + 56;
		bool flag = (Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			Camera main2 = Camera.main;
			Transform transform = main2.transform;
			obj = transform;
			// not recovered: Method not found @1833880
		}
		Vector3 vector = default;
		bool flag4;
		if ((bool)zone)
		{
			Vector3 position = _0024cqjEoc.position;
			bool flag3 = zone._0024OuRpsO(vector);
			flag4 = flag3;
		}
		else
		{
			flag4 = false;
		}
		bool flag5 = _0024TfsarM.enabled;
		if (flag4 != flag5)
		{
			_0024TfsarM.enabled = flag4;
		}
		if (!flag4)
		{
			return;
		}
		Transform transform2 = base.transform;
		Vector3 vector2 = Drones._0024ToTwhx(_0024cqjEoc);
		transform2.position = vector;
		Color fogColor = RenderSettings.fogColor;
		if ((bool)atmosphere)
		{
		}
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj3 = 0;
		_0024GvxjQV.SetColor((string)obj3, (Color)vector);
		WarZone warZone = zone;
		if (~(warZone.plains ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CD61E0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v312 @ X0_v29+98]
			object obj6 = 0;
			bool flag6 = atmosphere;
			bool flag7 = !flag6;
			float value = 0f;
			if (!flag7)
			{
				value = atmosphere._0024ZMneaX;
			}
			_0024GvxjQV.SetFloat((int)obj6, value);
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v322 @ X8_v16+98]
			object obj8 = 0;
			float num = Weather._0024RDPaOs;
			MaterialPropertyBlock materialPropertyBlock = _0024GvxjQV;
			// not recovered: Unmanaged memory load: [v216 @ X8_v17+4]
			materialPropertyBlock.SetFloat(0, num);
			object obj9 = obj4;
			// not recovered: Unmanaged memory load: [v324 @ X8_v18+98]
			object obj10 = 0;
			Vector3 vector3 = Weather._0024yOjqiO;
			MaterialPropertyBlock materialPropertyBlock2 = _0024GvxjQV;
			// not recovered: Unmanaged memory load: [v217 @ X8_v19+8]
			materialPropertyBlock2.SetVector(0, (Vector4)num);
		}
		_0024TfsarM.SetPropertyBlock(_0024GvxjQV);
	}

	[Token(Token = "0x6000C5D")]
	[Address(RVA = "0x19A4170", Offset = "0x19A0170", Length = "0x8")]
	public FogDome()
	{
	}

	[Token(Token = "0x6000C5E")]
	[Address(RVA = "0x19A4178", Offset = "0x19A0178", Length = "0xC8")]
	static FogDome()
	{
		// not recovered: Unmanaged memory load: [3CD61E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD61E0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD61F0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD61F8]
		object obj4 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v3+98]
		object obj6 = 0;
		obj6 = num;
		int num2 = Shader.PropertyToID((string)obj3);
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+98]
		object obj8 = 0;
		int num3 = Shader.PropertyToID((string)obj4);
		object obj9 = obj2;
		// not recovered: Unmanaged memory load: [v69 @ X8_v7+98]
		object obj10 = 0;
	}
}
