using System;
using System.Collections;

namespace Laba13.Houses
{
    public class Creator
    {
        private static Hashtable _houses = new Hashtable();
        private Creator() { }

        #region Создать здание (перегрузка)
        public static House CreateBuild()
        {
            return AddBuild(new House());
        }

        public static House CreateBuild(int height, byte floors, int flats, byte entrances)
        {
            return AddBuild(new House(height, floors, flats, entrances));
        }
        #endregion
        #region Добавить здание в таблицу 
        /// <summary>
        /// Кладет здание в хеш-таблицу
        /// </summary>
        private static House AddBuild(House house)
        {
            _houses.Add(house.BuildNumber, house);
            return house;
        }
        #endregion
        #region Удалить здание из таблицы
        public static void RemoveBuild(int buildNumber)
        {
            if (_houses.ContainsKey(buildNumber))
            {
                _houses.Remove(buildNumber);
                Console.WriteLine($"Здание {buildNumber} успешно снесено!");
            }
            else
            {
                Console.WriteLine($"Здание {buildNumber} не найдено!");
            }
        }
        #endregion
        #region Вывести все здания
        public static void PrintAll()
        {
            Console.WriteLine("Список всех зданий (на данный момент):");
            foreach (DictionaryEntry item in _houses)
            {
                ((House)item.Value!).PrintInfo();
            }
            Console.WriteLine();
        }
        #endregion

    }
}
