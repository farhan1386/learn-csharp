using System.Reflection;

namespace Advanced._10_ReflectionAndExpressionTrees
{
    public class CustomAttributes
    {
        public static void Run()
        {
            var payment = new PaymentRequest(OrderId: "", Amount: -500m, Currency: "INR");
            var errors = AttributeValidator.Validate(payment);

            Console.WriteLine($"Validation errors for {nameof(PaymentRequest)}: {errors.Count}");
            foreach (var error in errors)
            {
                Console.WriteLine($" - {error}");
            }
        }

        [AttributeUsage(AttributeTargets.Property)]
        private sealed class RequiredFieldAttribute : Attribute
        {
            public string ErrorMessage { get; }
            public RequiredFieldAttribute(string errorMessage) => ErrorMessage = errorMessage;
        }

        [AttributeUsage(AttributeTargets.Property)]
        private sealed class PositiveAmountAttribute : Attribute { }

        private record PaymentRequest(
            [property: RequiredField("OrderId cannot be blank.")] string OrderId,
            [property: PositiveAmount] decimal Amount,
            string Currency);

        private static class AttributeValidator
        {
            public static List<string> Validate(object target)
            {
                var errors = new List<string>();
                var properties = target.GetType().GetProperties();

                foreach (var prop in properties)
                {
                    object? value = prop.GetValue(target);

                    var requiredAttr = prop.GetCustomAttribute<RequiredFieldAttribute>();
                    if (requiredAttr is not null && string.IsNullOrWhiteSpace(value?.ToString()))
                    {
                        errors.Add($"{prop.Name}: {requiredAttr.ErrorMessage}");
                    }

                    if (prop.IsDefined(typeof(PositiveAmountAttribute)) && value is decimal amount && amount <= 0)
                    {
                        errors.Add($"{prop.Name}: Must be greater than zero.");
                    }
                }

                return errors;
            }
        }
    }
}