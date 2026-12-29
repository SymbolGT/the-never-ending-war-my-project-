using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
[Token(Token = "0x200013E")]
public class TextureTiling : MonoBehaviour
{
	[Token(Token = "0x4000A9E")]
	[FieldOffset(Offset = "0x20")]
	public float metersPerRepeat = 2f;

	[Token(Token = "0x4000A9F")]
	[FieldOffset(Offset = "0x28")]
	private MaterialPropertyBlock _0024bCgbwM;

	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x1B0A858", Offset = "0x1B06858", Length = "0x4")]
	private void OnEnable()
	{
		_0024oPAAje();
	}

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x1B0AA30", Offset = "0x1B06A30", Length = "0x4")]
	private void OnValidate()
	{
		_0024oPAAje();
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x1B0A85C", Offset = "0x1B0685C", Length = "0x1D4")]
	private void _0024oPAAje()
	{
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj = 0;
		// not recovered: Method not found @1E45870
		UnityEngine.Object obj2 = default;
		if (!obj2)
		{
			return;
		}
		Material sharedMaterial = ((Renderer)obj2).sharedMaterial;
		if ((bool)sharedMaterial)
		{
			object obj3 = this + 40;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4988]
				object obj5 = 0;
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				obj3 = materialPropertyBlock;
				// not recovered: Method not found @1833880
			}
			Transform transform = base.transform;
			Vector3 lossyScale = transform.lossyScale;
			((Renderer)obj2).GetPropertyBlock(_0024bCgbwM);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			object obj7 = default;
			object obj8 = default;
			object obj6 = obj7 - obj8;
			bool flag2 = (nint)obj6 < 0;
			bool flag3 = obj6 == null;
			object obj9 = obj7 ^ obj8;
			object obj10 = obj7 ^ obj6;
			object obj11 = obj9 & obj10;
			bool flag4 = (nint)obj11 < 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8))
			{
			}
			bool flag5 = flag2 == flag4;
			object obj12 = !flag3;
			object obj13 = flag5 & obj12;
			object obj14 = ~obj13;
			if (obj14 == null)
			{
			}
			// not recovered: Unmanaged memory load: [3CDB6F8]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [A1DB10]
			object obj16 = default;
			if ((nint)obj16 < 0)
			{
			}
			float num = metersPerRepeat;
			// not recovered: Unmanaged memory load: [A1DBB4]
			float num2;
			if (num < 0f)
			{
				// not recovered: Unmanaged memory load: [A1DBB4]
				num2 = 0f;
			}
			else
			{
				num2 = metersPerRepeat;
			}
			Vector4 value = (Vector4)(obj8 / num2);
			_0024bCgbwM.SetVector((string)obj15, value);
			((Renderer)obj2).SetPropertyBlock((MaterialPropertyBlock)obj3);
		}
	}

	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x1B0AA34", Offset = "0x1B06A34", Length = "0x10")]
	public TextureTiling()
	{
	}
}
