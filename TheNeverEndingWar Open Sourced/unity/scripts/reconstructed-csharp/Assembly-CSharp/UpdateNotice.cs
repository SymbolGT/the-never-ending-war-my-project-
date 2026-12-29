using System;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000132")]
public class UpdateNotice : MonoBehaviour
{
	[Token(Token = "0x4000A5A")]
	[FieldOffset(Offset = "0x20")]
	public TMP_FontAsset font;

	[Token(Token = "0x4000A5B")]
	[FieldOffset(Offset = "0x28")]
	public float distance;

	[Token(Token = "0x4000A5C")]
	[FieldOffset(Offset = "0x2C")]
	public float followSpeed;

	[Token(Token = "0x4000A5D")]
	[FieldOffset(Offset = "0x30")]
	public float linkHeight;

	[Token(Token = "0x4000A5E")]
	[FieldOffset(Offset = "0x34")]
	public Color oldColor;

	[Token(Token = "0x4000A5F")]
	[FieldOffset(Offset = "0x44")]
	public Color stopColor;

	[Token(Token = "0x4000A60")]
	[FieldOffset(Offset = "0x58")]
	private TextMeshPro _0024MUlESL;

	[Token(Token = "0x4000A61")]
	[FieldOffset(Offset = "0x60")]
	private Transform _0024trfycI;

	[Token(Token = "0x4000A62")]
	[FieldOffset(Offset = "0x68")]
	private _0024oAPMFi _0024gBGSlK;

	[Token(Token = "0x4000A63")]
	[FieldOffset(Offset = "0x70")]
	private bool _0024nIywFG;

