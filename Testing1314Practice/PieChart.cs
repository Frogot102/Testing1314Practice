using System;
using System.Linq;

namespace Testing1314Practice
{
    /// <summary>
    /// Класс "Круговая диаграмма"
    /// </summary>
    public class PieChart
    {
        // Поля класса
        private int numberOfElements;
        private double[] data;

        // Свойства для доступа к полям
        public int NumberOfElements
        {
            get { return numberOfElements; }
        }

        public double[] Data
        {
            get { return data; }
        }

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public PieChart()
        {
            this.numberOfElements = 0;
            this.data = new double[0];
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="data">Массив данных для построения диаграммы</param>
        public PieChart(double[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data), "Массив данных не может быть null");
            }

            this.data = data.ToArray(); // Создаем копию массива
            this.numberOfElements = data.Length;
        }

        /// <summary>
        /// Установить данные
        /// </summary>
        /// <param name="data">Массив данных</param>
        public void SetData(double[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data), "Массив данных не может быть null");
            }

            this.data = data.ToArray();
            this.numberOfElements = data.Length;
        }

        /// <summary>
        /// Метод 1: Определить наибольшее значение в массиве
        /// </summary>
        /// <returns>Наибольшее значение</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если массив пуст</exception>
        public double GetMaxValue()
        {
            if (numberOfElements == 0)
            {
                throw new InvalidOperationException("Невозможно определить максимальное значение: массив пуст");
            }

            double max = data[0];
            for (int i = 1; i < numberOfElements; i++)
            {
                if (data[i] > max)
                {
                    max = data[i];
                }
            }
            return max;
        }

        /// <summary>
        /// Метод 2: Определить наименьшее значение в массиве
        /// </summary>
        /// <returns>Наименьшее значение</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если массив пуст</exception>
        public double GetMinValue()
        {
            if (numberOfElements == 0)
            {
                throw new InvalidOperationException("Невозможно определить минимальное значение: массив пуст");
            }

            double min = data[0];
            for (int i = 1; i < numberOfElements; i++)
            {
                if (data[i] < min)
                {
                    min = data[i];
                }
            }
            return min;
        }

        /// <summary>
        /// Метод 3: Составить массив процентов, которые составляет каждый элемент
        /// </summary>
        /// <returns>Массив процентов (сумма = 100%)</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если массив пуст или сумма равна 0</exception>
        public double[] GetPercentages()
        {
            if (numberOfElements == 0)
            {
                throw new InvalidOperationException("Невозможно вычислить проценты: массив пуст");
            }

            // Вычисляем сумму всех элементов
            double sum = 0;
            for (int i = 0; i < numberOfElements; i++)
            {
                sum += data[i];
            }

            if (sum == 0)
            {
                throw new InvalidOperationException("Невозможно вычислить проценты: сумма элементов равна 0");
            }

            // Вычисляем проценты
            double[] percentages = new double[numberOfElements];
            for (int i = 0; i < numberOfElements; i++)
            {
                percentages[i] = (data[i] / sum) * 100.0;
            }

            return percentages;
        }

        /// <summary>
        /// Получить сумму всех элементов
        /// </summary>
        /// <returns>Сумма</returns>
        public double GetSum()
        {
            double sum = 0;
            for (int i = 0; i < numberOfElements; i++)
            {
                sum += data[i];
            }
            return sum;
        }

        /// <summary>
        /// Переопределение ToString для удобного отображения
        /// </summary>
        public override string ToString()
        {
            return $"PieChart: Elements={numberOfElements}, Data=[{string.Join(", ", data)}]";
        }
    }
}