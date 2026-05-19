using System;
using System.Collections.Generic;
using System.Linq;
using LABCS2.Models;
using LABCS2.Services;

namespace LABCS2 {
    class Program {
        static void Main(string[] args) {
            Library<Media> library = new Library<Media>();
            FillDefaultData(library);

            while (true) {
                Console.Clear();
                Console.Write($"Универсальная библиотека\n" +
                              $"1. Показать все медиа-ресурсы\n" +
                              $"2. Выдать медиа читателю\n" +
                              $"3. Вернуть медиа в библиотеку\n" +
                              $"4. Найти книги, выпущенные после года (LINQ)\n" +
                              $"5. Показать фильмы по длительности (LINQ)\n" +
                              $"6. Список всех выданных ресурсов (LINQ)\n" +
                              $"7. Добавить новую книгу\n" +
                              $"8. Экспорт данных в CSV-файл\n" +
                              $"0. Выход\n" +
                              $"Выберите действие: ");

                string? choice = Console.ReadLine();
                try {
                    switch (choice) {
                        case "1":
                            library.PrintAll();
                            break;
                        case "2":
                            Console.Write("Введите название для выдачи: ");
                            library.IssueMedia(Console.ReadLine() ?? "");
                            Console.Write("Успешно выдано!\n");
                            break;
                        case "3":
                            Console.Write("Введите название для возврата: ");
                            library.ReturnMedia(Console.ReadLine() ?? "");
                            Console.Write("Успешно возвращено!\n");
                            break;
                        case "4":
                            Console.Write("Введите год: ");
                            if (int.TryParse(Console.ReadLine(), out int year))
                            {
                                var books = library.FilterByYear(year).OfType<Book>();
                                PrintCustomList(books);
                            }
                            else Console.Write("Некорректный ввод года.\n");
                            break;
                        case "5":
                            PrintCustomList(library.GetSortedMovies());
                            break;
                        case "6":
                            PrintCustomList(library.GetAllUnavailable());
                            break;
                        case "7":
                            AddNewBook(library);
                            break;
                        case "8":
                            library.ExportToCsv("library_export.csv");
                            break;
                        case "0":
                            return;
                        default:
                            Console.Write("Неверный пункт меню.\n");
                            break;
                    }
                }
                catch (Exception ex) {
                    Console.Write($"\n[ПЕРЕХВАЧЕНО ИСКЛЮЧЕНИЕ] {ex.Message}\n");
                }

                Console.Write("\nНажмите любую клавишу для продолжения...\n");
                Console.ReadKey();
            }
        }

        private static void PrintCustomList<T>(IEnumerable<T> list) where T : Media {
            if (!list.Any()) {
                Console.Write("Список пуст.\n");
                return;
            }
            foreach (var m in list) {
                Console.Write($"- [{m.GetType().Name}] {m.Title} ({m.YearPublished} г.), Автор: {m.Author}\n");
            }
        }

        private static void AddNewBook(Library<Media> library) {
            Console.Write("Введите название книги: ");
            string title = Console.ReadLine() ?? "";
            Console.Write("Введите автора: ");
            string author = Console.ReadLine() ?? "";
            Console.Write("Введите год публикации: ");
            int.TryParse(Console.ReadLine(), out int year);
            Console.Write("Введите количество страниц: ");
            int.TryParse(Console.ReadLine(), out int pages);
            Console.Write("Введите жанр: ");
            string genre = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(title)) {
                throw new ArgumentException("Название книги не может быть пустым.");
            }

            library.Add(new Book {
                Title = title,
                Author = author,
                YearPublished = year,
                PageCount = pages,
                Genre = genre
            });
            Console.Write("Книга успешно добавлена!\n");
        }

        private static void FillDefaultData(Library<Media> library) {
            library.Add(new Book { Title = "1984", Author = "Джордж Оруэлл", YearPublished = 1949, PageCount = 328, Genre = "Антиутопия" });
            library.Add(new Book { Title = "Властелин Колец", Author = "Дж. Р. Р. Толкин", YearPublished = 1954, PageCount = 1200, Genre = "Фэнтези" });
            library.Add(new Movie { Title = "Интерстеллар", Author = "Кристофер Нолан", YearPublished = 2014, Duration = 169, Director = "Кристофер Нолан" });
            library.Add(new Movie { Title = "Начало", Author = "Кристофер Нолан", YearPublished = 2010, Duration = 148, Director = "Кристофер Нолан" });
            library.Add(new MusicAlbum { Title = "The Dark Side of the Moon", Author = "Pink Floyd", YearPublished = 1973, Artist = "Pink Floyd", TrackCount = 10 });

            library.IssueMedia("1984");
        }
    }
}