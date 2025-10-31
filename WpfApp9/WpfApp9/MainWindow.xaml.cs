using System;
using System.Data.SqlClient;
using System.Text;
using System.Windows;

namespace CoffeeShop
{
    public partial class MainWindow : Window
    {
        private SqlConnection connection;
        private string connString = @"Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AppendResults(string text)
        {
            ResultsTextBox.Text += text + Environment.NewLine + Environment.NewLine;
        }

        private void ClearResults()
        {
            ResultsTextBox.Text = string.Empty;
        }

        private void ExecuteQuery(string query, Action<SqlDataReader> action)
        {
            if (connection?.State != System.Data.ConnectionState.Open)
            {
                AppendResults("Нет подключения к базе данных!");
                return;
            }

            try
            {
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    action(reader);
                }
            }
            catch (Exception ex)
            {
                AppendResults($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        // Базовые методы из консольного приложения
        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                connection = new SqlConnection(connString);
                connection.Open();
                ConnectionStatus.Text = "Подключено";
                ConnectionStatus.Foreground = System.Windows.Media.Brushes.Green;
                AppendResults("Успешно подключено к базе данных!");
            }
            catch (Exception ex)
            {
                AppendResults($"Ошибка подключения: {ex.Message}");
            }
        }

        private void Disconnect_Click(object sender, RoutedEventArgs e)
        {
            connection?.Close();
            ConnectionStatus.Text = "Не подключено";
            ConnectionStatus.Foreground = System.Windows.Media.Brushes.Red;
            AppendResults("Отключено от базы данных!");
        }

        private void ShowAllCoffee_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ВСЯ ИНФОРМАЦИЯ О КОФЕ ===");
            ExecuteQuery("SELECT * FROM Coffee", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Type"]} | {reader["Grams"]}г | {reader["Cost"]}р");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowNames_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== НАЗВАНИЯ СОРТОВ ===");
            ExecuteQuery("SELECT Name FROM Coffee", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine(reader["Name"].ToString());
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowArabica_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== АРАБИКА ===");
            ShowByType("арабика");
        }

        private void ShowRobusta_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== РОБУСТА ===");
            ShowByType("робуста");
        }

