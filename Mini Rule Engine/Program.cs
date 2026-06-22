using Mini_Rule_Engine.Contracts;
using Mini_Rule_Engine.Engine;
using Mini_Rule_Engine.Entities;
using Mini_Rule_Engine.Exceptions;

namespace Mini_Rule_Engine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RuleEngine engine = new RuleEngine(5);
            RuleRegistration.Register(engine);

            IEntity[] entities =
            [
                new Player(1, "Cristiano Ronaldo", 7, "Forward", 39, 500000m),
                new Team(101, "Manchester United", "Ten Hag", "Manchester", 1878, 500000000m),
                new Match(201, "Manchester United", "Liverpool", "Old Trafford", DateTime.Now.AddDays(-5), "2-1"),

             
                new Player(2, "", 150, "Invalid", 100, -1000m),
                new Team(102, "", "", "", 2050, 0m),
                new Match(202, "Chelsea", "Chelsea", "", DateTime.Now.AddYears(-15), "invalid")
            ];

            Console.WriteLine("=== Fail-Fast Mode ===");
            foreach (var entity in entities)
            {
                try
                {
                    engine.ValidateFailFast(entity);
                    Console.WriteLine($"Valid: {entity}");
                }
                catch (RuleViolationException ex)
                {
                    Console.WriteLine($"Invalid: {entity}");
                    Console.WriteLine($"  Rule: {ex.RuleName}");
                    Console.WriteLine($"  Error: {ex.Message}");
                }
            }

            Console.WriteLine();

            Console.WriteLine("=== Collect-All Mode ===");
            foreach (var entity in entities)
            {
                try
                {
                    engine.ValidateCollectAll(entity);
                    Console.WriteLine($"Valid: {entity}");
                }
                catch (EntityValidationException ex)
                {
                    Console.WriteLine($"Invalid: {ex.Entity}");
                    Console.WriteLine($"  {ex.Message}");
                    foreach (var violation in ex.Violations)
                    {
                        Console.WriteLine($"    - [{violation.RuleName}] {violation.Message}");
                    }
                }
            }
        }
    }
}
