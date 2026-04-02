using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== Exercise 1: Student Grade Manager =====");
        StudentGradeManager();
        Console.WriteLine("\n===== Exercise 2: Leaderboard =====");
        LeaderboardManager();
        Console.WriteLine("\n===== Exercise 3: Phone Book =====");
        PhoneBookManager();
        Console.WriteLine("\n===== Exercise 4: Unique Email Validator =====");
        UniqueEmailValidator();
        Console.WriteLine("\n===== Exercise 5: Print Queue Simulator =====");
        PrintQueueSimulator();
        Console.WriteLine("\n===== Exercise 6: Browser History (Undo) =====");
        BrowserHistorySimulator();
    }











    // ===== Exercise 1 =====
    static void StudentGradeManager()
    {
        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
        Console.WriteLine("Grades: " + string.Join(", ", grades));
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First grade: " + grades.First());
        Console.WriteLine("Last grade: " + grades.Last());

        grades.Sort();
        Console.WriteLine("Sorted Grades: " + string.Join(", ", grades));

        Console.WriteLine("First grade above 90: " + grades.First(g => g > 90));

        var failing = grades.Where(g => g < 75).ToList();
        Console.WriteLine("Failing grades: " + string.Join(", ", failing));

        grades.RemoveAll(g => g < 75);
        Console.WriteLine("Grades after removing failing: " + string.Join(", ", grades));

        Console.WriteLine("Contains 100? " + grades.Contains(100));

        List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
        Console.WriteLine("Grades as strings: " + string.Join(", ", gradeStrings));
    }





















    // ===== Exercise 2 =====
    static void LeaderboardManager()
    {
        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
        {
            {500, "Shahd"},
            {200, "Sara"},
            {800, "Ali"},
            {350, "Moataz"}
        };

        foreach (var entry in leaderboard)
            Console.WriteLine($"{entry.Key} = {entry.Value}");

        Console.WriteLine("First key: " + leaderboard.First().Key);
        Console.WriteLine("First value: " + leaderboard.First().Value);

        Console.WriteLine("Contains score 500? " + leaderboard.ContainsKey(500));

        if (leaderboard.TryGetValue(999, out string player))
            Console.WriteLine(player);
        else
            Console.WriteLine("Score 999 not found");

        leaderboard.Remove(200);
        Console.WriteLine("After removing score 200:");
        foreach (var entry in leaderboard)
            Console.WriteLine($"{entry.Key} = {entry.Value}");
    }

















    // ===== Exercise 3 =====
    static void PhoneBookManager()
    {
        Dictionary<string, string> phoneBook = new Dictionary<string, string>
        {
            {"Shahd", "01012345678"},
            {"Sara", "01198765432"},
            {"Ali", "01234567890"},
            {"Moataz", "01556778899"}
        };

        phoneBook["John"] = "01011112222";

        try
        {
            phoneBook.Add("Shahd", "0100000000");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error using Add: " + ex.Message);
        }

        bool added = phoneBook.TryAdd("Shahd", "0100000000");
        Console.WriteLine("Added Ahmed using TryAdd? " + added);

        if (phoneBook.TryGetValue("Lina", out string number))
            Console.WriteLine(number);
        else
            Console.WriteLine("Lina not found");

        string phone = phoneBook.GetValueOrDefault("Lina", "Not Found");
        Console.WriteLine("Lina's phone: " + phone);

        Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
        Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));
    }







    // ===== Exercise 4 =====
    static void UniqueEmailValidator()
    {
        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "shahd@test.com",
            "Shahd@test.com",
            "moataz@test.com",
            "Moataz@Test.Com"
        };

        Console.WriteLine("Unique emails count: " + emails.Count);

        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        setA.UnionWith(setB);
        Console.WriteLine("Union: " + string.Join(", ", setA));

        setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        setA.IntersectWith(setB);
        Console.WriteLine("Intersection: " + string.Join(", ", setA));

        setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        setA.ExceptWith(setB);
        Console.WriteLine("Except: " + string.Join(", ", setA));

        bool isSubset = new HashSet<int> { 1, 2 }.IsSubsetOf(new HashSet<int> { 1, 2, 3, 4, 5 });
        Console.WriteLine("Is {1,2} subset of Set A? " + isSubset);
    }











    // ===== Exercise 5 =====
    static void PrintQueueSimulator()
    {
        Queue<string> printerQueue = new Queue<string>();
        printerQueue.Enqueue("Report.pdf");
        printerQueue.Enqueue("Invoice.pdf");
        printerQueue.Enqueue("Letter.docx");
        printerQueue.Enqueue("Resume.pdf");
        printerQueue.Enqueue("Photo.jpg");

        Console.WriteLine("Queue contents: " + string.Join(", ", printerQueue));
        Console.WriteLine("Count: " + printerQueue.Count);

        Console.WriteLine("Next document: " + printerQueue.Peek());

        while (printerQueue.Count > 0)
            Console.WriteLine("Printing: " + printerQueue.Dequeue());

        if (!printerQueue.TryDequeue(out string doc))
            Console.WriteLine("Queue is empty, nothing to dequeue.");
    }









    // ===== Exercise 6 =====
    static void BrowserHistorySimulator()
    {
        Stack<string> history = new Stack<string>();
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        Console.WriteLine("Current page: " + history.Peek());

        for (int i = 0; i < 3; i++)
        {
            string left = history.Pop();
            Console.WriteLine("Going back from: " + left);
        }

        Console.WriteLine("Current page after back: " + history.Peek());

        if (!history.TryPop(out string emptyCheck))
            Console.WriteLine("Stack is empty, nothing to pop.");
    }
}