using Mini_Rule_Engine.Contracts;

namespace Mini_Rule_Engine.Entities
{
    class Team : IEntity
    {
        public int Id { get; }
        public string EntityType => "Team";
        public string TeamName { get; set; }
        public string Coach { get; set; }
        public string City { get; set; }
        public int Founded { get; set; }
        public decimal Budget { get; set; }

        public Team(int id, string teamName, string coach, string city, int founded, decimal budget)
        {
            Id = id;
            TeamName = teamName;
            Coach = coach;
            City = city;
            Founded = founded;
            Budget = budget;
        }

        public override string ToString()
        {
            return $"Team(Id={Id}, TeamName='{TeamName}', Coach='{Coach}', City='{City}', Founded={Founded}, Budget={Budget:C})";
        }
    }
}
