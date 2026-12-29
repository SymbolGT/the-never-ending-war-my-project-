using UnityEngine;

[Token(Token = "0x2000205")]
public class TeamDoor : MonoBehaviour
{
	[Token(Token = "0x4001577")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x4001578")]
	[FieldOffset(Offset = "0x28")]
	public Renderer field;

	[Range(0f, 1f)]
	[Token(Token = "0x4001579")]
	[FieldOffset(Offset = "0x30")]
	public float fieldAlpha;

	[Token(Token = "0x400157A")]
	[FieldOffset(Offset = "0x34")]
	public float pulseSpeed;

	[Token(Token = "0x400157B")]
	[FieldOffset(Offset = "0x38")]
	private Collider _0024aOFTmT;

	[Token(Token = "0x400157C")]
	[FieldOffset(Offset = "0x40")]
	private MaterialPropertyBlock _0024QgoKIX;

	[Token(Token = "0x60010E7")]
	[Address(RVA = "0x1A19068", Offset = "0x1A15068", Length = "0x128")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4880]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj2 = 0;
		// not recovered: Method not found @1E45870
		object obj3 = this + 56;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj5 = this + 64;
		obj5 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v57 @ X22_v3-18]
		if ((bool)(Object)0)
		{
			field.enabled = false;
		}
		if ((bool)(Object)obj3)
		{
			((Collider)obj3).enabled = false;
		}
	}

	[Token(Token = "0x60010E8")]
	[Address(RVA = "0x1A19190", Offset = "0x1A15190", Length = "0x28C")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		bool flag3;
		if (!MapVote._0024TuhcKq)
		{
			bool flag = Traitors._0024RNniif;
			// not recovered: Unmanaged memory load: [v80 @ X8_v7+10]
			object obj4 = 0 & 0x80000000L;
			bool flag2 = obj4 == null;
			object obj5 = !flag2;
			flag3 = false;
			if (obj5 == null)
			{
				bool flag4 = !flag;
				object obj6 = !flag4;
				flag3 = false;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [v80 @ X8_v7+10]
					if ((nint)0 == team)
					{
						goto IL_001a;
					}
					// not recovered: Unmanaged memory load: [3CD5540]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v140 @ X0_v40+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v341 @ X8_v23+14]
					bool flag5 = (nint)0 == 0;
					flag3 = flag5;
				}
			}
			goto IL_0028;
		}
		goto IL_001a;
		IL_001a:
		flag3 = false;
		goto IL_0028;
		IL_0028:
		if ((bool)_0024aOFTmT)
		{
			bool flag6 = _0024aOFTmT.enabled;
			if (flag3 != flag6)
			{
				_0024aOFTmT.enabled = flag3;
				object obj10 = 0;
			}
		}
		if ((bool)field)
		{
			bool flag7 = field.enabled;
			bool flag8 = flag3 == flag7;
			bool flag9 = false;
			if (!flag8)
			{
				field.enabled = flag3;
				object obj10 = 0;
				flag9 = flag3;
			}
			if (flag3)
			{
				Color color = Teams._0024puazkm(team);
				float time = Time.time;
				float num = time * pulseSpeed;
				// not recovered: Method not found @3AE3DE0
				// not recovered: Unmanaged memory load: [3CD4C28]
				object obj11 = 0;
				Color value = default;
				_0024QgoKIX.SetColor((string)obj11, value);
				field.SetPropertyBlock(_0024QgoKIX);
			}
		}
	}

	[Token(Token = "0x60010E9")]
	[Address(RVA = "0x1A19680", Offset = "0x1A15680", Length = "0x14")]
	public TeamDoor()
	{
		// not recovered: Unmanaged memory load: [A1C5D8]
		fieldAlpha = 0f;
		base._002Ector();
	}
}
