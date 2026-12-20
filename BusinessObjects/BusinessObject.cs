using System.Collections.Generic;
using BusinessObjects.BusinessRules;

namespace BusinessObjects
{
    public abstract class BusinessObject
    {
        private readonly List<BusinessRule> _rules = new List<BusinessRule>();
        private readonly List<string> _errors = new List<string>();

        public IReadOnlyList<string> Errors => _errors;

        protected void AddRule(BusinessRule rule)
        {
            _rules.Add(rule);
        }
        public bool IsValid()
        {
            _errors.Clear();
            bool valid = true;

            foreach (var rule in _rules)
            {
                if (!rule.Validate(this))
                {
                    valid = false;
                    _errors.Add(rule.Error);
                }
            }
            return valid;
        }
    }
}
