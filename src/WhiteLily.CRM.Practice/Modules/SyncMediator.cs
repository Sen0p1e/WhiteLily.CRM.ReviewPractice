using System;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 15: Mediator (6 типов)
    public interface iSyncMediator { void notify(object sender, string ev); }
    public abstract class sync_component { protected iSyncMediator _m; public void SetMediator(iSyncMediator m) => _m = m; }
    public class WebCatalogSync : sync_component { public void UpdateSite() => _m?.notify(this, "SiteUpdated"); }
    public class PosCatalogSync : sync_component { public void UpdatePos() => Console.WriteLine("POS обновлён"); }
    public class MobileCatalogSync : sync_component { public void UpdateMobile() => Console.WriteLine("Mobile обновлён"); }
    public class SyncMediator : iSyncMediator
    {
        private readonly PosCatalogSync _pos; private readonly MobileCatalogSync _mob;
        public SyncMediator(PosCatalogSync p, MobileCatalogSync m) { _pos = p; _mob = m; }
        public void notify(object sender, string ev) { if (ev == "SiteUpdated") { _pos.UpdatePos(); _mob.UpdateMobile(); } }
    }
}
