using System;
using System.Collections.Generic;

namespace SugarCreamly.Domain.Entities
{
    public class ConsumeResponse
    {
        public bool Success { get; set; }
        public List<ConsumedItem> ConsumedItems { get; set; } = new();
        public List<string> FailedItems { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }

    public class ConsumedItem
    {
        public string IngredientId { get; set; } = string.Empty;
        public string IngredientName { get; set; } = string.Empty;
        public double QuantityConsumed { get; set; }
        public double RemainingStock { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