	[Token(Token = "0x600087E")]
	[Address(RVA = "0x1B05E54", Offset = "0x1B01E54", Length = "0x9D8")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v81 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		bool flag3;
		if (!_0024uJNaVh._0024ZMneaX || _0024uJNaVh._0024TuhcKq)
		{
			bool flag = _0024gBGSlK;
			bool flag2 = !flag;
			_0024oAPMFi obj5 = null;
			if (!flag2)
			{
				GameObject obj6 = _0024gBGSlK.gameObject;
				UnityEngine.Object.Destroy(obj6);
				obj5 = null;
			}
			flag3 = true;
		}
		else
		{
			object obj7 = this + 104;
			bool flag4 = (UnityEngine.Object)obj7;
			bool flag5 = !flag4;
			object obj8 = !flag5;
			_0024oAPMFi obj5 = null;
			if (obj8 == null)
			{
				_0024oAPMFi obj9 = _0024oAPMFi._0024knTXUv(font, stopColor);
				obj7 = obj9;
				// not recovered: Method not found @1833880
				obj5 = obj9;
			}
			flag3 = false;
		}
		bool flag7;
		if (_0024SQNFQT._0024IVYkWz)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			// not recovered: Method not found @3AE3EA0
			float num = realtimeSinceStartup - 15f;
			bool flag6 = num < 0f;
			flag7 = flag6;
		}
		else
		{
			flag7 = false;
		}
		object obj10;
		if (_0024oMNVzF._0024IVYkWz && (bool)(UnityEngine.Object)obj3)
		{
			bool flag8 = ((RoomManager)obj3)._0024WGppCI;
			obj10 = flag8;
		}
		else
		{
			obj10 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD4C48]
		object obj11 = 0;
		object obj12 = obj11;
		// not recovered: Unmanaged memory load: [v678 @ X0_v22+98]
		object obj13 = 0;
		bool flag9;
		if (!(UnityEngine.Object)obj13)
		{
			flag9 = false;
		}
		else
		{
			object obj14 = obj11;
			// not recovered: Unmanaged memory load: [v388 @ X0_v179+98]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v429 @ X8_v91+D8]
			bool flag10 = (nint)0 == 0;
			flag9 = flag10;
		}
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj17 = 0;
		object obj18;
		object obj19;
		if (!_0024mgHCdO._0024yOjqiO)
		{
			bool flag11 = !flag3;
			obj18 = 0;
			obj19 = 0;
			if (!flag11)
			{
				goto IL_02dc;
			}
		}
		else
		{
			object obj20 = obj11;
			// not recovered: Unmanaged memory load: [v770 @ X0_v168+98]
			object obj21 = 0;
			bool flag12 = (UnityEngine.Object)obj21;
			object obj22 = (flag9 ? 1 : 0) ^ 1;
			obj18 = flag12 & obj22;
			bool flag13 = !flag3;
			object obj23 = !flag13;
			if (obj23 != null)
			{
				goto IL_02dc;
			}
			obj19 = obj18;
		}
		goto IL_0b82;
		IL_0c5a:
		TextMeshPro textMeshPro;
		nint num2 = (nint)textMeshPro;
		// not recovered: Indirect call: [v435 @ X8_v30 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		Transform transform = main.transform;
		Vector3 forward = transform.forward;
		object obj25;
		object obj24 = obj25 * obj25;
		object obj27;
		object obj26 = obj27 * obj27;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj28 = 0;
		object obj29 = obj24 + obj26;
		// not recovered: Unmanaged memory load: [A1DFD4]
		object obj32;
		object obj33;
		if ((nint)obj29 < 0)
		{
			object obj30 = obj28;
			// not recovered: Unmanaged memory load: [v1025 @ X8_v45+98]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v1026 @ X8_v46+48]
			obj32 = 0;
			// not recovered: Unmanaged memory load: [v1026 @ X8_v46+50]
			obj33 = 0;
		}
		else
		{
			obj33 = obj27;
			obj32 = obj25;
		}
		Transform transform2 = main.transform;
		Vector3 position = transform2.position;
		object obj34 = obj33 * obj33;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		object obj35;
		if ((nint)obj34 > 0)
		{
			obj35 = obj32 / obj34;
		}
		else
		{
			object obj36 = obj28;
			// not recovered: Unmanaged memory load: [v1089 @ X8_v42+98]
			object obj37 = 0;
			obj35 = obj37;
		}
		object obj39;
		object obj38 = obj39 & 1;
		bool flag14 = obj38 == null;
		object obj40 = !flag14;
		object obj41 = default;
		float num5 = default;
		double num7 = default;
		if (obj40 != null)
		{
			float deltaTime = Time.deltaTime;
			float num3 = followSpeed * deltaTime;
			obj41 = 0f - num3;
			// not recovered: Method not found @3AE3DA0
			float num4 = (float)obj35 * distance;
			num5 = (float)obj29 + num4;
			double num6 = 1.0 - (double)obj41;
			Vector3 position2 = _0024trfycI.position;
			bool flag15 = num6 < 0.0;
			num7 = 0.0;
			if (!flag15)
			{
				bool flag16 = !(num6 > 1.0);
				num7 = num6;
				if (!flag16)
				{
					num7 = 1.0;
				}
			}
		}
		float num8 = num5 - (float)obj41;
		double num9 = (double)num8 * num7;
		Vector3 position3 = (Vector3)(obj41 + num9);
		_0024trfycI.position = position3;
		Vector3 position4 = _0024trfycI.position;
		Transform transform3 = main.transform;
		Vector3 position5 = transform3.position;
		object obj42 = obj28;
		// not recovered: Unmanaged memory load: [v1149 @ X8_v40+98]
		object obj43 = 0;
		Vector3 forward2 = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
		Transform transform4 = _0024trfycI;
		// not recovered: Unmanaged memory load: [v819 @ X8_v41+18]
		transform4.rotation = (Quaternion)0;
		return;
		IL_0683:
		string text2;
		string text = text2;
		goto IL_0c5a;
		IL_0b82:
		if (!_0024trfycI)
		{
			return;
		}
		if (_0024nIywFG != flag3)
		{
			_0024nIywFG = flag3;
			GameObject gameObject = _0024trfycI.gameObject;
			gameObject.SetActive(flag3);
		}
		if (!flag3)
		{
			return;
		}
		bool flag17 = _0024uJNaVh._0024ZMneaX;
		object obj44 = obj19 | flag17;
		object obj45 = obj44 & 1;
		if (obj45 != null)
		{
			goto IL_04aa;
		}
		if ((bool)(UnityEngine.Object)obj3)
		{
			bool flag18 = ((RoomManager)obj3)._0024lcpame;
			bool flag19 = !flag18;
			object obj46 = !flag19;
			if (obj46 != null)
			{
				goto IL_04aa;
			}
		}
		bool flag20 = _0024mgHCdO._0024RNniif;
		object obj47 = flag20;
		obj39 = 0;
		goto IL_0bf0;
		IL_04aa:
		obj47 = 0;
		obj39 = 1;
		goto IL_0bf0;
		IL_0bf0:
		TextMeshPro textMeshPro2 = _0024MUlESL;
		bool flag21 = _0024uJNaVh._0024ZMneaX;
		object obj48 = obj19 | flag21;
		object obj49 = obj48 & 1;
		if (obj49 != null)
		{
			obj25 = this + 68;
			object obj50 = this + 72;
			obj27 = this + 76;
			object obj51 = this + 80;
		}
		else
		{
			obj25 = this + 52;
			object obj50 = this + 56;
			obj27 = this + 60;
			object obj51 = this + 64;
		}
		nint num10 = (nint)textMeshPro2;
		// not recovered: Indirect call: [v190 @ X12_v2 (Il2CppClass<TMPro.TextMeshPro>)+2A0] (should have been resolved before IL gen)
		bool flag22 = _0024uJNaVh._0024ZMneaX;
		textMeshPro = _0024MUlESL;
		int _;
		if (flag22)
		{
			_ = 590;
		}
		else
		{
			if (obj19 != null)
			{
				object obj52 = obj17;
				// not recovered: Unmanaged memory load: [v393 @ X0_v129+98]
				object obj53 = 0;
				// not recovered: Unmanaged memory load: [v952 @ X8_v70+30]
				text = (string)0;
				goto IL_0c5a;
			}
			if (obj47 == null)
			{
				object obj54 = obj39 & 1;
				if (obj54 != null)
				{
					string text3 = _0024heeIMv._0024GSIWlx(599);
					string text4 = RoomManager._0024nlBMfZ;
					// not recovered: Unmanaged memory load: [v84 @ X20_v4 (UnityEngine.Object)+88]
					object obj55 = 0;
					// not recovered: Unmanaged memory load: [v439 @ X8_v59+10]
					string text7;
					if ((nint)0 > (nint)0)
					{
						string text5 = _0024heeIMv._0024GSIWlx(600);
						// not recovered: Unmanaged memory load: [v84 @ X20_v4 (UnityEngine.Object)+88]
						string text6 = text5 + (string)0;
						text7 = text6;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj56 = 0;
						text7 = (string)obj56;
					}
					string text8 = _0024heeIMv._0024GSIWlx(601);
					text2 = text3 + text4 + text7 + text8;
					bool flag23 = (object)_0024MUlESL == null;
					object obj57 = !flag23;
					if (obj57 != null)
					{
						goto IL_0683;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj58 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					string text9 = _0024heeIMv._0024GSIWlx(592);
					// not recovered: Method not found @15D4AC4
					bool flag24 = !flag7;
					object obj59 = !flag24;
					object obj60 = ~obj59;
					int _2 = ((obj60 != null) ? 593 : (593 + 1));
					object obj61 = !flag24;
					object obj62 = ~obj61;
					int _3 = ((obj62 != null) ? 596 : (596 + 1));
					string text10 = _0024heeIMv._0024GSIWlx(_2);
					// not recovered: Method not found @15D4AC4
					string text11 = _0024heeIMv._0024GSIWlx(595);
					// not recovered: Method not found @15D4AC4
					string text12 = _0024heeIMv._0024GSIWlx(_3);
					// not recovered: Method not found @15D4AC4
					string text13 = _0024heeIMv._0024GSIWlx(598);
					// not recovered: Method not found @15D4AC4
					string[] array = default;
					text2 = string.Concat(array);
					bool flag25 = (object)_0024MUlESL == null;
					object obj63 = !flag25;
					if (obj63 != null)
					{
						goto IL_0683;
					}
				}
				throw new NullReferenceException();
			}
			_ = 591;
		}
		text2 = _0024heeIMv._0024GSIWlx(_);
		goto IL_0683;
		IL_02dc:
		bool flag26 = _0024uJNaVh._0024ZMneaX;
		bool flag27 = (byte)((obj18 | flag26) ? 1 : 0) != 0;
		object obj64 = flag9 | flag27;
		object obj65 = obj64 & 1;
		bool flag28 = obj65 == null;
		object obj66 = !flag28;
		if (obj66 == null)
		{
			flag27 = (bool)(UnityEngine.Object)obj3 && ((RoomManager)obj3)._0024lcpame;
		}
		object obj67 = obj10 | flag7;
		object obj68 = obj67 | flag27;
		bool flag29 = obj68 == null;
		object obj69 = !flag29;
		if (obj69 != null || _0024mgHCdO._0024RNniif)
		{
			bool flag30 = _0024trfycI;
			bool flag31 = !flag30;
			object obj70 = !flag31;
			if (obj70 == null)
			{
				_0024wVoxrl();
			}
			obj19 = obj18;
			flag3 = true;
		}
		else
		{
			obj19 = obj18;
			flag3 = false;
		}
		goto IL_0b82;
	}

