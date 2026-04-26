using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace CIN_TASK.Models
{
    [PrimaryKey(nameof(MovieId), nameof(ActorId))]
    public class Actor_Movie
    {
        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        public int ActorId { get; set; }
        public Actor Actor { get; set; }
    }
}
