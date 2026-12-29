using System;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000EB")]
public static class ClientExtensionUtils
{
	[Token(Token = "0x40002B4")]
	public const float DefaultTimeoutSeconds = 2f;

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x2F911B8", Offset = "0x2F8D1B8", Length = "0x218")]
	public static void ExecuteAndWait(Request request, string methodName)
	{
		// not recovered: Unmanaged memory load: [3CF7578]
		object obj = 0;
		object obj2 = new object();
		bool flag = obj2 == null;
		object obj3 = null;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8F60]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3D13820]
			object obj5 = 0;
			object obj6 = obj2 + 16;
			obj6 = methodName;
			// not recovered: Method not found @1833880
			_ = 0;
			object obj7 = obj2 + 24;
			obj7 = 0;
			// not recovered: Method not found @1833880
			Message.Callback callback = new Message.Callback(obj2, (IntPtr)obj5);
			bool flag2 = request == null;
			object obj8 = 0;
			nint num = (nint)obj5;
			obj3 = obj2;
			if (!flag2)
			{
				Request request2 = request.OnComplete(callback);
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v51 @ X0_v3 (System.Object)+20]
				bool flag3 = (nint)0 == 0;
				object obj9 = !flag3;
				obj8 = 0;
				num = (nint)obj5;
				obj3 = callback;
				if (obj9 == null)
				{
					object obj10 = 0;
					object obj13 = default;
					while (true)
					{
						float realtimeSinceStartup2 = Time.realtimeSinceStartup;
						float num2 = realtimeSinceStartup2 - realtimeSinceStartup;
						if (!((double)num2 > 2.0))
						{
							bool flag4 = obj10 == null;
							object obj11 = !flag4;
							if (obj11 == null)
							{
								obj10 = 1;
							}
							Callback.RunCallbacks();
							// not recovered: Unmanaged memory load: [v51 @ X0_v3 (System.Object)+20]
							if ((nint)0 != 0)
							{
								realtimeSinceStartup = num2;
								obj8 = 0;
								num = (nint)obj5;
								obj3 = callback;
								break;
							}
							continue;
						}
						// not recovered: Unmanaged memory load: [3CE28B8]
						object obj12 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE5AF8]
						object format = 0;
						string message = string.Format((string)format, obj6, obj13);
						Debug.LogError(message);
						realtimeSinceStartup = num2;
						obj8 = 0;
						num = (nint)obj13;
						obj3 = null;
						break;
					}
				}
				bool flag5 = obj7 == null;
				object obj14 = !flag5;
				if (obj14 == null)
				{
					return;
				}
				// not recovered: Method not found @16023F8
				// not recovered: Method not found @18338E0
				throw new ArgumentNullException();
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1E3FC1C", Offset = "0x1E3BC1C", Length = "0x1FC")]
	public static T ExecuteAndWait<T>(Request<T> request, string methodName)
	{
		object obj = null;
		// not recovered: Method not found @2109A54
		bool flag = obj == null;
		object obj2 = null;
		if (!flag)
		{
			object obj3 = obj + 16;
			obj3 = methodName;
			// not recovered: Method not found @1833880
			object obj4 = obj + 32;
			obj4 = 0;
			object obj5 = obj + 24;
			obj5 = 0;
			_ = 0;
			// not recovered: Method not found @1833880
			nint num = 0;
			// not recovered: Unmanaged memory load: [v87 @ X8_v6 (Il2CppMethodRgctx<Oculus.Platform.ClientExtensionUtils::ExecuteAndWait>)+38]
			Message<System.__Canon>.Callback callback = new Message<System.__Canon>.Callback(obj, (IntPtr)0);
			nint num2 = 0;
			bool flag2 = request == null;
			// not recovered: Unmanaged memory load: [v87 @ X8_v6 (Il2CppMethodRgctx<Oculus.Platform.ClientExtensionUtils::ExecuteAndWait>)+38]
			nint num3 = 0;
			object obj6 = 0;
			obj2 = obj;
			if (!flag2)
			{
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v204 @ X8_v7 (Il2CppMethodRgctx<Oculus.Platform.ClientExtensionUtils::ExecuteAndWait>)+50]
				num3 = 0;
				Request<System.__Canon> request2 = ((Request<System.__Canon>)(object)request).OnComplete(callback);
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+28]
				bool flag3 = (nint)0 == 0;
				object obj7 = !flag3;
				obj6 = 0;
				obj2 = callback;
				if (obj7 == null)
				{
					object obj8 = 0;
					object obj11 = default;
					while (true)
					{
						float realtimeSinceStartup2 = Time.realtimeSinceStartup;
						float num5 = realtimeSinceStartup2 - realtimeSinceStartup;
						if (!((double)num5 > 2.0))
						{
							bool flag4 = obj8 == null;
							object obj9 = !flag4;
							if (obj9 == null)
							{
								obj8 = 1;
							}
							Callback.RunCallbacks();
							// not recovered: Unmanaged memory load: [v54 @ X0_v3 (System.Object)+28]
							if ((nint)0 != 0)
							{
								realtimeSinceStartup = num5;
								obj6 = 0;
								obj2 = callback;
								break;
							}
							continue;
						}
						// not recovered: Unmanaged memory load: [3CE28B8]
						object obj10 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE5AF8]
						object format = 0;
						string message = string.Format((string)format, obj3, obj11);
						Debug.LogError(message);
						realtimeSinceStartup = num5;
						num3 = (nint)obj11;
						obj6 = 0;
						obj2 = null;
						break;
					}
				}
				bool flag5 = obj4 == null;
				object obj12 = !flag5;
				if (obj12 != null)
				{
					// not recovered: Method not found @16023F8
					ArgumentNullException ex = new ArgumentNullException();
					return (T)ex;
				}
				return (T)obj5;
			}
		}
		throw new NullReferenceException();
	}
}
