namespace WhiteLily.CRM.CodeReview
{
    public interface IInventoryRepo
    {
        int? GetStockQuantity(string sku);
    }
}
