using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Oculus.Platform.Models;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000AF")]
public static class IAP
{
	[Token(Token = "0x600025C")]
	[Address(RVA = "0x2F791C8", Offset = "0x2F751C8", Length = "0x24C")]
	public static Request ConsumePurchase(string sku)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D308D0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)sku);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2BDD8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CF4980]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return new Request(requestID);
				}
			}
			return (Request)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v77 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x2F79414", Offset = "0x2F75414", Length = "0x260")]
	public static Request<ProductList> GetProductsBySKU(string[] skus)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D308D8]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)skus);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4E8]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE908]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<ProductList>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<ProductList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x2F79674", Offset = "0x2F75674", Length = "0x21C")]
	public static Request<PurchaseList> GetViewerPurchases()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE1E78]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> value = new Dictionary<System.__Canon, System.__Canon>();
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			if (jsonSerializerSettings != null)
			{
				// not recovered: Unmanaged memory load: [3D2DB38]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D588]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE918]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<PurchaseList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<PurchaseList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x600025F")]
	[Address(RVA = "0x2F79890", Offset = "0x2F75890", Length = "0x21C")]
	public static Request<PurchaseList> GetViewerPurchasesDurableCache()
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CE1E78]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> value = new Dictionary<System.__Canon, System.__Canon>();
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			if (jsonSerializerSettings != null)
			{
				// not recovered: Unmanaged memory load: [3D2DB38]
				object module = 0;
				// not recovered: Unmanaged memory load: [3D2D590]
				object requestName = 0;
				// not recovered: Unmanaged memory load: [3CEE918]
				object obj6 = 0;
				jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
				string requestData = JsonConvert.SerializeObject(value, jsonSerializerSettings);
				ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
				return (Request<PurchaseList>)(object)new Request<System.__Canon>(requestID);
			}
			return (Request<PurchaseList>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x2F79AAC", Offset = "0x2F75AAC", Length = "0x260")]
	public static Request<Purchase> LaunchCheckoutFlow(string sku)
	{
		// not recovered: Unmanaged memory load: [3CD8FA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X0_v6+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CEB6B8]
			object obj4 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			if (dictionary != null)
			{
				// not recovered: Unmanaged memory load: [3D308D0]
				object key = 0;
				// not recovered: Unmanaged memory load: [3CE1E78]
				object obj5 = 0;
				dictionary.Add((System.__Canon)key, (System.__Canon)(object)sku);
				JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
				if (jsonSerializerSettings != null)
				{
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2E518]
					object requestName = 0;
					// not recovered: Unmanaged memory load: [3CEE910]
					object obj6 = 0;
					jsonSerializerSettings.NullValueHandling = NullValueHandling.Ignore;
					string requestData = JsonConvert.SerializeObject(dictionary, jsonSerializerSettings);
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					return (Request<Purchase>)(object)new Request<System.__Canon>(requestID);
				}
			}
			return (Request<Purchase>)(object)new NullReferenceException();
		}
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+8]
		Debug.LogError(0);
		return null;
	}

	[Token(Token = "0x6000261")]
	[Address(RVA = "0x2F79D0C", Offset = "0x2F75D0C", Length = "0x224")]
	public static Request<BillingPlanList> GetNextBillingPlanListPage(BillingPlanList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F8F4
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D388]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7F8]
					object obj7 = 0;
					return (Request<BillingPlanList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C20]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<BillingPlanList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000262")]
	[Address(RVA = "0x2F79F30", Offset = "0x2F75F30", Length = "0x224")]
	public static Request<ProductList> GetNextProductListPage(ProductList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F8F4
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4E0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE908]
					object obj7 = 0;
					return (Request<ProductList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C70]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ProductList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000263")]
	[Address(RVA = "0x2F7A154", Offset = "0x2F76154", Length = "0x224")]
	public static Request<PurchaseList> GetNextPurchaseListPage(PurchaseList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F8F4
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4F8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE918]
					object obj7 = 0;
					return (Request<PurchaseList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C78]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<PurchaseList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000264")]
	[Address(RVA = "0x2F7A378", Offset = "0x2F76378", Length = "0x224")]
	public static Request<TrialOfferList> GetNextTrialOfferListPage(TrialOfferList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F8F4
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F954
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D558]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE960]
					object obj7 = 0;
					return (Request<TrialOfferList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23C88]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<TrialOfferList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000265")]
	[Address(RVA = "0x2F7A59C", Offset = "0x2F7659C", Length = "0x224")]
	public static Request<BillingPlanList> GetPreviousBillingPlanListPage(BillingPlanList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F924
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D388]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE7F8]
					object obj7 = 0;
					return (Request<BillingPlanList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23CC0]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<BillingPlanList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000266")]
	[Address(RVA = "0x2F7A7C0", Offset = "0x2F767C0", Length = "0x224")]
	public static Request<ProductList> GetPreviousProductListPage(ProductList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F924
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4E0]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE908]
					object obj7 = 0;
					return (Request<ProductList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D10]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<ProductList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000267")]
	[Address(RVA = "0x2F7A9E4", Offset = "0x2F769E4", Length = "0x224")]
	public static Request<PurchaseList> GetPreviousPurchaseListPage(PurchaseList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F924
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D4F8]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE918]
					object obj7 = 0;
					return (Request<PurchaseList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D18]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<PurchaseList>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000268")]
	[Address(RVA = "0x2F7AC08", Offset = "0x2F76C08", Length = "0x224")]
	public static Request<TrialOfferList> GetPreviousTrialOfferListPage(TrialOfferList list)
	{
		if (list != null)
		{
			// not recovered: Method not found @257F924
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v124 @ X0_v16+98]
				object obj5 = 0;
				if (obj5 != null)
				{
					// not recovered: Method not found @257F96C
					// not recovered: Unmanaged memory load: [3CEA7C0]
					object obj6 = 0;
					object value = null;
					// not recovered: Method not found @210E10C
					string requestData = JsonConvert.SerializeObject(value);
					// not recovered: Unmanaged memory load: [3D2DB38]
					object module = 0;
					// not recovered: Unmanaged memory load: [3D2D558]
					object requestName = 0;
					ulong requestID = PlatformClient.MakeRequest((string)module, (string)requestName, 1, requestData, 0);
					// not recovered: Unmanaged memory load: [3CEE960]
					object obj7 = 0;
					return (Request<TrialOfferList>)(object)new Request<System.__Canon>(requestID);
				}
				// not recovered: Unmanaged memory load: [v126 @ X8_v14+8]
				Debug.LogError(0);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3D23D28]
				object message = 0;
				Debug.LogWarning(message);
			}
			return null;
		}
		return (Request<TrialOfferList>)(object)new NullReferenceException();
	}
}
