using System;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000031")]
public class _0024wFnarq : MonoBehaviour
{
	[Token(Token = "0x4000298")]
	private const float _0024JIMUQQ = 0.07f;

	[Token(Token = "0x4000299")]
	private static readonly Color32 _0024eOYcHr;

	[Token(Token = "0x400029A")]
	private static readonly Color32 _0024HlTBtw;

	[Token(Token = "0x400029B")]
	private static readonly Color32 _0024NjGfdi;

	[Token(Token = "0x400029C")]
	private static readonly Color32 _0024aOwnRk;

	[Token(Token = "0x400029D")]
	private static readonly Color32 _0024wdNDCM;

	[Token(Token = "0x400029E")]
	private static readonly Color32 _0024bqPTab;

	[Token(Token = "0x400029F")]
	private static readonly Color32 _0024KiRpsg;

	[Token(Token = "0x40002A0")]
	private static readonly Color32 _0024BPTogC;

	[Token(Token = "0x40002A1")]
	private static readonly Color32 _0024sgIcwM;

	[Token(Token = "0x40002A2")]
	private static readonly Color32 _0024soXjIV;

	[Token(Token = "0x40002A3")]
	private static readonly Color32 _0024yARUty;

	[Token(Token = "0x40002A4")]
	private static readonly Color32 _0024uqBnHO;

	[Token(Token = "0x40002A5")]
	private static readonly Color32 _0024RhPdkj;

	[Token(Token = "0x40002A6")]
	private static readonly Color _0024HPnMWg;

