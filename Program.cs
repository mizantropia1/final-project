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

    if (animal == "Кошка") {
        Console.WriteLine("1 - Кошачий корм (800 руб.)");
        Console.WriteLine("2 - Кошачий лоток (1200 руб.)");
        Console.WriteLine("3 - Игрушка для кошек (300 руб.)");
    } else {
        Console.WriteLine("1 - Собачий корм (950 руб.)");
        Console.WriteLine("2 - Поводок для собак (700 руб.)");
        Console.WriteLine("3 - Игрушка для собак (400 руб.)");
    }

    Console.Write("Ваш выбор: ");
    string choice = Console.ReadLine();

    if (animal == "Кошка") {
        switch (choice) {
            case "1":
                product = "Кошачий корм";
                price = 800;
                break;
            case "2":
                product = "Кошачий лоток";
                price = 1200;
                break;
            case "3":
                product = "Игрушка для кошек";
                price = 300;
                break;
            default:
                Console.WriteLine("Такого товара нет, попробуйте ещё раз");
                break;
        }
    } else {
        switch (choice) {
            case "1":
                product = "Собачий корм";
                price = 950;
                break;
            case "2":
                product = "Поводок для собак";
                price = 700;
                break;
            case "3":
                product = "Игрушка для собак";
                price = 400;
                break;
            default:
                Console.WriteLine("Такого товара нет, попробуйте ещё раз");
                break;
        }
    }
}

string cardAnswer = "";
int discount = 0;
while (cardAnswer != "Да" && cardAnswer != "Нет") {
    Console.WriteLine();
    Console.Write("У вас есть скидочная карта? (Да/Нет): ");
    cardAnswer = Console.ReadLine();

    switch (cardAnswer) {
        case "Да":
            discount = price * 5 / 100;
            Console.WriteLine($"Скидка 5%");
            break;
        case "Нет":
            Console.WriteLine("Скидки не будет.");
            break;
        default:
            Console.WriteLine("Напишите Да или Нет.");
            break;
    }
}

int finalPrice = price - discount;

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

if (answer == "Да") {
    Console.WriteLine();
    Console.WriteLine("========================================");
    Console.WriteLine("       ЗООМАГАЗИН «Четыре лапы»");
    Console.WriteLine($"Дата и время: {DateTime.Now:dd.MM.yyyy HH:mm}");
    Console.WriteLine($"Покупатель:   {name}");
    Console.WriteLine($"Питомец:      {animal}");
    Console.WriteLine($"Скидочная карта: {cardAnswer}");
    Console.WriteLine($"Товар:        {product}");
    Console.WriteLine($"Цена:         {price} руб.");
    Console.WriteLine($"Скидка по скидочной карте:    -{discount} руб.");
    Console.WriteLine($"ИТОГО:        {finalPrice} руб.");
    Console.WriteLine("========================================");
    Console.WriteLine(" Спасибо за покупку, приходите ещё!");
    Console.WriteLine("========================================");
} else {
    Console.WriteLine("Заказ отменён. Всего доброго.");
}


