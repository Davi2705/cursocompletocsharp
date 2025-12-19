using Microsoft.AspNetCore.Mvc;


namespace primeira_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        // Tipos de interações ITERAÇÃO 
        // Post 
        // Get 
        // Put 
        // Delete 
        public IActionResult Get()
        {
            return Ok("Ola mundo!\n Estou criando minha primeira api");
        }
        
       
    }
}