	[Token(Token = "0x40002A7")]
	private static readonly Color _0024mxDNAt;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x20")]
	private TextMeshPro _0024YAcUCf;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x28")]
	private Badge _0024pFGKgW;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x2C")]
	private float _0024PhbLnU;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x30")]
	private float _0024fonimx = -1f;

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x1A3E0FC", Offset = "0x1A3A0FC", Length = "0x228")]
	public static _0024wFnarq _0024LdOlpb(Transform _1, TMP_FontAsset _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(0);
		GameObject gameObject = new GameObject(text);
		_0024wFnarq obj4 = default;
		TMP_Text tMP_Text = default;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD7C98]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CD4970]
					object obj3 = 0;
					transform2.localPosition = (Vector3)0;
					// not recovered: Method not found @1E8AC94
					// not recovered: Method not found @1E8AC94
					if ((object)obj4 != null)
					{
						object obj5 = obj4 + 32;
						obj5 = tMP_Text;
						// not recovered: Method not found @1833880
						if ((bool)_2)
						{
							if ((object)tMP_Text != null)
							{
								tMP_Text.font = _2;
								goto IL_01aa;
							}
						}
						else if ((object)tMP_Text != null)
						{
							goto IL_01aa;
						}
					}
				}
			}
		}
		goto IL_0252;
		IL_01aa:
		tMP_Text.alignment = TextAlignmentOptions.Center;
		RectTransform rectTransform = tMP_Text.rectTransform;
		if ((object)rectTransform != null)
		{
			rectTransform.sizeDelta = (Vector2)3.0;
			tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
			tMP_Text.richText = false;
			tMP_Text.outlineWidth = 0.25f;
			// not recovered: Method not found @19DBA14
			Color32 outlineColor = default;
			tMP_Text.outlineColor = outlineColor;
			return obj4;
		}
		goto IL_0252;
		IL_0252:
		return (_0024wFnarq)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x1A3E324", Offset = "0x1A3A324", Length = "0x368")]
	public void _0024rOiJUr(Badge _1, float _2, Material _3)
	{
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num = 0f;
		float num2 = _2;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num3 = num2 - 0f;
		bool flag = num3 < 0f;
		bool flag2 = num3 == 0f;
		// not recovered: Unmanaged memory load: [A1DBB4]
		object obj = _2 ^ 0;
		object obj2 = _2 ^ num3;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		bool flag5 = obj6 != null || _1 == Badge.None;
		bool flag6 = !flag5;
		GameObject gameObject = base.gameObject;
		bool activeSelf = gameObject.activeSelf;
		bool flag7 = flag6 == activeSelf;
		Material material = _3;
		if (!flag7)
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(flag6);
			material = null;
		}
		if (!flag6)
		{
			return;
		}
		if (_0024pFGKgW != _1)
		{
			bool flag8 = _1 == Badge.Creator;
			// not recovered: Unmanaged memory load: [A1D710]
			num = 0f;
			_0024pFGKgW = _1;
			if (!flag8 && _1 != Badge.Trial)
			{
				object obj7 = _1 - 6;
				bool flag9 = obj7 == null;
				object obj8 = 10604544 + 1544;
				// not recovered: Unmanaged memory load: [v347 @ X9_v12+v353 @ Z_v21 (System.Boolean)*4]
				num = 0f;
			}
			_0024YAcUCf.fontSize = num;
			TextMeshPro textMeshPro = _0024YAcUCf;
			if (_1 == Badge.Creator)
			{
				string text = _0024heeIMv._0024GSIWlx(32);
			}
			else
			{
				string text2 = _0024heeIMv._0024GSIWlx(30);
				string text3 = _0024bBlagq._0024MELCFn(_1);
				string text4 = _0024heeIMv._0024GSIWlx(31);
				string text = text2 + text3 + text4;
			}
			nint num4 = (nint)textMeshPro;
			// not recovered: Unmanaged memory load: [v332 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+538]
			material = (Material)0;
			// not recovered: Indirect call: [v332 @ X8_v33 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			_0024PhbLnU = 0f;
		}
		bool flag10 = _3;
		bool flag11 = !flag10;
		UnityEngine.Object obj9 = null;
		if (!flag11)
		{
			TextMeshPro textMeshPro2 = _0024YAcUCf;
			nint num5 = (nint)textMeshPro2;
			// not recovered: Indirect call: [v186 @ X8_v25 (Il2CppClass<TMPro.TextMeshPro>)+540] (should have been resolved before IL gen)
			UnityEngine.Object obj10 = default;
			bool flag12 = obj10 != _3;
			bool flag13 = !flag12;
			material = null;
			obj9 = _3;
			if (!flag13)
			{
				TextMeshPro textMeshPro3 = _0024YAcUCf;
				nint num6 = (nint)textMeshPro3;
				// not recovered: Unmanaged memory load: [v380 @ X8_v26 (Il2CppClass<TMPro.TextMeshPro>)+558]
				material = (Material)0;
				// not recovered: Indirect call: [v380 @ X8_v26 (Il2CppClass<TMPro.TextMeshPro>)+550] (should have been resolved before IL gen)
				_0024PhbLnU = 0f;
				obj9 = _3;
			}
		}
		float time = Time.time;
		if (time < _0024PhbLnU)
		{
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			float num7 = _0024fonimx;
			// not recovered: Unmanaged memory load: [A1DE4C]
			if (num7 < 0f)
			{
				return;
			}
		}
		float time2 = Time.time;
		float num8 = time2;
		// not recovered: Unmanaged memory load: [A1DFE0]
		float num9 = num8 + 0f;
		_0024PhbLnU = num9;
		_0024fonimx = _2;
		float time3 = Time.time;
		float num10 = _2 * 1.1323965E+09f;
		// not recovered: Method not found @3AE3D50
		double num11;
		float num12;
		float num13 = default;
		if (num10 < 0f)
		{
			if ((double)num10 == -0.5)
			{
				num11 = -1.0;
				num12 = num13;
				goto IL_058f;
			}
			num12 = num10 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num10 == 0.5)
			{
				num11 = 1.0;
				num12 = num13;
				goto IL_058f;
			}
			num12 = num10 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_05d9;
		IL_05d9:
		_0024IXECqm(time3, (byte)(int)num12);
		return;
		IL_058f:
		double num14 = (double)num12 + num11;
		object obj11 = num12 & 1;
		bool flag14 = obj11 == null;
		object obj12 = !flag14;
		if (obj12 != null)
		{
			num12 = (float)num14;
		}
		goto IL_05d9;
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x1A3E890", Offset = "0x1A3A890", Length = "0x2BC")]
	private void _0024IXECqm(float _1, byte _2)
	{
		TMP_Text tMP_Text = _0024YAcUCf;
		if (~(tMP_Text.m_havePropertiesChanged ? 1u : 0u) == 0)
		{
			nint num = (nint)tMP_Text;
			// not recovered: Indirect call: [v257 @ X8_v23 (Il2CppClass<TMPro.TMP_Text>)+7D0] (should have been resolved before IL gen)
			tMP_Text = _0024YAcUCf;
		}
		TMP_TextInfo textInfo = tMP_Text.textInfo;
		if (textInfo.characterCount < 1)
		{
			goto IL_03e3;
		}
		int num2 = _2 << 24;
		float num4 = default;
		float num3 = num4;
		float num5 = default;
		float value = num5;
		float num6 = _1;
		object obj = 400;
		float num7 = 0f;
		object obj2 = 0;
		TMP_TextInfo tMP_TextInfo = textInfo;
		byte b = default;
		object obj25 = default;
		while (true)
		{
			TMP_CharacterInfo[] characterInfo = textInfo.characterInfo;
			bool flag = num7 < (float)characterInfo.Length;
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			object obj4 = (object)characterInfo + obj;
			object obj5 = obj4 & 1;
			if (obj5 != null)
			{
				TMP_MeshInfo[] meshInfo = textInfo.meshInfo;
				object obj6 = obj4 - 320;
				bool flag2 = (nint)obj6 < meshInfo.Length;
				object obj7 = !flag2;
				if (obj7 != null)
				{
					break;
				}
				object obj8 = obj6 * 80;
				object obj9 = (object)meshInfo + obj8;
				object obj10 = obj4 - 300;
				// not recovered: Unmanaged memory load: [v231 @ X9_v10+58]
				object obj11 = 0;
				bool flag3 = obj2 == null;
				object obj12 = !flag3;
				if (obj12 == null)
				{
					obj2 = 1;
				}
				Color color = _0024wvjFdN(_0024pFGKgW, _1, num7);
				float num8 = Mathf.GammaToLinearSpace(_1);
				float num9 = Mathf.GammaToLinearSpace(num7);
				float value2 = Mathf.GammaToLinearSpace(value);
				// not recovered: Method not found @19DBA14
				float num10 = num7 + 1f;
				Color color2 = _0024wvjFdN(_0024pFGKgW, _1, num10);
				num6 = Mathf.GammaToLinearSpace(_1);
				float num11 = Mathf.GammaToLinearSpace(num10);
				float num12 = Mathf.GammaToLinearSpace(value2);
				// not recovered: Method not found @19DBA14
				object obj13 = obj10 + 1;
				// not recovered: Unmanaged memory load: [v364 @ X28_v6+18]
				bool flag4 = (nint)obj13 < 0;
				object obj14 = !flag4;
				if (obj14 != null)
				{
					break;
				}
				int num13 = b & 0xFFFFFF;
				object obj15 = obj11 + obj13;
				int num14 = num13 | num2;
				// not recovered: Unmanaged memory load: [v364 @ X28_v6+18]
				bool flag5 = (nint)obj10 < 0;
				object obj16 = !flag5;
				if (obj16 != null)
				{
					break;
				}
				object obj17 = obj11 + obj10;
				object obj18 = obj10 + 3;
				// not recovered: Unmanaged memory load: [v364 @ X28_v6+18]
				bool flag6 = (nint)obj18 < 0;
				object obj19 = !flag6;
				if (obj19 != null)
				{
					break;
				}
				object obj20 = tMP_TextInfo & 0xFFFFFF;
				object obj21 = obj11 + obj18;
				int num15 = obj20 | num2;
				object obj22 = obj10 + 2;
				// not recovered: Unmanaged memory load: [v364 @ X28_v6+18]
				bool flag7 = (nint)obj22 < 0;
				object obj23 = !flag7;
				if (obj23 != null)
				{
					break;
				}
				object obj24 = obj11 + obj22;
				num3 = num11;
				value = num12;
			}
			num7++;
			obj += 376;
			bool flag8 = num7 < (float)textInfo.characterCount;
			obj25 = obj25;
			if (flag8)
			{
				continue;
			}
			goto IL_03e3;
		}
		goto IL_0404;
		IL_03e3:
		TextMeshPro textMeshPro = _0024YAcUCf;
		nint num16 = (nint)textMeshPro;
		// not recovered: Indirect jump: [v332 @ X8_v8 (Il2CppClass<TMPro.TextMeshPro>)+7F0] (should have been resolved before IL gen)
		goto IL_0404;
		IL_0404:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x1A3EB4C", Offset = "0x1A3AB4C", Length = "0x49C")]
	public static Color _0024wvjFdN(Badge _1, float _2, float _3)
	{
		Badge badge = default;
		Color result = default;
		float num28;
		do
		{
			if (badge == Badge.Owner)
			{
				float num = _2;
				// not recovered: Unmanaged memory load: [A1DD50]
				float num2 = num * 0f;
				float num3 = _3;
				// not recovered: Unmanaged memory load: [A1DD44]
				float num4 = num3 * 0f;
				float num5 = num2 + num4;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				float num6 = num5 - num4;
				bool flag = num6 < 0f;
				float num7 = 0f;
				if (!flag)
				{
					bool flag2 = !((double)num6 > 1.0);
					num7 = num6;
					if (!flag2)
					{
						num7 = 1f;
					}
				}
				float h = num7;
				// not recovered: Unmanaged memory load: [A1D714]
				result = Color.HSVToRGB(h, 0f, 1f, hdr: true);
				break;
			}
			float num8 = _2 * 1.5f;
			float num9 = _3;
			// not recovered: Unmanaged memory load: [A1DBD4]
			float num10 = num9 * 0f;
			float num11 = num8 + num10;
			// not recovered: Method not found @3AE3DE0
			float num12 = num11 * 0.5f;
			float num13 = num12 + 0.5f;
			object obj4;
			object obj5;
			if (badge <= Badge.Manager)
			{
				if (badge <= Badge.Trial)
				{
					if (badge == Badge.Mod)
					{
						goto IL_0302;
					}
					if (badge != Badge.Trial)
					{
						goto IL_040a;
					}
					// not recovered: Unmanaged memory load: [3CD7CA0]
					object obj = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v458 @ X0_v39+98]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v460 @ X8_v33+2C]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v460 @ X8_v33+30]
					obj5 = 0;
				}
				else
				{
					if (badge == Badge.Dev)
					{
						float num14 = _2;
						// not recovered: Unmanaged memory load: [A1D9A4]
						float num15 = num14 * 0f;
						float num16 = _3;
						// not recovered: Unmanaged memory load: [A1DED8]
						float num17 = num16 * 0f;
						float num18 = num15 + num17;
						// not recovered: Method not found @3AE3DE0
						float num19 = num18 * 0.5f;
						float num20 = num19 + 0.5f;
						if (num20 < 0f || !((double)num20 > 1.0))
						{
							break;
						}
						goto IL_03e8;
					}
					if (badge != Badge.Manager)
					{
						goto IL_040a;
					}
					// not recovered: Unmanaged memory load: [3CD7CA0]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v489 @ X0_v31+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v514 @ X8_v27+4]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v514 @ X8_v27+8]
					obj5 = 0;
				}
			}
			else
			{
				if (badge > Badge.Admin)
				{
					if (badge == Badge.HeadMod)
					{
						goto IL_03e8;
					}
					if (badge == Badge.CoOwner)
					{
						// not recovered: Unmanaged memory load: [3CD7CA0]
						object obj9 = 0;
						float num21 = _2;
						// not recovered: Unmanaged memory load: [A1DAC8]
						float num22 = num21 * 0f;
						float num23 = _3;
						// not recovered: Unmanaged memory load: [A1D7FC]
						float num24 = num23 * 0f;
						float num25 = num22 + num24;
						// not recovered: Method not found @3AE3DE0
						float num26 = num25 * 0.5f;
						float num27 = num26 + 0.5f;
						// not recovered: Method not found @3AE3E40
						if (num27 < 0f || !((double)num27 > 1.0))
						{
							break;
						}
						goto IL_0302;
					}
					goto IL_040a;
				}
				if (badge != Badge.HeadAdmin)
				{
					if (badge != Badge.Admin)
					{
						goto IL_040a;
					}
					// not recovered: Unmanaged memory load: [3CD7CA0]
					object obj10 = 0;
					object obj11 = obj10;
					// not recovered: Unmanaged memory load: [v488 @ X0_v26+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v539 @ X8_v21+14]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v539 @ X8_v21+18]
					obj5 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD7CA0]
					object obj13 = 0;
					object obj14 = obj13;
					// not recovered: Unmanaged memory load: [v442 @ X0_v22+98]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v444 @ X8_v18+C]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [v444 @ X8_v18+10]
					obj5 = 0;
				}
			}
			goto IL_06a8;
			IL_06a8:
			object obj16 = obj4 & 0xFF;
			object obj17 = obj4 >> 8;
			object obj18 = obj17 & 0xFF;
			object obj19 = obj4 >> 16;
			object obj20 = obj19 & 0xFF;
			object obj21 = obj4 >> 24;
			object obj22 = obj16 / 1132396544;
			object obj23 = obj5 & 0xFF;
			object obj24 = obj5 >> 8;
			object obj25 = obj24 & 0xFF;
			object obj26 = obj5 >> 16;
			object obj27 = obj26 & 0xFF;
			object obj28 = obj5 >> 24;
			object obj29 = obj18 / 1132396544;
			object obj30 = obj20 / 1132396544;
			object obj31 = obj21 / 1132396544;
			object obj32 = obj23 / 1132396544;
			object obj33 = obj25 / 1132396544;
			object obj34 = obj27 / 1132396544;
			object obj35 = obj28 / 1132396544;
			// not recovered: Method not found @1A57FE4
			break;
			IL_03e8:
			// not recovered: Unmanaged memory load: [3CD7CA0]
			object obj36 = 0;
			object obj37 = obj36;
			// not recovered: Unmanaged memory load: [v452 @ X0_v12+98]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v454 @ X8_v10+1C]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [v454 @ X8_v10+20]
			obj5 = 0;
			goto IL_06a8;
			IL_040a:
			// not recovered: Unmanaged memory load: [3CD7CA0]
			object obj39 = 0;
			result = (Color)obj39;
			num28 = num13 * 0.75f;
			continue;
			IL_0302:
			// not recovered: Unmanaged memory load: [3CD7CA0]
			object obj40 = 0;
			object obj41 = obj40;
			// not recovered: Unmanaged memory load: [v410 @ X0_v35+98]
			object obj42 = 0;
			// not recovered: Unmanaged memory load: [v412 @ X8_v30+24]
			obj4 = 0;
			// not recovered: Unmanaged memory load: [v412 @ X8_v30+28]
			obj5 = 0;
			goto IL_06a8;
		}
		while (!(num28 < 0f) && (double)num28 > 1.0);
		return result;
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x1A3EFE8", Offset = "0x1A3AFE8", Length = "0x10")]
	public _0024wFnarq()
	{
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x1A3EFF8", Offset = "0x1A3AFF8", Length = "0x138")]
	static _0024wFnarq()
	{
		// not recovered: Unmanaged memory load: [3CD7CA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 4279548671L;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v42 @ X8_v5+98]
		object obj5 = 0;
		_ = 4283603676L;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj7 = 0;
		_ = 4286959861L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj8 = 0;
		_ = 4282269375L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj9 = 0;
		_ = 4282927357L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj10 = 0;
		_ = 4292512157L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj11 = 0;
		_ = 4294493390L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj12 = 0;
		_ = 4280703126L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj13 = 0;
		_ = 4282885371L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj14 = 0;
		_ = 4290667643L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj15 = 0;
		_ = 4293369262L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj16 = 0;
		_ = 4291998811L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj17 = 0;
		_ = 4294768044L;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [A21050]
		_ = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v7+98]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [A1F7F0]
		_ = 0;
	}
}
