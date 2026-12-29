using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001B6")]
public class HillZone : MonoBehaviour
{
	[Token(Token = "0x40012B0")]
	[FieldOffset(Offset = "0x20")]
	public float radius;

	[Token(Token = "0x40012B1")]
	[FieldOffset(Offset = "0x24")]
	public float height;

	[Token(Token = "0x40012B2")]
	[FieldOffset(Offset = "0x28")]
	public int segments = 48;

	[Token(Token = "0x40012B3")]
	[FieldOffset(Offset = "0x30")]
	public TMP_FontAsset font;

	[Token(Token = "0x40012B4")]
	[FieldOffset(Offset = "0x38")]
	public Material overlay;

	[Token(Token = "0x40012B5")]
	[FieldOffset(Offset = "0x40")]
	public float nearSize;

	[Token(Token = "0x40012B6")]
	[FieldOffset(Offset = "0x44")]
	public float farSize;

	[Token(Token = "0x40012B7")]
	[FieldOffset(Offset = "0x48")]
	public float fadeNear;

	[Token(Token = "0x40012B8")]
	[FieldOffset(Offset = "0x4C")]
	public float fadeFar;

	[Range(0f, 1f)]
	[Token(Token = "0x40012B9")]
	[FieldOffset(Offset = "0x50")]
	public float farAlpha;

	[Token(Token = "0x40012BA")]
	[FieldOffset(Offset = "0x54")]
	public float hideBeyond;

	[Token(Token = "0x40012BB")]
	[FieldOffset(Offset = "0x58")]
	private LineRenderer _0024rWzBJY;

	[Token(Token = "0x40012BC")]
	[FieldOffset(Offset = "0x60")]
	private Renderer _0024FJQHHb;

