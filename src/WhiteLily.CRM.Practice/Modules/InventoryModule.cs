using System;
using System.Collections.Generic;

namespace WhiteLily.CRM.Modules
{
    // ПЗ №1, Вариант 1: Паттерн Repository (5 типов, намеренные нарушения стиля именования)
    public class flower_item
    {
        public int id;
        public string nazvanie;
        public int kolichestvo;
        public double tsena;
    }

    public interface iInventoryRepo
    {
        void Add(flower_item item);
        flower_item GetById(int id);
        List<flower_item> GetAll();
    }

    public class InMemoryInventoryRepo : iInventoryRepo
    {
        private List<flower_item> spisok = new List<flower_item>();

        public void Add(flower_item item) => spisok.Add(item);

        public flower_item GetById(int id) => spisok.Find(x => x.id == id);

        public List<flower_item> GetAll() => spisok;
    }

    public class InventoryValidator
    {
        public bool is_valid(flower_item item)
        {
            return item != null && item.kolichestvo >= 0 && item.tsena > 0;
        }
    }

    public class InventoryService
    {
        private readonly iInventoryRepo _repo;
        private readonly InventoryValidator _validator = new InventoryValidator();

        public InventoryService(iInventoryRepo repo)
        {
            _repo = repo;
        }

        public void register_arrival(flower_item item)
        {
            if (_validator.is_valid(item))
                _repo.Add(item);
        }
    }
}
