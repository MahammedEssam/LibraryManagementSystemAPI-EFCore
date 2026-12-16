using System.Net.Http.Json;

var handler = new HttpClientHandler
{
    // لتجربة محلية فقط
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};
var http = new HttpClient(handler) { BaseAddress = new Uri("https://localhost:7182") };
var run = Guid.NewGuid().ToString("N")[..6];

// ===== Scenario 1: آخر نسخة، 5 أعضاء مختلفين =====
Console.WriteLine("Scenario 1: 1 copy, 5 members borrow at the same time");
var book = await Post<BookResult>("/api/Book",
    new { title = $"Concurrency-{run}", authorId = 1, isbn = $"C{run}", totalCopies = 1, availableCopies = 1 });

var memberIds = new List<int>();
for (int i = 0; i < 5; i++)
{
    var m = await Post<MemberResult>("/api/Members",
        new { name = $"Tester{i}", email = $"t{i}-{run}@test.com", phone = "000" });
    memberIds.Add(m.MemberId);
}

var responses = await Task.WhenAll(memberIds.Select(id =>
    http.PostAsJsonAsync("/api/Loans/borrow", new { bookId = book.BookId, memberId = id, borrowDays = 3 })));
Print(responses);

var after = await http.GetFromJsonAsync<BookResult>($"/api/Book/{book.BookId}");
Console.WriteLine($"  AvailableCopies after = {after!.AvailableCopies} (expected 0)");

// ===== Scenario 2: عضو واحد، 5 كتب مختلفة =====
Console.WriteLine("\nScenario 2: 1 member borrows 5 different books at the same time");
var solo = await Post<MemberResult>("/api/Members",
    new { name = "Solo", email = $"solo-{run}@test.com", phone = "000" });

var bookIds = new List<int>();
for (int i = 0; i < 5; i++)
{
    var b = await Post<BookResult>("/api/Book",
        new { title = $"Multi-{run}-{i}", authorId = 1, isbn = $"M{run}{i}", totalCopies = 5, availableCopies = 5 });
    bookIds.Add(b.BookId);
}

responses = await Task.WhenAll(bookIds.Select(id =>
    http.PostAsJsonAsync("/api/Loans/borrow", new { bookId = id, memberId = solo.MemberId, borrowDays = 3 })));
Print(responses);
Console.WriteLine("  (expected: 3 x 201 and 2 x 400)");

async Task<T> Post<T>(string url, object body)
{
    var res = await http.PostAsJsonAsync(url, body);
    res.EnsureSuccessStatusCode();
    return (await res.Content.ReadFromJsonAsync<T>())!;
}

void Print(HttpResponseMessage[] items)
{
    foreach (var g in items.GroupBy(r => (int)r.StatusCode).OrderBy(g => g.Key))
        Console.WriteLine($"  {g.Key}: {g.Count()} request(s)");
}

Print(responses);

Console.WriteLine("\nPress Enter to exit...");
Console.ReadLine();   // يخلي النافذة مفتوحة لحد ما تدوس Enter

record BookResult(int BookId, int AvailableCopies);
record MemberResult(int MemberId);