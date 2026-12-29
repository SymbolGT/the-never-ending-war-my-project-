using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultExecutionOrder(800)]
[Token(Token = "0x200014A")]
public class TankSight : MonoBehaviour
{
	[Token(Token = "0x4000C20")]
	[FieldOffset(Offset = "0x20")]
	public Tank tank;

	[Token(Token = "0x4000C21")]
	[FieldOffset(Offset = "0x28")]
	public int seat;

	[Token(Token = "0x4000C22")]
	[FieldOffset(Offset = "0x30")]
	public Transform spot;

	[Token(Token = "0x4000C23")]
	[FieldOffset(Offset = "0x38")]
	public Material glass;

	[Token(Token = "0x4000C24")]
	[FieldOffset(Offset = "0x40")]
	public Material picture;

	[Token(Token = "0x4000C25")]
	[FieldOffset(Offset = "0x48")]
	public float fieldOfView = 16f;

	[Token(Token = "0x4000C26")]
	[FieldOffset(Offset = "0x4C")]
	public int resolution;

	[Token(Token = "0x4000C27")]
	[FieldOffset(Offset = "0x50")]
	public int mobileResolution;

	[Token(Token = "0x4000C28")]
	[FieldOffset(Offset = "0x54")]
	public int weakResolution;

	[Token(Token = "0x4000C29")]
	[FieldOffset(Offset = "0x58")]
	public float eyeRange;

	[Token(Token = "0x4000C2A")]
	[FieldOffset(Offset = "0x5C")]
	public int restEvery;

	[Token(Token = "0x4000C2B")]
	private static readonly int _0024HytEHf;

	[Token(Token = "0x4000C2C")]
	[FieldOffset(Offset = "0x60")]
	private Renderer _0024muPkWQ;

	[Token(Token = "0x4000C2D")]
	[FieldOffset(Offset = "0x68")]
	private Camera _0024cKeFUp;

	[Token(Token = "0x4000C2E")]
	[FieldOffset(Offset = "0x70")]
	private RenderTexture _0024chDsXt;

	[Token(Token = "0x4000C2F")]
	[FieldOffset(Offset = "0x78")]
	private Material _0024gTCcfV;

