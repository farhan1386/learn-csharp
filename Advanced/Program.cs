using Advanced._01_NullSafetyAndStrings;
using Advanced._02_CollectionsAndInterfaces;
using Advanced._03_GenericsAndLinearStructures;
using Advanced._04_ExceptionHandling;
using Advanced._05_DelegatesAndLambdas;
using Advanced._06_Linq;
using Advanced._07_AsyncAndConcurrency;
using Advanced._08_MemoryAndPerformance;
using Advanced._09_FileIOAndSerialization;
using Advanced._10_ReflectionAndExpressionTrees;
using Advanced._11_RefactoringAndCapstone;
using System.Text;

namespace Advanced
{
    public class Program
    {
        private record TopicItem(Action RuntimeTask, string DisplayTitle, string Category);

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var topicsRegistry = new TopicItem[]
            {
                // 01. Null Safety & Strings
                new(NullHandlingOperators.Run, "Null Handling Operators", "01. Null Safety & Strings"),
                new(NullableReferenceTypes.Run, "Nullable Reference Types", "01. Null Safety & Strings"),
                new(StringBuilderDemo.Run, "StringBuilder Optimization", "01. Null Safety & Strings"),

                // 02. Collections & Interfaces
                new(ListCollection.Run, "List<T> Collection", "02. Collections & Interfaces"),
                new(DictionaryCollection.Run, "Dictionary<TKey, TValue> Collection", "02. Collections & Interfaces"),
                new(HashSetCollection.Run, "HashSet<T> & Set Operations", "02. Collections & Interfaces"),
                new(ICollectionExample.Run, "ICollection Example", "02. Collections & Interfaces"),
                new(IEnumerableExample.Run, "IEnumerable Example", "02. Collections & Interfaces"),
                new(IListExample.Run, "IList Example", "02. Collections & Interfaces"),
                new(IQueryableExample.Run, "IQueryable Example", "02. Collections & Interfaces"),

                // 03. Generics & Linear Structures
                new(GenericsBasics.Run, "Generics Basics", "03. Generics & Linear Structures"),
                new(GenericConstraints.Run, "Generic Constraints & Generic Math", "03. Generics & Linear Structures"),
                new(VarianceInOut.Run, "Covariance (out) & Contravariance (in)", "03. Generics & Linear Structures"),
                new(QueueAndStack.Run, "Queue & Stack", "03. Generics & Linear Structures"),
                new(PriorityQueueAndLinkedList.Run, "PriorityQueue & LinkedList", "03. Generics & Linear Structures"),

                // 04. Exception Handling
                new(TryCatchFinally.Run, "Try-Catch-Finally", "04. Exception Handling"),
                new(CustomExceptions.Run, "Custom Exceptions", "04. Exception Handling"),
                new(ResultPattern.Run, "Result Pattern (Error Handling)", "04. Exception Handling"),

                // 05. Delegates & Lambdas
                new(DelegatesBasics.Run, "Delegates Basics", "05. Delegates & Lambdas"),
                new(LambdaExpressions.Run, "Lambda Expressions", "05. Delegates & Lambdas"),
                new(BuiltInDelegatesAndEvents.Run, "Built-in Delegates & Events", "05. Delegates & Lambdas"),

                // 06. LINQ
                new(LinqMethodSyntax.Run, "LINQ Method Syntax", "06. LINQ"),
                new(LinqQuerySyntax.Run, "LINQ Query Syntax", "06. LINQ"),
                new(DeferredVsImmediateExecution.Run, "Deferred vs. Immediate Execution", "06. LINQ"),

                // 07. Async & Concurrency
                new(AsyncAwaitBasics.Run, "Async & Await Basics", "07. Async & Concurrency"),
                new(TaskCombinators.Run, "Task Combinators", "07. Async & Concurrency"),
                new(CancellationTokens.Run, "Cancellation Tokens", "07. Async & Concurrency"),
                new(ChannelsAndThreadSafety.Run, "Channels & Thread Safety", "07. Async & Concurrency"),

                // 08. Memory & Performance
                new(DisposablePattern.Run, "IDisposable & IAsyncDisposable", "08. Memory & Performance"),
                new(SpanAndMemory.Run, "Span<T> & Memory<T>", "08. Memory & Performance"),
                new(ArrayPoolAndRefStructs.Run, "ArrayPool & ref structs", "08. Memory & Performance"),

                // 09. File I/O & Serialization
                new(JsonSerialization.Run, "System.Text.Json Serialization", "09. File I/O & Serialization"),
                new(AsyncFileStreams.Run, "Async File Streams", "09. File I/O & Serialization"),

                // 10. Reflection & Expression Trees
                new(CustomAttributes.Run, "Custom Attributes", "10. Reflection & Expression Trees"),
                new(ReflectionBasics.Run, "Reflection Basics", "10. Reflection & Expression Trees"),
                new(ExpressionTrees.Run, "Expression Trees", "10. Reflection & Expression Trees"),

                // 11. Refactoring & Capstone
                new(CodeRefactoring.Run, "Code Refactoring", "11. Refactoring & Capstone"),
                new(InventoryManagementApp.Run, "Inventory Management App", "11. Refactoring & Capstone")
            };

            bool keepRunningWorkspace = true;

            while (keepRunningWorkspace)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("🚀 Phase 3: Advanced C# Programming");
                Console.WriteLine("==================================================================");
                Console.WriteLine("Select a topic file to execute:\n");

                string currentCategory = string.Empty;

                for (int i = 0; i < topicsRegistry.Length; i++)
                {
                    if (topicsRegistry[i].Category != currentCategory)
                    {
                        currentCategory = topicsRegistry[i].Category;
                        Console.WriteLine($"\n--- {currentCategory} ---");
                    }

                    Console.WriteLine($" [{i + 1,2}] {topicsRegistry[i].DisplayTitle}");
                }

                Console.WriteLine("\n==================================================================");
                Console.WriteLine(" [ 0] Exit Application Workspace");
                Console.WriteLine("==================================================================");

                Console.Write($"\nEnter choice entry index (0-{topicsRegistry.Length}): ");
                string? choiceInput = Console.ReadLine();

                if (!int.TryParse(choiceInput, out int targetSelection) || targetSelection < 0 || targetSelection > topicsRegistry.Length)
                {
                    Console.WriteLine("\n[Selection Warning]: Invalid selection constraints.");
                    PromptToContinue(ref keepRunningWorkspace);
                    continue;
                }

                if (targetSelection == 0)
                {
                    Console.WriteLine("\nReleasing active workspace console session. Goodbye!");
                    break;
                }

                Console.Clear();
                int arrayIndex = targetSelection - 1;
                var selectedTopic = topicsRegistry[arrayIndex];

                Console.WriteLine("==================================================================");
                Console.WriteLine($"⚙️ Running -> [{selectedTopic.Category}] {selectedTopic.DisplayTitle}");
                Console.WriteLine("==================================================================\n");

                try
                {
                    selectedTopic.RuntimeTask();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Runtime Pipeline Halt Failure]: {ex.Message}");
                }

                PromptToContinue(ref keepRunningWorkspace);
            }
        }

        private static void PromptToContinue(ref bool keepRunningWorkspace)
        {
            Console.WriteLine("\n--------------------------------------------------");
            Console.Write("Execution complete. Do you want to continue? (Y/N): ");
            string? input = Console.ReadLine()?.Trim();

            if (!string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(input, "YES", StringComparison.OrdinalIgnoreCase))
            {
                keepRunningWorkspace = false;
                Console.WriteLine("\nReleasing active workspace console session. Goodbye!");
            }
        }
    }
}