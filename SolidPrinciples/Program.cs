using System.Text;
using SolidPrinciples._01_SingleResponsibility;
using SolidPrinciples._02_OpenClosed;
using SolidPrinciples._03_LiskovSubstitution;
using SolidPrinciples._04_InterfaceSegregation;
using SolidPrinciples._05_DependencyInversion;
using SolidPrinciples._06_Diagnostics;
using SolidPrinciples._07_Pragmatism;

namespace SolidPrinciples
{
    public class Program
    {
        private record TopicItem(Action RuntimeTask, string DisplayTitle, string Category);

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var topicsRegistry = new TopicItem[]
            {
                // 01. Single Responsibility Principle (SRP)
                new(SrpViolation.Run, "SRP Violation", "01. Single Responsibility Principle (SRP)"),
                new(SrpSolution.Run, "SRP Solution", "01. Single Responsibility Principle (SRP)"),

                // 02. Open/Closed Principle (OCP)
                new(OcpViolation.Run, "OCP Violation", "02. Open/Closed Principle (OCP)"),
                new(OcpSolution.Run, "OCP Solution", "02. Open/Closed Principle (OCP)"),

                // 03. Liskov Substitution Principle (LSP)
                new(LspViolation.Run, "LSP Violation", "03. Liskov Substitution Principle (LSP)"),
                new(LspSolution.Run, "LSP Solution", "03. Liskov Substitution Principle (LSP)"),

                // 04. Interface Segregation Principle (ISP)
                new(IspViolation.Run, "ISP Violation", "04. Interface Segregation Principle (ISP)"),
                new(IspSolution.Run, "ISP Solution", "04. Interface Segregation Principle (ISP)"),

                // 05. Dependency Inversion Principle (DIP)
                new(DipViolation.Run, "DIP Violation", "05. Dependency Inversion Principle (DIP)"),
                new(DipSolution.Run, "DIP Solution", "05. Dependency Inversion Principle (DIP)"),

                // 06. Diagnostics & Anti-Patterns
                new(DiagnosticsViolation.Run, "Diagnostics Violation", "06. Diagnostics & Anti-Patterns"),
                new(DiagnosticsSolution.Run, "Diagnostics Solution", "06. Diagnostics & Anti-Patterns"),

                // 07. Architectural Pragmatism
                new(PragmatismViolation.Run, "Pragmatism Violation", "07. Architectural Pragmatism"),
                new(PragmatismSolution.Run, "Pragmatism Solution", "07. Architectural Pragmatism")
            };

            bool keepRunningWorkspace = true;

            while (keepRunningWorkspace)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("🚀 Phase 4: SOLID Principles & Clean Software Design");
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