using Mini_Rule_Engine.Contracts;
using Mini_Rule_Engine.Exceptions;
using Mini_Rule_Engine.Rules;

namespace Mini_Rule_Engine.Engine
{
    class RuleEngine
    {
        internal Rule[] _rules;
        private int _count;

        public RuleEngine(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
                initialCapacity = 4;

            _rules = new Rule[initialCapacity];
            _count = 0;
        }

        public void AddRule(Rule rule)
        {
            if (_count == _rules.Length)
            {
                Array.Resize(ref _rules, _rules.Length * 2);
            }

            _rules[_count++] = rule;
        }

        public void ValidateFailFast(IEntity entity)
        {
            for (int i = 0; i < _count; i++)
            {
                Rule rule = _rules[i];

                if (!rule.AppliesTo(entity))
                    continue;

                try
                {
                    rule.Check(entity);
                }
                catch (RuleViolationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new RuleViolationException(rule.Name, $"Unexpected rule error: {ex.Message}");
                }
            }
        }

        public void ValidateCollectAll(IEntity entity)
        {
            RuleViolationException[] violations = new RuleViolationException[_count];
            int violationCount = 0;
            for (int i = 0; i < _count; i++)
            {
                Rule rule = _rules[i];

                if (!rule.AppliesTo(entity))
                    continue;

                try
                {
                    rule.Check(entity);
                }
                catch (RuleViolationException ex)
                {
                    violations[violationCount++] = ex;
                }
                catch (Exception ex)
                {
                    violations[violationCount++] = new RuleViolationException(rule.Name, $"Unexpected rule error: {ex.Message}");
                }
            }

            if (violationCount > 0)
            {
                throw new EntityValidationException(entity, violations[..violationCount]);
            }
        }
    }
}
