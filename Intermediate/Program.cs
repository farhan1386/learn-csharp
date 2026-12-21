using System.Text;
using Intermediate._01_ClassesAndObjects;
using Intermediate._02_EncapsulationAndAbstraction;
using Intermediate._03_InheritanceAndPolymorphism;
using Intermediate._04_InterfacesAndAbstractClasses;
using Intermediate._05_StaticAndCustomTypes;

namespace Intermediate
{
    public class Program
    {
        private record TopicItem(Action RuntimeTask, string DisplayTitle, string Category);

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var topicsRegistry = new TopicItem[]
            {
                // 01. Classes & Objects
                new(ClassesAndObjects.Run, "Classes & Objects", "01. Classes & Objects"),
                new(Constructors.Run, "Constructors", "01. Classes & Objects"),
                new(AccessModifiers.Run, "Access Modifiers", "01. Classes & Objects"),
                new(Properties.Run, "Properties", "01. Classes & Objects"),

                // 02. Encapsulation & Abstraction
                new(Abstraction.Run, "Abstraction", "02. Encapsulation & Abstraction"),
                new(Encapsulation.Run, "Encapsulation", "02. Encapsulation & Abstraction"),

                // 03. Inheritance & Polymorphism
                new(Inheritance.Run, "Inheritance", "03. Inheritance & Polymorphism"),
                new(Polymorphism.Run, "Polymorphism", "03. Inheritance & Polymorphism"),
                new(MethodOverloading.Run, "Method Overloading", "03. Inheritance & Polymorphism"),
                new(MethodOverriding.Run, "Method Overriding", "03. Inheritance & Polymorphism"),
                new(MethodHiding.Run, "Method Hiding", "03. Inheritance & Polymorphism"),

                // 04. Interfaces & Abstract Classes
                new(AbstractClass.Run, "Abstract Class", "04. Interfaces & Abstract Classes"),
                new(InterfaceBasic.Run, "Interface Basic", "04. Interfaces & Abstract Classes"),
                new(CompositionOverInheritance.Run, "Composition Over Inheritance", "04. Interfaces & Abstract Classes"),

                // 05. Static & Custom Types
                new(StaticAndSynthesis.Run, "Static & Synthesis", "05. Static & Custom Types"),
                new(StructsAndEnums.Run, "Structs & Enums", "05. Static & Custom Types"),
                new(Records.Run, "Records", "05. Static & Custom Types")
            };

            bool keepRunningWorkspace = true;

            while (keepRunningWorkspace)
            {
                Console.Clear();
                Console.WriteLine("==================================================================");
                Console.WriteLine("🚀 Phase 2: Intermediate C# Programming (OOP)");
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