        private void ShowBlends_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== КУПАЖИ/БЛЕНДЫ ===");
            ShowByType("купаж/бленд");
        }

        private void ShowByType(string type)
        {
            ExecuteQuery($"SELECT * FROM Coffee WHERE Type = '{type}'", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} - {reader["Grams"]}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowLowStock_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== КОФЕ МЕНЬШЕ 200Г ===");
            ExecuteQuery("SELECT Name FROM Coffee WHERE Grams <= 200", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine(reader["Name"].ToString());
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowStats_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== СТАТИСТИКА ===");

            if (connection?.State != System.Data.ConnectionState.Open)
            {
                AppendResults("Нет подключения!");
                return;
            }

            try
            {
                var result = new StringBuilder();

                // Минимальная стоимость
                var cmd = new SqlCommand("SELECT MIN(Cost) FROM Coffee", connection);
                result.AppendLine($"Мин. стоимость: {cmd.ExecuteScalar()}р");

                // Максимальная стоимость
                cmd.CommandText = "SELECT MAX(Cost) FROM Coffee";
                result.AppendLine($"Макс. стоимость: {cmd.ExecuteScalar()}р");

                // Средняя стоимость
                cmd.CommandText = "SELECT AVG(Cost) FROM Coffee";
                result.AppendLine($"Сред. стоимость: {cmd.ExecuteScalar():F2}р");

                // Количество по типам
                cmd.CommandText = "SELECT Type, COUNT(*) FROM Coffee GROUP BY Type";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.AppendLine($"{reader[0]}: {reader[1]} шт");
                    }
                }

                AppendResults(result.ToString());
            }
            catch (Exception ex)
            {
                AppendResults($"Ошибка: {ex.Message}");
            }
        }

        // Задание 1: CRUD операции
        private void AddCoffee_Click(object sender, RoutedEventArgs e)
        {
            // Реализация диалога добавления
            AppendResults("Функция добавления кофе...");
            // Здесь будет диалоговое окно для ввода данных
        }

        private void EditCoffee_Click(object sender, RoutedEventArgs e)
        {
            AppendResults("Функция редактирования кофе...");
            // Здесь будет диалоговое окно для редактирования
        }

        private void DeleteCoffee_Click(object sender, RoutedEventArgs e)
        {
            AppendResults("Функция удаления кофе...");
            // Здесь будет диалоговое окно для удаления
        }

        // Задание 2: Фильтрация
        private void ShowWithCherry_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== КОФЕ С УПОМИНАНИЕМ ВИШНИ ===");
            ExecuteQuery("SELECT * FROM Coffee WHERE Description LIKE '%вишн%'", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Type"]}");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowByCostRange_Click(object sender, RoutedEventArgs e)
        {
            // Реализация диалога ввода диапазона
            AppendResults("Фильтр по себестоимости...");
        }

        private void ShowByGramsRange_Click(object sender, RoutedEventArgs e)
        {
            // Реализация диалога ввода диапазона
            AppendResults("Фильтр по количеству грамм...");
        }

        private void ShowByCountries_Click(object sender, RoutedEventArgs e)
        {
            // Реализация выбора стран
            AppendResults("Фильтр по странам...");
        }

        // Задание 3: Аналитика
        private void ShowCountriesStats_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== СОРТА ПО СТРАНАМ ===");
            ExecuteQuery("SELECT Country, COUNT(*) as VarietyCount FROM Coffee GROUP BY Country", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Country"]}: {reader["VarietyCount"]} сортов");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowAvgGramsByCountry_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== СРЕДНИЙ ВЕС ПО СТРАНАМ ===");
            ExecuteQuery("SELECT Country, AVG(Grams) as AvgGrams FROM Coffee GROUP BY Country", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Country"]}: {reader["AvgGrams"]:F0}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3CheapByCountry_Click(object sender, RoutedEventArgs e)
        {
            // Реализация выбора страны
            AppendResults("Топ-3 дешевых по стране...");
        }

        private void ShowTop3ExpensiveByCountry_Click(object sender, RoutedEventArgs e)
        {
            // Реализация выбора страны
            AppendResults("Топ-3 дорогих по стране...");
        }

        private void ShowTop3Cheap_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 САМЫХ ДЕШЕВЫХ ===");
            ExecuteQuery("SELECT TOP 3 * FROM Coffee ORDER BY Cost ASC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Cost"]}р");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3Expensive_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 САМЫХ ДОРОГИХ ===");
            ExecuteQuery("SELECT TOP 3 * FROM Coffee ORDER BY Cost DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Cost"]}р");
                }
                AppendResults(result.ToString());
            });
        }

        // Задание 4: Топы
        private void ShowTop3CountriesByVarieties_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 СТРАН ПО КОЛИЧЕСТВУ СОРТОВ ===");
            ExecuteQuery("SELECT TOP 3 Country, COUNT(*) as VarietyCount FROM Coffee GROUP BY Country ORDER BY VarietyCount DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Country"]}: {reader["VarietyCount"]} сортов");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3CountriesByGrams_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 СТРАН ПО КОЛИЧЕСТВУ ГРАММ ===");
            ExecuteQuery("SELECT TOP 3 Country, SUM(Grams) as TotalGrams FROM Coffee GROUP BY Country ORDER BY TotalGrams DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Country"]}: {reader["TotalGrams"]}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3Arabica_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 АРАБИКИ ПО КОЛИЧЕСТВУ ГРАММ ===");
            ExecuteQuery("SELECT TOP 3 * FROM Coffee WHERE Type = 'арабика' ORDER BY Grams DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Grams"]}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3Robusta_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 РОБУСТЫ ПО КОЛИЧЕСТВУ ГРАММ ===");
            ExecuteQuery("SELECT TOP 3 * FROM Coffee WHERE Type = 'робуста' ORDER BY Grams DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Grams"]}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3Blends_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 КУПАЖЕЙ ПО КОЛИЧЕСТВУ ГРАММ ===");
            ExecuteQuery("SELECT TOP 3 * FROM Coffee WHERE Type = 'купаж/бленд' ORDER BY Grams DESC", reader =>
            {
                var result = new StringBuilder();
                while (reader.Read())
                {
                    result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Grams"]}г");
                }
                AppendResults(result.ToString());
            });
        }

        private void ShowTop3ByEachType_Click(object sender, RoutedEventArgs e)
        {
            ClearResults();
            AppendResults("=== ТОП-3 ПО КАЖДОМУ ВИДУ ===");

            string[] types = { "арабика", "робуста", "купаж/бленд" };

            foreach (string type in types)
            {
                AppendResults($"--- {type.ToUpper()} ---");
                ExecuteQuery($"SELECT TOP 3 * FROM Coffee WHERE Type = '{type}' ORDER BY Grams DESC", reader =>
                {
                    var result = new StringBuilder();
                    while (reader.Read())
                    {
                        result.AppendLine($"{reader["Name"]} | {reader["Country"]} | {reader["Grams"]}г");
                    }
                    AppendResults(result.ToString());
                });
            }
        }
    }
}