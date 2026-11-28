using System;
namespace ModuloAdicional
{
	// Token: 0x0200002D RID: 45
	public class Customers
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x0000C0B8 File Offset: 0x0000A4B8
		// (set) Token: 0x06001450 RID: 5200 RVA: 0x0000C0C2 File Offset: 0x0000A4C2
		public string Id { get; set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06001451 RID: 5201 RVA: 0x0000C0CB File Offset: 0x0000A4CB
		// (set) Token: 0x06001452 RID: 5202 RVA: 0x0000C0D5 File Offset: 0x0000A4D5
		public DateTime CreatedAt { get; set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0000C0DE File Offset: 0x0000A4DE
		// (set) Token: 0x06001454 RID: 5204 RVA: 0x0000C0E8 File Offset: 0x0000A4E8
		public bool Livemode { get; set; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0000C0F1 File Offset: 0x0000A4F1
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x0000C0FB File Offset: 0x0000A4FB
		public string Email { get; set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x0000C104 File Offset: 0x0000A504
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x0000C10E File Offset: 0x0000A50E
		public string Phone { get; set; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x0000C117 File Offset: 0x0000A517
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x0000C121 File Offset: 0x0000A521
		public DBApiJC.Address Address { get; set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0000C12A File Offset: 0x0000A52A
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x0000C134 File Offset: 0x0000A534
		public string LegalName { get; set; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0000C13D File Offset: 0x0000A53D
		// (set) Token: 0x0600145E RID: 5214 RVA: 0x0000C147 File Offset: 0x0000A547
		public string TaxId { get; set; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0000C150 File Offset: 0x0000A550
		// (set) Token: 0x06001460 RID: 5216 RVA: 0x0000C15A File Offset: 0x0000A55A
		public string TaxSystem { get; set; }
	}
}


