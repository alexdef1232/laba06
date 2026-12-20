using System;
using System.Reflection;
namespace BusinessObjects.BusinessRules
{
    public abstract class BusinessRule
    {
        public string Property { get; set; }
        public string Error { get; set; }
        protected BusinessRule(string property)
        {
            Property = property;
            Error = $"Некорректное значение свойства {property}";
        }
        protected BusinessRule(string property, string error)
        {
            Property = property;
            Error = error;
        }
        public abstract bool Validate(BusinessObject businessObject);

        protected object GetPropertyValue(BusinessObject businessObject)
        {
            PropertyInfo propInfo = businessObject.GetType().GetProperty(Property);
            if (propInfo == null)
                throw new ArgumentException($"Свойство '{Property}' не найдено в типе {businessObject.GetType().Name}");

            return propInfo.GetValue(businessObject, null);
        }
    }
    public class NotEmptyRule : BusinessRule
    {
        public NotEmptyRule(string property, string error) : base(property, error) { }

        public override bool Validate(BusinessObject businessObject)
        {
            var value = GetPropertyValue(businessObject) as string;
            return !string.IsNullOrWhiteSpace(value);
        }
    }
    public class NumberRangeRule : BusinessRule
    {
        private readonly double _min;
        private readonly bool _strictlyGreater;
        public NumberRangeRule(string property, double min, bool strictlyGreater, string error)
            : base(property, error)
        {
            _min = min;
            _strictlyGreater = strictlyGreater;
        }
        public override bool Validate(BusinessObject businessObject)
        {
            object raw = GetPropertyValue(businessObject);
            if (raw == null) return false;

            double val = Convert.ToDouble(raw);
            if (double.IsNaN(val) || double.IsInfinity(val)) return false;

            return _strictlyGreater ? val > _min : val >= _min;
        }
    }
}