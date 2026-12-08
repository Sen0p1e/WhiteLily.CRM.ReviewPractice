using System;
using System.Collections.Generic;
namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 8: Builder (6 типов)
    public class FilterCondition { public string Field { get; set; } public string Value { get; set; } }
    public class SearchQuery { public string Table { get; set; } public List<FilterCondition> Conditions { get; set; } = new List<FilterCondition>(); public string OrderBy { get; set; } }
    public interface iQueryBuilder { iQueryBuilder from_table(string t); iQueryBuilder where(string f, string v); SearchQuery build(); }
    public class SqlQueryBuilder : iQueryBuilder
    {
        private readonly SearchQuery _q = new SearchQuery();
        public iQueryBuilder from_table(string t) { _q.Table = t; return this; }
        public iQueryBuilder where(string f, string v) { _q.Conditions.Add(new FilterCondition { Field = f, Value = v }); return this; }
        public SearchQuery build() => _q;
    }
    public class QueryDirector { public SearchQuery BuildActiveOrders(iQueryBuilder b) => b.from_table("FlowerOrders").where("Status", "New").build(); }
    public class QueryPrinter { public string Format(SearchQuery q) => $"SELECT * FROM {q.Table} ({q.Conditions.Count} filters)"; }
}
