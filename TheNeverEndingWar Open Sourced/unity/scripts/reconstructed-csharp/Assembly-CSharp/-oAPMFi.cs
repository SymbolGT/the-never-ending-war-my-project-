using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x200010D")]
public class _0024oAPMFi : MonoBehaviour
{
	[Token(Token = "0x4000925")]
	private const int _0024VJgcmN = 30;

	[Token(Token = "0x4000926")]
	private const float _0024mFCkTf = 8f;

	[Token(Token = "0x4000927")]
	private const float _0024oVnIRs = 3f;

	[Token(Token = "0x4000928")]
	private const float _0024SQXiyj = 2.3f;

	[Token(Token = "0x4000929")]
	private const float _0024hgONgF = 0.8f;

	[Token(Token = "0x400092A")]
	private const float _0024JfzFva = 3.3f;

	[Token(Token = "0x400092B")]
	private const float _0024eTsRbP = 3.9f;

	[Token(Token = "0x400092C")]
	private const float _0024bFEnkE = 1.5f;

	[Token(Token = "0x400092D")]
	private const float _0024dywovg = 1.2f;

	[Token(Token = "0x400092E")]
	private const float _0024WPAagt = 0.7f;

	[Token(Token = "0x400092F")]
	private const float _0024wtpslQ = 3.5f;

	[Token(Token = "0x4000930")]
	private const float _0024MTsPER = 0.75f;

	[Token(Token = "0x4000931")]
	private static readonly int _0024XuMEwT;

	[Token(Token = "0x4000932")]
	private static readonly int _0024GxbOcR;

	[Token(Token = "0x4000933")]
	private static _0024oAPMFi _0024bitvyL;

	[Token(Token = "0x4000934")]
	[FieldOffset(Offset = "0x20")]
	private Material _0024weaREB;

	[Token(Token = "0x4000935")]
	[FieldOffset(Offset = "0x28")]
	private Material _0024RsxoEJ;

	[Token(Token = "0x4000936")]
	[FieldOffset(Offset = "0x30")]
	private Mesh _0024RcSnGc;

	[Token(Token = "0x4000937")]
	[FieldOffset(Offset = "0x38")]
	private TextMeshPro _0024rCNgcU;

	[Token(Token = "0x4000938")]
	[FieldOffset(Offset = "0x40")]
	private AudioSource _0024nKjbPr;

	[Token(Token = "0x4000939")]
	[FieldOffset(Offset = "0x48")]
	private Camera _0024DfRgVX;

	[Token(Token = "0x400093A")]
	[FieldOffset(Offset = "0x50")]
	private int _0024MHfGKw;

	[Token(Token = "0x400093B")]
	[FieldOffset(Offset = "0x54")]
	private CameraClearFlags _0024UFIJfU;

	[Token(Token = "0x400093C")]
	[FieldOffset(Offset = "0x58")]
	private Color _0024ApJcJl;

