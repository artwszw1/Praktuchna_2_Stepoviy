using Praktuchna_2_Stepoviy;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding  = System.Text.Encoding.UTF8;

var group = new StudentGroup("КН-21", "Комп'ютерні науки", course: 2);

SeedDemoData(group);

var menu = new MenuHandler(group);
menu.Run();

// ── Демонстраційні дані ──────────────────────────────────────────────────

static void SeedDemoData(StudentGroup group)
{
    var students = new[]
    {
        CreateStudent("Іванченко Олександр Петрович", "12345678",
            new DateTime(2003, 5, 15), "ivan@example.com",
            new DateTime(2022, 9, 1), 94.5),
        CreateStudent("Петренко Марія Василівна", "23456789",
            new DateTime(2002, 11, 20), "maria@example.com",
            new DateTime(2022, 9, 1), 78.0),
        CreateStudent("Коваленко Дмитро Андрійович", "34567890",
            new DateTime(2004, 3, 7), "dmytro@example.com",
            new DateTime(2023, 9, 1), 55.0),
        CreateStudent("Шевченко Анна Ігорівна", "45678901",
            new DateTime(2003, 8, 25), "anna@example.com",
            new DateTime(2022, 9, 1), 91.0),
        CreateStudent("Бондаренко Сергій Олегович", "56789012",
            new DateTime(2001, 12, 10), "serhii@example.com",
            new DateTime(2021, 9, 1), 45.0, StudentStatus.AcademicLeave),
    };

    foreach (var s in students)
        group.AddStudent(s);

    // Лабораторні оцінки для першого студента
    byte[] grades1 = { 95, 88, 92, 97, 85, 90, 93, 91, 87, 96 };
    for (int i = 0; i < grades1.Length; i++)
        students[0].AddLabGrade(i, grades1[i]);

    // Лабораторні для другого
    byte[] grades2 = { 70, 75, 80, 65, 72, 68, 77, 73, 71, 69 };
    for (int i = 0; i < grades2.Length; i++)
        students[1].AddLabGrade(i, grades2[i]);

    // Відкриваємо кілька портів і прив'язуємо студентів
    group.Matrix.OpenPort(0, 0);
    group.Matrix.OpenPort(0, 1);
    group.AssignStudentToPort(students[0], 0, 0);
    group.AssignStudentToPort(students[1], 0, 1);

    // Лог
    group.Logger.LogOperation("INIT", 0, "Система запущена, демо-дані завантажено");
}

static Student CreateStudent(string name, string rb, DateTime dob, string email,
    DateTime enroll, double grade, StudentStatus status = StudentStatus.Active)
{
    var s = new Student(name, rb, dob, email, enroll) { Status = status };
    s.SetAverageGradeDirectly(grade);
    return s;
}
