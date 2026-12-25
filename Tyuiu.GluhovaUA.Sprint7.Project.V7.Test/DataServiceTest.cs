using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tyuiu.GluhovaUA.Sprint7.Project.V7.Lib
{
    public class HousingRecord_GUA
    {
        public int Entrance { get; set; }             // номер подъезда
        public int Apartment { get; set; }            // номер квартиры
        public double TotalArea { get; set; }         // общая площадь
        public double UsefulArea { get; set; }        // полезная площадь
        public int Rooms { get; set; }                // количество комнат
        public string TenantName { get; set; }        // фамилия квартиросъёмщика
        public string RegistrationDate { get; set; }  // дата прописки
        public int FamilyMembers { get; set; }        // количество членов семьи
        public int Children { get; set; }             // количество детей
        public bool HasDebt { get; set; }             // есть ли задолженность
        public string Note { get; set; }              // примечание
    }

    public class DataService_GUA
    {
        // === Чтение из CSV ===
        public List<HousingRecord_GUA> LoadFromCsv(string path)
        {
            var result = new List<HousingRecord_GUA>();
            if (!File.Exists(path)) return result;

            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var p = lines[i].Split(';');
                if (p.Length < 11) continue;

                result.Add(new HousingRecord_GUA
                {
                    Entrance = int.Parse(p[0]),
                    Apartment = int.Parse(p[1]),
                    TotalArea = double.Parse(p[2]),
                    UsefulArea = double.Parse(p[3]),
                    Rooms = int.Parse(p[4]),
                    TenantName = p[5],
                    RegistrationDate = p[6],
                    FamilyMembers = int.Parse(p[7]),
                    Children = int.Parse(p[8]),
                    HasDebt = p[9].Trim().ToLower() == "да" || p[9].Trim() == "true",
                    Note = p[10]
                });
            }
            return result;
        }

        // === Сохранение в CSV ===
        public void SaveToCsv(string path, List<HousingRecord_GUA> records)
        {
            var lines = new List<string>
            {
                "Подъезд;Квартира;ОбщаяПлощадь;ПолезнаяПлощадь;Комнаты;Фамилия;ДатаПрописки;ЧленыСемьи;Дети;Задолженность;Примечание"
            };

            foreach (var r in records)
            {
                lines.Add($"{r.Entrance};{r.Apartment};{r.TotalArea};{r.UsefulArea};{r.Rooms};{r.TenantName};{r.RegistrationDate};{r.FamilyMembers};{r.Children};{(r.HasDebt ? "Да" : "Нет")};{r.Note}");
            }
            File.WriteAllLines(path, lines);
        }

        // === Статистика ===
        public int GetCount(List<HousingRecord_GUA> records) => records.Count;

        public double GetSumTotalArea(List<HousingRecord_GUA> records)
            => records.Sum(r => r.TotalArea);

        public double GetAverageTotalArea(List<HousingRecord_GUA> records)
            => records.Count == 0 ? 0 : records.Average(r => r.TotalArea);

        public double GetMinTotalArea(List<HousingRecord_GUA> records)
            => records.Count == 0 ? 0 : records.Min(r => r.TotalArea);

        public double GetMaxTotalArea(List<HousingRecord_GUA> records)
            => records.Count == 0 ? 0 : records.Max(r => r.TotalArea);

        // === Сумма по должникам (для примера) ===
        public double GetSumDebt(List<HousingRecord_GUA> records)
            => records.Where(r => r.HasDebt).Sum(r => r.TotalArea);

        // === Поиск и фильтрация ===
        public List<HousingRecord_GUA> FilterByTenant(List<HousingRecord_GUA> records, string query)
            => records.Where(r => r.TenantName.ToLower().Contains(query.ToLower())).ToList(); public List<HousingRecord_GUA> FilterWithDebt(List<HousingRecord_GUA> records)
            => records.Where(r => r.HasDebt).ToList();

        // === Сортировка ===
        public List<HousingRecord_GUA> SortByArea(List<HousingRecord_GUA> records, bool ascending = true)
            => ascending ? records.OrderBy(r => r.TotalArea).ToList()
                         : records.OrderByDescending(r => r.TotalArea).ToList();
    }
}
