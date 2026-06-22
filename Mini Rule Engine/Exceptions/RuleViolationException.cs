namespace Mini_Rule_Engine.Exceptions
{
    class RuleViolationException : Exception
    {
        public readonly string RuleName;

        public RuleViolationException(string ruleName, string message)
            : base(message)
        {
            RuleName = ruleName;
        }
    }
}
