using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(Renderer))]
[Token(Token = "0x2000141")]
public class VRMirror : MonoBehaviour
{
	[Token(Token = "0x4000AB3")]
	[FieldOffset(Offset = "0x20")]
	public Transform viewer;

	[Token(Token = "0x4000AB4")]
	[FieldOffset(Offset = "0x28")]
	public int resolution;

	[Token(Token = "0x4000AB5")]
	[FieldOffset(Offset = "0x2C")]
	public int antiAliasing;

	[Token(Token = "0x4000AB6")]
	[FieldOffset(Offset = "0x30")]
	public float maxViewDistance;

	[Token(Token = "0x4000AB7")]
	[FieldOffset(Offset = "0x34")]
	public float farClip;

	[Token(Token = "0x4000AB8")]
	[FieldOffset(Offset = "0x38")]
	public bool renderShadows;

	[Token(Token = "0x4000AB9")]
	[FieldOffset(Offset = "0x3C")]
	public LayerMask reflectLayers;

	[Token(Token = "0x4000ABA")]
	[FieldOffset(Offset = "0x40")]
	private Camera _0024fddsvE;

	[Token(Token = "0x4000ABB")]
	[FieldOffset(Offset = "0x48")]
	private RenderTexture _0024MQvUQP;

	[Token(Token = "0x4000ABC")]
	[FieldOffset(Offset = "0x50")]
	private Renderer _0024LMBgMN;

	[Token(Token = "0x4000ABD")]
	[FieldOffset(Offset = "0x58")]
	private Material _0024ntroUS;

