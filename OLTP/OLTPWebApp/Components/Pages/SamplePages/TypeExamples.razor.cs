namespace OLTPWebApp.Components.Pages.SamplePages
{
    public partial class TypeExamples
    {
        #region Demo Type
        // A class is a REFERENCE type.
        public class StudentClass
        {
            public int StudentID { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        // A struct is a VALUE type.
        public struct StudentStruct
        {
            public int StudentID { get; set; }
            public string Name { get; set; }
        }

        private class Demo
        {
            public string Title { get; set; } = string.Empty;
            public bool IsShared { get; set; }
            // Text for the coloured tag on the card. String overrides this, see demo 5.
            public string? LabelOverride { get; set; }
            public string Label => LabelOverride ?? (IsShared ? "Shared (reference)" : "Copied (value)");
            public string Code { get; set; } = string.Empty;
            public string Why { get; set; } = string.Empty;
            public Func<List<string>> RunCode { get; set; } = () => new List<string>();
            public List<string> Output { get; set; } = new();
        }

        private List<Demo> demos = [];
        #endregion

        protected override void OnInitialized()
        {
            demos = new List<Demo>
            {
                new Demo
                {
                    Title = "1. int",
                    IsShared = false,
                    RunCode = IntDemo,
                    Why = "int is a value type. b = a copies the number 10 into b. After that, a and b have nothing to do with each other.",
                    Code =
"""
int a = 10;
int b = a;    // copy the value
b = 99;       // change the copy
"""
                },
                new Demo
                {
                    Title = "2. struct",
                    IsShared = false,
                    RunCode = StructDemo,
                    Why = "A struct is a value type, so the whole struct (every property) is copied. Changing the copy leaves the original alone.",
                    Code =
"""
StudentStruct first = new StudentStruct { StudentID = 1, Name = "Ann" };
StudentStruct second = first;   // copies every property
second.Name = "Bob";            // change the copy
"""
                },
                new Demo
                {
                    Title = "3. class",
                    IsShared = true,
                    RunCode = ClassDemo,
                    Why = "A class is a reference type. second = first copies the address, not the object. There is only ONE student object, and both variables point at it.",
                    Code =
"""
StudentClass first = new StudentClass { StudentID = 1, Name = "Ann" };
StudentClass second = first;    // copies the address only
second.Name = "Bob";            // change through second
"""
                },
                new Demo
                {
                    Title = "4. List",
                    IsShared = true,
                    RunCode = ListDemo,
                    Why = "List is a class, so it is a reference type. Both variables point at the same list, so the Add shows up in both. To get a separate list, make a new one: new List<int>(original) or original.ToList().",
                    Code =
"""
List<int> original = new List<int> { 1, 2, 3 };
List<int> other = original;     // same list, two names
other.Add(4);                   // add through other
"""
                },
                new Demo
                {
                    Title = "5. string (the odd one)",
                    IsShared = false,
                    RunCode = StringDemo,
                    LabelOverride = "Reference, but acts like a value",
                    Why = "string is a reference type, but it is immutable (it can never be changed). b = \"World\" does not change the original string. It creates a new string and points b at it, so a still points at \"Hello\". That is why strings act like values.",
                    Code =
"""
string a = "Hello";
string b = a;       // both point at "Hello"
b = "World";        // b now points at a NEW string
"""
                },
                new Demo
                {
                    Title = "6. LINQ FirstOrDefault on a List of classes",
                    IsShared = true,
                    RunCode = LinqClassDemo,
                    Why = "FirstOrDefault hands back a reference to the object that is in the list, not a copy. Changing found changes the student in the list. This is the same thing that happens with records you get back from Entity Framework.",
                    Code =
"""
List<StudentClass> students = new List<StudentClass>
{
    new StudentClass { StudentID = 1, Name = "Ann" },
    new StudentClass { StudentID = 2, Name = "Bob" }
};
StudentClass? found = students.FirstOrDefault(s => s.StudentID == 2);
found!.Name = "Robert";         // change the found student
"""
                },
                new Demo
                {
                    Title = "7. LINQ FirstOrDefault on a List of structs",
                    IsShared = false,
                    RunCode = LinqStructDemo,
                    Why = "With a struct, FirstOrDefault hands back a COPY of the item. Changing found does not touch the list. To change the list you would have to put the copy back: students[1] = found.",
                    Code =
"""
List<StudentStruct> students = new List<StudentStruct>
{
    new StudentStruct { StudentID = 1, Name = "Ann" },
    new StudentStruct { StudentID = 2, Name = "Bob" }
};
StudentStruct found = students.FirstOrDefault(s => s.StudentID == 2);
found.Name = "Robert";          // change the copy
"""
                }
            };
        }

        #region Buttons
        private void Run(Demo demo)
        {
            demo.Output = demo.RunCode();
        }

        private void RunAll()
        {
            foreach (var demo in demos)
            {
                Run(demo);
            }
        }

        private void ClearAll()
        {
            foreach (var demo in demos)
            {
                demo.Output.Clear();
            }
        }
        #endregion

        #region Demo Methods
        // Each method below runs the same code that is shown on its card,
        // and returns the before and after values to display.

        private List<string> IntDemo()
        {
            List<string> output = new();
            int a = 10;
            int b = a;
            output.Add($"Before:  a = {a},  b = {b}");
            b = 99;
            output.Add($"After:   a = {a},  b = {b}");
            return output;
        }

        private List<string> StructDemo()
        {
            List<string> output = new();
            StudentStruct first = new StudentStruct { StudentID = 1, Name = "Ann" };
            StudentStruct second = first;
            output.Add($"Before:  first.Name = {first.Name},  second.Name = {second.Name}");
            second.Name = "Bob";
            output.Add($"After:   first.Name = {first.Name},  second.Name = {second.Name}");
            return output;
        }

        private List<string> ClassDemo()
        {
            List<string> output = new();
            StudentClass first = new StudentClass { StudentID = 1, Name = "Ann" };
            StudentClass second = first;
            output.Add($"Before:  first.Name = {first.Name},  second.Name = {second.Name}");
            second.Name = "Bob";
            output.Add($"After:   first.Name = {first.Name},  second.Name = {second.Name}");
            // ReferenceEquals checks if two variables point at the exact same object
            output.Add($"Same object? {ReferenceEquals(first, second)}");
            return output;
        }

        private List<string> ListDemo()
        {
            List<string> output = new();
            List<int> original = new List<int> { 1, 2, 3 };
            List<int> other = original;
            output.Add($"Before:  original = [{string.Join(", ", original)}],  other = [{string.Join(", ", other)}]");
            other.Add(4);
            output.Add($"After:   original = [{string.Join(", ", original)}],  other = [{string.Join(", ", other)}]");
            output.Add($"Same object? {ReferenceEquals(original, other)}");
            return output;
        }

        private List<string> StringDemo()
        {
            List<string> output = new();
            string a = "Hello";
            string b = a;
            output.Add($"Before:  a = {a},  b = {b}");
            output.Add($"Same object? {ReferenceEquals(a, b)}");
            b = "World";
            output.Add($"After:   a = {a},  b = {b}");
            output.Add($"Same object? {ReferenceEquals(a, b)}");
            return output;
        }

        private List<string> LinqClassDemo()
        {
            List<string> output = new();
            List<StudentClass> students = new List<StudentClass>
            {
                new StudentClass { StudentID = 1, Name = "Ann" },
                new StudentClass { StudentID = 2, Name = "Bob" }
            };
            output.Add($"Before:  list = [{string.Join(", ", students.Select(s => s.Name))}]");
            StudentClass? found = students.FirstOrDefault(s => s.StudentID == 2);
            found!.Name = "Robert";
            output.Add($"After:   list = [{string.Join(", ", students.Select(s => s.Name))}],  found.Name = {found.Name}");
            output.Add($"Same object as students[1]? {ReferenceEquals(found, students[1])}");
            return output;
        }

        private List<string> LinqStructDemo()
        {
            List<string> output = new();
            List<StudentStruct> students = new List<StudentStruct>
            {
                new StudentStruct { StudentID = 1, Name = "Ann" },
                new StudentStruct { StudentID = 2, Name = "Bob" }
            };
            output.Add($"Before:  list = [{string.Join(", ", students.Select(s => s.Name))}]");
            StudentStruct found = students.FirstOrDefault(s => s.StudentID == 2);
            found.Name = "Robert";
            output.Add($"After:   list = [{string.Join(", ", students.Select(s => s.Name))}],  found.Name = {found.Name}");
            return output;
        }
        #endregion
    }
}
