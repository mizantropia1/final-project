Console.WriteLine(">>> Зоомагазин «Четыре лапы» <<<");

Console.Write("Введите имя покупателя: ");
string name = Console.ReadLine();

string animal = "";
while (animal == "") {
    Console.WriteLine();
    Console.WriteLine("Для какого питомца покупка?");
    Console.WriteLine("1 - Кошка");
    Console.WriteLine("2 - Собака");
    Console.Write("Ваш выбор: ");
    string choice = Console.ReadLine();
    switch (choice) {
        case "1":
            animal = "Кошка";
            break;
        case "2":
            animal = "Собака";
            break;
        default:
            Console.WriteLine("Такого питомца нет, попробуйте ещё раз");
            break;
    }
}

string product = "";
int price = 0;
while (price == 0) {
    Console.WriteLine();
    Console.WriteLine($"Товары для: {animal}");
    Console.WriteLine("1 - Корм (800 руб.)");
    Console.WriteLine("2 - Игрушка (400 руб.)");
    Console.Write("Ваш выбор: ");
    string choice = Console.ReadLine()!;
    switch (choice) {
        case "1":
            product = "Корм";
            price = 800;
            break;
        case "2":
            product = "Игрушка";
            price = 400;
            break;
        default:
            Console.WriteLine("Такого товара нет, попробуйте ещё раз");
            break;
    }
}

string answer = "";
while (answer != "Да" && answer != "Нет") {
    Console.WriteLine();
    Console.Write("Подтверждаете покупку? (Да/Нет): ");
    answer = Console.ReadLine();
    switch (answer) {
        case "Да":
            Console.WriteLine("Покупка оформлена.");
            break;
        case "Нет":
            Console.WriteLine("Покупка отменена.");
            break;
        default:
            Console.WriteLine("Напишите Да или Нет.");
            break;
    }
}

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("       ЗООМАГАЗИН «ЧЕТЫРЕ ЛАПЫ»");
Console.WriteLine($" Дата и время: {DateTime.Now:dd.MM.yyyy HH:mm}");
Console.WriteLine($" Покупатель:   {name}");
Console.WriteLine($" Питомец:      {animal}");
Console.WriteLine($" Товар:        {product}");
Console.WriteLine($" Цена:         {price} руб.");
Console.WriteLine("----------------------------------------");
Console.WriteLine($" Статус:       {answer}");
Console.WriteLine("========================================");
Console.WriteLine(" Спасибо за покупку, приходите ещё!");
Console.WriteLine("========================================");