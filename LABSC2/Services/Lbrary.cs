using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using LABCS2.Interfaces;
using LABCS2.Models;

namespace LABCS2.Services {
    public class Library<T> : IMediaManager<T> where T : Media {
        private readonly List<T> _mediaList = new List<T>();
        private readonly Dictionary<string, T> _mediaDictionary = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);

        public void Add(T item) {
            if (_mediaDictionary.ContainsKey(item.Title)) {
                throw new InvalidOperationException($"Ошибка: Элемент с названием '{item.Title}' уже существует в библиотеке.");
            }
            _mediaList.Add(item);
            _mediaDictionary.Add(item.Title, item);
        }

        public bool Remove(string title) {
            if (!_mediaDictionary.TryGetValue(title, out T item)) {
                throw new KeyNotFoundException($"Ошибка: Элемент с названием '{title}' не найден для удаления.");
            }
            _mediaList.Remove(item);
            return _mediaDictionary.Remove(title);
        }

        public T FindByTitle(string title) {
            if (!_mediaDictionary.TryGetValue(title, out T item)) {
                throw new KeyNotFoundException($"Ошибка: Элемент с названием '{title}' не найден в коллекции.");
            }
            return item;
        }

        public IEnumerable<T> FilterByYear(int year) {
            return _mediaList.Where(m => m.YearPublished > year);
        }

        public IEnumerable<T> GetAllAvailable() {
            return _mediaList.Where(m => m.IsAvailable);
        }

        public IEnumerable<Movie> GetSortedMovies() {
            return _mediaList.OfType<Movie>().OrderBy(m => m.Duration);
        }

        public IEnumerable<T> GetAllUnavailable() {
            return _mediaList.Where(m => !m.IsAvailable);
        }

        public void IssueMedia(string title) {
            T item = FindByTitle(title);
            if (!item.IsAvailable) {
                throw new InvalidOperationException($"Ошибка: Медиа-ресурс '{title}' уже выдан.");
            }
            item.IsAvailable = false;
        }

        public void ReturnMedia(string title) {
            T item = FindByTitle(title);
            if (item.IsAvailable) {
                throw new InvalidOperationException($"Ошибка: Медиа-ресурс '{title}' уже находится в библиотеке.");
            }
            item.IsAvailable = true;
        }

        public void PrintAll() {
            if (!_mediaList.Any()) {
                Console.Write("Библиотека пуста.\n");
                return;
            }
            Console.Write($"\n{"Тип",-12} | {"Название",-25} | {"Автор/Режиссер",-20} | {"Год",-5} | {"Статус",-12} | Специфика\n" +
                          $"{new string('-', 90)}\n");

            foreach (var m in _mediaList) {
                string status = m.IsAvailable ? "Доступен" : "Выдан";
                string specific = m switch {
                    Book b => $"Стр: {b.PageCount}, Жанр: {b.Genre}",
                    Movie mo => $"Длительность: {mo.Duration} мин, Режиссер: {mo.Director}",
                    MusicAlbum ma => $"Исполнитель: {ma.Artist}, Треков: {ma.TrackCount}",
                    _ => ""
                };
                Console.Write($"{m.GetType().Name,-12} | {m.Title,-25} | {m.Author,-20} | {m.YearPublished,-5} | {status,-12} | {specific}\n");
            }
        }

        public void ExportToCsv(string filePath) {
            try {
                var lines = _mediaList.Select(m => m.ToCsvRow());
                File.WriteAllLines(filePath, lines);
                Console.Write($"Данные успешно экспортированы в файл: {filePath}\n");
            }
            catch (Exception ex) {
                throw new IOException($"Не удалось экспортировать данные в CSV: {ex.Message}", ex);
            }
        }
    }
}
