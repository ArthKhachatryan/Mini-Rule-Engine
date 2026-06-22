using Mini_Rule_Engine.Contracts;

namespace Mini_Rule_Engine.Entities
{
    class Match : IEntity
    {
        public int Id { get; }
        public string EntityType => "Match";
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public string Stadium { get; set; }
        public DateTime Date { get; set; }
        public string Result { get; set; }

        public Match(int id, string homeTeam, string awayTeam, string stadium, DateTime date, string result)
        {
            Id = id;
            HomeTeam = homeTeam;
            AwayTeam = awayTeam;
            Stadium = stadium;
            Date = date;
            Result = result;
        }

        public override string ToString()
        {
            return $"Match(Id={Id}, HomeTeam='{HomeTeam}' vs '{AwayTeam}', Stadium='{Stadium}', Date={Date:yyyy-MM-dd}, Result='{Result}')";
        }
    }
}