	[Token(Token = "0x600087F")]
	[Address(RVA = "0x1B0682C", Offset = "0x1B0282C", Length = "0x2C4")]
	private void _0024wVoxrl()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(602);
		GameObject gameObject = new GameObject(text);
		Transform transform = gameObject.transform;
		object obj2 = this + 96;
		obj2 = transform;
		// not recovered: Method not found @1833880
		Camera main = Camera.main;
		if ((bool)main)
		{
			Transform transform2 = main.transform;
			Vector3 position = transform2.position;
			Transform transform3 = main.transform;
			Vector3 forward = transform3.forward;
			float num2 = default;
			float num = num2 * distance;
			float num4 = default;
			float num3 = num4 * distance;
			Vector3 vector = default;
			float num5 = (float)vector * distance;
			num2 += num;
			num4 += num3;
			vector += num5;
			((Transform)obj2).position = vector;
		}
		GameObject gameObject2 = ((Component)obj2).gameObject;
		// not recovered: Unmanaged memory load: [3CD4970]
		object obj3 = 0;
		// not recovered: Method not found @1E8AC94
		object obj4 = this + 88;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		Transform transform4 = ((TextMeshPro)obj4).transform;
		_0024trfycI = transform4;
		// not recovered: Method not found @1833880
		if ((bool)font)
		{
			((TMP_Text)obj4).font = font;
		}
		object obj6 = obj4;
		// not recovered: Unmanaged memory load: [A1D994]
		((TMP_Text)obj6).fontSize = 0f;
		((TMP_Text)obj4).alignment = TextAlignmentOptions.Center;
		((TMP_Text)obj4).outlineWidth = 0.25f;
		// not recovered: Method not found @19DBA14
		Color32 outlineColor = default;
		((TMP_Text)obj4).outlineColor = outlineColor;
		RectTransform rectTransform = ((TMP_Text)obj4).rectTransform;
		// not recovered: Unmanaged memory load: [A1DAC8]
		rectTransform.sizeDelta = (Vector2)0;
		GameObject gameObject3 = ((Component)obj2).gameObject;
		gameObject3.SetActive(value: false);
	}

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x1B06AF0", Offset = "0x1B02AF0", Length = "0x34")]
	public UpdateNotice()
	{
		// not recovered: Unmanaged memory load: [A1EC30]
		distance = 0f;
		// not recovered: Unmanaged memory load: [A201F0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1CD10]
		_ = 0;
		_ = 1065353216;
		base._002Ector();
	}
}
