Dictionary<int, string> students = new();

static void AddStudent(Dictionary<int, string> students, int id, string student)
{
    if (id <= 0 || string.IsNullOrWhiteSpace(student))
    {
        Console.WriteLine("Данные указаны неверно.");
        return;
    }
    if (students.ContainsKey(id))
    {
        Console.WriteLine("Этот id уже занят.");
        return;
    }

    students.Add(id, student);
    Console.WriteLine("Студент успешно добавлен.");
}

static bool FindStudentById(Dictionary<int, string> students, int studentId, out string name)
{
    return students.TryGetValue(studentId, out name);
}

static void DeleteStudent(Dictionary<int, string> students, int id)
{
    if (!FindStudentById(students, id, out string name))
    {
        Console.WriteLine("Студент не найден.");
        return;
    }

    students.Remove(id);
    Console.WriteLine("Студент удален из списка.");
}

static void UpdateStudent(Dictionary<int, string> students, int id, string newname)
{
    if(!FindStudentById(students, id, out string name))
    {
        Console.WriteLine("Студент не найден или передан пустой список.");
        return;
    }
    if (string.IsNullOrWhiteSpace(newname))
    {
        Console.WriteLine("Неверно указано новое имя.");
        return;
    }

    students[id] = newname;
    Console.WriteLine($"Студент под id {id} успешно переименован на {newname}.");
}

static void ShowStudentsList(Dictionary<int, string> students)
{
    if (students.Count == 0)
    {
        Console.WriteLine("Список студентов пуст.");
    }

    foreach (var student in students)
    {
        Console.WriteLine($"Студент {student.Key}: {student.Value}");
    }
}

//Main

bool active = true;

while (active)
{
    Console.WriteLine("\n1. Добавить студента." +
        "\n2. Удалить студента." +
        "\n3. Найти студента по ID." +
        "\n4. Изменить имя студента." +
        "\n5. Показать всех студентов." +
        "\n\n\n0. Выход\n");

    if (!int.TryParse(Console.ReadLine(), out int input)) 
    {
        Console.WriteLine("Нераспознанное действие.");
        continue;
    }

    switch(input)
    {
        case 1:
            Console.WriteLine("Укажите id: ");
            int.TryParse(Console.ReadLine(), out int addid);
            Console.WriteLine("Укажите имя: ");
            string addname = Console.ReadLine();

            AddStudent(students, addid, addname);
            break;
        case 2:
            if (students.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                continue;
            }

            Console.WriteLine("Укажите id:");
            int.TryParse(Console.ReadLine(), out int delid);

            DeleteStudent(students, delid);
            break;
        case 3:
            if (students.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                continue;
            }

            Console.WriteLine("Укажите id:");
            int.TryParse(Console.ReadLine(), out int fndid);

            if(!FindStudentById(students, fndid, out string name))
            {
                Console.WriteLine("Студент не найден.");
                continue;
            }

            Console.WriteLine($"Студент под id {fndid} - {name}");
            break;
        case 4:
            if (students.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                continue;
            }

            Console.WriteLine("Введите id:");
            int.TryParse(Console.ReadLine(), out int updid);
            Console.WriteLine("Введите новое имя:");
            string updname = Console.ReadLine();

            UpdateStudent(students, updid, updname);
            break;
        case 5:
            ShowStudentsList(students);
            break;
        case 0:
            Console.WriteLine("\nВыходим...\n");
            active = false;
            break;
    }
}