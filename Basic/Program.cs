using Basic._01_DataTypes;
using Basic._02_Operators;
using Basic._03_ControlFlow;
using Basic._04_Loops;
using Basic._05_JumpStatements;
using Basic._06_Keywords;

using System.Text;

namespace Basic
{
    public class Program
    {
        private record TopicItem(Action RuntimeTask, string DisplayTitle, string Category);

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var topicsRegistry = new TopicItem[]
            {
                // 01. Data Types
                new(VariablesAndDataTypes.Run, "Variables & Data Types", "01. Data Types"),

                // 02. Operators
                new(ArithmeticOperators.Run, "Arithmetic Operators", "02. Operators"),
                new(RelationalOperators.Run, "Relational Operators", "02. Operators"),
                new(AssignmentOperators.Run, "Assignment Operators", "02. Operators"),
                new(LogicalOperators.Run, "Logical Operators", "02. Operators"),
                new(BitwiseOperators.Run, "Bitwise Operators", "02. Operators"),
                new(IncrementDecrementOperators.Run, "Increment & Decrement Operators", "02. Operators"),
                new(NullCoalescingOperator.Run, "Null-Coalescing Operator", "02. Operators"),
                new(TernaryOperator.Run, "Ternary Operator", "02. Operators"),

                // 03. Control Flow
                new(IfStatement.Run, "If Statement", "03. Control Flow"),
                new(IfElseStatement.Run, "If-Else Statement", "03. Control Flow"),
                new(IfElseIfLadderStatement.Run, "If-Else-If Ladder Statement", "03. Control Flow"),
                new(NestedIfStatement.Run, "Nested-If Statement", "03. Control Flow"),
                new(SwitchStatement.Run, "Switch Statement", "03. Control Flow"),
                new(NestedSwitchStatement.Run, "Nested Switch Statement", "03. Control Flow"),

                // 04. Loops
                new(ForLoop.Run, "For Loop", "04. Loops"),
                new(ForEachLoop.Run, "For-Each Loop", "04. Loops"),
                new(WhileLoop.Run, "While Loop", "04. Loops"),
                new(DoWhileLoop.Run, "Do-While Loop", "04. Loops"),
                new(NestedLoops.Run, "Nested Loops", "04. Loops"),

                // 05. Jump Statements
                new(BreakStatement.Run, "Break Statement", "05. Jump Statements"),
                new(ContinueStatement.Run, "Continue Statement", "05. Jump Statements"),
                new(GotoStatement.Run, "Goto Statement", "05. Jump Statements"),
                new(ReturnStatement.Run, "Return Statement", "05. Jump Statements"),
                new(ThrowStatement.Run, "Throw Statement", "05. Jump Statements"),

                // 06. Keywords
                new(InParameterKeyword.Run, "In Parameter Keyword", "06. Keywords"),
                new(OutParameterKeyword.Run, "Out Parameter Keyword", "06. Keywords"),
                new(RefParameterKeyword.Run, "Ref Parameter Keyword", "06. Keywords"),
                new(ConstModifierKeyword.Run, "Const Modifier Keyword", "06. Keywords"),
                new(ReadonlyModifierKeyword.Run, "Readonly Modifier Keyword", "06. Keywords"),
                new(ClassReferenceKeyword.Run, "Class Reference Keyword", "06. Keywords"),
                new(StructValueKeyword.Run, "Struct Value Keyword", "06. Keywords"),
                new(RecordSemanticKeyword.Run, "Record Semantic Keyword", "06. Keywords"),
                new(VirtualModifierKeyword.Run, "Virtual Modifier Keyword", "06. Keywords"),
                new(OverrideModifierKeyword.Run, "Override Modifier Keyword", "06. Keywords"),
                new(AbstractKeyword.Run, "Abstract Keyword", "06. Keywords"),
                new(InterfaceKeyword.Run, "Interface Keyword", "06. Keywords")
            };

            bool keepRunningWorkspace = true;

            while (keepRunningWorkspace)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("🚀 Phase 1: Basics of C# Programming");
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