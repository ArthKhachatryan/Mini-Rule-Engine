using Mini_Rule_Engine.Contracts;

namespace Mini_Rule_Engine.Exceptions
{
    class EntityValidationException : Exception
    {
        public readonly IEntity Entity;
        public readonly RuleViolationException[] Violations;

        public EntityValidationException(IEntity entity, RuleViolationException[] violations)
            : base($"{entity.EntityType} #{entity.Id} has {violations.Length} validation error(s).")
        {
            Entity = entity;
            Violations = violations;
        }
    }
}
