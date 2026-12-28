using System.Linq.Expressions;

namespace Advanced._10_ReflectionAndExpressionTrees
{
    public class ExpressionTrees
    {
        public static void Run()
        {
            Expression<Func<Employee, bool>> filterExpr = e => e.Salary >= 80000m && e.Department == "Engineering";

            Console.WriteLine($"Expression Body : {filterExpr.Body}");
            Console.WriteLine($"Parameter       : {filterExpr.Parameters[0].Name} ({filterExpr.Parameters[0].Type.Name})");

            if (filterExpr.Body is BinaryExpression binary)
            {
                Console.WriteLine($"Root Operator   : {binary.NodeType}");
                Console.WriteLine($"Left Clause     : {binary.Left}");
                Console.WriteLine($"Right Clause    : {binary.Right}");
            }

            Func<Employee, bool> compiledPredicate = filterExpr.Compile();

            var emp1 = new Employee("Rohan", "Engineering", 95000m);
            var emp2 = new Employee("Meera", "Marketing", 85000m);

            Console.WriteLine($"\n{emp1.Name} matches: {compiledPredicate(emp1)}");
            Console.WriteLine($"{emp2.Name} matches: {compiledPredicate(emp2)}");

            var customFilter = BuildGreaterThanFilter<Employee, decimal>(nameof(Employee.Salary), 90000m);
            Console.WriteLine($"{emp1.Name} > 90k (Dynamic Tree): {customFilter(emp1)}");
        }

        private static Func<T, bool> BuildGreaterThanFilter<T, TValue>(string propertyName, TValue threshold)
        {
            ParameterExpression param = Expression.Parameter(typeof(T), "x");
            MemberExpression property = Expression.Property(param, propertyName);
            ConstantExpression constant = Expression.Constant(threshold, typeof(TValue));
            BinaryExpression comparison = Expression.GreaterThan(property, constant);

            return Expression.Lambda<Func<T, bool>>(comparison, param).Compile();
        }

        private record Employee(string Name, string Department, decimal Salary);
    }
}