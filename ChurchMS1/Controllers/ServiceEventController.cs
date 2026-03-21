using ChurchMS1.Models;
using ChurchMS1.Repositories;
using System;
using System.Collections.Generic;

namespace ChurchMS1.Controllers
{
    public class ServiceEventController
    {
        private readonly ServiceEventRepository _repo;

        public ServiceEventController(ServiceEventRepository repo)
        {
            _repo = repo;
        }

        public List<ServiceEventItem> GetAll() => _repo.GetAll();

        public List<ServiceEventItem> Search(string keyword) => _repo.Search(keyword);

        public ServiceEventItem Add(ServiceEventItem item)
        {
            Validate(item);
            return _repo.Add(item);
        }

        public bool Update(ServiceEventItem item)
        {
            Validate(item);
            return _repo.Update(item);
        }

        public bool ToggleStatus(int id) => _repo.ToggleStatus(id);

        public ServiceEventItem? GetById(int id) => _repo.GetById(id);

        private static void Validate(ServiceEventItem item)
        {
            if (item == null) throw new Exception("Invalid item.");

            item.Name = (item.Name ?? string.Empty).Trim();
            item.Category = (item.Category ?? "Service").Trim();
            item.DiscountType = (item.DiscountType ?? "Percentage").Trim();
            item.Status = string.IsNullOrWhiteSpace(item.Status) ? "Active" : item.Status.Trim();

            if (string.IsNullOrWhiteSpace(item.Name))
                throw new Exception("Name is required.");
            if (item.Name.Length > 120)
                throw new Exception("Name is too long.");

            bool isService = item.Category.Equals("Service", StringComparison.OrdinalIgnoreCase);
            bool isEvent = item.Category.Equals("Event", StringComparison.OrdinalIgnoreCase);
            if (!isService && !isEvent)
                throw new Exception("Category must be Service or Event.");

            if (item.BasePrice < 0)
                throw new Exception("Base price cannot be negative.");

            if (isEvent)
            {
                if (!item.EventDate.HasValue)
                    throw new Exception("Event date is required for Event category.");
            }

            if (item.PromotionEnabled)
            {
                if (!(item.DiscountType.Equals("Percentage", StringComparison.OrdinalIgnoreCase)
                      || item.DiscountType.Equals("Fixed", StringComparison.OrdinalIgnoreCase)))
                    throw new Exception("Discount type must be Percentage or Fixed.");

                if (item.DiscountValue <= 0)
                    throw new Exception("Discount value must be greater than 0.");

                if (item.DiscountType.Equals("Percentage", StringComparison.OrdinalIgnoreCase) && item.DiscountValue > 100)
                    throw new Exception("Percentage discount cannot exceed 100%.");

                // Promo date rules
                if (item.PromoStartDate.HasValue && item.PromoEndDate.HasValue)
                {
                    if (item.PromoStartDate.Value.Date > item.PromoEndDate.Value.Date)
                        throw new Exception("Promo start date must be before or equal to promo end date.");
                }
            }
        }
    }
}
