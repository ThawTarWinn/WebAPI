
using SuperHeroAPI.Models;

namespace SuperHeroAPI.Services.SuperHeroService
{
    public class SuperHeroService : ISuperHeroService
    {
        //private static List<SuperHero> superhero = new List<SuperHero>
        //    {
        //        new SuperHero{
        //            Id=1,
        //            Name="Spider Man",
        //            FirstName="Peter",
        //            LastName="Parker",
        //            Place="New York"
        //        },
        //         new SuperHero{
        //            Id=2,
        //            Name="Iron Man",
        //            FirstName="Tony",
        //            LastName="Stack",
        //            Place="Malibu"
        //        }
        //    };
        private readonly DataContext _context;
        public SuperHeroService(DataContext context)
        {
            _context = context;
        }
        public async Task<List<SuperHero>> AddHero(SuperHero newHero)
        {
            //superhero.Add(newHero);
            //return superhero;
             _context.SuperHero.Add(newHero);
            await _context.SaveChangesAsync();
            return await _context.SuperHero.ToListAsync(); ;
        }

        public Task<List<SuperHero>> DeleteUser(int id)
        {
            //var hero = superhero.Find(x => x.Id == id);
            //if (hero is null)
            //{
            //    return null;
            //}
            //superhero.Remove(hero);
            //return superhero;

            var hero = _context.SuperHero.Find(id);
            if (hero is null)
            {
                return null;
            }
            _context.SuperHero.Remove(hero);
            _context.SaveChangesAsync();
            return _context.SuperHero.ToListAsync();
        }

        public async Task<List<SuperHero>> GetAllHeroes()
        {
            var superheros =await _context.SuperHero.ToListAsync();
            return superheros;
        }

        public async Task<SuperHero?> GetSingleHero(int id)
        {
            //var hero = superhero.Find(x => x.Id == id);
            //if (hero is null)
            //{
            //    return null;
            //}
            //return hero;

            var hero = await _context.SuperHero.FindAsync(id);
            if (hero is null)
            {
                return null;
            }
            return hero;
        }

        public async Task<List<SuperHero>> UpdateHero(int id, SuperHero edithero)
        {
            //var hero = superhero.Find(x => x.Id == id);
            //if (hero is null)
            //{
            //    return null;
            //}
            //hero.Name = edithero.Name;
            //hero.FirstName = edithero.FirstName;
            //hero.LastName = edithero.LastName;
            //hero.Place = edithero.Place;
            //return superhero;

            var hero = _context.SuperHero.Find(id);
            if (hero is null)
            {
                return null;
            }
            hero.Name = edithero.Name;
            hero.FirstName = edithero.FirstName;
            hero.LastName = edithero.LastName;
            hero.Place = edithero.Place;
            await _context.SaveChangesAsync();
            return await _context.SuperHero.ToListAsync();
                
        }
    }
}
