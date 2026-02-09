using Microsoft.EntityFrameworkCore;
using BookShopRe1zz.Entities;
using BookShopRe1zz.Data;
using System.Runtime.InteropServices;

using var context = new BookContext();
context.Database.EnsureCreated();

while (true)
{
    Console.WriteLine(@"
      Добро Пожаловать!
      Пройдите Регистрацию чтобы начать:
      1. Register
      2. Sign In
      0. Leave
    ");

    var intro = Console.ReadLine();

    switch (intro)
    {
        case "1":
            if (Start()) ShowMainMenu();
            break;
        case "2":
        if (ComeBack()) ShowMainMenu();
            break;
        case "0":
            return 0;
    }



}



bool Start()
{
    Console.WriteLine("Enter the name:");
    string name = Console.ReadLine();
    Console.WriteLine("Create Password(Don't forget):");
    string password = Console.ReadLine();

    var user = new User { Name = name, Password = password };
    context.Users.Add(user);
    context.SaveChanges();

    Console.WriteLine("Поздравляю вы прошли Регистрацию!");
    return true;

}

bool ComeBack()
{
    Console.WriteLine("Enter the name:");
    string name = Console.ReadLine();
    Console.WriteLine("Create Password:");
    string password = Console.ReadLine();

    var user = context.Users.FirstOrDefault(r => r.Name == name && r.Password == password);
    if (user == null)
    {
        Console.WriteLine("Password or Name was WRONG, try again");
        return false;
    }

    else
    {
        Console.WriteLine("Поздравляю вы прошли Регистрацию!");
        return true;
    }


}

void ShowMainMenu()
{
    while (true) {
        Console.WriteLine(@"
      1. Добавить Книгу
      2. Удалить Книгу
      3. Редактировать Параметры 
      4. Продать Книгу
      5. Списать Книгу
      6. Доступные Акций
      7. Сохранить Книгу
      8. ТОП книги
      9. Искать 
      10. Показать Список Книг
      0. Выйти 
      ");

        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1": AddBooks(); break;
            case "2": DeleteBooks(); break;
            //case "3": ChangeBookAspects(); break;
            //case "4": Trade(); break;
            //case "5": BustBooks(); break;
            //case "6": Businesses(); break;
            //case "7": Save(); break;
            //case "8": Bests(); break;
            //case "9": FindBook(); break;
            case "10": CheckBooks(); break;
                //case "0": return;
                default: Console.WriteLine("Неверный выбор"); break;
        }
    }

}

void AddBooks()
{
    Console.WriteLine("Название книги:");
    string title = Console.ReadLine();
    Console.WriteLine("Введите Жанр:");
    string genre = Console.ReadLine();
    Console.WriteLine("Введите Автора:");
    string author = Console.ReadLine();
    Console.WriteLine("Издатель:");
    string producers = Console.ReadLine();
    Console.WriteLine("Количество Страниц:");
    int pages = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Себестоимость:");
    decimal selfPrice = decimal.Parse(Console.ReadLine());

    var book = new Book { Title = title, Genre = genre, Author = author, Producers = producers, Page = pages, CostPrice = selfPrice };
    context.Books.Add(book);
    context.SaveChanges();
    Console.WriteLine("Вы успешно добавили книгу");
}

void CheckBooks()
{
    Console.WriteLine("Список всех КНИГ:");

    var books = context.Books.ToList();

    if (books.Count == 0)
    {
        Console.WriteLine("Список Пуст, нужно добавить книгу!");
    }

    else
    {
        foreach (var book in books) {
            Console.WriteLine(@$"
             {book.Id}
             Название: {book.Title} 
             Жанр: {book.Genre}
             Автор: {book.Author}
             Год: {book.Year}
             Изготовитель: {book.Producers}
             Кол-во страниц: {book.Page}
             Часть: {book.PreviousBook}
              ");
       }
    }
}

void DeleteBooks()
{
    CheckBooks();
    Console.WriteLine("Выберите айди для Удаления:");
    if (!int.TryParse(Console.ReadLine(), out int bookId)) ;

    var book2 = context.Books.Find(bookId);
    if(book2 == null)
    {
        Console.WriteLine("Такой ID не существует!");
        return;
    }

    context.Books.Remove(book2);
    context.SaveChanges();

    Console.WriteLine("Вы успешно Удалили книгу!");

}