	[Token(Token = "0x60008BA")]
	[Address(RVA = "0x1B0B0FC", Offset = "0x1B070FC", Length = "0x4D0")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				Transform transform = main2.transform;
				obj = transform;
				// not recovered: Method not found @1833880
			}
		}
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj3 = 0;
		// not recovered: Method not found @1E45870
		object obj4 = this + 80;
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
		Transform transform2 = base.transform;
		// not recovered: Unmanaged memory load: [3CD5ED8]
		object obj6 = 0;
		Vector3 lossyScale = transform2.lossyScale;
		object obj8 = default;
		object obj9 = default;
		object obj7 = obj8 / obj9;
		double num = resolution;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num3;
		double num4;
		double num5 = default;
		double num6;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0))
		{
			double num2 = (double)obj7 * (double)resolution;
			// not recovered: Method not found @3AE3D50
			if (num2 < 0.0)
			{
				if (num2 == -0.5)
				{
					num3 = -1.0;
					num4 = num5;
					goto IL_0743;
				}
				num4 = num2 + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				num6 = -0.5;
			}
			else
			{
				if (num2 == 0.5)
				{
					num3 = 1.0;
					num4 = num5;
					goto IL_0743;
				}
				num4 = num2 + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				num6 = 0.5;
			}
			goto IL_07dc;
		}
		double num7 = (double)resolution / (double)obj7;
		// not recovered: Method not found @3AE3D50
		double num8;
		double num9;
		if (num7 < 0.0)
		{
			if (num7 == -0.5)
			{
				num8 = -1.0;
				num9 = num5;
				goto IL_078d;
			}
			num9 = num7 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num6 = -0.5;
		}
		else
		{
			if (num7 == 0.5)
			{
				num8 = 1.0;
				num9 = num5;
				goto IL_078d;
			}
			num9 = num7 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num6 = 0.5;
		}
		goto IL_07fb;
		IL_0822:
		double num10;
		RenderTexture renderTexture = new RenderTexture((int)num, (int)num10, 24, RenderTextureFormat.Default);
		object obj10 = this + 72;
		obj10 = renderTexture;
		// not recovered: Method not found @1833880
		object obj11 = antiAliasing - 1;
		bool flag3 = (nint)obj11 < 0;
		bool flag4 = obj11 == null;
		int num11 = antiAliasing ^ 1;
		int num12 = antiAliasing ^ obj11;
		int num13 = num11 & num12;
		bool flag5 = num13 < 0;
		bool flag6 = flag3 == flag5;
		object obj12 = !flag4;
		object obj13 = flag6 & obj12;
		object obj14 = ~obj13;
		int num14 = ((obj14 != null) ? 1 : antiAliasing);
		((RenderTexture)obj10).antiAliasing = num14;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CDB730]
		object obj16 = 0;
		bool flag7 = _0024MQvUQP.Create();
		GameObject gameObject = new GameObject((string)obj16);
		// not recovered: Unmanaged memory load: [3CD6070]
		object obj17 = 0;
		gameObject.hideFlags = HideFlags.DontSave;
		// not recovered: Method not found @1E8AC94
		object obj18 = this + 64;
		object obj19 = default;
		obj18 = obj19;
		// not recovered: Method not found @1833880
		((Behaviour)obj18).enabled = false;
		((Camera)obj18).stereoTargetEye = StereoTargetEyeMask.None;
		((Camera)obj18).targetTexture = (RenderTexture)obj10;
		((Camera)obj18).cullingMask = (int)reflectLayers;
		_0024fddsvE.allowHDR = false;
		object obj20 = antiAliasing - 1;
		bool flag8 = (nint)obj20 < 0;
		bool flag9 = obj20 == null;
		int num15 = antiAliasing ^ 1;
		int num16 = antiAliasing ^ obj20;
		int num17 = num15 & num16;
		bool flag10 = num17 < 0;
		bool flag11 = flag8 == flag10;
		object obj21 = !flag9;
		bool allowMSAA = (byte)((flag11 & obj21) ? 1 : 0) != 0;
		((Camera)obj18).allowMSAA = allowMSAA;
		_0024fddsvE.useOcclusionCulling = false;
		Camera main3 = Camera.main;
		bool flag12 = main3;
		bool flag13 = !flag12;
		object obj22 = 0;
		Color backgroundColor2;
		if (!flag13)
		{
			Camera main4 = Camera.main;
			CameraClearFlags clearFlags = main4.clearFlags;
			((Camera)obj18).clearFlags = clearFlags;
			Camera main5 = Camera.main;
			Color backgroundColor = main5.backgroundColor;
			((Camera)obj18).backgroundColor = backgroundColor2;
			obj22 = 0;
		}
		Material material = ((Renderer)obj4).material;
		object obj23 = this + 88;
		obj23 = material;
		// not recovered: Method not found @1833880
		((Material)obj23).mainTexture = (Texture)obj10;
		((Material)obj23).mainTextureScale = (Vector2)(-1.0);
		((Material)obj23).mainTextureOffset = (Vector2)1.0;
		return;
		IL_078d:
		num6 = num9 + num8;
		object obj24 = num9 & 1;
		bool flag14 = obj24 == null;
		object obj25 = !flag14;
		if (obj25 != null)
		{
			num9 = num6;
		}
		goto IL_07fb;
		IL_07dc:
		num10 = resolution;
		backgroundColor2 = (Color)num4;
		num = num4;
		goto IL_0822;
		IL_07fb:
		num10 = num9;
		backgroundColor2 = (Color)num9;
		goto IL_0822;
		IL_0743:
		num6 = num4 + num3;
		object obj26 = num4 & 1;
		bool flag15 = obj26 == null;
		object obj27 = !flag15;
		if (obj27 != null)
		{
			num4 = num6;
		}
		goto IL_07dc;
	}

	[Token(Token = "0x60008BB")]
	[Address(RVA = "0x1B0B5CC", Offset = "0x1B075CC", Length = "0x71C")]
	private unsafe void LateUpdate()
	{
		if (!viewer || !_0024LMBgMN.isVisible)
		{
			return;
		}
		Vector3 position = viewer.position;
		Transform transform = base.transform;
		Vector3 forward = transform.forward;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		object obj2 = default;
		object obj = obj2 - obj2;
		object obj4 = default;
		object obj3 = obj4 - obj4;
		object obj6 = default;
		object obj5 = obj6 - obj6;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num = 0f;
		object obj7 = obj4 * obj3;
		object obj8 = 0 - obj7;
		object obj9 = obj2 * obj;
		object obj10 = obj8 - obj9;
		object obj11 = obj6 * obj5;
		object obj12 = obj10 - obj11;
		// not recovered: Unmanaged memory load: [A1DBB4]
		bool flag = (nint)obj12 < 0;
		object obj13 = !flag;
		float num2 = (float)obj12;
		// not recovered: Unmanaged memory load: [A1DBB4]
		float num3 = num2 - 0f;
		bool flag2 = num3 == 0f;
		object obj14 = ~obj13;
		object obj15 = obj14 | flag2;
		if (obj15 == null && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)maxViewDistance))
		{
			Transform transform3 = base.transform;
			Vector3 right = transform3.right;
			Transform transform4 = base.transform;
			Vector3 lossyScale = transform4.lossyScale;
			Transform transform5 = base.transform;
			Vector3 up = transform5.up;
			Transform transform6 = base.transform;
			Vector3 lossyScale2 = transform6.lossyScale;
			Transform transform7 = base.transform;
			object obj16 = obj5 * obj11;
			object obj17 = obj11 * obj11;
			float num4 = maxViewDistance * (float)obj11;
			float num5 = maxViewDistance * maxViewDistance;
			float num6 = (float)obj11 * maxViewDistance;
			float num7 = (float)obj5 * maxViewDistance;
			double num8 = (double)num5 * 0.5;
			double num9 = (double)num6 * 0.5;
			double num10 = (double)num7 * 0.5;
			double num11 = (double)obj16 * 0.5;
			double num12 = (double)obj17 * 0.5;
			double num13 = (double)num4 * 0.5;
			Vector3 position3 = transform7.position;
			double num14 = num8 + (double)num5;
			double num15 = num9 + (double)num6;
			double num16 = num10 + (double)num7;
			double num17 = (double)num5 - num8;
			double num18 = (double)num6 - num9;
			double num19 = (double)num7 - num10;
			double num20 = num14 - num13;
			double num21 = num15 - num12;
			double num22 = num16 - num11;
			double num23 = num17 - num13;
			double num24 = num18 - num12;
			double num25 = num19 - num11;
			double num26 = num23 - num20;
			double num27 = num24 - num21;
			double num28 = num25 - num22;
			double num29 = num26 * num26;
			double num30 = num27 * num27;
			double num31 = num29 + num30;
			double num32 = num28 * num28;
			double num33 = num32 + num31;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			double num36;
			double num37;
			double num38;
			if (num33 > 0.0)
			{
				double num34 = num26 / num33;
				double num35 = num27 / num33;
				num36 = num28 / num33;
				num37 = num34;
				num38 = num35;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj18 = 0;
				object obj19 = obj18;
				// not recovered: Unmanaged memory load: [v685 @ X8_v36+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v686 @ X8_v37+8]
				num36 = 0.0;
				num37 = (double)obj20;
				// not recovered: Unmanaged memory load: [v686 @ X8_v37+4]
				num38 = 0.0;
			}
			double num39 = num13 + num14;
			double num40 = num12 + num15;
			double num41 = num11 + num16;
			double num42 = num39 - num20;
			double num43 = num40 - num21;
			double num44 = num41 - num22;
			double num45 = num42 * num42;
			double num46 = num43 * num43;
			double num47 = num45 + num46;
			double num48 = num44 * num44;
			double num49 = num48 + num47;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			double num50;
			double num51;
			double num52;
			if (num49 > 0.0)
			{
				num50 = num42 / num49;
				num51 = num43 / num49;
				num52 = num44 / num49;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj21 = 0;
				object obj22 = obj21;
				// not recovered: Unmanaged memory load: [v756 @ X8_v31+98]
				object obj23 = 0;
				num50 = (double)obj23;
				// not recovered: Unmanaged memory load: [v757 @ X8_v32+4]
				num51 = 0.0;
				// not recovered: Unmanaged memory load: [v757 @ X8_v32+8]
				num52 = 0.0;
			}
			double num53 = num36 * num51;
			double num54 = num36 * num50;
			object obj24 = obj12 + obj12;
			double num55 = num38 * num52;
			double num56 = num37 * num52;
			double num57 = num38 * num50;
			double num58 = num37 * num51;
			double num59 = num53 - num55;
			double num60 = num56 - num54;
			double num61 = num57 - num58;
			object obj25 = obj4 * obj24;
			object obj26 = obj2 * obj24;
			object obj27 = obj6 * obj24;
			double num62 = num59 * num59;
			double num63 = num60 * num60;
			double num64 = num62 + num63;
			double num65 = num61 * num61;
			double num66 = num65 + num64;
			object obj28 = obj4 + obj25;
			Vector3 vector = (Vector3)(obj2 + obj26);
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			object obj29 = obj6 + obj27;
			// not recovered: Unmanaged memory load: [A1DF8C]
			double num67;
			double num68;
			double num69;
			if (num66 > 0.0)
			{
				num67 = num59 / num66;
				num68 = num60 / num66;
				num69 = num61 / num66;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj30 = 0;
				object obj31 = obj30;
				// not recovered: Unmanaged memory load: [v838 @ X8_v26+98]
				object obj32 = 0;
				num67 = (double)obj32;
				// not recovered: Unmanaged memory load: [v839 @ X8_v27+4]
				num68 = 0.0;
				// not recovered: Unmanaged memory load: [v839 @ X8_v27+8]
				num69 = 0.0;
			}
			double num70 = num20 - (double)vector;
			double num71 = num21 - (double)obj28;
			double num72 = num22 - (double)obj29;
			double num73 = num70 * num67;
			double num74 = num71 * num68;
			double num75 = num73 + num74;
			double num76 = num72 * num69;
			double num77 = num76 + num75;
			float num78 = (float)(0.0 - num77);
			double num79 = num77;
			// not recovered: Unmanaged memory load: [A1D890]
			double num80 = num79 - 0.0;
			bool flag3 = num80 < 0.0;
			bool flag4 = num80 == 0.0;
			// not recovered: Unmanaged memory load: [A1D890]
			object obj33 = num77 ^ 0;
			object obj34 = num77 ^ num80;
			object obj35 = obj33 & obj34;
			bool flag5 = (nint)obj35 < 0;
			bool flag6 = flag3 == flag5;
			object obj36 = !flag4;
			object obj37 = flag6 & obj36;
			object obj38 = ~obj37;
			if (obj38 != null)
			{
				num = num78;
			}
			Transform transform8 = _0024fddsvE.transform;
			Quaternion rotation = (Quaternion)(0.0 - num67);
			Vector3 forward2 = default;
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(in forward2, in upwards);
			transform8.SetPositionAndRotation(vector, rotation);
			_0024fddsvE.nearClipPlane = num;
			double num81 = num70 * num50;
			double num82 = num23 - (double)vector;
			double num83 = num24 - (double)obj28;
			double num84 = num39 - (double)vector;
			double num85 = num41 - (double)obj29;
			double num86 = num70 * num37;
			double num87 = num71 * num38;
			double num88 = num40 - (double)obj28;
			double num89 = num71 * num51;
			double num90 = num82 * num37;
			double num91 = num83 * num38;
			double num92 = num84 * num50;
			float num93 = num / num78;
			double num94 = num86 + num87;
			double num95 = num25 - (double)obj29;
			double num96 = num88 * num51;
			double num97 = num90 + num91;
			double num98 = num81 + num89;
			double num99 = num85 * num52;
			double num100 = num72 * num36;
			double num101 = num95 * num36;
			double num102 = num72 * num52;
			double num103 = num92 + num96;
			double num104 = num100 + num94;
			double num105 = num101 + num97;
			double num106 = num102 + num98;
			double num107 = num99 + num103;
			double num108 = num105 * (double)num93;
			double num109 = num104 * (double)num93;
			double num110 = num106 * (double)num93;
			double num111 = num107 * (double)num93;
			_0024fddsvE.farClipPlane = farClip;
			Matrix4x4 matrix4x = Matrix4x4.Frustum((float)num109, (float)num108, (float)num110, (float)num111, num, farClip);
			object obj39 = default;
			_0024fddsvE.projectionMatrix = (Matrix4x4)(&obj39);
			float shadowDistance = QualitySettings.shadowDistance;
			bool flag7 = (byte)(~(renderShadows ? 1u : 0u)) != 0;
			object obj40 = !flag7;
			if (obj40 == null)
			{
				QualitySettings.shadowDistance = 0f;
			}
			_0024fddsvE.Render();
			bool flag8 = (byte)(~(renderShadows ? 1u : 0u)) != 0;
			object obj41 = !flag8;
			if (obj41 == null)
			{
				QualitySettings.shadowDistance = shadowDistance;
			}
		}
	}

	[Token(Token = "0x60008BC")]
	[Address(RVA = "0x1B0BCE8", Offset = "0x1B07CE8", Length = "0xA8")]
	private void OnDestroy()
	{
		if ((bool)_0024fddsvE)
		{
			GameObject obj = _0024fddsvE.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		if ((bool)_0024MQvUQP)
		{
			_0024MQvUQP.Release();
		}
	}

	[Token(Token = "0x60008BD")]
	[Address(RVA = "0x1B0BD90", Offset = "0x1B07D90", Length = "0x40")]
	public VRMirror()
	{
		// not recovered: Unmanaged memory load: [A1D6B0]
		resolution = 0;
		// not recovered: Unmanaged memory load: [A1CDA8]
		maxViewDistance = 0f;
		reflectLayers = -1;
		base._002Ector();
	}
}
