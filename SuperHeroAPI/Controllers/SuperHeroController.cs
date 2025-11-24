using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SuperHeroAPI.Models;
using SuperHeroAPI.Services.SuperHeroService;

namespace SuperHeroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private readonly ISuperHeroService _superheroservice;
        public SuperHeroController(ISuperHeroService superHeroService)
        {
            _superheroservice = superHeroService;
        }
       
        [HttpGet]
        public async Task<ActionResult<List<SuperHero>>> GetAllHeroes()
        {

            return await _superheroservice.GetAllHeroes();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SuperHero>> GetSingleHero(int id)
        {

            //var hero = superhero.Find(x => x.Id == id);
            //if(hero is null)
            //{
            //    return NotFound("Hero not found");
            //}
            //return Ok(hero);
            var result = await _superheroservice.GetSingleHero(id);
            if (result is null)
            {
                return NotFound("Hero not found");

            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<List<SuperHero>>> AddHero(SuperHero newHero)
        {
            var result =await _superheroservice.AddHero(newHero);
            return Ok(result);

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<List<SuperHero>>> UpdateHero(int id, SuperHero edithero)
        {

            //var hero = superhero.Find(x => x.Id == id);
            //if (hero is null)
            //{
            //    return NotFound("Hero not found");
            //}
            //hero.Name = edithero.Name;
            //hero.FirstName = edithero.FirstName;
            //hero.LastName = edithero.LastName;
            //hero.Place = edithero.Place;
            //return Ok(superhero);
            var result =await _superheroservice.UpdateHero(id,edithero);
            if (result is null)
            {
                return NotFound("Hero not found");

            }
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<List<SuperHero>>> DeleteUser(int id)
        {

            //var hero = superhero.Find(x => x.Id == id);
            //if (hero is null)
            //{
            //    return NotFound("Hero not found");
            //}
            //superhero.Remove(hero);
            //return Ok(superhero);
            var result = await _superheroservice.DeleteUser(id);
            if(result is null)
            {
                return NotFound("Hero not found");

            }
            return Ok(result);
        }
    }
}
