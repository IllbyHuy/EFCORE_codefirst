namespace EFCore_CodeFirst.Db.Models
{
    // Slide 15 - Creating entity models
    public class Player
    {
        public int PlayerId { get; set; }
        public string NickName { get; set; }
        public DateTime JoinedDate { get; set; }
        public List<PlayerInstrument> Instruments { get; set; }
    }
}
