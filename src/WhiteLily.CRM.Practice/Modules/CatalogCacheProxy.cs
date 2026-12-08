using System;
using System.Collections.Generic;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 9: Proxy (4 типа)
    public class CatalogItem { public int Id { get; set; } public string Title { get; set; } }
    public interface iCatalogSource { List<CatalogItem> load_items(); }
    public class DbCatalogSource : iCatalogSource { public List<CatalogItem> load_items() => new List<CatalogItem> { new CatalogItem { Id = 1, Title = "Лилия" } }; }
    public class CatalogCacheProxy : iCatalogSource
    {
        private readonly DbCatalogSource _real = new DbCatalogSource();
        private List<CatalogItem> _cache;
        public List<CatalogItem> load_items() => _cache ?? (_cache = _real.load_items());
    }
}