	[Token(Token = "0x400093D")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024cWiQrS;

	[Token(Token = "0x400093E")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024sPblar;

	[Token(Token = "0x600076E")]
	[Address(RVA = "0x1AF04F0", Offset = "0x1AEC4F0", Length = "0x138")]
	public static _0024oAPMFi _0024knTXUv(TMP_FontAsset _1, Color _2)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(51);
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CDA9D0]
			object obj2 = 0;
			// not recovered: Method not found @1E8AC94
			_0024oAPMFi obj3 = default;
			if ((object)obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CD73E0]
				object obj4 = 0;
				obj3._0024ESiAwg(_1, _2);
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v128 @ X0_v13+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v128 @ X0_v13+98]
				object obj7 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				return obj3;
			}
		}
		return (_0024oAPMFi)(object)new NullReferenceException();
	}

	[Token(Token = "0x600076F")]
	[Address(RVA = "0x1AF0BB0", Offset = "0x1AECBB0", Length = "0xA8")]
	public static void _0024bCaRTc()
	{
		// not recovered: Unmanaged memory load: [3CD73E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X9_v1+8]
		if ((bool)(UnityEngine.Object)0)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v61 @ X8_v6+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v62 @ X8_v7+8]
			object obj6 = 0;
			_ = 0;
		}
	}

	[Token(Token = "0x6000770")]
	[Address(RVA = "0x1AF0628", Offset = "0x1AEC628", Length = "0x588")]
	private void _0024ESiAwg(TMP_FontAsset _1, Color _2)
	{
		string _3 = _0024heeIMv._0024GSIWlx(52);
		Material material = _0024scyhXV(_3);
		object obj = this + 32;
		obj = material;
		// not recovered: Method not found @1833880
		string _4 = _0024heeIMv._0024GSIWlx(53);
		Material material2 = _0024scyhXV(_4);
		object obj2 = this + 40;
		obj2 = material2;
		// not recovered: Method not found @1833880
		Mesh mesh = _0024dnhbUj();
		object obj3 = this + 48;
		obj3 = mesh;
		// not recovered: Method not found @1833880
		string _5 = _0024heeIMv._0024GSIWlx(54);
		_0024bPUIfp(_5, (Mesh)obj3, (Material)obj);
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		// not recovered: Unmanaged memory load: [3CD48E0]
		object obj4 = 0;
		// not recovered: Method not found @1E8AD04
		UnityEngine.Object obj5 = default;
		UnityEngine.Object.Destroy(obj5);
		string text = _0024heeIMv._0024GSIWlx(0);
		gameObject.name = text;
		gameObject.layer = 30;
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		transform.SetParent(parent, worldPositionStays: false);
		Transform transform2 = gameObject.transform;
		transform2.localPosition = (Vector3)0;
		Transform transform3 = gameObject.transform;
		// not recovered: Unmanaged memory load: [3CD6E88]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [A1DA7C]
		transform3.localScale = (Vector3)0;
		// not recovered: Method not found @1E8AD04
		MeshRenderer _6 = default;
		_0024Lpztiz(_6, (Material)obj2);
		string text2 = _0024heeIMv._0024GSIWlx(56);
		GameObject gameObject2 = new GameObject(text2);
		// not recovered: Unmanaged memory load: [3CD4970]
		object obj8 = 0;
		// not recovered: Method not found @1E8AC94
		object obj9 = this + 56;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		GameObject gameObject3 = ((Component)obj9).gameObject;
		gameObject3.layer = 30;
		Transform transform4 = ((TextMeshPro)obj9).transform;
		Transform parent2 = base.transform;
		transform4.SetParent(parent2, worldPositionStays: false);
		Transform transform5 = ((TextMeshPro)obj9).transform;
		transform5.localPosition = (Vector3)0;
		if ((bool)_1)
		{
			((TMP_Text)obj9).font = _1;
		}
		object obj11 = obj9;
		// not recovered: Unmanaged memory load: [A1DA58]
		((TMP_Text)obj11).fontSize = 0f;
		((TMP_Text)obj9).alignment = TextAlignmentOptions.Center;
		object obj12 = obj9;
		object obj13 = obj12;
		// not recovered: Indirect call: [v288 @ X8_v16+2A0] (should have been resolved before IL gen)
		RectTransform rectTransform = ((TMP_Text)obj9).rectTransform;
		// not recovered: Unmanaged memory load: [A1DB9C]
		rectTransform.sizeDelta = (Vector2)0;
		object obj14 = obj9;
		string text3 = _0024heeIMv._0024GSIWlx(57);
		object obj15 = obj14;
		// not recovered: Indirect call: [v290 @ X8_v18+530] (should have been resolved before IL gen)
		GameObject gameObject4 = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [3CD65E0]
		object obj17 = 0;
		// not recovered: Method not found @1E8AC94
		object obj18 = this + 64;
		object obj19 = default;
		obj18 = obj19;
		// not recovered: Method not found @1833880
		string text4 = _0024heeIMv._0024GSIWlx(58);
		// not recovered: Method not found @1FC30BC
		AudioClip clip = default;
		((AudioSource)obj18).clip = clip;
		((AudioSource)obj18).loop = true;
		((AudioSource)obj18).playOnAwake = false;
		((AudioSource)obj18).spatialBlend = 0f;
		((AudioSource)obj18).bypassListenerEffects = true;
		((AudioSource)obj18).bypassReverbZones = true;
		((AudioSource)obj18).ignoreListenerPause = true;
		((AudioSource)obj18).priority = 0;
		((AudioSource)obj18).volume = 0f;
		AudioListener.pause = true;
		AudioClip clip2 = ((AudioSource)obj18).clip;
		if ((bool)clip2)
		{
			((AudioSource)obj18).Play();
		}
		_0024bBvrSn(0f);
	}

	[Token(Token = "0x6000771")]
	[Address(RVA = "0x1AF145C", Offset = "0x1AED45C", Length = "0x27C")]
	private void LateUpdate()
	{
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		object obj = this + 72;
		if (main != (UnityEngine.Object)obj)
		{
			_0024HmvSBE();
			_0024DfRgVX = main;
			// not recovered: Method not found @1833880
			int cullingMask = main.cullingMask;
			_0024MHfGKw = cullingMask;
			CameraClearFlags clearFlags = main.clearFlags;
			_0024UFIJfU = clearFlags;
			Color backgroundColor = main.backgroundColor;
			Color color = default;
			_0024ApJcJl = color;
		}
		main.cullingMask = 1073741824;
		main.clearFlags = CameraClearFlags.Color;
		main.backgroundColor = (Color)0;
		Transform transform = main.transform;
		Vector3 position = transform.position;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		if (~(_0024cWiQrS ? 1u : 0u) == 0)
		{
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			// not recovered: Unmanaged memory load: [A1D90C]
			if ((nint)0 <= (nint)0)
			{
				object obj2 = 0 * 0;
				object obj3 = 0 * 0;
				object obj4 = obj2 + obj3;
				// not recovered: Unmanaged memory load: [A1DE2C]
				if ((nint)obj4 <= 0)
				{
					goto IL_0208;
				}
			}
		}
		Transform _ = main.transform;
		_0024iRpqIZ(_);
		goto IL_0208;
		IL_0208:
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num = _0024sPblar + unscaledDeltaTime;
		float num2 = num;
		// not recovered: Unmanaged memory load: [A1DC40]
		float num3 = num2 + 0f;
		_0024sPblar = num;
		float num4 = num3 / 3.5f;
		bool flag = num4 < 0f;
		double num5 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)num4 > 1.0);
			num5 = num4;
			if (!flag2)
			{
				num5 = 1.0;
			}
		}
		double num6 = num5 + num5;
		double num7 = num5 * 3.0;
		double num8 = num5 * num6;
		double num9 = num5 * num8;
		double num10 = num5 * num7;
		double num11 = num10 - num9;
		double num12 = 1.0 - num11;
		double num13 = num12 * 0.0;
		double num14 = num11 + num13;
		_0024bBvrSn((float)num14);
		float volume = (float)num14 * 0.75f;
		_0024nKjbPr.volume = volume;
	}

	[Token(Token = "0x6000772")]
	[Address(RVA = "0x1AF179C", Offset = "0x1AED79C", Length = "0x1C0")]
	private void _0024iRpqIZ(Transform _1)
	{
		_0024cWiQrS = true;
		Vector3 forward = _1.forward;
		Vector3 vector = default;
		object obj = vector * vector;
		object obj3 = default;
		object obj2 = obj3 * obj3;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		object obj5 = obj + obj2;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if ((nint)obj5 < 0)
		{
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v160 @ X8_v11+98]
			object obj7 = 0;
		}
		Transform transform = base.transform;
		Vector3 position = _1.position;
		object obj8 = obj4;
		// not recovered: Unmanaged memory load: [v228 @ X8_v7+98]
		object obj9 = 0;
		Vector3 forward2 = default;
		Vector3 upwards = default;
		Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
		// not recovered: Unmanaged memory load: [3CD73E0]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v161 @ X8_v12+48]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v145 @ X8_v8+18]
		transform.SetPositionAndRotation((Vector3)num, (Quaternion)0);
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v242 @ X0_v14+98]
		object obj12 = 0;
		Transform transform2 = base.transform;
		Vector3 vector2 = transform2.TransformPoint((Vector3)0);
		Material material = _0024weaREB;
		// not recovered: Unmanaged memory load: [v146 @ X8_v10+4]
		material.SetVector(0, (Vector4)0);
	}

	[Token(Token = "0x6000773")]
	[Address(RVA = "0x1AF13A8", Offset = "0x1AED3A8", Length = "0xB4")]
	private void _0024bBvrSn(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD73E0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+98]
		object obj3 = 0;
		_0024weaREB.SetFloat((int)obj3, _1);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+98]
		object obj5 = 0;
		_0024RsxoEJ.SetFloat((int)obj5, _1);
		_0024rCNgcU.alpha = _1;
	}

	[Token(Token = "0x6000774")]
	[Address(RVA = "0x1AF16D8", Offset = "0x1AED6D8", Length = "0xC4")]
	private void _0024HmvSBE()
	{
		object obj = this + 72;
		if ((bool)(UnityEngine.Object)obj)
		{
			((Camera)obj).cullingMask = _0024MHfGKw;
			_0024DfRgVX.clearFlags = _0024UFIJfU;
			_0024DfRgVX.backgroundColor = _0024ApJcJl;
			_0024DfRgVX = null;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000775")]
	[Address(RVA = "0x1AF195C", Offset = "0x1AED95C", Length = "0x88")]
	private void OnDestroy()
	{
		AudioListener.pause = false;
		_0024HmvSBE();
		UnityEngine.Object.Destroy(_0024weaREB);
		UnityEngine.Object.Destroy(_0024RsxoEJ);
		UnityEngine.Object.Destroy(_0024RcSnGc);
	}

	[Token(Token = "0x6000776")]
	[Address(RVA = "0x1AF0C58", Offset = "0x1AECC58", Length = "0x8C")]
	private static Material _0024scyhXV(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD63B8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj2 = 0;
		// not recovered: Method not found @1FC30BC
		Material source = default;
		return new Material(source);
	}

	[Token(Token = "0x6000777")]
	[Address(RVA = "0x1AF1204", Offset = "0x1AED204", Length = "0x148")]
	private void _0024bPUIfp(string _1, Mesh _2, Material _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_1);
		gameObject.layer = 30;
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4948]
		object obj2 = 0;
		transform.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		// not recovered: Unmanaged memory load: [3CD4950]
		object obj3 = 0;
		MeshFilter meshFilter = default;
		meshFilter.sharedMesh = _2;
		// not recovered: Method not found @1E8AC94
		MeshRenderer _4 = default;
		_0024Lpztiz(_4, _3);
	}

	[Token(Token = "0x6000778")]
	[Address(RVA = "0x1AF134C", Offset = "0x1AED34C", Length = "0x5C")]
	private static void _0024Lpztiz(MeshRenderer _1, Material _2)
	{
		_1.sharedMaterial = _2;
		_1.shadowCastingMode = ShadowCastingMode.Off;
		_1.receiveShadows = false;
		_1.lightProbeUsage = LightProbeUsage.Off;
		_1.reflectionProbeUsage = ReflectionProbeUsage.Off;
	}

	[Token(Token = "0x6000779")]
	[Address(RVA = "0x1AF0CE4", Offset = "0x1AECCE4", Length = "0x520")]
	private static Mesh _0024dnhbUj()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
				bool flag = (nint)0 == 1;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v365 @ X9_v3+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v366 @ X9_v4+48]
				_ = 0;
				// not recovered: Unmanaged memory load: [v366 @ X9_v4+50]
				_ = 0;
				if (!flag)
				{
					object obj6 = obj3;
					// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
					bool flag2 = (nint)0 < (nint)2;
					object obj7 = !flag2;
					// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
					object obj8 = -2;
					bool flag3 = obj8 == null;
					// not recovered: Unmanaged memory load: [v533 @ X9_v5+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v417 @ X9_v6+54]
					_ = 0;
					// not recovered: Unmanaged memory load: [v417 @ X9_v6+5C]
					_ = 0;
					object obj10 = ~obj7;
					object obj11 = obj10 | flag3;
					if (obj11 == null)
					{
						object obj12 = obj3;
						// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
						bool flag4 = (nint)0 == 3;
						// not recovered: Unmanaged memory load: [v613 @ X9_v7+98]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v418 @ X9_v8+30]
						_ = 0;
						// not recovered: Unmanaged memory load: [v418 @ X9_v8+38]
						_ = 0;
						if (!flag4)
						{
							object obj14 = obj3;
							// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
							bool flag5 = (nint)0 < (nint)4;
							object obj15 = !flag5;
							// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
							object obj16 = -4;
							bool flag6 = obj16 == null;
							// not recovered: Unmanaged memory load: [v615 @ X9_v9+98]
							object obj17 = 0;
							// not recovered: Unmanaged memory load: [v419 @ X9_v10+3C]
							_ = 0;
							// not recovered: Unmanaged memory load: [v419 @ X9_v10+44]
							_ = 0;
							object obj18 = ~obj15;
							object obj19 = obj18 | flag6;
							if (obj19 == null)
							{
								object obj20 = obj3;
								// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
								bool flag7 = (nint)0 == 5;
								// not recovered: Unmanaged memory load: [v618 @ X9_v11+98]
								object obj21 = 0;
								// not recovered: Unmanaged memory load: [v420 @ X9_v12+24]
								_ = 0;
								// not recovered: Unmanaged memory load: [v420 @ X9_v12+2C]
								_ = 0;
								if (!flag7)
								{
									object obj22 = obj3;
									// not recovered: Unmanaged memory load: [v620 @ X8_v6+98]
									object obj23 = 0;
									// not recovered: Unmanaged memory load: [3CD4E08]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [3CD4B30]
									object obj25 = 0;
									// not recovered: Unmanaged memory load: [v626 @ X8_v7+18]
									_ = 0;
									// not recovered: Unmanaged memory load: [3CD4B38]
									object obj26 = 0;
									// not recovered: Unmanaged memory load: [v626 @ X8_v7+20]
									_ = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									Vector2[] array = default;
									object obj27 = array + 32;
									object obj28 = 0;
									object obj29 = 0;
									object obj30 = 0;
									Vector3[] array2 = default;
									object obj73 = default;
									object obj78 = default;
									Vector3[] array3 = default;
									int[] array4 = default;
									while (true)
									{
										bool flag8 = (nint)obj28 < 4;
										object obj31 = !flag8;
										object obj32 = ~obj31;
										object obj33 = ~obj32;
										if (obj33 == null)
										{
											object obj34 = 32;
										}
										else
										{
											object obj34 = 80;
										}
										object obj35 = obj28;
										// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
										bool flag9 = (nint)obj35 < 0;
										object obj36 = !flag9;
										if (obj36 != null)
										{
											break;
										}
										object obj37 = obj28 * 12;
										object obj38 = obj2 + obj37;
										object obj39 = obj3;
										bool flag10 = (nint)obj28 < 4;
										object obj40 = !flag10;
										// not recovered: Unmanaged memory load: [v681 @ X3_v4+98]
										object obj41 = 0;
										object obj42 = ~obj40;
										object obj43 = ~obj42;
										if (obj43 == null)
										{
											object obj44 = 28;
										}
										else
										{
											object obj44 = 76;
										}
										object obj45 = obj38 + 32;
										object obj46 = ~obj40;
										object obj47 = ~obj46;
										if (obj47 == null)
										{
											object obj48 = 24;
										}
										else
										{
											object obj48 = 72;
										}
										object obj49 = obj28 << 2;
										// not recovered: Unmanaged memory load: [v692 @ X3_v5+v697 @ X2_v5]
										object obj50 = 0 * obj45;
										// not recovered: Unmanaged memory load: [v692 @ X3_v5+v401 @ X2_v4]
										nint num = 0;
										// not recovered: Unmanaged memory load: [v232 @ X1_v10+4]
										object obj51 = num * 0;
										// not recovered: Unmanaged memory load: [v692 @ X3_v5+v401 @ X2_v4]
										nint num2 = 0;
										// not recovered: Unmanaged memory load: [v232 @ X1_v10+4]
										object obj52 = num2 * 0;
										// not recovered: Unmanaged memory load: [v692 @ X3_v5+v705 @ X2_v6]
										nint num3 = 0;
										// not recovered: Unmanaged memory load: [v232 @ X1_v10+4]
										object obj53 = num3 * 0;
										// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
										object obj54 = obj53 - obj50;
										object obj55 = obj51 - obj52;
										// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
										// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
										// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
										object obj56 = obj30;
										object obj57 = 0;
										while (true)
										{
											object obj58 = obj57 - 1;
											bool flag11 = (nint)obj58 < 2;
											object obj59 = !flag11;
											object obj60 = ~obj59;
											bool flag12 = (nint)obj57 < 1;
											object obj61 = !flag12;
											object obj62 = obj57 - 1;
											bool flag13 = obj62 == null;
											object obj63 = !flag13;
											object obj64 = obj61 & obj63;
											object obj65 = obj28;
											// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
											bool flag14 = (nint)obj65 < 0;
											object obj66 = !flag14;
											if (obj66 != null)
											{
												break;
											}
											if (array2 != null)
											{
												object obj67 = obj29 + obj57;
												bool flag15 = (nint)obj67 < array2.Length;
												object obj68 = !flag15;
												if (obj68 != null)
												{
													break;
												}
												// not recovered: Unmanaged memory load: [A1CED0]
												object obj69 = obj45 * 0;
												// not recovered: Unmanaged memory load: [v232 @ X1_v10+8]
												double num4 = 0.0 * 5.5;
												object obj70 = (object)array2 + obj56;
												// not recovered: Unmanaged memory load: [A1D620]
												object obj71 = obj69 + 0;
												double num5 = num4 + 2.5;
												// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
												// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
												// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
												object obj72 = obj55 * obj73;
												object obj74 = obj54 * obj60;
												object obj75 = obj72 + obj71;
												// not recovered: Unmanaged memory load: [v692 @ X3_v5+v705 @ X2_v6]
												object obj76 = 0 * obj64;
												double num6 = (double)obj74 + num5;
												// not recovered: Unmanaged memory load: [v692 @ X3_v5+v401 @ X2_v4]
												object obj77 = 0 * obj78;
												object obj79 = obj76 + obj75;
												double num7 = (double)obj77 + num6;
												object obj80 = obj28;
												// not recovered: Unmanaged memory load: [v52 @ X0_v3+18]
												bool flag16 = (nint)obj80 < 0;
												object obj81 = !flag16;
												if (obj81 != null)
												{
													break;
												}
												if (array3 != null)
												{
													bool flag17 = (nint)obj67 < array3.Length;
													object obj82 = !flag17;
													if (obj82 != null)
													{
														break;
													}
													object obj83 = (object)array3 + obj56;
													// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
													// not recovered: Unmanaged memory load: [v232 @ X1_v10+8]
													object obj84 = -0;
													if (array != null)
													{
														bool flag18 = (nint)obj67 < array.Length;
														object obj85 = !flag18;
														if (obj85 != null)
														{
															break;
														}
														// not recovered: Unmanaged memory load: [v626 @ X8_v7+20]
														object obj86 = obj60 * 0;
														obj56 += 12;
														obj57++;
														if ((nint)obj57 != 4)
														{
															continue;
														}
														goto IL_06b7;
													}
												}
											}
											goto IL_09c4;
										}
										break;
										IL_06b7:
										if (array4 != null)
										{
											object obj87 = obj28 + obj28;
											object obj88 = obj87 << 1;
											bool flag19 = (nint)obj88 < array4.Length;
											object obj89 = !flag19;
											if (obj89 != null)
											{
												break;
											}
											object obj90 = (object)array4 + obj88;
											object obj91 = obj88 | 1;
											bool flag20 = (nint)obj91 < array4.Length;
											object obj92 = !flag20;
											if (obj92 != null)
											{
												break;
											}
											object obj93 = (object)array4 + obj91;
											object obj94 = obj88 + 2;
											object obj95 = obj49 | 2;
											bool flag21 = (nint)obj94 < array4.Length;
											object obj96 = !flag21;
											if (obj96 != null)
											{
												break;
											}
											object obj97 = (object)array4 + obj94;
											object obj98 = obj49 | 1;
											object obj99 = obj88 + 3;
											bool flag22 = (nint)obj99 < array4.Length;
											object obj100 = !flag22;
											if (obj100 != null)
											{
												break;
											}
											object obj101 = (object)array4 + obj99;
											object obj102 = obj88 + 4;
											bool flag23 = (nint)obj102 < array4.Length;
											object obj103 = !flag23;
											if (obj103 != null)
											{
												break;
											}
											object obj104 = (object)array4 + obj102;
											object obj105 = obj49 | 3;
											object obj106 = obj88 + 5;
											bool flag24 = (nint)obj106 < array4.Length;
											object obj107 = !flag24;
											if (obj107 != null)
											{
												break;
											}
											object obj108 = (object)array4 + obj106;
											obj28++;
											obj29 += 4;
											obj30 += 48;
											obj27 += 32;
											if ((nint)obj28 != 6)
											{
												continue;
											}
											Mesh mesh = new Mesh();
											string text = _0024heeIMv._0024GSIWlx(59);
											if ((object)mesh != null)
											{
												mesh.name = text;
												mesh.vertices = array2;
												mesh.normals = array3;
												mesh.uv = array;
												mesh.triangles = array4;
												mesh.RecalculateBounds();
												return mesh;
											}
										}
										goto IL_09c4;
									}
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		goto IL_09c4;
		IL_09c4:
		return (Mesh)(object)new NullReferenceException();
	}

	[Token(Token = "0x600077A")]
	[Address(RVA = "0x1AF19E4", Offset = "0x1AED9E4", Length = "0x8")]
	public _0024oAPMFi()
	{
	}

	[Token(Token = "0x600077B")]
	[Address(RVA = "0x1AF19EC", Offset = "0x1AED9EC", Length = "0x98")]
	static _0024oAPMFi()
	{
		// not recovered: Unmanaged memory load: [3CD73E0]
		object obj = 0;
		string text = _0024heeIMv._0024GSIWlx(60);
		int num = Shader.PropertyToID(text);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+98]
		object obj3 = 0;
		obj3 = num;
		string text2 = _0024heeIMv._0024GSIWlx(61);
		int num2 = Shader.PropertyToID(text2);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v6+98]
		object obj5 = 0;
	}
}
