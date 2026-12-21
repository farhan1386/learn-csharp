# 🚀 C# & .NET Engineering Roadmap (`LearnCSharp`)

A structured, hands-on C# and .NET reference repository designed for mastering modern software development—progressing systematically from core language fundamentals (`Basic`) to Object-Oriented Programming (`Intermediate`), functional C# & LINQ (`Advanced`), SOLID architecture (`SolidPrinciples`), and enterprise design patterns (`DesignPatterns`).

---

## 🗂️ Solution Architecture

| Phase / Project | Focus Area | Key Topics Covered |
| :--- | :--- | :--- |
| **`Basic`** | Language Fundamentals | Data Types, Operators, Control Flow, Loops, Jump Statements, Keywords & Core Language Mechanics |
| **`Intermediate`** | Object-Oriented Programming & Data | Classes, Encapsulation, Inheritance, Polymorphism, Method Hiding, Interfaces, Composition, Structs, Enums, Records, Generics, Collections & LINQ |
| **`Advanced`** | Collections, Functional C# & LINQ | Null Safety, `StringBuilder`, Generic Collections, `IEnumerable`/`IQueryable`, Generics, Exceptions, Delegates, Lambdas & LINQ |
| **`SolidPrinciples`** | Clean Software Design | Single Responsibility (SRP), Open/Closed (OCP), Liskov Substitution (LSP), Interface Segregation (ISP), Dependency Inversion (DIP), Diagnostics & Pragmatism |
| **`DesignPatterns`** | Reusable Architectural Solutions | Creational (`Singleton`, `Simple Factory`, `Factory Method`, `Abstract Factory`, `Builder`), Structural (`Adapter`, `Facade`, `Decorator`) & Behavioral (`Observer`, `Strategy`) |

---

## 📑 Master Table of Contents