	[Token(Token = "0x40012BD")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024OfKwHV;

	[Token(Token = "0x40012BE")]
	[FieldOffset(Offset = "0x70")]
	private TextMeshPro _0024eoiPQc;

	[Token(Token = "0x40012BF")]
	[FieldOffset(Offset = "0x78")]
	private MaterialPropertyBlock _0024uaKupi;

	[Token(Token = "0x40012C0")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024enaxlY;

	[Token(Token = "0x40012C1")]
	[FieldOffset(Offset = "0x81")]
	private bool _0024TTgcit;

	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0x19E3FD4", Offset = "0x19DFFD4", Length = "0x98")]
	public bool _0024pDWGUj(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				object obj2 = default;
				object obj = obj2 - obj2;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)(-1.0)))
				{
					double num = (double)height + 1.0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num))
					{
						object obj3 = _1 - _1;
						object obj5 = default;
						object obj4 = obj5 - obj5;
						object obj6 = obj3 * obj3;
						object obj7 = obj4 * obj4;
						object obj8 = obj6 + obj7;
						float num2 = radius * radius;
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2);
						object obj9 = !flag;
						float num3 = (float)obj8 - num2;
						bool flag2 = num3 == 0f;
						object obj10 = ~obj9;
						return (byte)((obj10 | flag2) ? 1 : 0) != 0;
					}
				}
				return false;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0x19E406C", Offset = "0x19E006C", Length = "0x7DC")]
	private void _0024JnRunL()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6110]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD6D78]
		object obj5 = 0;
		_0024enaxlY = true;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 120;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
		Shader shader = Shader.Find((string)obj2);
		Material sharedMaterial = new Material(shader);
		GameObject gameObject = new GameObject((string)obj5);
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD6098]
		object obj7 = 0;
		transform.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj8 = this + 88;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		((LineRenderer)obj8).useWorldSpace = false;
		((LineRenderer)obj8).loop = true;
		_0024rWzBJY.positionCount = segments;
		LineRenderer lineRenderer = _0024rWzBJY;
		// not recovered: Unmanaged memory load: [A1D9F8]
		lineRenderer.widthMultiplier = 0f;
		((Renderer)obj8).sharedMaterial = sharedMaterial;
		((Renderer)obj8).shadowCastingMode = ShadowCastingMode.Off;
		int num = segments;
		if (segments >= 1)
		{
			float num3 = default;
			float num2 = num3;
			object obj10 = 0;
			int num4 = 0;
			object obj13 = default;
			object obj14 = default;
			bool flag;
			do
			{
				int num5 = num4;
				// not recovered: Unmanaged memory load: [A1DE50]
				object obj11 = (nint)num5 * (nint)0;
				object obj12 = obj11 + obj11;
				int num6 = obj12 / num;
				// not recovered: Method not found @3AE3E00
				float num7 = (float)obj13 * radius;
				Vector3 position = (Vector3)(obj14 * radius);
				((LineRenderer)obj8).SetPosition(num4, position);
				num = segments;
				num4++;
				flag = num4 < segments;
				num2 = radius;
				obj10 = 0;
			}
			while (flag);
		}
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		// not recovered: Unmanaged memory load: [3CD48E0]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD6D80]
		object obj16 = 0;
		// not recovered: Method not found @1E8AD04
		UnityEngine.Object obj17 = default;
		UnityEngine.Object.Destroy(obj17);
		gameObject2.name = (string)obj16;
		Transform transform2 = gameObject2.transform;
		Transform parent2 = base.transform;
		transform2.SetParent(parent2, worldPositionStays: false);
		Transform transform3 = gameObject2.transform;
		transform3.localPosition = (Vector3)0;
		Transform transform4 = gameObject2.transform;
		// not recovered: Unmanaged memory load: [3CD48E8]
		object obj18 = 0;
		Vector3 localScale = (Vector3)(radius + radius);
		transform4.localScale = localScale;
		// not recovered: Method not found @1E8AD04
		object obj19 = this + 96;
		object obj20 = default;
		obj19 = obj20;
		// not recovered: Method not found @1833880
		((Renderer)obj19).sharedMaterial = sharedMaterial;
		((Renderer)obj19).shadowCastingMode = ShadowCastingMode.Off;
		GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		// not recovered: Unmanaged memory load: [3CD6D88]
		object obj21 = 0;
		// not recovered: Method not found @1E8AD04
		UnityEngine.Object obj22 = default;
		UnityEngine.Object.Destroy(obj22);
		gameObject3.name = (string)obj21;
		Transform transform5 = gameObject3.transform;
		Transform parent3 = base.transform;
		transform5.SetParent(parent3, worldPositionStays: false);
		Transform transform6 = gameObject3.transform;
		transform6.localPosition = (Vector3)0;
		Transform transform7 = gameObject3.transform;
		float num8 = height + height;
		// not recovered: Unmanaged memory load: [A1DC98]
		transform7.localScale = (Vector3)0;
		// not recovered: Method not found @1E8AD04
		object obj23 = this + 104;
		object obj24 = default;
		obj23 = obj24;
		// not recovered: Method not found @1833880
		((Renderer)obj23).sharedMaterial = sharedMaterial;
		// not recovered: Unmanaged memory load: [3CD4AA0]
		object obj25 = 0;
		((Renderer)obj23).shadowCastingMode = ShadowCastingMode.Off;
		GameObject gameObject4 = new GameObject((string)obj25);
		Transform transform8 = gameObject4.transform;
		Transform parent4 = base.transform;
		transform8.SetParent(parent4, worldPositionStays: false);
		Transform transform9 = gameObject4.transform;
		// not recovered: Unmanaged memory load: [3CD4970]
		object obj26 = 0;
		float num9 = height;
		// not recovered: Unmanaged memory load: [A1D90C]
		float num10 = num9 + 0f;
		transform9.localPosition = (Vector3)0;
		// not recovered: Method not found @1E8AC94
		object obj27 = this + 112;
		object obj28 = default;
		obj27 = obj28;
		// not recovered: Method not found @1833880
		object obj29 = this + 48;
		TMP_Text tMP_Text;
		if ((bool)(UnityEngine.Object)obj29)
		{
			tMP_Text = (TMP_Text)obj27;
			goto IL_05e8;
		}
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj30 = 0;
		object obj31 = obj30;
		// not recovered: Unmanaged memory load: [v638 @ X0_v105+98]
		object obj32 = 0;
		if ((bool)(UnityEngine.Object)obj32)
		{
			object obj33 = obj30;
			// not recovered: Unmanaged memory load: [v295 @ X0_v110+98]
			object obj34 = 0;
			object obj35 = obj34;
			// not recovered: Unmanaged memory load: [v352 @ X8_v27+20]
			if ((bool)(UnityEngine.Object)0)
			{
				tMP_Text = (TMP_Text)obj27;
				object obj36 = obj30;
				// not recovered: Unmanaged memory load: [v296 @ X0_v115+98]
				object obj37 = 0;
				obj29 = obj37 + 32;
				goto IL_05e8;
			}
		}
		goto IL_066b;
		IL_066b:
		((TMP_Text)obj27).alignment = TextAlignmentOptions.Center;
		if ((bool)overlay)
		{
			object obj38 = obj27;
			object obj39 = obj38;
			// not recovered: Indirect call: [v666 @ X8_v17+550] (should have been resolved before IL gen)
		}
		((TMP_Text)obj27).fontSize = nearSize;
		_0024eoiPQc.textWrappingMode = TextWrappingModes.NoWrap;
		RectTransform rectTransform = ((TMP_Text)obj27).rectTransform;
		rectTransform.sizeDelta = (Vector2)30.0;
		object obj40 = obj27;
		// not recovered: Unmanaged memory load: [A1DB10]
		((TMP_Text)obj40).outlineWidth = 0f;
		// not recovered: Method not found @19DBA14
		Color32 outlineColor = default;
		((TMP_Text)obj27).outlineColor = outlineColor;
		return;
		IL_05e8:
		tMP_Text.font = (TMP_FontAsset)obj29;
		goto IL_066b;
	}

	[Token(Token = "0x6000EAF")]
	[Address(RVA = "0x19E4848", Offset = "0x19E0848", Length = "0xA34")]
	public void _0024UaZOsn(bool _1, int _2, float _3, bool _4)
	{
		bool flag = default;
		if (flag)
		{
			bool flag2 = (byte)(~(_0024enaxlY ? 1u : 0u)) != 0;
			object obj = !flag2;
			if (obj == null)
			{
				_0024JnRunL();
			}
		}
		if (~(_0024enaxlY ? 1u : 0u) != 0)
		{
			return;
		}
		bool flag3 = _0024TTgcit == flag;
		int num = _2;
		if (!flag3)
		{
			_0024TTgcit = flag;
			GameObject gameObject = _0024rWzBJY.gameObject;
			gameObject.SetActive(flag);
			GameObject gameObject2 = _0024FJQHHb.gameObject;
			gameObject2.SetActive(flag);
			GameObject gameObject3 = _0024OfKwHV.gameObject;
			gameObject3.SetActive(flag);
			GameObject gameObject4 = _0024eoiPQc.gameObject;
			gameObject4.SetActive(flag);
			num = 0;
		}
		if (!flag)
		{
			return;
		}
		int num2 = (int)(_2 & 0x80000000L);
		bool flag4 = num2 == 0;
		object obj2 = !flag4;
		float num3;
		object obj3;
		double num5;
		double num6 = default;
		float num7;
		float num8 = default;
		double num4 = default;
		if (obj2 == null)
		{
			Color color = Teams._0024puazkm(_2);
			num3 = (float)num4;
			obj3 = 1;
			num5 = num6;
			num7 = num8;
			flag = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DB18]
			num3 = 0f;
			obj3 = 0;
			// not recovered: Unmanaged memory load: [A1DB18]
			num5 = 0.0;
			// not recovered: Unmanaged memory load: [A1DB18]
			num7 = 0f;
		}
		// not recovered: Unmanaged memory load: [A1DBB4]
		int _5;
		double num9;
		int num10;
		if (num8 > 0f)
		{
			_5 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1D890]
			bool flag5 = !(num8 < 0f);
			_5 = 1;
			num9 = num3;
			num10 = 1;
			if (flag5)
			{
				goto IL_0e22;
			}
		}
		int num11 = (int)(_2 & 0x80000000L);
		bool flag6 = num11 == 0;
		object obj4 = !flag6;
		double num19 = default;
		if (obj4 == null)
		{
			num9 = num3;
			num10 = 0;
		}
		else
		{
			Color color2 = Teams._0024puazkm(_5);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Unmanaged memory load: [A1D890]
			float num12 = 0f - num7;
			double num13 = num6 - num5;
			double num14 = num4 - (double)num3;
			double num16 = default;
			double num15 = num16 - 1.0;
			bool flag7 = num15 < 0.0;
			bool flag8 = num15 == 0.0;
			object obj5 = num16 ^ 1.0;
			object obj6 = num16 ^ num15;
			object obj7 = obj5 & obj6;
			bool flag9 = (nint)obj7 < 0;
			bool flag10 = flag7 == flag9;
			object obj8 = !flag8;
			object obj9 = flag10 & obj8;
			object obj10 = ~obj9;
			if (obj10 == null)
			{
			}
			double num17 = 1.0 * (double)num12;
			double num18 = 1.0 * num13;
			num4 = 1.0 * num14;
			num7 += (float)num17;
			num5 += num18;
			num9 = (double)num3 + num4;
			num19 = 1.0;
			obj3 = 1;
			flag = false;
			num10 = 0;
		}
		goto IL_0e22;
		IL_0e22:
		if (_4)
		{
			float time = Time.time;
			float num20 = time * 9f;
			// not recovered: Method not found @3AE3DE0
		}
		_0024rWzBJY.endColor = (Color)num7;
		_0024rWzBJY.startColor = (Color)num7;
		_0024yLBYgI(_0024FJQHHb, (Color)num7);
		_0024yLBYgI(_0024OfKwHV, (Color)num7);
		object obj11;
		string text2;
		Color color3;
		double num23;
		Vector3 vector;
		Vector3 forward = default;
		double num22;
		if (_4)
		{
			// not recovered: Unmanaged memory load: [3CD6D98]
			obj11 = 0;
		}
		else
		{
			int num21 = (int)(_2 & 0x80000000L);
			bool flag11 = num21 == 0;
			object obj12 = !flag11;
			if (obj12 == null)
			{
				bool flag12 = obj3 == null;
				object obj13 = !flag12;
				if (obj13 == null)
				{
				}
				string text = Teams._0024MVTLNc(_2);
				// not recovered: Unmanaged memory load: [3CD6DA8]
				object obj14 = 0;
				text2 = text + (string)obj14;
				num22 = num5;
				color3 = (Color)num7;
				goto IL_067c;
			}
			if ((num10 & 1) == 0)
			{
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj15 = num7 * 1120403456;
				// not recovered: Method not found @3AE3D50
				if ((nint)obj15 < 0)
				{
					if (obj15 == (object)(-0.5))
					{
						num23 = -1.0;
						vector = forward;
						goto IL_0f3b;
					}
					double num24 = (double)obj15 + -0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					num22 = -0.5;
					color3 = (Color)num24;
				}
				else
				{
					if (obj15 == (object)0.5)
					{
						num23 = 1.0;
						vector = forward;
						goto IL_0f3b;
					}
					double num25 = (double)obj15 + 0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					num22 = 0.5;
					color3 = (Color)num25;
				}
				goto IL_0f85;
			}
			// not recovered: Unmanaged memory load: [3CD6DA0]
			obj11 = 0;
		}
		string text3 = (string)obj11;
		num22 = num5;
		color3 = (Color)num7;
		goto IL_0ed5;
		IL_0f3b:
		num22 = (double)vector + num23;
		object obj16 = vector & 1;
		bool flag13 = obj16 == null;
		object obj17 = !flag13;
		color3 = ((obj17 != null) ? ((Color)num22) : ((Color)vector));
		goto IL_0f85;
		IL_067c:
		text3 = text2;
		goto IL_0ed5;
		IL_0f85:
		int num26 = default;
		string text4 = num26.ToString();
		// not recovered: Unmanaged memory load: [3CD6D90]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD4BC0]
		object obj19 = 0;
		text2 = (string)obj18 + text4 + (string)obj19;
		goto IL_067c;
		IL_0ed5:
		// not recovered: Unmanaged memory load: [3CD6DB0]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CD6268]
		object obj21 = 0;
		string text5 = (string)obj20 + text3 + (string)obj21;
		TextMeshPro textMeshPro = _0024eoiPQc;
		nint num27 = (nint)textMeshPro;
		// not recovered: Indirect call: [v593 @ X9_v7 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
		string text6 = default;
		bool flag14 = text6 != text5;
		bool flag15 = !flag14;
		object obj22 = 0;
		if (!flag15)
		{
			TextMeshPro textMeshPro2 = _0024eoiPQc;
			nint num28 = (nint)textMeshPro2;
			// not recovered: Unmanaged memory load: [v980 @ X8_v51 (Il2CppClass<TMPro.TextMeshPro>)+538]
			obj22 = 0;
			// not recovered: Indirect call: [v980 @ X8_v51 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		Camera main = Camera.main;
		bool flag16 = main;
		bool flag17 = !flag16;
		double num29 = 1.0;
		if (!flag17)
		{
			Transform transform = main.transform;
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			Vector3 position2 = transform2.position;
			float num30 = (float)color3 - (float)color3;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			bool flag18 = num30 > hideBeyond;
			num29 = 0.0;
			double num31 = num9;
			double num32 = hideBeyond;
			if (!flag18)
			{
				bool flag19 = fadeFar == fadeNear;
				double num33 = 0.0;
				if (!flag19)
				{
					float num34 = num30 - fadeFar;
					float num35 = fadeNear - fadeFar;
					double num36 = (double)num34 / (double)num35;
					bool flag20 = num36 < 0.0;
					num33 = 0.0;
					if (!flag20)
					{
						bool flag21 = num36 > 1.0;
						num33 = 1.0;
						if (!flag21)
						{
							num33 = num36;
						}
					}
				}
				double num37 = num33 + num33;
				double num38 = num33 * 3.0;
				double num39 = num33 * num37;
				double num40 = num33 * num39;
				double num41 = num33 * num38;
				double num42 = num41 - num40;
				double num43 = 1.0 - num42;
				double num44 = num43 * 0.0;
				double num45 = num42 + num44;
				num31 = farAlpha;
				bool flag22 = num45 < 0.0;
				double num46 = 0.0;
				if (!flag22)
				{
					bool flag23 = !(num45 > 1.0);
					num46 = num45;
					if (!flag23)
					{
						num46 = 1.0;
					}
				}
				double num47 = 1.0 - num31;
				num32 = num47 * num46;
				num29 = num31 + num32;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj23 = 0;
			double num54;
			if (num30 < radius)
			{
				object obj24 = obj23;
				// not recovered: Unmanaged memory load: [v1194 @ X8_v35+98]
				object obj25 = 0;
				Transform transform3 = main.transform;
				Vector3 forward2 = transform3.forward;
				Transform transform4 = main.transform;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				Vector3 forward3 = transform4.forward;
				// not recovered: Unmanaged memory load: [v657 @ X8_v36+18]
				float num48 = 0f * num30;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				num32 = (double)color3 + (double)num48;
				double num49 = num31;
				// not recovered: Unmanaged memory load: [A1DF8C]
				double num50;
				double num51;
				if (num49 > 0.0)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					num50 = num31 / num31;
					num51 = 0.0 / num19;
				}
				else
				{
					object obj26 = obj23;
					// not recovered: Unmanaged memory load: [v1300 @ X8_v47+98]
					object obj27 = 0;
					num51 = (double)obj27;
					// not recovered: Unmanaged memory load: [v1301 @ X8_v48+8]
					num50 = 0.0;
				}
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [A1DCE0]
				object obj28 = 0;
				double num52 = num50;
				// not recovered: Unmanaged memory load: [A1DCE0]
				num31 = num52 * 0.0;
				double num53 = num51 * num19;
				num54 = num32 + num53;
			}
			else
			{
				Transform transform5 = base.transform;
				Vector3 position3 = transform5.position;
				object obj29 = obj23;
				// not recovered: Unmanaged memory load: [v1220 @ X9_v13+98]
				object obj30 = 0;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v34+20]
				num19 = 0.0;
				// not recovered: Unmanaged memory load: [v1223 @ X8_v34+18]
				object obj31 = default;
				object obj28 = 0 * obj31;
				num54 = num32 + (double)obj28;
			}
			Transform transform6 = _0024eoiPQc.transform;
			Transform transform7 = _0024eoiPQc.transform;
			Vector3 position4 = transform7.position;
			bool flag24 = !(num30 < radius);
			double num55 = num32;
			if (!flag24)
			{
				float deltaTime = Time.deltaTime;
				float num56 = deltaTime * -14f;
				// not recovered: Method not found @3AE3DA0
				num19 = 1.0 - (double)num56;
				bool flag25 = num19 < 0.0;
				num55 = num32;
				if (!flag25)
				{
					bool flag26 = !(num19 > 1.0);
					num55 = num32;
					if (!flag26)
					{
						num55 = num32;
					}
				}
			}
			double num57 = num54 - num55;
			object obj32 = default;
			double num58 = num57 * (double)obj32;
			Vector3 position5 = (Vector3)(num55 + num58);
			transform6.position = position5;
			bool flag27 = num30 < radius;
			float num59 = num30;
			// not recovered: Unmanaged memory load: [A1D790]
			float fontSize = 0f;
			if (!flag27)
			{
				num19 = fadeFar;
				bool flag28 = fadeNear == fadeFar;
				num59 = num30;
				double num60 = 0.0;
				if (!flag28)
				{
					num59 = num30 - fadeNear;
					double num61 = (double)fadeFar - (double)fadeNear;
					double num62 = (double)num59 / num61;
					bool flag29 = num62 < 0.0;
					num60 = 0.0;
					if (!flag29)
					{
						bool flag30 = num62 > 1.0;
						num60 = 1.0;
						if (!flag30)
						{
							num60 = num62;
						}
					}
				}
				float num63 = farSize - nearSize;
				double num64 = (double)num63 * num60;
				fontSize = nearSize + (float)num64;
			}
			_0024eoiPQc.fontSize = fontSize;
			Transform transform8 = _0024eoiPQc.transform;
			Transform transform9 = _0024eoiPQc.transform;
			Vector3 position6 = transform9.position;
			object obj33 = obj23;
			// not recovered: Unmanaged memory load: [v1437 @ X8_v31+98]
			object obj34 = 0;
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
			// not recovered: Unmanaged memory load: [v661 @ X8_v32+18]
			transform8.rotation = (Quaternion)0;
			obj22 = 0;
		}
		TextMeshPro textMeshPro3 = _0024eoiPQc;
		nint num65 = (nint)textMeshPro3;
		// not recovered: Indirect call: [v243 @ X8_v24 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
		double num66 = num29;
		// not recovered: Unmanaged memory load: [A1DBB4]
		double num67 = num66 - 0.0;
		bool flag31 = num67 < 0.0;
		bool flag32 = num67 == 0.0;
		double num68 = num29;
		// not recovered: Unmanaged memory load: [A1DBB4]
		object obj35 = num68 ^ 0;
		object obj36 = num29 ^ num67;
		object obj37 = obj35 & obj36;
		bool flag33 = (nint)obj37 < 0;
		bool flag34 = flag31 == flag33;
		object obj38 = !flag32;
		bool flag35 = (byte)((flag34 & obj38) ? 1 : 0) != 0;
		_0024eoiPQc.enabled = flag35;
	}

	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0x19E527C", Offset = "0x19E127C", Length = "0xAC")]
	private void _0024yLBYgI(Renderer _1, Color _2)
	{
		_1.GetPropertyBlock(_0024uaKupi);
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		_0024uaKupi.SetColor((string)obj, _2);
		_1.SetPropertyBlock(_0024uaKupi);
	}

	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0x19E5328", Offset = "0x19E1328", Length = "0x34")]
	public HillZone()
	{
		// not recovered: Unmanaged memory load: [A1D360]
		radius = 0f;
		// not recovered: Unmanaged memory load: [A20510]
		nearSize = 0f;
		// not recovered: Unmanaged memory load: [A1CA88]
		farAlpha = 0f;
		base._002Ector();
	}
}
