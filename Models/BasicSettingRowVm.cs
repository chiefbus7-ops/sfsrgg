namespace Glory77.Models
{
    /// <summary>
    /// صف واحد من جدول الإعدادات الأساسية للعرض في الجدول والـ API (مطابق لأعمدة الجدول).
    /// </summary>
    public class BasicSettingRowVm
    {
        public long Id { get; set; }

        public long? SendTransferServiceId { get; set; }
        public long? ReceiveTransferServiceId { get; set; }
        public long? InstantRechargeServiceId { get; set; }
        public long? YouPackagesServiceId { get; set; }
        public long? SabafonPackagesServiceId { get; set; }
        public long? SabafonUnitsServiceId { get; set; }
        public long? MobileBalanceServiceId { get; set; }
        public long? WholesaleServiceId { get; set; }
        public long? FixedDiscountsServiceId { get; set; }
        public long? InternetDiscountsServiceId { get; set; }
        public long? MobileWholesaleServiceId { get; set; }
        public long? SabafonWholesaleServiceId { get; set; }
        public long? YouWholesaleServiceId { get; set; }
    }
}
