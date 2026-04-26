using CIN_TASK.Models;
using Microsoft.EntityFrameworkCore;

namespace CIN_TASK.DataAcces
{
    public class ApplicationDbContext:DbContext

    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {


            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=HospitaFinallDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;");
        }


        public DbSet<CIN_TASK.Models.Actor> Actors { get; set; }
        public DbSet<CIN_TASK.Models.Cinema> Cinemas { get; set; }
        public DbSet<CIN_TASK.Models.Movie> Movies { get; set; }
        public DbSet<CIN_TASK.Models.Actor_Movie> Actors_Movies { get; set; }

    }
}
