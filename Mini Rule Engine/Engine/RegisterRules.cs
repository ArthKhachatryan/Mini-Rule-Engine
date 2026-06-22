using Mini_Rule_Engine.Entities;
using Mini_Rule_Engine.Exceptions;
using Mini_Rule_Engine.Rules;

namespace Mini_Rule_Engine.Engine
{
    internal class RuleRegistration
    {
        public static void Register(RuleEngine engine)
        {
            engine.AddRule(new Rule(
                "PlayerNameRequired",
                "Player",
                (entity) =>
                {
                    var player = (Player)entity;
                    if (string.IsNullOrWhiteSpace(player.Name))
                        throw new RuleViolationException("PlayerNameRequired", "Player name is required.");
                }
            ));

            engine.AddRule(new Rule(
                "PlayerJerseyValid",
                "Player",
                (entity) =>
                {
                    var player = (Player)entity;
                    if (player.JerseyNumber < 1 || player.JerseyNumber > 99)
                        throw new RuleViolationException("PlayerJerseyValid", "Player jersey number must be between 1 and 99.");
                }
            ));

            engine.AddRule(new Rule(
                "PlayerPositionValid",
                "Player",
                (entity) =>
                {
                    var player = (Player)entity;
                    var validPositions = new[] { "Goalkeeper", "Defender", "Midfielder", "Forward" };
                    if (!Array.Exists(validPositions, pos => pos == player.Position))
                        throw new RuleViolationException("PlayerPositionValid", "Player position must be Goalkeeper, Defender, Midfielder, or Forward.");
                }
            ));

            engine.AddRule(new Rule(
                "PlayerAgeValid",
                "Player",
                (entity) =>
                {
                    var player = (Player)entity;
                    if (player.Age < 16 || player.Age > 45)
                        throw new RuleViolationException("PlayerAgeValid", "Player age must be between 16 and 45.");
                }
            ));

            engine.AddRule(new Rule(
                "PlayerSalaryPositive",
                "Player",
                (entity) =>
                {
                    var player = (Player)entity;
                    if (player.Salary <= 0)
                        throw new RuleViolationException("PlayerSalaryPositive", "Player salary must be positive.");
                }
            ));

            engine.AddRule(new Rule(
                "TeamNameRequired",
                "Team",
                (entity) =>
                {
                    var team = (Team)entity;
                    if (string.IsNullOrWhiteSpace(team.TeamName))
                        throw new RuleViolationException("TeamNameRequired", "Team name is required.");
                }
            ));

            engine.AddRule(new Rule(
                "TeamCoachRequired",
                "Team",
                (entity) =>
                {
                    var team = (Team)entity;
                    if (string.IsNullOrWhiteSpace(team.Coach))
                        throw new RuleViolationException("TeamCoachRequired", "Team coach is required.");
                }
            ));

            engine.AddRule(new Rule(
                "TeamCityRequired",
                "Team",
                (entity) =>
                {
                    var team = (Team)entity;
                    if (string.IsNullOrWhiteSpace(team.City))
                        throw new RuleViolationException("TeamCityRequired", "Team city is required.");
                }
            ));

            engine.AddRule(new Rule(
                "TeamFoundedValid",
                "Team",
                (entity) =>
                {
                    var team = (Team)entity;
                    if (team.Founded < 1850 || team.Founded > DateTime.Now.Year)
                        throw new RuleViolationException("TeamFoundedValid", "Team founded year must be between 1850 and current year.");
                }
            ));

            engine.AddRule(new Rule(
                "TeamBudgetPositive",
                "Team",
                (entity) =>
                {
                    var team = (Team)entity;
                    if (team.Budget <= 0)
                        throw new RuleViolationException("TeamBudgetPositive", "Team budget must be positive.");
                }
            ));

            engine.AddRule(new Rule(
                "MatchTeamsRequired",
                "Match",
                (entity) =>
                {
                    var match = (Match)entity;
                    if (string.IsNullOrWhiteSpace(match.HomeTeam) || string.IsNullOrWhiteSpace(match.AwayTeam))
                        throw new RuleViolationException("MatchTeamsRequired", "Match teams are required.");
                }
            ));

            engine.AddRule(new Rule(
                "MatchTeamsDifferent",
                "Match",
                (entity) =>
                {
                    var match = (Match)entity;
                    if (match.HomeTeam == match.AwayTeam)
                        throw new RuleViolationException("MatchTeamsDifferent", "Home team and away team must be different.");
                }
            ));

            engine.AddRule(new Rule(
                "MatchStadiumRequired",
                "Match",
                (entity) =>
                {
                    var match = (Match)entity;
                    if (string.IsNullOrWhiteSpace(match.Stadium))
                        throw new RuleViolationException("MatchStadiumRequired", "Match stadium is required.");
                }
            ));

            engine.AddRule(new Rule(
                "MatchDateValid",
                "Match",
                (entity) =>
                {
                    var match = (Match)entity;
                    if (match.Date < DateTime.Now.AddYears(-10))
                        throw new RuleViolationException("MatchDateValid", "Match date cannot be more than 10 years old.");
                }
            ));

            engine.AddRule(new Rule(
                "MatchResultValid",
                "Match",
                (entity) =>
                {
                    var match = (Match)entity;
                    if (string.IsNullOrWhiteSpace(match.Result) || !match.Result.Contains("-"))
                        throw new RuleViolationException("MatchResultValid", "Match result must be in format 'X-Y'.");
                }
            ));
        }
    }
}
