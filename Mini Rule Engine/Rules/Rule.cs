using Mini_Rule_Engine.Contracts;

namespace Mini_Rule_Engine.Rules
{
    class Rule
    {
        public readonly string Name;
        public readonly string TargetEntityType;
        public readonly RuleCheck Check;

        public Rule(string name, string targetEntityType, RuleCheck check)
        {
            Name = name;
            TargetEntityType = targetEntityType;
            Check = check;
        }

        public bool AppliesTo(IEntity entity)
        {
            return entity.EntityType == TargetEntityType;
        }
    }
}
