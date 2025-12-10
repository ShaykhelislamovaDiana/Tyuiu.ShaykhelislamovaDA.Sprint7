using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.ShaykhelislamovaDA.Sprint7.Project.V12.Lib
{
    public class DataService
    {
        static string[] computers = new string[10] {"1HP ProDesk 400 G7 MT", "2Lenovo IdeaCentre 3 07ADA05", "3DELL Vostro 3681 SFF (3681-2673)", 
        "4ASUS ExpertCenter D5", "5HP M01 Mini-Tower", "6TopComp PG 71729704", "7HYPERPC LUMEN PRO", "8HP Pavilion Gaming 790-0001ur", 
        "9ASUS S500MC-5114000190", "10Apple Mac Studio M1 Ultra"};

        static string[] firma_izdotovitel = new string[10] { "HP", "Lenovo", "Dell", "ASUS", "HP", "TopComp", "HYPERPC", "HP", 
        "ASUS", "Apple" };

        static string[] processor_type = new string[10] { "Intel Core i5-10500", "AMD Ryzen 5 4600G", "Intel Core i5-10400", 
        "Intel Core i5-11400", "AMD Ryzen 5 3500", "Intel Core i5-10400F", "Intel Core i7-12700K", "Intel Core i5-10400F", 
        "Intel Core i5-11400", "Apple M1 Ultra" };

        static string[] takt_chastota = new string[10] { "3.10 ГГц / 4.50 ГГц", "3.70 ГГц / 4.20 ГГц", "2.90 ГГц / 4.30 ГГц", 
        "2.60 ГГц / 4.40 ГГц", "3.60 ГГц / 4.10 ГГц", "2.90 ГГц / 4.30 ГГц", "3.60 ГГц / 5.00 ГГц", "2.90 ГГц / 4.30 ГГц", 
        "2.60 ГГц / 4.40 ГГц", "Интегрированная архитектура, до 3.20 ГГц" };

        static string[] obem_OZU = new string[10] { "8 ГБ", "8 ГБ", "8 ГБ", "8 ГБ", "8 ГБ", "16 ГБ", "32 ГБ", "8 ГБ", "8 ГБ", "64 ГБ" };

        static string[] obem_hard_driveHDD = new string[10] { "1000 ГБ", "1000 ГБ", "1000 ГБ", "0 ГБ0", "0 ГБ",
        "1000 ГБ", "0 ГБ", "1000 ГБ", "1000 ГБ", "0 ГБ" };

        static string[] obem_hard_driveSSD = new string[10] { "256 ГБ", "256 ГБ", "256 ГБ","512 ГБ", "256 ГБ", 
        "512 ГБ", "512 ГБ", "256 ГБ", "512 ГБ", "1000 ГБ" };

        static string[] date_of_release = new string[10] { "2020", "2020–2021", "2020", "2021", "2020", "2021", "2022", "2020", 
        "2021", "2022" };

        static string[] name_firm_release = new string[10] { "DNS", "М.Видео", "Ситилинк", "Регард", "DNS", "DNS", "HYPERPC", "М.Видео", "Регард", "re:Store" };

        static string[] adress_firm_release = new string[10] { "Россия, г. Владивосток, пр-т 100-летия Владивостока, д. 155, корпус 3", 
        "Россия, г. Москва, ул. Красносельская Нижняя, д. 40/12, корп. 20", "Россия, г. Москва, Щелковское шоссе, д. 7, корп. 1", 
        "Россия, г. Москва, Филевский бульвар, д. 39", "Россия, г. Владивосток, пр-т 100-летия Владивостока, д. 155, корпус 3", 
        "Россия, г. Владивосток, пр-т 100-летия Владивостока, д. 155, корпус 3", "Россия, г. Москва, ул. Складочная, д. 1", 
        "Россия, г. Москва, ул. Красносельская Нижняя, д. 40/12, корп. 20", "Россия, г. Москва, Филевский бульвар, д. 39", 
        "Россия, г. Москва, ул. Причальный проезд, д. 2" };

        static string[] telephone_number_firm_release = new string[10] { "8(800)770-78-88", "8(800)600-77-75", "8(495)780-20-02", "8(800)250-41-58", 
        "8(800)770-78-88", "8(800)770-78-88", "8(800)775-82-35", "8(800)600-77-75", "8(800)250-41-58", "8(800)700-19-44" };

        static string[] primechanie = new string[10] { "Корпус Mini-Tower", "Базовая офисная/домашняя конфигурация", 
        "Корпус SFF (малый форм-фактор)", "Бизнес-серия, модульная конструкция", "Бюджетная домашняя серия", 
        "Игровая конфигурация, без встроенной графики", "Высокопроизводительная игровая/рабочая станция", "Игровой ПК начального уровня", 
        "Компактный корпус, мультимедийная серия", "Рабочая станция для профессиональных задач, без возможности апгрейда"};


        public double[] GetNumbersArrayForSort(string[] StringsArray)
        {
            double[] Numbers = new double[StringsArray.Length];

            // Регулярное выражение для поиска отриц. и положит. чисел с точкой и без
            string pattern = @"-?\d+(\.\d+)?";

            for (int i = 0; i < StringsArray.Length; i++)
            {
                MatchCollection matches = Regex.Matches(StringsArray[i], pattern);
                List<double> MatchNumbersList = new List<double>();

                foreach (Match match in matches)
                {
                    
                    if (double.TryParse(match.Value,
                        NumberStyles.Any,               //"принимай любые форматы чисел"
                        CultureInfo.InvariantCulture,   //"используй точку как десятичный разделитель, а не запятую"
                        out double number))
                    {
                        MatchNumbersList.Add(number);   //добавляю в список числа типа double
                    }
                }

                int count = MatchNumbersList.Count;     //количество чисел в списке
                if (count > 0)
                {
                    double middle = 0;
                    foreach (double n in MatchNumbersList)
                    {
                        middle += n;
                    }
                    middle /= count;                    //среднее арифметическое чисел в списке(т.е. в строке)
                    Numbers[i] = middle;
                }
                else
                {
                    Numbers[i] = 0;
                }
            }
            return Numbers;                             //метод позволяет находить максимальную или минимальную характеристику
                                                        //и сортировать характеристики по убыванию или возрастанию
        }

        public List<int[]> FindWord(string FindWord)
        {
            List<string[]> ListArrays = new List<string[]> { computers, firma_izdotovitel, processor_type, takt_chastota, obem_OZU, 
            obem_hard_driveHDD, obem_hard_driveSSD, date_of_release, name_firm_release, adress_firm_release, telephone_number_firm_release, primechanie };
            List<int[]> ListFindStr = new List<int[]>();
            for (int arrNumb = 0; arrNumb < ListArrays.Count; arrNumb++)
            {
                string[] array = ListArrays[arrNumb];
                for (int str = 0; str < ListArrays[arrNumb].Length; str++)
                {
                    int[] ArrayStringsNumbers = new int[2];
                    if (array[str].Contains(FindWord))
                    {
                        ArrayStringsNumbers[0] = str;
                        ArrayStringsNumbers[1] = arrNumb;
                        ListFindStr.Add(ArrayStringsNumbers);
                    }
                }
            }                  
            return ListFindStr;                         //Возвращает лист из массивов по 2 элемента в каждом: номер пк и номер характеристики
        }
    }
}
