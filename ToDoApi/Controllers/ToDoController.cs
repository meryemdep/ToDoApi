using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ToDoApi.Controllers
{
    [Route("api/[controller]")]  // Bu, endpoint'i tanımlar: /api/ToDo
    [ApiController]  // API için özel attribute
    public class ToDoController : ControllerBase
    {
        private static List<string> _todos = new List<string>();  // Basit bellek içi liste (veritabanı sonradan)

        [HttpGet]  // GET isteği için
        public ActionResult<IEnumerable<string>> Get()
        {
            return _todos;  // Tüm ToDo'ları döndür
        }

        [HttpPost]  // POST isteği için
        public ActionResult Post([FromBody] string todo)
        {
            _todos.Add(todo);  // Yeni ToDo ekle
            return Ok();  // Başarılı yanıt
        }
    }
}