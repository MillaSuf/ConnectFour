using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectFour.Core.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string GameCode { get; set; } = string.Empty;
        public int Player1Id { get; set; }
        public User Player1 { get; set; }
        public int Player2Id { get; set; }
        public User Player2 { get; set; }
        public int CurrentTurnPlayerId { get; set; }
        public int? WinnerId { get; set; }
        public GameStatus Status { get; set; } = GameStatus.Waiting;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; } 

        public ICollection<Move> Moves { get; set; } = new List<Move>();
    }

    public enum GameStatus
    {
        Waiting,
        Playing,
        Finished
    }
}
