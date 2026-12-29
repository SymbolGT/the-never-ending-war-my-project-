using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(800)]
[Token(Token = "0x20001F1")]
public class Scope : MonoBehaviour
{
	[Token(Token = "0x40014C4")]
	[FieldOffset(Offset = "0x20")]
	public Transform lens;

	[Token(Token = "0x40014C5")]
	[FieldOffset(Offset = "0x28")]
	public Material liveMaterial;

	[Token(Token = "0x40014C6")]
	[FieldOffset(Offset = "0x30")]
	public float fieldOfView = 6f;

	[Token(Token = "0x40014C7")]
	[FieldOffset(Offset = "0x34")]
	public int resolution;

	[Token(Token = "0x40014C8")]
	[FieldOffset(Offset = "0x38")]
	public float eyeDistance;

	[Token(Token = "0x40014C9")]
	[FieldOffset(Offset = "0x3C")]
	public float eyeRange;

	[Token(Token = "0x40014CA")]
	[FieldOffset(Offset = "0x40")]
	public int restEvery;

	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0x44")]
	public Vector2 imageScale;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0x50")]
	private Gun _0024WmokKd;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0x58")]
	private Camera _0024hxaCnm;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0x60")]
	private RenderTexture _0024JYShHg;

	[Token(Token = "0x40014CF")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024baDBbR;

	[Token(Token = "0x40014D0")]
	[FieldOffset(Offset = "0x70")]
	private Material _0024GJRVRL;

	[Token(Token = "0x40014D1")]
	[FieldOffset(Offset = "0x78")]
	private Material _0024qdaXIz;

	[Token(Token = "0x40014D2")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024THhhaW;

	[Token(Token = "0x40014D3")]
	[FieldOffset(Offset = "0x84")]
	private int _0024SVkkHW;

	[Token(Token = "0x6001050")]
	[Address(RVA = "0x1A095C4", Offset = "0x1A055C4", Length = "0xDC")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5388]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 80;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v64 @ X20_v4-30]
		if ((bool)(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [3CD4968]
			object obj4 = 0;
			// not recovered: Method not found @1E45870
			object obj5 = this + 104;
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001051")]
	[Address(RVA = "0x1A096A0", Offset = "0x1A056A0", Length = "0x51C")]
	private void LateUpdate()
	{
		Camera main = Camera.main;
		Vector3 vector2 = default;
		Quaternion quaternion;
		bool flag4;
		if ((bool)_0024WmokKd && _0024WmokKd._0024BJlIFZ && (bool)lens && (bool)main)
		{
			bool flag = _0024hxaCnm;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				_0024xcuhvz();
			}
			Material sharedMaterial = _0024baDBbR.sharedMaterial;
			if (sharedMaterial != _0024GJRVRL)
			{
				_0024baDBbR.sharedMaterial = _0024GJRVRL;
			}
			Transform transform = base.transform;
			Vector3 position = lens.position;
			Vector3 vector = transform.InverseTransformPoint(vector2);
			Gun gun = _0024WmokKd;
			object obj2;
			object obj3 = default;
			if ((bool)gun.muzzle)
			{
				Transform transform2 = base.transform;
				Gun gun2 = _0024WmokKd;
				Vector3 position2 = gun2.muzzle.position;
				Vector3 vector3 = transform2.InverseTransformPoint(vector2);
				// not recovered: Unmanaged memory load: [A1DBBC]
				obj2 = obj3 + 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [A1DF3C]
				obj2 = obj3 + 0;
			}
			Transform transform3 = _0024hxaCnm.transform;
			Transform transform4 = base.transform;
			Vector3 vector4 = transform4.TransformPoint(vector2);
			Transform transform5 = _0024WmokKd.transform;
			Quaternion rotation = transform5.rotation;
			transform3.SetPositionAndRotation(vector2, (Quaternion)vector2);
			Transform transform6 = main.transform;
			Vector3 position3 = transform6.position;
			Vector3 position4 = lens.position;
			object obj4 = vector2 - vector2;
			object obj6 = default;
			object obj5 = obj6 - obj6;
			quaternion = (Quaternion)(obj2 - obj2);
			object obj7 = obj4 * obj4;
			object obj8 = obj5 * obj5;
			object obj9 = obj7 + obj8;
			object obj10 = quaternion * quaternion;
			object obj11 = obj10 + obj9;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)eyeRange))
			{
				Transform transform7 = main.transform;
				Vector3 forward = transform7.forward;
				Transform transform8 = _0024WmokKd.transform;
				Vector3 forward2 = transform8.forward;
				object obj12 = obj11 * obj11;
				float num = eyeRange * eyeRange;
				float num2 = (float)obj12 + num;
				object obj13 = quaternion * quaternion;
				float num3 = (float)obj13 + num2;
				if ((double)num3 > 0.5)
				{
					bool flag3 = (byte)(~(_0024THhhaW ? 1u : 0u)) != 0;
					object obj14 = !flag3;
					if (obj14 == null)
					{
						_0024SVkkHW = 0;
					}
					flag4 = true;
					goto IL_085f;
				}
			}
			flag4 = false;
			goto IL_085f;
		}
		if ((bool)_0024hxaCnm && _0024hxaCnm.enabled)
		{
			_0024hxaCnm.enabled = false;
		}
		if ((bool)_0024baDBbR && (bool)_0024qdaXIz)
		{
			Material sharedMaterial2 = _0024baDBbR.sharedMaterial;
			if (sharedMaterial2 != _0024qdaXIz)
			{
				_0024baDBbR.sharedMaterial = _0024qdaXIz;
			}
		}
		return;
		IL_085f:
		_0024THhhaW = flag4;
		int frameCount = Time.frameCount;
		if (frameCount >= _0024SVkkHW)
		{
			int frameCount2 = Time.frameCount;
			int num4;
			if (flag4)
			{
				bool isMobilePlatform = Application.isMobilePlatform;
				bool flag5 = !isMobilePlatform;
				object obj15 = !flag5;
				object obj16 = ~obj15;
				num4 = ((obj16 != null) ? 1 : (1 + 1));
			}
			else
			{
				num4 = restEvery;
			}
			int num5 = num4 + frameCount2;
			_0024SVkkHW = num5;
			float num6 = _0024hxaCnm.fieldOfView;
			// not recovered: Unmanaged memory load: [3CD4860]
			object obj17 = 0;
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			object obj18 = obj17;
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			// not recovered: Unmanaged memory load: [v590 @ X8_v20+98]
			object obj19 = 0;
			object obj20 = quaternion - vector2;
			bool flag6 = (nint)obj20 < 0;
			bool flag7 = obj20 == null;
			object obj21 = quaternion ^ vector2;
			object obj22 = quaternion ^ obj20;
			object obj23 = obj21 & obj22;
			bool flag8 = (nint)obj23 < 0;
			bool flag9 = flag6 == flag8;
			object obj24 = !flag7;
			object obj25 = flag9 & obj24;
			object obj26 = ~obj25;
			if (obj26 != null)
			{
				quaternion = (Quaternion)vector2;
			}
			Quaternion quaternion2 = quaternion;
			// not recovered: Unmanaged memory load: [A1DE9C]
			object obj27 = quaternion2 * 0;
			object obj28 = obj27;
			// not recovered: Unmanaged memory load: [v285 @ X8_v21+4]
			object obj29 = obj28 - 0;
			bool flag10 = (nint)obj29 < 0;
			bool flag11 = obj29 == null;
			object obj30 = obj27;
			// not recovered: Unmanaged memory load: [v285 @ X8_v21+4]
			object obj31 = obj30 ^ 0;
			object obj32 = obj27 ^ obj29;
			object obj33 = obj31 & obj32;
			bool flag12 = (nint)obj33 < 0;
			bool flag13 = flag10 == flag12;
			object obj34 = !flag11;
			object obj35 = flag13 & obj34;
			object obj36 = ~obj35;
			if (obj36 != null)
			{
				// not recovered: Unmanaged memory load: [v285 @ X8_v21+4]
				obj27 = 0;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num6) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27))
			{
				_0024hxaCnm.fieldOfView = fieldOfView;
			}
			_0024hxaCnm.Render();
		}
	}

	[Token(Token = "0x6001052")]
	[Address(RVA = "0x1A09BBC", Offset = "0x1A05BBC", Length = "0x32C")]
	private void _0024xcuhvz()
	{
		// not recovered: Unmanaged memory load: [3CD5ED8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7778]
		object obj3 = 0;
		RenderTexture renderTexture = new RenderTexture(resolution, resolution, 16);
		object obj4 = this + 96;
		obj4 = renderTexture;
		// not recovered: Method not found @1833880
		GameObject gameObject = new GameObject((string)obj3);
		Transform transform = gameObject.transform;
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD6070]
		object obj5 = 0;
		transform.SetParent(parent, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj6 = this + 88;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		((Behaviour)obj6).enabled = false;
		((Camera)obj6).stereoTargetEye = StereoTargetEyeMask.None;
		((Camera)obj6).targetTexture = (RenderTexture)obj4;
		((Camera)obj6).fieldOfView = fieldOfView;
		Camera camera = _0024hxaCnm;
		// not recovered: Unmanaged memory load: [A1DBBC]
		camera.nearClipPlane = 0f;
		((Camera)obj6).farClipPlane = 900f;
		((Camera)obj6).cullingMask = -257;
		Camera main = Camera.main;
		if ((bool)main)
		{
			CameraClearFlags clearFlags = main.clearFlags;
			((Camera)obj6).clearFlags = clearFlags;
			Color backgroundColor = main.backgroundColor;
			((Camera)obj6).backgroundColor = (Color)1147207680;
		}
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj8 = 0;
		Material material = new Material(liveMaterial);
		material.mainTexture = _0024JYShHg;
		object obj9 = this + 112;
		obj9 = material;
		// not recovered: Method not found @1833880
		((Material)obj9).mainTextureScale = imageScale;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		_0024GJRVRL.mainTextureOffset = (Vector2)0;
		object obj10 = this + 120;
		if (!(UnityEngine.Object)obj10)
		{
			Material sharedMaterial = _0024baDBbR.sharedMaterial;
			obj10 = sharedMaterial;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001053")]
	[Address(RVA = "0x1A09EE8", Offset = "0x1A05EE8", Length = "0x80")]
	private void OnDestroy()
	{
		if ((bool)_0024JYShHg)
		{
			_0024JYShHg.Release();
		}
	}

	[Token(Token = "0x6001054")]
	[Address(RVA = "0x1A09F68", Offset = "0x1A05F68", Length = "0x30")]
	public Scope()
	{
		// not recovered: Unmanaged memory load: [A1C9E8]
		eyeDistance = 0f;
		// not recovered: Unmanaged memory load: [A1D268]
		restEvery = 0;
		_ = 1065353216;
		base._002Ector();
	}
}
