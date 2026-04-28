namespace API.Models;

    public class Game
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Platform { get; set; }
        
        //initial status for new entries
        public string? Status { get; set; }
        

        //time to beat logic
        public int EstimatedHours { get; set; }
    }