	[Token(Token = "0x4000C30")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024fJNimQ;

	[Token(Token = "0x4000C31")]
	[FieldOffset(Offset = "0x81")]
	private bool _0024FJsqJe;

	[Token(Token = "0x4000C32")]
	[FieldOffset(Offset = "0x84")]
	private int _0024KnhyyC;

	[Token(Token = "0x6000989")]
	[Address(RVA = "0x1B1F2D0", Offset = "0x1B1B2D0", Length = "0x60")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4968]
		object obj = 0;
		// not recovered: Method not found @1E45870
		object obj2 = this + 96;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600098A")]
	[Address(RVA = "0x1B1F330", Offset = "0x1B1B330", Length = "0x484")]
	private void LateUpdate()
	{
		Camera main = Camera.main;
		if (!main || !Vehicles._0024RDPaOs)
		{
			goto IL_04cd;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v247 @ X8_v7+98]
		object obj3 = 0;
		object obj4 = obj3;
		float num = default;
		double num2 = default;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v116 @ X8_v9+90]
			bool flag = (UnityEngine.Object)0 != this.tank;
			bool flag2 = !flag;
			object obj5 = !flag2;
			if (obj5 != null)
			{
				goto IL_04cd;
			}
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v415 @ X8_v14+98]
			object obj7 = 0;
			object obj8 = obj7;
			if (obj7 != null)
			{
				// not recovered: Unmanaged memory load: [v393 @ X8_v16+98]
				if ((nint)0 != seat)
				{
					goto IL_04cd;
				}
				bool flag3 = _0024cKeFUp;
				bool flag4 = !flag3;
				object obj9 = !flag4;
				if (obj9 == null)
				{
					_0024vxzzyN();
				}
				bool flag5 = (byte)(~(_0024fJNimQ ? 1u : 0u)) != 0;
				object obj10 = !flag5;
				if (obj10 == null)
				{
					_0024KnhyyC = 0;
					_0024fJNimQ = true;
					if ((object)_0024muPkWQ == null)
					{
						goto IL_068d;
					}
					_0024muPkWQ.sharedMaterial = _0024gTCcfV;
				}
				Tank tank = this.tank;
				if ((object)this.tank != null)
				{
					Vehicle.Seat[] seats = tank.seats;
					if (tank.seats != null)
					{
						bool flag6 = seat < seats.Length;
						object obj11 = !flag6;
						if (obj11 != null)
						{
							goto IL_069b;
						}
						object obj12 = tank.seats + seat;
						// not recovered: Unmanaged memory load: [v433 @ X9_v7+20]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v433 @ X9_v7+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v358 @ X9_v8+48]
							if (!((UnityEngine.Object)0 == tank.cannon))
							{
								goto IL_037b;
							}
							// not recovered: Unmanaged memory load: [3CDB8C8]
							object obj14 = 0;
							object obj15 = obj14;
							Tank tank2 = this.tank;
							if ((object)this.tank != null)
							{
								TankGun cannon = tank2.cannon;
								if ((object)tank2.cannon != null)
								{
									bool flag7 = (byte)(~(cannon._0024qoQPRs ? 1u : 0u)) != 0;
									object obj16 = !flag7;
									num = 1f;
									if (obj16 == null)
									{
										if (!cannon._0024IxJWDj)
										{
											num2 = 0.5;
											num = 0f;
										}
										else
										{
											num2 = 0.5;
											num = 0.5f;
										}
									}
									if ((object)_0024gTCcfV != null)
									{
										// not recovered: Unmanaged memory load: [v363 @ X0_v66+98]
										object obj17 = 0;
										_0024gTCcfV.SetFloat((int)obj17, num);
										goto IL_037b;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_068d;
		IL_0834:
		int num4;
		int frameCount;
		int num3 = num4 + frameCount;
		_0024KnhyyC = num3;
		float shadowDistance = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = 0f;
		if ((object)_0024cKeFUp != null)
		{
			_0024cKeFUp.Render();
			QualitySettings.shadowDistance = shadowDistance;
			return;
		}
		goto IL_068d;
		IL_068d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_069b;
		IL_037b:
		bool flag9;
		if ((object)_0024muPkWQ != null)
		{
			Bounds bounds = _0024muPkWQ.bounds;
			if ((object)main != null)
			{
				Transform transform = main.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					object obj18 = default;
					float num5 = (float)obj18 - num;
					object obj19 = default;
					double num6 = (double)obj19 - num2;
					object obj21 = default;
					object obj22 = default;
					object obj20 = obj21 - obj22;
					object obj23 = obj20 * obj20;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					object obj24 = default;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)eyeRange))
					{
						Transform transform2 = main.transform;
						if ((object)transform2 == null)
						{
							goto IL_068d;
						}
						Vector3 forward = transform2.forward;
						// not recovered: Unmanaged memory load: [A1DF8C]
						float num7;
						double num8;
						object obj25;
						if ((nint)obj24 > 0)
						{
							num7 = num5 / (float)obj24;
							num8 = num6 / (double)obj24;
							obj25 = obj20 / obj24;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj26 = 0;
							object obj27 = obj26;
							// not recovered: Unmanaged memory load: [v600 @ X8_v51+98]
							object obj28 = 0;
							num7 = (float)obj28;
							// not recovered: Unmanaged memory load: [v601 @ X8_v52+4]
							num8 = 0.0;
							// not recovered: Unmanaged memory load: [v601 @ X8_v52+8]
							obj25 = 0;
						}
						float num9 = eyeRange * num7;
						double num10 = (double)obj23 * num8;
						float num11 = num9 + (float)num10;
						object obj29 = obj22 * obj25;
						float num12 = (float)obj29 + num11;
						if ((double)num12 > 0.5)
						{
							bool flag8 = (byte)(~(_0024FJsqJe ? 1u : 0u)) != 0;
							object obj30 = !flag8;
							if (obj30 == null)
							{
								_0024KnhyyC = 0;
							}
							flag9 = true;
							goto IL_08bc;
						}
					}
					flag9 = false;
					goto IL_08bc;
				}
			}
		}
		goto IL_068d;
		IL_069b:
		throw new IndexOutOfRangeException();
		IL_08bc:
		_0024FJsqJe = flag9;
		int frameCount2 = Time.frameCount;
		if (frameCount2 < _0024KnhyyC)
		{
			return;
		}
		bool flag10 = HeadsetSettings._0024TuhcKq;
		frameCount = Time.frameCount;
		int num13;
		if (~(_0024FJsqJe ? 1u : 0u) == 0)
		{
			if (flag10)
			{
				num4 = 3;
				goto IL_0834;
			}
			bool flag11 = HeadsetSettings._0024ZMneaX;
			bool flag12 = !flag11;
			object obj31 = !flag12;
			object obj32 = ~obj31;
			num13 = ((obj32 != null) ? 1 : (1 + 1));
		}
		else
		{
			num13 = restEvery;
			if (flag10)
			{
				num4 = restEvery << 1;
				goto IL_0834;
			}
		}
		int num14 = num13 + frameCount;
		_0024KnhyyC = num14;
		float shadowDistance2 = QualitySettings.shadowDistance;
		if ((object)_0024cKeFUp != null)
		{
			_0024cKeFUp.Render();
			return;
		}
		goto IL_068d;
		IL_04cd:
		_0024CXcMXE();
	}

	[Token(Token = "0x600098B")]
	[Address(RVA = "0x1B1FAE0", Offset = "0x1B1BAE0", Length = "0x4")]
	private void OnDisable()
	{
		_0024CXcMXE();
	}

	[Token(Token = "0x600098C")]
	[Address(RVA = "0x1B1F7B4", Offset = "0x1B1B7B4", Length = "0x48")]
	private void _0024CXcMXE()
	{
		if (~(_0024fJNimQ ? 1u : 0u) == 0)
		{
			_0024fJNimQ = false;
			_0024muPkWQ.sharedMaterial = glass;
			_0024chDsXt.Release();
		}
	}

	[Token(Token = "0x600098D")]
	[Address(RVA = "0x1B1F7FC", Offset = "0x1B1B7FC", Length = "0x2E4")]
	private void _0024vxzzyN()
	{
		// not recovered: Unmanaged memory load: [3CD5ED8]
		object obj = 0;
		bool flag = HeadsetSettings._0024ZMneaX;
		bool flag2 = HeadsetSettings._0024TuhcKq;
		object obj2;
		if (flag)
		{
			if (!flag2)
			{
				goto IL_00c4;
			}
			obj2 = this + 84;
			goto IL_0372;
		}
		int antiAliasing;
		if (HeadsetSettings._0024TuhcKq)
		{
			bool flag3 = !flag2;
			obj2 = this + 84;
			object obj3 = !flag3;
			antiAliasing = ((obj3 != null) ? 1 : 4);
		}
		else
		{
			if (flag2)
			{
				goto IL_00c4;
			}
			obj2 = this + 76;
			antiAliasing = 4;
		}
		goto IL_0397;
		IL_0372:
		antiAliasing = 1;
		goto IL_0397;
		IL_00c4:
		obj2 = this + 80;
		goto IL_0372;
		IL_0397:
		RenderTexture renderTexture = new RenderTexture((int)obj2, (int)obj2, 16);
		renderTexture.antiAliasing = antiAliasing;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB8D0]
		object obj5 = 0;
		object obj6 = this + 112;
		obj6 = renderTexture;
		// not recovered: Method not found @1833880
		GameObject gameObject = new GameObject((string)obj5);
		Transform transform = gameObject.transform;
		// not recovered: Unmanaged memory load: [3CD6070]
		object obj7 = 0;
		transform.SetParent(spot, worldPositionStays: false);
		// not recovered: Method not found @1E8AC94
		object obj8 = this + 104;
		object obj9 = default;
		obj8 = obj9;
		// not recovered: Method not found @1833880
		((Behaviour)obj8).enabled = false;
		((Camera)obj8).stereoTargetEye = StereoTargetEyeMask.None;
		((Camera)obj8).targetTexture = (RenderTexture)obj6;
		((Camera)obj8).fieldOfView = fieldOfView;
		Camera camera = _0024cKeFUp;
		// not recovered: Unmanaged memory load: [A1DBBC]
		camera.nearClipPlane = 0f;
		bool flag4 = HeadsetSettings._0024TuhcKq;
		bool flag5 = !flag4;
		object obj10 = !flag5;
		object obj11 = ~obj10;
		float num = (((Camera)obj8).farClipPlane = ((obj11 != null) ? 1.1472077E+09f : 1.1422925E+09f));
		((Camera)obj8).cullingMask = -257;
		Camera main = Camera.main;
		CameraClearFlags clearFlags = main.clearFlags;
		((Camera)obj8).clearFlags = clearFlags;
		Color backgroundColor = main.backgroundColor;
		// not recovered: Unmanaged memory load: [3CD4810]
		object obj12 = 0;
		((Camera)obj8).backgroundColor = (Color)num;
		Material material = new Material(picture);
		material.mainTexture = _0024chDsXt;
		object obj13 = this + 120;
		obj13 = material;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600098E")]
	[Address(RVA = "0x1B1FAE4", Offset = "0x1B1BAE4", Length = "0x94")]
	private void OnDestroy()
	{
		if ((bool)_0024chDsXt)
		{
			UnityEngine.Object.Destroy(_0024chDsXt);
		}
		if ((bool)_0024gTCcfV)
		{
			UnityEngine.Object.Destroy(_0024gTCcfV);
		}
	}

	[Token(Token = "0x600098F")]
	[Address(RVA = "0x1B1FB78", Offset = "0x1B1BB78", Length = "0x34")]
	public TankSight()
	{
		// not recovered: Unmanaged memory load: [A1D398]
		resolution = 0;
		weakResolution = 384;
		restEvery = 15;
		base._002Ector();
	}

	[Token(Token = "0x6000990")]
	[Address(RVA = "0x1B1FBAC", Offset = "0x1B1BBAC", Length = "0x68")]
	static TankSight()
	{
		// not recovered: Unmanaged memory load: [3CDB8D8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB8C8]
		object obj2 = 0;
		int num = Shader.PropertyToID((string)obj);
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		obj4 = num;
	}
}
