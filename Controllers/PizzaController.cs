using CasaDaPizza.Services;
using CasaDaPizza.Models;
using Microsoft.AspNetCore.Mvc;

namespace CasaDaPizza.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PizzaController : Controller
    {
        public PizzaController() { }

        //estão todos no caminho padrão "pizza/"
        [HttpGet]
        public ActionResult<List<Pizza>> GetAll() => PizzaService.GetAll();

        [HttpGet("buscarPorId/{id}")]
        public ActionResult<Pizza> Get(int id)
        {
            var pizza = PizzaService.Get(id);

            if(pizza == null)
            {
                return NotFound();
            }

            return pizza;
        }

        [HttpPost("cadastrar/")]
        public IActionResult Create(Pizza pizza)
        {
            if (pizza == null)
            {
                throw new ArgumentNullException(nameof(pizza));
            }

            PizzaService.Add(pizza);
            return CreatedAtAction(nameof(Get), new { id = pizza.Id }, pizza);
        }

        [HttpPut("atualizar/{id}")]
        public IActionResult Update(int id, Pizza pizza) {

            if (id != pizza.Id) {
                return BadRequest();
            }

            if(PizzaService.Get(id) != null)
            {
                PizzaService.Update(pizza);
                return NoContent();
            }
            return NotFound();
        }

        [HttpDelete("deletar/{id}")]
        public IActionResult Delete(int id)
        {
            if (PizzaService.Get(id) != null)
            {
                PizzaService.Delete(id);
                return NoContent();
            }

            return NotFound();
        }

    }
}
