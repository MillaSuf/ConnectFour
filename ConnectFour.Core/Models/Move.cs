using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectFour.Core.Models
{
    public class Move
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;
        public int PlayerId { get; set; }
        public User Player { get; set; } = null!;
        public int Column { get; set; }
        public int Row { get; set; }
        public DateTime MadeAt { get; set; } = DateTime.UtcNow;
        public int MoveNumber { get; set; }
    }
}