1. [Phase 1: Basics of C# Programming (`Basic`)](#-phase-1-basics-of-c-programming-basic)
   * [1.1 Data Types (`01_DataTypes`)](#11-data-types-01_datatypes)
   * [1.2 Operators (`02_Operators`)](#12-operators-02_operators)
   * [1.3 Control Flow & Decision Making (`03_ControlFlow`)](#13-control-flow--decision-making-03_controlflow)
   * [1.4 Loops & Iteration (`04_Loops`)](#14-loops--iteration-04_loops)
   * [1.5 Jump & Exception Statements (`05_JumpStatements`)](#15-jump--exception-statements-05_jumpstatements)
   * [1.6 Modifiers, Type Architecture & OOP Keywords (`06_Keywords`)](#16-modifiers-type-architecture--oop-keywords-06_keywords)
   * [1.7 Core Runtime, Memory & Concurrency Concepts](#17-core-runtime-memory--concurrency-concepts)
   * [1.8 C# Reserved & Contextual Keywords Reference](#18-c-reserved--contextual-keywords-reference)
2. [Phase 2: Intermediate C# Programming (`Intermediate`)](#-phase-2-intermediate-c-programming-intermediate)
   * [2.1 Classes & Objects (`01_ClassesAndObjects`)](#21-classes--objects-01_classesandobjects)
   * [2.2 Encapsulation & Abstraction (`02_EncapsulationAndAbstraction`)](#22-encapsulation--abstraction-02_encapsulationandabstraction)
   * [2.3 Inheritance & Polymorphism (`03_InheritanceAndPolymorphism`)](#23-inheritance--polymorphism-03_inheritanceandpolymorphism)
   * [2.4 Interfaces & Abstract Classes (`04_InterfacesAndAbstractClasses`)](#24-interfaces--abstract-classes-04_interfacesandabstractclasses)
   * [2.5 Static & Custom Types (`05_StaticAndCustomTypes`)](#25-static--custom-types-05_staticandcustomtypes)
   * [2.6 Collections, Error Handling & LINQ](#26-collections-error-handling--linq)
3. [Phase 3: Advanced C# Programming (`Advanced`)](#-phase-3-advanced-c-programming-advanced)
   * [3.1 Null Safety & String Optimization (`01_NullSafetyAndStrings`)](#31-null-safety--string-optimization-01_nullsafetyandstrings)
   * [3.2 Collections & Core Interfaces (`02_CollectionsAndInterfaces`)](#32-collections--core-interfaces-02_collectionsandinterfaces)
   * [3.3 Generics & Linear Data Structures (`03_GenericsAndLinearStructures`)](#33-generics--linear-data-structures-03_genericsandlinearstructures)
   * [3.4 Advanced Exception Handling (`04_ExceptionHandling`)](#34-advanced-exception-handling-04_exceptionhandling)
   * [3.5 Delegates & Lambda Expressions (`05_DelegatesAndLambdas`)](#35-delegates--lambda-expressions-05_delegatesandlambdas)
   * [3.6 Language Integrated Query — LINQ (`06_Linq`)](#36-language-integrated-query--linq-06_linq)
   * [3.7 Refactoring & Capstone Architecture (`07_RefactoringAndCapstone`)](#37-refactoring--capstone-architecture-07_refactoringandcapstone)
4. [Phase 4: SOLID Principles (`SolidPrinciples`)](#-phase-4-solid-principles-solidprinciples)
   * [4.1 Single Responsibility Principle (`01_SingleResponsibility`)](#41-single-responsibility-principle-01_singleresponsibility)
   * [4.2 Open/Closed Principle (`02_OpenClosed`)](#42-openclosed-principle-02_openclosed)
   * [4.3 Liskov Substitution Principle (`03_LiskovSubstitution`)](#43-liskov-substitution-principle-03_liskovsubstitution)
   * [4.4 Interface Segregation Principle (`04_InterfaceSegregation`)](#44-interface-segregation-principle-04_interfacesegregation)
   * [4.5 Dependency Inversion Principle (`05_DependencyInversion`)](#45-dependency-inversion-principle-05_dependencyinversion)
   * [4.6 Diagnostics & Architectural Anti-Patterns (`06_Diagnostics`)](#46-diagnostics--architectural-anti-patterns-06_diagnostics)
   * [4.7 Architectural Pragmatism (`07_Pragmatism`)](#47-architectural-pragmatism-07_pragmatism)
5. [Phase 5: Design Patterns (`DesignPatterns`)](#-phase-5-design-patterns-designpatterns)
   * [5.1 Creational Design Patterns (`01_Creational`)](#51-creational-design-patterns-01_creational)
   * [5.2 Structural Design Patterns (`02_Structural`)](#52-structural-design-patterns-02_structural)
   * [5.3 Behavioral Design Patterns (`03_Behavioral`)](#53-behavioral-design-patterns-03_behavioral)

# 📗 Phase 1: Basics of C# Programming (`Basic`)

The **`Basic`** project builds a rock-solid foundation in C# syntax, type systems, control flow, memory behavior, and core language keywords—organized into six modular topic directories (`01_DataTypes` through `06_Keywords`) with clean `PascalCase` classes for rapid lookup and hands-on experimentation.

### 📂 `Basic` Project Folder Map
```text
Basic/
├── Program.cs                  # Entry point runner
├── 01_DataTypes/               # Value, reference, and pointer data types
├── 02_Operators/               # Arithmetic, relational, assignment, logical, bitwise, ternary & null-coalescing
├── 03_ControlFlow/             # Conditional branching (if, if-else, else-if ladder, nested if, switch)
├── 04_Loops/                   # Iteration constructs (for, foreach, while, do-while, nested loops)
├── 05_JumpStatements/          # Execution flow modifiers (break, continue, goto, return, throw)
└── 06_Keywords/                # Parameter modifiers (ref, out, in), mutability, type declarations & OOP contracts
```

---

## 1.1 Data Types (`01_DataTypes`)
* 📄 **Source File:** `01_DataTypes/VariablesAndDataTypes.cs`

* **Variable:** A named memory location used to store data during program execution. The stored value can be accessed, modified, and reused throughout the program. Each variable consists of three components:
  * **Name:** Identifier used to reference the variable.
  * **Type:** Specifies the type of data the variable can store (`int`, `char`, `double`, etc.).
  * **Value:** The actual data stored in the variable.

* **Data Type:** Specifies the type of data that a variable can store. Whenever a variable is declared in C#, the compiler allocates memory based on the data type.

### 1. Value Data Types (Stored on the Stack)
Store the actual value directly in memory. Each variable maintains its own copy of the data; changes made to one variable do not affect another variable.
* **`int`**: Stores 32-bit signed whole numbers ($-2^{31}$ to $2^{31} - 1$).
* **`float`**: Stores single-precision decimal numbers. Requires the suffix `f` or `F` during initialization (e.g., `12.5f`). Optimized for lower memory profiles.
* **`double`**: Stores high-precision 64-bit decimal numbers (default type for fractional literals).
* **`char`**: Stores a single 2-byte Unicode character enclosed in single quotes (`'A'`). Occupies 2 bytes in memory.
* **`bool`**: Stores logical values (`true` or `false`). Drives conditional control structures.

### 2. Reference Data Types (Stored on the Heap)
Store a reference (memory address) pointing to the data instead of the actual value. Multiple variables can refer to the same object in memory; any changes made through one variable will affect the other variables referring to the same object.
* **`string`**: Stores an immutable sequence of characters (text). Reassigning changes the reference address, not the value in place.
* **`object`**: The base type of all C# objects; supports boxing and unboxing conversions.
* **`Array`**: A fixed-size collection of elements of the same data type stored in contiguous memory locations (single-dimensional or multi-dimensional).

### 3. Pointer Data Types
* **`int* p`**: Stores raw memory addresses for low-level `unsafe` memory manipulation.
---

## 1.2 Operators (`02_Operators`)
* 📄 **Source Files:**
  * `02_Operators/ArithmeticOperators.cs`
  * `02_Operators/RelationalOperators.cs`
  * `02_Operators/AssignmentOperators.cs`
  * `02_Operators/LogicalOperators.cs`
  * `02_Operators/BitwiseOperators.cs`
  * `02_Operators/IncrementDecrementOperators.cs`
  * `02_Operators/NullCoalescingOperator.cs`
  * `02_Operators/TernaryOperator.cs`

* **Operators:** Special symbols that take one or more operands to perform mathematical, relational, logical, bitwise, or assignment operations and produce a result.

### 1. Arithmetic Operators (`ArithmeticOperators.cs`)
Perform basic mathematical operations on numeric values:
* **`+` (Addition):** Computes the sum of two numerical values. When applied to `string` parameters, it acts as a concatenation operator.
* **`-` (Subtraction):** Subtracts the right operand from the left operand.
* **`*` (Multiplication):** Multiplies two numerical values together.
* **`/` (Division):** Divides the left operand by the right operand. *Note: Integer division truncates the decimal remainder (e.g., `7 / 2` yields `3`); floating-point division preserves decimal accuracy (`7.0 / 2` yields `3.5`).*
* **`%` (Modulus):** Performs division between two values and returns exclusively the remaining integer balance (remainder).

### 2. Relational Operators (`RelationalOperators.cs`)
Compare two values and return a `bool` (`true` or `false`):
* **`==` (Equal to):** Evaluates whether the left value is identical to the right value.
* **`!=` (Not equal to):** Evaluates whether two values are distinct from one another.
* **`<` (Less than):** Checks whether the left value is strictly smaller than the right value.
* **`<=` (Less than or equal to):** Verifies whether the left value is smaller than or equal to the right value.
* **`>` (Greater than):** Checks whether the left value is strictly larger than the right value.
* **`>=` (Greater than or equal to):** Verifies whether the left value is larger than or equal to the right value.

### 3. Assignment Operators (`AssignmentOperators.cs`)
Store values or references into variables and combine operations into shorthand compound statements:
* **Simple & Arithmetic Compound Assignments:**
  * **`=` (Simple Assignment):** Stores the right-hand value or expression result into the left-hand variable.
  * **`+=`, `-=`, `*=`, `/=`, `%=`:** Performs addition, subtraction, multiplication, division, or modulus with the right operand and saves the updated result back into the variable.
* **Bitwise & Shift Compound Assignments:**
  * **`&=`, `|=`, `^=`:** Performs bitwise AND, OR, or XOR in place and stores the result back into the variable.
  * **`<<=`, `>>=`, `>>>=`:** Performs left shift, signed right shift, or unsigned right shift (`>>>=`, C# 11+) in place.
* **Null-Coalescing & Reference Assignments:**
  * **`??=` (Null-Coalescing Assignment, C# 8.0+):** Assigns the right-hand value **only** if the left-hand variable is currently `null` (skips evaluation when non-null).
  * **`= ref` (`ref` Assignment, C# 7.3+):** Rebinds a `ref` local variable to point to a different variable's memory location.

### 4. Logical Operators (`LogicalOperators.cs`)
Combine or invert boolean conditions for decision-making logic:
* **Conditional (Short-Circuiting) Logical Operators:**
  * **`&&` (Logical AND):** Returns `true` **only** when both conditions evaluate to `true`. Stops early (short-circuits) if the first condition is `false`.
  * **`||` (Logical OR):** Returns `true` if **at least one** condition evaluates to `true`. Stops early if the first condition is `true`.
  * **`!` (Logical NOT):** Unary operator that reverses a boolean value (`!true` becomes `false`, `!false` becomes `true`).
* **Boolean Logical Operators (Always Evaluate Both Sides):**
  * **`&` (Boolean AND):** Evaluates both operands and returns `true` only if both are `true`.
  * **`|` (Boolean OR):** Evaluates both operands and returns `true` if at least one is `true`.
  * **`^` (Boolean XOR / Exclusive OR):** Returns `true` **only** when the two boolean operands are different (`true ^ false` is `true`; `true ^ true` is `false`).

### 5. Increment (`++`) & Decrement (`--`) Operators (`IncrementDecrementOperators.cs`)
Increase or decrease the numeric value of a variable by `1`:
* **Increment (`++`):**
  * **Post-Increment (`x++`):** Returns the current value of `x` in the expression first, then increases `x` by `1`.
  * **Pre-Increment (`++x`):** Increases `x` by `1` first, then returns the newly updated value.
* **Decrement (`--`):**
  * **Post-Decrement (`x--`):** Returns the current value of `x` in the expression first, then decreases `x` by `1`.
  * **Pre-Decrement (`--x`):** Decreases `x` by `1` first, then returns the newly updated value.

### 6. Bitwise Operators (`BitwiseOperators.cs`)
Perform bit-level operations directly on the individual binary representations of integer values:
* **`&` (Bitwise AND):** Sets each bit to `1` only if both corresponding bits are `1`.
* **`|` (Bitwise OR):** Sets each bit to `1` if at least one corresponding bit is `1`.
* **`^` (Bitwise XOR):** Sets each bit to `1` only if the corresponding bits differ.
* **`~` (Bitwise NOT / Complement):** Inverts every bit (`0` becomes `1`, `1` becomes `0`).
* **`<<`, `>>`, `>>>` (Shift Operators):** Shifts bits left (`<<`), signed right (`>>`), or unsigned right (`>>>`, zero-filling high bits).

### 7. Null-Coalescing & Null-Conditional Operators (`NullCoalescingOperator.cs`)
Safely handle `null` values without triggering `NullReferenceException`:
* **`??` (Null-Coalescing Operator):** Returns the left-hand value if non-null; otherwise returns the right-hand fallback default.
* **`??=` (Null-Coalescing Assignment):** Assigns a fallback value only when the target variable is `null`.
* **`?.` and `?[]` (Null-Conditional Member & Element Access):** Safely accesses properties (`user?.Name`) or array/list elements (`items?[0]`), short-circuiting to `null` instead of crashing when the target is `null`:
```csharp
string displayName = username ?? "GuestUser";
int length = emptyName?.Length ?? 0;
```

### 8. Ternary Conditional Operator (`TernaryOperator.cs`)
* **`?:` (Ternary Operator):** A concise inline shorthand for an `if-else` statement (`condition ? trueValue : falseValue`) that evaluates a boolean condition and returns one of two expressions (supports nesting for multi-branch checks):
```csharp
string status = (score >= 50) ? "Pass" : "Fail";
```

## 1.3 Control Flow & Decision Making (`03_ControlFlow`)
* 📄 **Source Files:**
  * `03_ControlFlow/IfStatement.cs`
  * `03_ControlFlow/IfElseStatement.cs`
  * `03_ControlFlow/IfElseIfLadderStatement.cs`
  * `03_ControlFlow/NestedIfStatement.cs`
  * `03_ControlFlow/SwitchStatement.cs`
  * `03_ControlFlow/NestedSwitchStatement.cs`

Decision-making structures direct the application's execution path by branching code execution based on whether specific evaluation criteria yield a `true` or `false` boolean state.

### 1. `if` Statement
Checks a single boolean conditional expression. If it evaluates to `true`, the enclosed code block executes; if `false`, the block is skipped entirely.
```csharp
if (condition) 
{  
    // Code to be executed if condition is true
}
```

### 2. `if-else` Statement
Handles mutual exclusion logic paths. If the primary expression evaluates to `true`, the first block runs; if `false`, execution jumps into the `else` block.
```csharp
if (condition)
{  
    // Code executed if condition is true  
}
else
{  
    // Code executed if condition is false  
}
```

### 3. `if-else-if` Ladder Statement
Processes a sequential evaluation chain from top to bottom. The first block that returns `true` executes and immediately ends the ladder; if every check fails, the final `else` block handles fall-through.
```csharp
if (condition1)
{  
    // Code executed if condition1 is true  
}
else if (condition2)
{  
    // Code executed if condition2 is true  
}  
else if (condition3)
{  
    // Code executed if condition3 is true  
}  
else
{
    // Code executed if all conditions are false  
}
```

### 4. Nested `if` Statement
Embeds a dependent `if` condition inside the body of another `if` block. The inner block evaluates only if the outer parent condition returns `true`.
```csharp
if (condition1) 
{
    // Executes if condition1 is true 
    if (condition2) 
    {
        // Executes only if both condition1 and condition2 are true 
    }
}
```

### 5. `switch` Statement
Tests a single target expression against an explicit list of literal `case` constants. Each non-empty `case` must terminate with `break` (or `return`/`goto`) to prevent fall-through, with an optional `default` fallback branch.
```csharp
switch (command)
{
    case "START":
        Console.WriteLine("System starting...");
        break;
    case "STOP":
        Console.WriteLine("System stopping...");
        break;
    default:
        Console.WriteLine("Unknown command.");
        break;
}
```

### 6. Nested `switch` Statement
Places an inner `switch` block inside a `case` branch of an outer `switch` block for multi-tier selection logic.
```csharp
switch (outerExpression)
{
    case value1:
        switch (innerExpression)
        {
            case subValue1:
                // Statements...
                break;
            case subValue2:
                // Statements...
                break;
        }
        break;
    case value2:
        // Statements...
        break;
}
```

---

## 1.4 Loops & Iteration (`04_Loops`)
* 📄 **Source Files:**
  * `04_Loops/ForLoop.cs`
  * `04_Loops/ForEachLoop.cs`
  * `04_Loops/WhileLoop.cs`
  * `04_Loops/DoWhileLoop.cs`
  * `04_Loops/NestedLoops.cs`

Looping structures execute a block of statements repeatedly while a specified condition evaluates to `true`.

### 1. `for` Loop
Executes a block repeatedly for a predetermined number of iterations using an initializer, condition, and iterator.
```csharp
for (int i = 0; i < 10; i++)
{    
    // Statements to be executed
}
```

### 2. `foreach` Loop
Iterates sequentially through collections (`IEnumerable`) such as arrays or lists, safely managing bounds without manual index counters.
```csharp
foreach (var element in collection)
{
    // Statements using element
}
```

### 3. `while` Loop
Entry-controlled loop that evaluates its condition *before* running the body. If initially `false`, the loop body executes 0 times.
```csharp
while (condition)
{
    // Statements to be executed
}
```

### 4. `do-while` Loop
Exit-controlled loop that executes its body *at least once* before evaluating the condition at the end.
```csharp
do
{
    // Executes at least once
} while (condition);
```

### 5. Nested Loops
Places an inner loop inside the body of an outer loop. The inner loop completes all of its iterations for every single iteration of the outer loop (ideal for matrices and 2D grids).
```csharp
for (int row = 0; row < 3; row++)
{
    for (int col = 0; col < 3; col++)
    {
        // Inner loop statements
    }
}
```

---

## 1.5 Jump & Exception Statements (`05_JumpStatements`)
* 📄 **Source Files:**
  * `05_JumpStatements/BreakStatement.cs`
  * `05_JumpStatements/ContinueStatement.cs`
  * `05_JumpStatements/GotoStatement.cs`
  * `05_JumpStatements/ReturnStatement.cs`
  * `05_JumpStatements/ThrowStatement.cs`

### 1. `break` Statement
Instantly terminates the nearest enclosing loop (`for`, `while`, `do-while`, `foreach`) or `switch` statement, transferring control to the first statement following that structure.
```csharp
while (condition)
{
    if (triggerCondition)
    {
        break; // Exits the enclosing loop immediately
    }
}
```

### 2. `continue` Statement
Immediately skips the remaining statements in the current iteration of a loop and jumps straight to the next iteration.
```csharp
for (int i = 0; i < limit; i++)
{
    if (skipCondition)
    {
        continue; // Skips remaining code and jumps to the next iteration
    }
    // Executed only when skipCondition is false
}
```

### 3. `goto` Statement
Transfers program control directly to a named label (`MyLabel:`). Generally avoided in modern structured code except for jumping between `switch` cases.
```csharp
if (condition)
{
    goto MyLabel; // Jumps directly to the label
}

// Skipped if condition is true

MyLabel:
    // Statements executed after the jump
```

### 4. `return` Statement
Terminates execution of the current method immediately and returns control (and an optional value matching the return type) to the caller.
```csharp
public int CalculateSum(int a, int b)
{
    return a + b; // Returns result and exits method
}

public void ProcessData(bool dataIsEmpty)
{
    if (dataIsEmpty)
    {
        return; // Exits void method immediately
    }
}
```

### 5. `throw` Statement
Signals a runtime exception, interrupting normal execution and transferring control to the nearest matching `catch` block.
```csharp
// Instantiate and throw a new exception
if (userInput == null)
{
    throw new ArgumentNullException(nameof(userInput), "Input cannot be null.");
}

// Rethrow inside a catch block while preserving the stack trace
try
{
    // Risky operation
}
catch (Exception)
{
    throw;
}
```

---

## 1.6 Modifiers, Type Architecture & OOP Keywords (`06_Keywords`)
* 📄 **Source Files:**
  * `06_Keywords/InParameterKeyword.cs`, `06_Keywords/OutParameterKeyword.cs`, `06_Keywords/RefParameterKeyword.cs`
  * `06_Keywords/ConstModifierKeyword.cs`, `06_Keywords/ReadonlyModifierKeyword.cs`
  * `06_Keywords/ClassReferenceKeyword.cs`, `06_Keywords/StructValueKeyword.cs`, `06_Keywords/RecordSemanticKeyword.cs`
  * `06_Keywords/VirtualModifierKeyword.cs`, `06_Keywords/OverrideModifierKeyword.cs`
  * `06_Keywords/AbstractKeyword.cs`, `06_Keywords/InterfaceKeyword.cs`

### 1. Method Parameter Modifiers (`ref`, `out`, `in`)

| Modifier | Direction | Caller Must Initialize? | Method Must Assign? | Primary Use Case |
| :--- | :--- | :--- | :--- | :--- |
| **`ref`** | Bidirectional (In & Out) | **Yes** | No | Modifying an existing variable directly in place. |
| **`out`** | Outbound only | No | **Yes** | Returning multiple values from a single method call. |
| **`in`** | Inbound (Read-Only) | **Yes** | Forbidden (Read-only) | Passing large `struct` values by reference without copying or mutating. |

```csharp
// 1. ref: Caller initializes; method can modify original variable
public void ModifyValue(ref int number) => number += 10;

// 2. out: Caller does not need to initialize; method must assign before exit
public void GetCoordinates(out int x, out int y)
{
    x = 10;
    y = 20;
}

// 3. in: Passed by read-only reference for zero-copy performance
public void DisplayDetails(in BigStructure data)
{
    // data.Value = 10; // Compile Error: 'in' parameter is read-only
    Console.WriteLine(data.LargeDataChunk);
}
```

### 2. Value Mutability Constraints (`const`, `readonly`)

* **`const` Keyword (Compile-Time Constant):** Defines a compile-time constant whose value must be assigned at declaration and can never change. Evaluated at compile time (cannot use runtime values) and is implicitly `static`.
* **`readonly` Keyword (Runtime Constant):** Defines a runtime constant that can be initialized at declaration **or** inside a class constructor, allowing dynamic runtime initialization before becoming immutable once constructed.

```csharp
public class Configuration
{
    public const double Pi = 3.14159;
    // public const DateTime CurrentTime = DateTime.Now; // Compile Error: Not a compile-time constant

    public readonly string ConnectionString = "Server=myServerAddress;";
    public readonly DateTime InstanceCreationTime;

    public Configuration()
    {
        InstanceCreationTime = DateTime.Now; // Allowed at runtime inside constructor
    }

    public void UpdateSettings()
    {
        // ConnectionString = "NewServer;"; // Compile Error: Cannot modify outside a constructor
    }
}
```

### 3. Type Architecture & Semantics (`class`, `struct`, `record`)

* **`class`:** Reference type stored on the Heap; supports inheritance and polymorphism. Copying a `class` variable copies the memory reference so both variables point to the same object.
* **`struct`:** Lightweight value type typically stored on the Stack (or inline within a containing type). Copying a `struct` duplicates all member values independently, and structs do not support class inheritance.
* **`record`:** Specialized type (`record class` or `record struct`) optimized for immutable data models, built-in **value-based equality**, and non-destructive mutation via `with` expressions.

```csharp
// 1. Class (Reference Type)
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Customer(int id, string name) => (Id, Name) = (id, name);
}

// 2. Struct (Value Type)
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }
    public Point(int x, int y) => (X, Y) = (x, y);
}

// 3. Record (Immutable Value-Equality Model)
public record Product(int Id, string Name, double Price);

Product product1 = new Product(101, "Laptop", 999.99);
Product product2 = new Product(101, "Laptop", 999.99);
bool isEqual = (product1 == product2); // Evaluates to true (value-based equality)

Product updatedProduct = product1 with { Price = 899.99 };
```

### 4. Polymorphism Core Keywords (`virtual`, `override`, `new`)

* **`virtual` Modifier:** Declares inside a base class that a method, property, or indexer provides a default implementation that can be overridden in derived subclasses.
* **`override` Modifier:** Replaces or extends an inherited `virtual` or `abstract` member in a derived subclass, enabling **runtime polymorphism** even when accessed through a base class reference.
* **`new` Modifier (Method Hiding):** Explicitly hides an inherited base class member with an independent implementation. When accessed via a base class reference, the original base method executes instead of the hidden subclass method.

```csharp
public class BaseClass
{
    public virtual void DisplayMessage() => Console.WriteLine("Message from BaseClass");
}

public class SubClass : BaseClass
{
    public override void DisplayMessage() => Console.WriteLine("Message from SubClass");
}

public class AnotherSubClass : BaseClass
{
    public new void DisplayMessage() => Console.WriteLine("Message from AnotherSubClass");
}

// Polymorphism vs. Method Hiding in Action:
BaseClass polyRef = new SubClass();
polyRef.DisplayMessage(); // Outputs: "Message from SubClass"

BaseClass hiddenRef = new AnotherSubClass();
hiddenRef.DisplayMessage(); // Outputs: "Message from BaseClass"
```

### 5. Advanced Abstraction Contracts (`abstract`, `interface`)

* **`abstract` Class:** Incomplete base blueprint that cannot be instantiated directly (`new`). Mixes concrete implemented methods with unimplemented `abstract` methods that derived subclasses must override ("is-a" relationship).
* **`interface`:** Pure behavioral contract of methods, properties, events, or indexers without instance data fields. Classes and structs can implement multiple interfaces simultaneously ("can-do" relationship).

```csharp
public abstract class Vehicle
{
    public abstract void StartEngine();
    public void Honk() => Console.WriteLine("Beep beep!");
}

public class Car : Vehicle
{
    public override void StartEngine() => Console.WriteLine("Car engine started via ignition key.");
}

public interface IPrintable
{
    void Print();
}

public interface IStorable
{
    void Save(string path);
}

public class Document : IPrintable, IStorable
{
    public void Print() => Console.WriteLine("Printing document text...");
    public void Save(string path) => Console.WriteLine($"Document saved safely to {path}");
}
```
---

## 1.7 Core Runtime, Memory & Concurrency Concepts

### 1. `static` vs. Instance Members

* **`static` Members:** Belong directly to the class structure itself rather than to individual object instances. Only one shared copy exists in memory, accessed directly via the class name.
* **Instance Members:** Belong explicitly to an individual object instance created from the class template; each object maintains its own separate field state.

```csharp
public class Counter
{
    public static int InstanceCount { get; private set; }
    public string Label { get; set; }

    public Counter(string label)
    {
        Label = label;
        InstanceCount++; // Shared global counter across all instances
    }

    public static void ResetCount() => InstanceCount = 0;
    public void Display() => Console.WriteLine($"[{Label}] Total Instances: {InstanceCount}");
}

Counter c1 = new Counter("First");
Counter c2 = new Counter("Second");
int total = Counter.InstanceCount; // Evaluates to 2
```

### 2. `throw` vs. `throw ex` Statements

* **`throw;` (Preserving Original Stack Trace):** Rethrows the caught exception while preserving its complete original stack trace so debuggers and logs point to the true origin line.
* **`throw ex;` (Resetting Stack Trace — Avoid):** Explicitly rethrows the exception variable and overwrites the stack trace history, making it appear as though the error originated at the `throw ex;` line.

```csharp
try
{
    int result = int.Parse("InvalidNumber");
}
catch (Exception ex)
{
    // Good Practice: Log details locally, then rethrow with bare 'throw;'
    throw;

    // Bad Practice: Overwrites and resets stack trace origin
    // throw ex;
}
```

### 3. `Thread` vs. `Task` Abstractions

* **`Thread` Abstraction (Low-Level OS Thread):** Wraps an operating system thread directly. Gives low-level control over priorities and foreground/background state, but incurs heavy memory overhead and context-switching costs.
* **`Task` Abstraction (High-Level / TPL):** Represents a higher-level asynchronous operation scheduled onto the managed `ThreadPool`, reusing existing threads efficiently and powering `async`/`await`.

```csharp
using System.Threading;
using System.Threading.Tasks;

// 1. Low-Level OS Thread
Thread thread = new Thread(() =>
{
    Console.WriteLine("Working directly on an OS thread...");
    Thread.Sleep(1000);
});
thread.Start();
thread.Join();

// 2. High-Level Managed Task
async Task<int> FetchDataLengthAsync()
{
    await Task.Delay(1000);
    return 42;
}

int result = await FetchDataLengthAsync();
```

### 4. `async` vs. `await` Directives

* **`async` Modifier:** Marks a method, lambda expression, or anonymous method as asynchronous, signaling to the compiler that the method performs non-blocking operations and enabling `await` inside its body. Must return `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>`, or `void` (for event handlers only).
* **`await` Operator:** Suspends evaluation of the enclosing `async` method non-blockingly until the awaited task finishes, returning control to the caller so threads remain responsive.

```csharp
public async Task ProcessDownloadAsync()
{
    using HttpClient client = new HttpClient();

    // Pauses non-blockingly until GetStringAsync completes
    string content = await client.GetStringAsync("https://example.com");

    // Resumes here seamlessly with 'content' populated
    Console.WriteLine(content.Length);
}
```

### 5. `lock` vs. `Monitor` Synchronization

* **`lock` Statement:** Clean syntactic wrapper guaranteeing mutual exclusion so only one thread enters a critical code section at a time, automatically releasing the lock even if an exception occurs.
* **`Monitor` Class:** Low-level static synchronization mechanism underlying `lock`, exposing timeout thresholds (`Monitor.TryEnter`) and explicit thread signaling (`Wait`, `Pulse`, `PulseAll`).

```csharp
public class SynchronizationDemo
{
    private readonly object _lockObject = new object();
    private int _counter = 0;

    // 1. Standard Lock
    public void IncrementSafe()
    {
        lock (_lockObject)
        {
            _counter++;
        }
    }

    // 2. Monitor with Timeout Threshold
    public void TryProcessingData()
    {
        bool lockAcquired = false;
        try
        {
            Monitor.TryEnter(_lockObject, TimeSpan.FromSeconds(2), ref lockAcquired);
            if (lockAcquired)
            {
                Console.WriteLine("Lock acquired successfully via Monitor.");
            }
            else
            {
                Console.WriteLine("Lock acquisition timed out.");
            }
        }
        finally
        {
            if (lockAcquired) Monitor.Exit(_lockObject);
        }
    }
}
```

### 6. `is` vs. `as` vs. Explicit Casting

* **Explicit Type Casting (`(TargetType)obj`):** Forces an expression into a target type directly; throws `InvalidCastException` immediately if the runtime type is incompatible.
* **`as` Operator (`obj as TargetType`):** Attempts a safe type conversion and returns `null` instead of throwing an exception on mismatch (valid only for reference and nullable types).
* **`is` Operator (`obj is TargetType typedVar`):** Evaluates whether an object matches a target runtime type and optionally declares a strongly typed variable inline via pattern matching.

```csharp
object obj = "Hello World";

// 1. Explicit Cast (Throws InvalidCastException on mismatch)
string explicitText = (string)obj;

// 2. Safe Cast with 'as' (Returns null on mismatch)
string? safeText = obj as string;
int? safeNumber = obj as int?; // null

// 3. Pattern Matching with 'is'
if (obj is string verifiedText)
{
    Console.WriteLine(verifiedText.Length);
}
```

### 7. `IEnumerable` vs. `IQueryable` Execution

* **`IEnumerable` (Client-Side In-Memory Evaluation):** Loads elements into local application memory (RAM) and executes LINQ filtering, sorting, and projection locally. Ideal for in-memory arrays, lists, and collections.
* **`IQueryable` (Server-Side Remote Evaluation):** Parses LINQ queries into an expression tree and translates them into native remote queries (such as SQL via Entity Framework) so filtering happens on the database server before returning results over the network.

```csharp
using System.Collections.Generic;
using System.Linq;

// 1. Client-Side In-Memory Query
List<Product> memoryCollection = GetProductList();
IEnumerable<Product> filteredMemory = memoryCollection
    .Where(p => p.Price > 500)
    .Take(10);

// 2. Server-Side Database Query
MyDbContext dbContext = new MyDbContext();
IQueryable<Product> dbQuery = dbContext.Products
    .Where(p => p.Price > 500)
    .Take(10); // Translates to "SELECT TOP 10 ... WHERE Price > 500" in SQL
```

---

## 1.8 C# Reserved & Contextual Keywords Reference

In C#, keywords are predefined words carrying special meaning for the compiler and cannot be used as regular identifiers unless prefixed with `@` (e.g., `int @class = 5;`).

* **Reserved Keywords:** Always reserved by the compiler anywhere in code (`int`, `class`, `public`, `return`, `void`, `if`, `switch`, `for`, `while`, `static`, `abstract`, `interface`, etc.).
* **Contextual Keywords:** Reserved only within specific language features; valid as ordinary variable names outside those contexts:
  * **Data & Properties:** `get`, `set`, `init`, `value`, `var`, `dynamic`, `record`
  * **Asynchronous Programming:** `async`, `await`
  * **LINQ Query Expressions:** `from`, `where`, `select`, `join`, `orderby`, `group`, `into`, `equals`
  * **Miscellaneous:** `nameof`, `when`, `yield`, `with`
---

# 📘 Phase 2: Intermediate C# Programming (`Intermediate`)

The **`Intermediate`** project transitions from procedural syntax to Object-Oriented Programming (OOP), data encapsulation, runtime polymorphism, custom value types, and collection pipelines—organized into five modular topic directories (`01_ClassesAndObjects` through `05_StaticAndCustomTypes`) with clean `PascalCase` classes.

### 📂 `Intermediate` Project Folder Map
```text
Intermediate/
├── Program.cs                           # Interactive OOP topic menu runner
├── 01_ClassesAndObjects/                # Blueprints, instances, constructors, access modifiers & properties
├── 02_EncapsulationAndAbstraction/      # Data hiding & high-level behavioral contracts
├── 03_InheritanceAndPolymorphism/       # Base/derived hierarchies, overloading, overriding & method hiding
├── 04_InterfacesAndAbstractClasses/     # Partial abstract templates, interfaces & composition over inheritance
└── 05_StaticAndCustomTypes/             # Static utility members, value-type structs, enums & immutable records

```

---

## 2.1 Classes & Objects (`01_ClassesAndObjects`)
* 📄 **Source Files:**
  * `01_ClassesAndObjects/ClassesAndObjects.cs`
  * `01_ClassesAndObjects/Constructors.cs`
  * `01_ClassesAndObjects/AccessModifiers.cs`
  * `01_ClassesAndObjects/Properties.cs`

### 1. Classes, Objects & Constructors

* **Class:** A blueprint used to create objects with similar properties and behaviors.
* **Object:** An instance of a class allocated in memory.
* **Constructors:** Special initialization methods sharing the exact name of the class with no return type, automatically called when an object is instantiated. Supports overloading across distinct parameter signatures.
* **Constraints:** Constructors cannot be `virtual` or `abstract`. Only a parameterless class-level constructor can be `static`.

#### Types of Constructors
1. **Default Constructor:** Takes no arguments. If omitted, the C# compiler automatically generates one that initializes fields to their standard default values.
2. **Parameterized Constructor:** Accepts one or more parameters to initialize an object's fields with custom values upon instantiation.
3. **Copy Constructor:** Initializes a new object instance by copying the member values from an existing object of the same class.
4. **Private Constructor:** Marked with `private` to prevent external classes from instantiating the class directly (commonly used in Singleton patterns and static utility classes).
5. **Static Constructor:** A special class-level constructor used to initialize `static` fields or execute one-time setup logic before the first instance is created or any static member is accessed.

```csharp
public class Employee
{
    public string Name { get; set; }
    public static string CompanyName;

    // 1. Static Constructor (runs once per type)
    static Employee()
    {
        CompanyName = "TechCorp Global";
    }

    // 2. Default Constructor
    public Employee()
    {
        Name = "Unassigned";
    }

    // 3. Parameterized Constructor
    public Employee(string name)
    {
        Name = name;
    }

    // 4. Copy Constructor
    public Employee(Employee existingEmployee)
    {
        Name = existingEmployee.Name;
    }
}
```

### 2. Access Modifiers & Properties

* **Access Modifiers:** Keywords that establish visibility and accessibility boundary rules across code files and compiled assemblies:
  * **`public`:** Exposed with zero restrictions; accessible by any external class, assembly, or project.
  * **`private`:** Completely restricted; visible and modifiable only within the declaring class.
  * **`protected`:** Accessible within the declaring class and inherited by derived child classes.
  * **`internal`:** Accessible only by classes compiled inside the exact same assembly project.
  * **`protected internal`:** Accessible anywhere within the same assembly project, OR by derived child classes located in external assemblies.
  * **`private protected`:** Accessible strictly within the declaring class and derived child classes located inside the exact same assembly project.
* **Properties (Encapsulation):** Language wrappers that shield private backing fields from direct mutation while exposing them safely:
  * **Getters (`get`):** Executed when the property is read, allowing values to be computed or formatted before leaving the object.
  * **Setters (`set`):** Executed when data is written, enforcing validation rules to prevent invalid states.

```csharp
public class BankAccount
{
    private decimal _balance;

    public decimal Balance
    {
        get => _balance;
        private set
        {
            if (value >= 0)
            {
                _balance = value;
            }
        }
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0) Balance += amount;
    }
}
```

---

## 2.2 Encapsulation & Abstraction (`02_EncapsulationAndAbstraction`)
* 📄 **Source Files:**
  * `02_EncapsulationAndAbstraction/Abstraction.cs`
  * `02_EncapsulationAndAbstraction/Encapsulation.cs`

* **Encapsulation (Data Hiding):** Bundling data (fields) and methods into a single unit while restricting direct operational access to internal states, ensuring objects remain sovereign over their own data integrity.
* **Abstraction:** The strategic architectural practice of hiding complex background implementation mechanics and exposing only clean, essential functionality contracts to the caller.

---

## 2.3 Inheritance & Polymorphism (`03_InheritanceAndPolymorphism`)
* 📄 **Source Files:**
  * `03_InheritanceAndPolymorphism/Inheritance.cs`
  * `03_InheritanceAndPolymorphism/Polymorphism.cs`
  * `03_InheritanceAndPolymorphism/MethodOverloading.cs`
  * `03_InheritanceAndPolymorphism/MethodOverriding.cs`
  * `03_InheritanceAndPolymorphism/MethodHiding.cs`

* **Inheritance (`:`):** A mechanism where a derived child class acquires the non-private fields, properties, and methods of a base parent class, promoting code reuse and allowing parent constructors to be invoked via `base()`.
* **Method Overloading (Compile-Time Polymorphism):** Defining multiple methods with the exact same name within a class using distinct parameter types, counts, or orders.
* **Method Overriding (Runtime Polymorphism):** Specializing an inherited `virtual` or `abstract` base method in a derived class using `override` so calls dispatch dynamically based on the actual runtime object type.
* **Method Hiding (`new`):** Concealing an inherited non-virtual base method with a new implementation in a derived class; resolved at compile time based on the variable's reference type rather than the runtime object type.

## 2.4 Interfaces & Abstract Classes (`04_InterfacesAndAbstractClasses`)
* 📄 **Source Files:**
  * `04_InterfacesAndAbstractClasses/AbstractClass.cs`
  * `04_InterfacesAndAbstractClasses/InterfaceBasic.cs`
  * `04_InterfacesAndAbstractClasses/CompositionOverInheritance.cs`

* **Abstract Class (`abstract`):** Serves as a partial base template that cannot be instantiated directly (`new`). Mixes shared concrete methods and fields with unimplemented `abstract` methods that derived subclasses are forced to override.
* **Interface (`interface`):** Defines a pure behavioral contract without instance fields. Classes and structs can implement multiple interfaces simultaneously, and explicit interface implementation resolves method name collisions.
* **Composition Over Inheritance ("Has-A" vs. "Is-A"):** Building complex functionality by injecting focused interface dependencies (`IBillingGateway`, `IReceiptNotifier`) into a class constructor rather than creating rigid, deep inheritance hierarchies.

## 2.5 Static & Custom Types (`05_StaticAndCustomTypes`)
* 📄 **Source Files:**
  * `05_StaticAndCustomTypes/StaticAndSynthesis.cs`
  * `05_StaticAndCustomTypes/StructsAndEnums.cs`
  * `05_StaticAndCustomTypes/Records.cs`

* **Static Members (`static`):** Belong directly to the type rather than an object instance—ideal for stateless helper methods, shared counters, and configuration utilities.
* **Structs (`struct`):** Lightweight value types allocated on the Stack (or inline within containing objects), copying data by value to minimize heap allocations and Garbage Collection overhead.
* **Enums (`enum`):** Strongly-typed sets of named integral constants that replace magic numbers and improve code readability.
* **Records (`record`):** Immutable reference (or value) data models featuring automatic value-based equality, readable `ToString()` formatting, and non-destructive copying via `with` expressions.

## 2.6 Collections, Error Handling & LINQ

### 1. Memory Optimization & Null Safety
* **`StringBuilder`:** Mutable character buffer preventing repeated heap string allocations inside loops.
* **Null Safety (`T?`, `?.`, `??`):** Nullable value/reference types, null-conditional short-circuiting, and null-coalescing fallbacks.

### 2. Dynamic Data Structures & Fast Lookups
* **`List<T>`:** Auto-resizing contiguous generic collection for dynamic ordered sequences.
* **`Dictionary<TKey, TValue>`:** Hash-table collection providing $O(1)$ average-time key-value lookups.

### 3. Linear Pipelines & Type Reusability
* **`Queue<T>` (FIFO) & `Stack<T>` (LIFO):** Specialized linear processing collections for task scheduling and undo/backtracking pipelines.
* **Generics (`<T>`):** Type-safe parameterized classes and methods (`where T : class`, `new()`) that eliminate value-type boxing overhead.

### 4. Defensive Error Handling & Custom Exceptions
* **`try-catch-finally` & Custom Exceptions:** Structured exception interception, deterministic cleanup in `finally`, and domain-specific exception classes inheriting from `System.Exception`.

### 5. Delegates & Anonymous Inline Logic
* **Delegates (`Action`, `Func`, `Predicate`) & Lambdas (`=>`):** Type-safe function pointers and concise inline expressions powering callbacks and LINQ predicates.

### 6. Language Integrated Query (LINQ)
* **Fluent Method Syntax & Query Syntax:** Declarative filtering, sorting, grouping, and projection using `.Where()`, `.OrderBy()`, `.Select()`, `.GroupBy()`, and SQL-like query expressions.

```csharp
var highEarners = employees
    .Where(e => e.Salary >= 90000)
    .OrderByDescending(e => e.Salary)
    .Select(e => new { e.Name, e.Department });
```
---

# 📙 Phase 3: Advanced C# Programming (`Advanced`)

The **`Advanced`** project focuses on memory-efficient text manipulation, null-safe defensive coding, generic collection interfaces, custom exception pipelines, functional delegates/lambdas, and declarative LINQ querying—organized into seven modular topic directories (`01_NullSafetyAndStrings` through `07_RefactoringAndCapstone`) with clean `PascalCase` classes.

### 📂 `Advanced` Project Folder Map
```text
Advanced/
├── Program.cs                           # Interactive Advanced C# topic menu runner
├── 01_NullSafetyAndStrings/             # Null-conditional/coalescing operators & StringBuilder buffer optimization
├── 02_CollectionsAndInterfaces/         # List<T>, Dictionary<K,V>, ICollection, IEnumerable, IList & IQueryable
├── 03_GenericsAndLinearStructures/      # Type-safe generic constraints, FIFO Queue<T> & LIFO Stack<T>
├── 04_ExceptionHandling/                # Structured try-catch-finally & domain-specific custom exceptions
├── 05_DelegatesAndLambdas/              # Action, Func, Predicate delegates & anonymous lambda expressions
├── 06_Linq/                             # Fluent LINQ method syntax & declarative SQL-like query syntax
└── 07_RefactoringAndCapstone/           # Clean code refactoring & end-to-end inventory management capstone
```

---

## 3.1 Null Safety & String Optimization (`01_NullSafetyAndStrings`)
* 📄 **Source Files:**
  * `01_NullSafetyAndStrings/NullHandlingOperators.cs`
  * `01_NullSafetyAndStrings/StringBuilder.cs`

* **Null-Safe Operators (`?.`, `??`, `??=`):** Prevent `NullReferenceException` cleanly by short-circuiting member access (`user?.Profile?.Email`), providing fallback defaults (`name ?? "Guest"`), and assigning only when `null` (`cache ??= LoadCache()`).
* **`StringBuilder`:** A mutable character buffer that modifies text in place without allocating intermediate immutable `string` objects on the Heap during loops or heavy concatenation.

```csharp
var sb = new System.Text.StringBuilder();
for (int i = 1; i <= 5; i++)
{
    sb.AppendLine($"Item #{i}");
}
string result = sb.ToString();
```

---

## 3.2 Collections & Core Interfaces (`02_CollectionsAndInterfaces`)
* 📄 **Source Files:**
  * `02_CollectionsAndInterfaces/ListCollection.cs`
  * `02_CollectionsAndInterfaces/DictionaryCollection.cs`
  * `02_CollectionsAndInterfaces/ICollectionExample.cs`
  * `02_CollectionsAndInterfaces/IEnumerableExample.cs`
  * `02_CollectionsAndInterfaces/IListExample.cs`
  * `02_CollectionsAndInterfaces/IQueryableExample.cs`

| Interface / Collection | Capability & Primary Use Case |
| :--- | :--- |
| **`IEnumerable<T>`** | Read-only forward iteration (`foreach`) with deferred in-memory LINQ execution. |
| **`ICollection<T>`** | Extends `IEnumerable<T>` with `.Count`, `.Add()`, `.Remove()`, and `.Contains()`. |
| **`IList<T>`** | Extends `ICollection<T>` with zero-based positional index access (`items[0]`, `.Insert()`). |
| **`IQueryable<T>`** | Translates LINQ expression trees into remote native queries (e.g., SQL) for server-side filtering. |
| **`List<T>`** | Dynamic auto-resizing contiguous array ideal for fast sequential access and sorting. |
| **`Dictionary<TKey, TValue>`** | Hash-table key-value store delivering $O(1)$ average-time lookups by unique key. |

---

## 3.3 Generics & Linear Data Structures (`03_GenericsAndLinearStructures`)
* 📄 **Source Files:**
  * `03_GenericsAndLinearStructures/GenericsBasics.cs`
  * `03_GenericsAndLinearStructures/QueueAndStack.cs`

* **Generics (`<T>`):** Enable type-safe reusable classes, interfaces, and methods with compile-time type checking and zero value-type boxing overhead, enforced via constraints (`where T : class`, `struct`, `new()`).
* **`Queue<T>` (FIFO — First-In, First-Out):** Processes items in exact arrival order using `.Enqueue()` and `.Dequeue()` (ideal for job pipelines and messaging queues).
* **`Stack<T>` (LIFO — Last-In, First-Out):** Processes the most recently added item first using `.Push()` and `.Pop()` (ideal for undo histories and expression parsing).

```csharp
public class Repository<T> where T : class, new()
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);
    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
}
```

---

## 3.4 Advanced Exception Handling (`04_ExceptionHandling`)
* 📄 **Source Files:**
  * `04_ExceptionHandling/TryCatchFinally.cs`
  * `04_ExceptionHandling/CustomExceptions.cs`

* **`try-catch-finally`:** Intercepts specific runtime exceptions (`ArgumentException`, `IOException`) while guaranteeing deterministic resource cleanup inside `finally` regardless of success or failure.
* **Custom Exceptions:** Domain-specific exception classes inheriting from `System.Exception` that expose meaningful error context and preserve inner exceptions.

```csharp
public class InsufficientStockException : Exception
{
    public string ProductSku { get; }
    public InsufficientStockException(string sku, string message) : base(message)
        => ProductSku = sku;
}
```

---

## 3.5 Delegates & Lambda Expressions (`05_DelegatesAndLambdas`)
* 📄 **Source Files:**
  * `05_DelegatesAndLambdas/DelegatesBasics.cs`
  * `05_DelegatesAndLambdas/LambdaExpressions.cs`

* **Delegates (`Action`, `Func`, `Predicate`):** Type-safe function pointers encapsulating method references for callbacks and decoupled execution pipelines:
  * **`Action<T>`:** Encapsulates a method that takes parameters and returns `void`.
  * **`Func<T, TResult>`:** Encapsulates a method that takes parameters and returns a value of type `TResult`.
  * **`Predicate<T>`:** Encapsulates a boolean condition test (`T -> bool`).
* **Lambda Expressions (`=>`):** Concise inline anonymous functions used to pass behavior directly into LINQ operators and event callbacks.

```csharp
Func<decimal, decimal, decimal> applyDiscount = (price, percent) => price * (1 - percent / 100m);
Predicate<int> isEven = number => number % 2 == 0;
```

---

## 3.6 Language Integrated Query — LINQ (`06_Linq`)
* 📄 **Source Files:**
  * `06_Linq/LinqMethodSyntax.cs`
  * `06_Linq/LinqQuerySyntax.cs`

* **Fluent Method Syntax:** Chains extension methods (`.Where()`, `.OrderBy()`, `.GroupBy()`, `.Select()`, `.FirstOrDefault()`) using lambda expressions with deferred execution.
* **Declarative Query Syntax:** SQL-inspired comprehension syntax (`from ... where ... orderby ... select`) compiled directly into standard LINQ method calls.

```csharp
// Method Syntax
var activeHighValue = orders
    .Where(o => o.IsPaid && o.Total > 250m)
    .OrderByDescending(o => o.Total)
    .Select(o => new { o.OrderId, o.Total });

// Query Syntax
var queryResult =
    from o in orders
    where o.IsPaid && o.Total > 250m
    orderby o.Total descending
    select new { o.OrderId, o.Total };
```

---

## 3.7 Refactoring & Capstone Architecture (`07_RefactoringAndCapstone`)
* 📄 **Source Files:**
  * `07_RefactoringAndCapstone/CodeRefactoring.cs`
  * `07_RefactoringAndCapstone/InventoryManagementApp.cs`

* **Code Refactoring:** Decomposing monolithic methods into focused, single-responsibility helper methods with guard clauses, meaningful naming, and strongly typed models.
* **Inventory Management Capstone:** Synthesizes generic collections (`Dictionary<TKey, TValue>`, `List<T>`), custom exception guards, `StringBuilder` reporting, and LINQ analytics into an interactive console application.
---

# 📕 Phase 4: SOLID Principles (`SolidPrinciples`)

The **`SolidPrinciples`** project demonstrates clean object-oriented architecture through side-by-side **Violation vs. Solution** comparisons—organized into seven modular topic directories (`01_SingleResponsibility` through `07_Pragmatism`) with clean `PascalCase` classes.

### 📂 `SolidPrinciples` Project Folder Map
```text
SolidPrinciples/
├── Program.cs                           # Interactive SOLID Violation vs. Solution menu runner
├── 01_SingleResponsibility/             # SRP: Separating business logic, persistence & reporting
├── 02_OpenClosed/                       # OCP: Extending behavior via abstractions without modifying existing code
├── 03_LiskovSubstitution/               # LSP: Preserving behavioral contracts across base and derived subtypes
├── 04_InterfaceSegregation/             # ISP: Splitting fat interfaces into focused role-specific contracts
├── 05_DependencyInversion/              # DIP: Decoupling high-level modules from low-level concretions via DI
├── 06_Diagnostics/                      # Detecting coupling smells, tight dependencies & design regressions
└── 07_Pragmatism/                       # Balancing SOLID abstractions against over-engineering (KISS & YAGNI)
```

---

## 4.1 Single Responsibility Principle (`01_SingleResponsibility`)
* 📄 **Source Files:** `01_SingleResponsibility/SrpViolation.cs`, `01_SingleResponsibility/SrpSolution.cs`

* **Core Rule:** A class should have **one, and only one, reason to change**.
* **Violation vs. Solution:** Avoid bundling validation, database persistence, and email notifications into a single god-class; delegate each concern to a dedicated, cohesive service.

---

## 4.2 Open/Closed Principle (`02_OpenClosed`)
* 📄 **Source Files:** `02_OpenClosed/OcpViolation.cs`, `02_OpenClosed/OcpSolution.cs`

* **Core Rule:** Software entities should be **open for extension, but closed for modification**.
* **Violation vs. Solution:** Replace growing `if-else` or `switch` discount/tax ladders with polymorphic interfaces (`IDiscountStrategy`) so new rules plug in without editing tested code.

---

## 4.3 Liskov Substitution Principle (`03_LiskovSubstitution`)
* 📄 **Source Files:** `03_LiskovSubstitution/LspViolation.cs`, `03_LiskovSubstitution/LspSolution.cs`

* **Core Rule:** Subtypes must be **substitutable for their base types** without altering correctness or throwing unexpected `NotSupportedException` errors.
* **Violation vs. Solution:** Separate incompatible capabilities (e.g., `Bird` vs. `IFlyingBird`) instead of forcing derived classes to break inherited base contracts.

---

## 4.4 Interface Segregation Principle (`04_InterfaceSegregation`)
* 📄 **Source Files:** `04_InterfaceSegregation/IspViolation.cs`, `04_InterfaceSegregation/IspSolution.cs`

* **Core Rule:** Clients should **not be forced to depend on interfaces they do not use**.
* **Violation vs. Solution:** Split bloated multi-purpose interfaces (`IMultiFunctionDevice`) into granular role interfaces (`IPrinter`, `IScanner`, `IFax`).

---

## 4.5 Dependency Inversion Principle (`05_DependencyInversion`)
* 📄 **Source Files:** `05_DependencyInversion/DipViolation.cs`, `05_DependencyInversion/DipSolution.cs`

* **Core Rule:** High-level modules should not depend on low-level modules; **both should depend on abstractions**.
* **Violation vs. Solution:** Inject abstractions (`INotificationSender`) via constructor dependency injection rather than instantiating concrete classes (`new SmtpEmailSender()`) directly inside business workflows.

---

## 4.6 Diagnostics & Architectural Anti-Patterns (`06_Diagnostics`)
* 📄 **Source Files:** `06_Diagnostics/DiagnosticsViolation.cs`, `06_Diagnostics/DiagnosticsSolution.cs`

* **Focus:** Identifying structural code smells—tight coupling, hidden static dependencies, and leaky abstractions—and refactoring them into testable, modular components.

---

## 4.7 Architectural Pragmatism (`07_Pragmatism`)
* 📄 **Source Files:** `07_Pragmatism/PragmatismViolation.cs`, `07_Pragmatism/PragmatismSolution.cs`

* **Focus:** Applying SOLID thoughtfully alongside **KISS** (*Keep It Simple*) and **YAGNI** (*You Aren't Gonna Need It*) so abstractions solve real change vectors without needless boilerplate.
---

# 📓 Phase 5: Design Patterns (`DesignPatterns`)

The **`DesignPatterns`** project implements classic **Gang of Four (GoF)** software design patterns across **Creational**, **Structural**, and **Behavioral** categories—pairing each pattern with a concrete **Anti-Pattern / Violation** comparison and domain-scoped `Interfaces`, `Domain`, and `Concrete` subfolders.

### 📂 `DesignPatterns` Project Folder Map
```text
DesignPatterns/
├── 01_Creational/                       # Object creation & instantiation decoupling
│   ├── Program.cs                       # Creational patterns menu runner
│   ├── Day_1_Singleton/                 # Thread-safe double-checked locking LoadBalancer
│   ├── Day_2_Factory/                   # Centralized Simple NotificationFactory
│   ├── Day_3_Factory_Method/            # Polymorphic AppointmentFactory hierarchy
│   ├── Day_4_Abstract_Factory/          # Cloud provider families (AWS vs. Azure)
│   └── Day_5_Builder/                   # Fluent step-by-step OrderManifestBuilder
├── 02_Structural/                       # Object composition & interface adaptation
│   ├── Program.cs                       # Structural patterns menu runner
│   ├── Day_1_Adapter_Pattern/           # Wrapping incompatible third-party Payment SDK
│   ├── Day_2_Facade_Pattern/            # Unified Mortgage eligibility gateway
│   └── Day_3_Decorator_Pattern/         # Dynamic runtime Borrowable library item wrapper
└── 03_Behavioral/                       # Runtime communication & algorithm encapsulation
    ├── Program.cs                       # Behavioral patterns menu runner
    ├── Day_1_Observer_Pattern/          # Event-driven Stock ticker & Investor notifications
    └── Day_2_Strategy_Pattern/          # Interchangeable runtime shipping rate calculators
```

---

## 5.1 Creational Design Patterns (`01_Creational`)
* 📄 **Runner:** `01_Creational/Program.cs`

| Pattern | Folder | Architectural Intent & Key Implementation |
| :--- | :--- | :--- |
| **Singleton** | `Day_1_Singleton` | Guarantees a single shared instance (`LoadBalancer`) using thread-safe double-checked locking instead of uncontrolled per-request instantiation. |
| **Simple Factory** | `Day_2_Factory` | Centralizes object creation (`NotificationFactory.CreateNotification`) behind `INotification`, removing `if-else` instantiation chains from client code. |
| **Factory Method** | `Day_3_Factory_Method` | Delegates instantiation to polymorphic subclasses (`CheckupAppointmentFactory`, `RootCanalAppointmentFactory`, `OrthodonticAppointmentFactory`). |
| **Abstract Factory** | `Day_4_Abstract_Factory` | Produces compatible families of related cloud resources (`IComputeInstance` + `IStorageBucket`) for **AWS** and **Azure** without vendor lock-in. |
| **Builder** | `Day_5_Builder` | Replaces unreadable telescoping constructors with a fluent, step-by-step `IOrderBuilder` (`OrderManifestBuilder`). |

---

## 5.2 Structural Design Patterns (`02_Structural`)
* 📄 **Runner:** `02_Structural/Program.cs`

| Pattern | Folder | Architectural Intent & Key Implementation |
| :--- | :--- | :--- |
| **Adapter** | `Day_1_Adapter_Pattern` | Translates internal `TransactionRequest` models into third-party `AdvancedPaymentSDK` payloads via `PaymentSDKAdapter` implementing `IPaymentGatewayTarget`. |
| **Facade** | `Day_2_Facade_Pattern` | Exposes a single high-level `Mortgage.IsEligible()` method that orchestrates `Bank`, `Loan`, and `Credit` subsystem checks behind one clean gateway. |
| **Decorator** | `Day_3_Decorator_Pattern` | Attaches `Borrowable` tracking responsibilities dynamically to `LibraryItem` (`Book`, `Video`) at runtime without subclass explosion. |

---

## 5.3 Behavioral Design Patterns (`03_Behavioral`)
* 📄 **Runner:** `03_Behavioral/Program.cs`

| Pattern | Folder | Architectural Intent & Key Implementation |
| :--- | :--- | :--- |
| **Observer** | `Day_1_Observer_Pattern` | Decouples `Stock` (`IBM`) state changes from `IInvestor` (`Investor`) subscribers so price updates broadcast automatically to attached listeners. |
| **Strategy** | `Day_2_Strategy_Pattern` | Encapsulates interchangeable shipping algorithms (`FedexGround`, `DhlExpress`) behind `IShipping` so `OrderProcessor` swaps carriers dynamically at runtime. |
