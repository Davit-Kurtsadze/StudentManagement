using StudentManagement.Models;

namespace StudentManagement.Data;

/// <summary>ტესტ მონაცემების ჩატვირთვა (100 სტუდენტი), თუ ცხრილი ცარიელია.</summary>
public static class DbSeeder
{
    private static readonly string[] FirstNames =
    {
        "Samanta", "Tony", "Karen", "Jordan", "Nadila", "Johnny", "Maria", "Ahmad", "Sinta", "Budi",
        "Dewi", "Rizky", "Putri", "Andi", "Citra", "Fajar", "Gita", "Hana", "Indra", "Joko",
        "Kirana", "Lukas", "Mira", "Nico", "Olivia", "Pandu", "Qori", "Rani", "Satria", "Tania"
    };

    private static readonly string[] LastNames =
    {
        "William", "Soap", "Hope", "Nico", "Adja", "Ahmad", "Santoso", "Wijaya", "Pratama", "Lestari",
        "Kusuma", "Hartono", "Susanto", "Rahman", "Saputra", "Nugroho", "Wibowo", "Hidayat", "Setiawan", "Putra"
    };

    private static readonly string[] ParentFirstNames =
    {
        "Mana", "James", "Justin", "Amanda", "Jack", "Danny", "Rina", "Hadi", "Yusuf", "Lina"
    };

    private static readonly string[] Cities = { "Jakarta", "Bandung", "Surabaya", "Medan", "Bali" };
    private static readonly string[] Grades = { "VII A", "VII B", "VII C" };

    public static void Seed(AppDbContext db)
    {
        if (db.Students.Any()) return;

        var rnd = new Random(42); // ფიქსირებული seed — ყოველთვის ერთნაირი მონაცემები
        var students = new List<Student>();

        for (int i = 0; i < 100; i++)
        {
            var first = FirstNames[i % FirstNames.Length];
            var last = LastNames[(i * 7 + i / FirstNames.Length) % LastNames.Length];
            var parent = ParentFirstNames[rnd.Next(ParentFirstNames.Length)];

            students.Add(new Student
            {
                FirstName = first,
                LastName = last,
                BirthDate = new DateTime(2008, 1, 1).AddDays(rnd.Next(0, 365 * 3)),
                // i ემატება ელფოსტას, რომ უნიკალური იყოს
                Email = $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}{i + 1}@akademi.test",
                PhoneNumber = $"+62 8{rnd.Next(10, 99)} {rnd.Next(1000, 9999)} {rnd.Next(1000, 9999)}",
                ParentName = $"{parent} {last}",
                City = i % 3 == 0 ? Cities[rnd.Next(Cities.Length)] : "Jakarta",
                Grade = Grades[rnd.Next(Grades.Length)]
            });
        }

        db.Students.AddRange(students);
        db.SaveChanges();
    }
}
