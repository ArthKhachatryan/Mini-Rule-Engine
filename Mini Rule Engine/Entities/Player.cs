using Mini_Rule_Engine.Contracts;

namespace Mini_Rule_Engine.Entities
{
    class Player : IEntity
    {
        public int Id { get; }
        public string EntityType => "Player";
        public string Name { get; set; }
        public int JerseyNumber { get; set; }
        public string Position { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public Player(int id, string name, int jerseyNumber, string position, int age, decimal salary)
        {
            Id = id;
            Name = name;
            JerseyNumber = jerseyNumber;
            Position = position;
            Age = age;
            Salary = salary;
        }

        public override string ToString()
        {
            return $"Player(Id={Id}, Name='{Name}', Jersey=#{JerseyNumber}, Position='{Position}', Age={Age}, Salary={Salary:C})";
        }
    }
}
