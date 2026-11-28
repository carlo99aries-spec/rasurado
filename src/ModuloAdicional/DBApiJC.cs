using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ModuloAdicional
{
	// Token: 0x02000006 RID: 6
	public class DBApiJC
	{
		// Token: 0x02000007 RID: 7
		public class Address
		{
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000030 RID: 48 RVA: 0x00002147 File Offset: 0x00000547
			// (set) Token: 0x06000031 RID: 49 RVA: 0x00002151 File Offset: 0x00000551
			[JsonProperty("street")]
			public string Street { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000032 RID: 50 RVA: 0x0000215A File Offset: 0x0000055A
			// (set) Token: 0x06000033 RID: 51 RVA: 0x00002164 File Offset: 0x00000564
			[JsonProperty("exterior")]
			public int Exterior { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000034 RID: 52 RVA: 0x0000216D File Offset: 0x0000056D
			// (set) Token: 0x06000035 RID: 53 RVA: 0x00002177 File Offset: 0x00000577
			[JsonProperty("interior")]
			public int Interior { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000036 RID: 54 RVA: 0x00002180 File Offset: 0x00000580
			// (set) Token: 0x06000037 RID: 55 RVA: 0x0000218A File Offset: 0x0000058A
			[JsonProperty("neighborhood")]
			public string Neighborhood { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000038 RID: 56 RVA: 0x00002193 File Offset: 0x00000593
			// (set) Token: 0x06000039 RID: 57 RVA: 0x0000219D File Offset: 0x0000059D
			[JsonProperty("city")]
			public string City { get; set; }

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600003A RID: 58 RVA: 0x000021A6 File Offset: 0x000005A6
			// (set) Token: 0x0600003B RID: 59 RVA: 0x000021B0 File Offset: 0x000005B0
			[JsonProperty("municipality")]
			public string Municipality { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600003C RID: 60 RVA: 0x000021B9 File Offset: 0x000005B9
			// (set) Token: 0x0600003D RID: 61 RVA: 0x000021C3 File Offset: 0x000005C3
			[JsonProperty("zip")]
			public int Zip { get; set; }

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600003E RID: 62 RVA: 0x000021CC File Offset: 0x000005CC
			// (set) Token: 0x0600003F RID: 63 RVA: 0x000021D6 File Offset: 0x000005D6
			[JsonProperty("state")]
			public string State { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000040 RID: 64 RVA: 0x000021DF File Offset: 0x000005DF
			// (set) Token: 0x06000041 RID: 65 RVA: 0x000021E9 File Offset: 0x000005E9
			[JsonProperty("country")]
			public string Country { get; set; }
		}

		// Token: 0x02000008 RID: 8
		public class APiCustomers
		{
			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000043 RID: 67 RVA: 0x000021F2 File Offset: 0x000005F2
			// (set) Token: 0x06000044 RID: 68 RVA: 0x000021FC File Offset: 0x000005FC
			[JsonProperty("id")]
			public string Id { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000045 RID: 69 RVA: 0x00002205 File Offset: 0x00000605
			// (set) Token: 0x06000046 RID: 70 RVA: 0x0000220F File Offset: 0x0000060F
			[JsonProperty("created_at")]
			public DateTime CreatedAt { get; set; }

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x06000047 RID: 71 RVA: 0x00002218 File Offset: 0x00000618
			// (set) Token: 0x06000048 RID: 72 RVA: 0x00002222 File Offset: 0x00000622
			[JsonProperty("livemode")]
			public bool Livemode { get; set; }

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000049 RID: 73 RVA: 0x0000222B File Offset: 0x0000062B
			// (set) Token: 0x0600004A RID: 74 RVA: 0x00002235 File Offset: 0x00000635
			[JsonProperty("legal_name")]
			public string LegalName { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x0600004B RID: 75 RVA: 0x0000223E File Offset: 0x0000063E
			// (set) Token: 0x0600004C RID: 76 RVA: 0x00002248 File Offset: 0x00000648
			[JsonProperty("tax_id")]
			public string TaxId { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600004D RID: 77 RVA: 0x00002251 File Offset: 0x00000651
			// (set) Token: 0x0600004E RID: 78 RVA: 0x0000225B File Offset: 0x0000065B
			[JsonProperty("tax_system")]
			public string TaxSystem { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600004F RID: 79 RVA: 0x00002264 File Offset: 0x00000664
			// (set) Token: 0x06000050 RID: 80 RVA: 0x0000226E File Offset: 0x0000066E
			[JsonProperty("email")]
			public string Email { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000051 RID: 81 RVA: 0x00002277 File Offset: 0x00000677
			// (set) Token: 0x06000052 RID: 82 RVA: 0x00002281 File Offset: 0x00000681
			[JsonProperty("phone")]
			public long Phone { get; set; }

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000053 RID: 83 RVA: 0x0000228A File Offset: 0x0000068A
			// (set) Token: 0x06000054 RID: 84 RVA: 0x00002294 File Offset: 0x00000694
			[JsonProperty("address")]
			public DBApiJC.Address Address { get; set; }
		}

		// Token: 0x02000009 RID: 9
		public class Root
		{
			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000056 RID: 86 RVA: 0x0000229D File Offset: 0x0000069D
			// (set) Token: 0x06000057 RID: 87 RVA: 0x000022A7 File Offset: 0x000006A7
			public int returnCode { get; set; }

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000058 RID: 88 RVA: 0x000022B0 File Offset: 0x000006B0
			// (set) Token: 0x06000059 RID: 89 RVA: 0x000022BA File Offset: 0x000006BA
			public string returnMessage { get; set; }

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600005A RID: 90 RVA: 0x000022C3 File Offset: 0x000006C3
			// (set) Token: 0x0600005B RID: 91 RVA: 0x000022CD File Offset: 0x000006CD
			public List<DBApiJC.APiCustomers> transactions { get; set; }
		}
	}
}
