using Microsoft.AspNetCore.Mvc;
using To_do_list.Models;
using System.Collections.Generic;
using System.Linq;

namespace To_do_list.Controllers
{
    public class ListController1 : Controller
    {
        private static List<TodoItem> _list = new List<TodoItem>()
        {
            new TodoItem {Id = 1 , Task = "Cleaning",  Status = false, TimeFrame = "27-may-2025 02h30"},
            new TodoItem {Id = 2 ,Task = "Cleaning", Status = true, TimeFrame = "27-may-2025 02h30" },
            new TodoItem {Id = 3 ,Task = "Cleaning", Status = true, TimeFrame = "27-may-2025 02h30"},
            new TodoItem {Id = 4 ,Task = "Cleaning", Status = true, TimeFrame = "27-may-2025 02h30"},
            new TodoItem {Id = 5 ,Task = "Cleaning", Status = true, TimeFrame = "27-may-2025 02h30"}


        };

        public IActionResult Index()
        {
            return View(_list); // _list should be a List<TodoItem>
        }





        // GET: /Home/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Home/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TodoItem list)
        {
            Console.WriteLine($"Task: {list.Task}");
            Console.WriteLine($"TimeFrame: {list.TimeFrame}");

            list.Id = _list.Count > 0 ? _list.Max(l => l.Id) + 1 : 1;
            _list.Add(list);
            return RedirectToAction("Index");
        }

        // GET: /Home/Edit/
        public IActionResult Edit(int id)
        {
            var item = _list.FirstOrDefault(l => l.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // POST: /Home/Edit/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TodoItem updatedItem)
        {
            var item = _list.FirstOrDefault(l => l.Id == updatedItem.Id);
            if (item == null)
            {
                return NotFound();
            }

            item.Task = updatedItem.Task;
            item.TimeFrame = updatedItem.TimeFrame;
            item.Status = updatedItem.Status;

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var list = _list.FirstOrDefault(l => l.Id == id);
            if (list != null)
                _list.Remove(list);
            return RedirectToAction("Index");
        }
        
    }
}
