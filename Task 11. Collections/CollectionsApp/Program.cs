using CollectionsApp.Models;

Dictionary<int, Student> studentsById = new();

studentsById.Add(
    401,
    new Student(401, "Ana Lopez", 20, "Computer Science"));

studentsById.Add(
    402,
    new Student(402, "Luis Perez", 22, "Mathematics"));

bool wasAdded = studentsById.TryAdd(
    402,
    new Student(402, "Different Student", 22, "Mathematics"));

Console.WriteLine($"Added duplicate ID: {wasAdded}");

studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

Student ana = studentsById[401];
Console.WriteLine(ana);

if (studentsById.TryGetValue(402, out Student? luis))
{
    Console.WriteLine($"Found: {luis}");
}
else
{
    Console.WriteLine("Student 402 was not found.");
}

Console.WriteLine(
    $"Contains student 401: {studentsById.ContainsKey(401)}");

Console.WriteLine(
    $"Contains Ana: {studentsById.ContainsValue(ana)}");

foreach (int studentId in studentsById.Keys)
{
    Console.WriteLine($"Key: {studentId}");
}

foreach (Student student in studentsById.Values)
{
    Console.WriteLine($"Value: {student}");
}

foreach (KeyValuePair<int, Student> entry in studentsById)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

studentsById[403] =
    new Student(403, "Sara Kim", 22, "Data Science");

bool wasRemoved = studentsById.Remove(402);
Console.WriteLine($"Student 402 removed: {wasRemoved}");


studentsById.Add(404, new Student(404, "Omar Diaz", 23, "Engineering"));
studentsById.Add(405, new Student(405, "Mia Chen", 19, "Biology"));
studentsById.Add(406, new Student(406, "John Smith", 24, "History"));

bool addedAgain = studentsById.TryAdd(
    404, new Student(404, "Test Student", 20, "Art"));
Console.WriteLine($"Added 404 again: {addedAgain}");


studentsById[405] = new Student(405, "Mia Chen", 20, "Chemistry");

if (!studentsById.TryGetValue(999, out Student? missing))
{
    Console.WriteLine("Student 999 was not found.");
}


bool removed406 = studentsById.Remove(406);
Console.WriteLine($"Student 406 removed: {removed406}");

studentsById.Clear();
Console.WriteLine($"Dictionary count: {studentsById.Count}");