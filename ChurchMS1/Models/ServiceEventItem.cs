using System;

namespace ChurchMS1.Models
{
    public class ServiceEventItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // "Service" or "Event"
        public string Category { get; set; } = "Service";

        public decimal BasePrice { get; set; } = 0m;

        // Only meaningful when Category == "Event"
        public DateTime? EventDate { get; set; }

        // Promotion / Discount
        public bool PromotionEnabled { get; set; } = false;

        // "Percentage" or "Fixed"
        public string DiscountType { get; set; } = "Percentage";
        public decimal DiscountValue { get; set; } = 0m;

        public DateTime? PromoStartDate { get; set; }
        public DateTime? PromoEndDate { get; set; }

        // "Active" or "Inactive"
        public string Status { get; set; } = "Active";

        /// <summary>
        /// Returns true if promotion is enabled, the item is Active, and the given date is within
        /// the configured promotion window (PromoStartDate..PromoEndDate).
        ///
        /// Window rules:
        /// - If PromoStartDate is null, promotion is valid starting from the earliest date.
        /// - If PromoEndDate is null, promotion is valid indefinitely.
        /// - If both are null, promotion is always valid (when enabled).
        /// </summary>
        public bool IsPromotionActive(DateTime asOfDate)
        {
            if (!PromotionEnabled) return false;
            if (!string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase)) return false;
            return IsWithinPromoWindow(asOfDate);
        }

        /// <summary>
        /// Checks whether the provided date falls within the configured promo window.
        /// (Not used yet — we will wire this up when fixing Start/End Date logic.)
        /// </summary>
        public bool IsWithinPromoWindow(DateTime asOfDate)
        {
            var d = asOfDate.Date;
            var start = PromoStartDate?.Date;
            var end = PromoEndDate?.Date;

            if (start.HasValue && end.HasValue)
                return d >= start.Value && d <= end.Value;
            if (start.HasValue)
                return d >= start.Value;
            if (end.HasValue)
                return d <= end.Value;

            return true;
        }

        /// <summary>
        /// Computes the effective price for the given date.
        ///
        /// DiscountType:
        /// - Percentage: DiscountValue is treated as percent (e.g., 3 = 3%)
        /// - Fixed: DiscountValue is treated as currency amount
        ///
        /// The effective price is clamped to a minimum of 0.
        /// </summary>
        public decimal GetEffectivePrice(DateTime? asOfDate = null)
        {
            var date = (asOfDate ?? DateTime.Today).Date;
            var basePrice = BasePrice;

            if (!IsPromotionActive(date))
                return basePrice;

            var type = (DiscountType ?? "Percentage").Trim();
            var discount = DiscountValue;
            decimal discounted;

            if (string.Equals(type, "Fixed", StringComparison.OrdinalIgnoreCase))
            {
                discounted = basePrice - discount;
            }
            else
            {
                discounted = basePrice - (basePrice * (discount / 100m));
            }

            if (discounted < 0m) discounted = 0m;
            return decimal.Round(discounted, 2);
        }
    }
}
