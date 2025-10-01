using System;
using System.Collections.Generic; // Для List
using System.Linq; // Для Sum, Any
namespace shoping
{
    // Простой класс Заказа
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; } // Идентификатор клиента
        public List<OrderItem> Items { get; set; } = new List<OrderItem>(); // Список  позиций в заказе
    public decimal TotalAmount { get; set; } // Общая сумма заказа
        public bool IsProcessed { get; set; } // Статус обработки
    }
    // Простой класс Позиции Заказа
    public class OrderItem
    {
        public int ProductId { get; set; } // Идентификатор товара
        public int Quantity { get; set; } // Количество
        public decimal UnitPrice { get; set; } // Цена за единицу
                                               // Вычисляемая сумма строки
        public decimal LineTotal => Quantity * UnitPrice;
    }
    // Класс для валидации заказа - основной объект анализа и тестирования
    public class OrderValidator
    {
        // Примеры жестко заданных данных - в реальном приложении может быть сервис
        private List<int> validCustomerIds = new List<int> { 101, 105, 203 };
        private decimal MaxOrderTotal = 10000.0M; // Максимально допустимая сумма заказа
        /// <summary>
        /// Выполняет базовую валидацию заказа.
        /// </summary>
        /// <param name="order">Объект заказа для валидации.</param>
        /// <returns>True, если заказ валиден; False в противном случае.</returns>
        public bool IsOrderValid(Order order)
        {
            // --- Потенциальные точки для статического анализа ---
            // Локальная переменная, которая может быть помечена анализатором как  нечитаемая / неиспользуемая
        string validationStatusMessage = "Validation started";
            // Проверка на null - критично
            if (order == null)
            {
                // LogError("ERROR: Order object is null."); // Предполагаем наличие метода логирования
            return false; // Заказ не валиден
            }
            // Проверка CustomerId
            if (!validCustomerIds.Contains(order.CustomerId)) // Использование списка
            {
                // LogWarning($"WARN: Invalid CustomerId: {order.CustomerId}");
                return false; // Невалидный клиент
            }
            // Проверка списка позиций
            if (order.Items == null || order.Items.Count == 0) // Проверка на null и  пустоту
        {
                // LogWarning("WARN: Order must contain items.");
                return false; // Заказ без позиций не валиден
            }
            // --- Логика с ветвлениями для анализа покрытия кода ---
            // Проверка каждой позиции в заказе
            foreach (var item in order.Items)
            {
                if (item.Quantity <= 0) // Ветвь 1: Невалидное количество
                {
                    // LogError($"ERROR: Invalid quantity ({item.Quantity}) for ProductId  { item.ProductId} ");
                return false; // Невалидная позиция -> невалидный заказ
                }
                if (item.UnitPrice < 0) // Ветвь 2: Отрицательная цена
                {
                    // LogError($"ERROR: Negative unit price ({item.UnitPrice}) for ProductId { item.ProductId} ");
                return false; // Невалидная позиция -> невалидный заказ
                }
                // Проверка на слишком большое количество одной позиции (бизнес-правило)
                if (item.Quantity > 100) // Ветвь 3: Слишком большое количество
                {
                    // LogWarning($"WARN: Suspiciously high quantity ({item.Quantity}) for ProductId { item.ProductId} ");
                // Это может быть только предупреждение или делать заказ невалидным в зависимости от правил
                // return false; // Если считаем такой заказ невалидным
 }
            }
            // Проверка общей суммы заказа
            decimal calculatedTotal = order.Items.Sum(item => item.Quantity *
           item.UnitPrice); // Суммируем

            // Потенциальная точка для ошибки округления или несоответствия при сравнении
            if (calculatedTotal != order.TotalAmount) // Ветвь 4: Несоответствие суммы
            {
            // LogWarning($"WARN: Total amount mismatch for OrderId {order.OrderId}. Calculated: { calculatedTotal}, Provided: { order.TotalAmount}");
            // return false; // Если несоответствие делает заказ невалидным
 }
            // Проверка на превышение максимально допустимой суммы заказа
            if (order.TotalAmount > MaxOrderTotal) // Ветвь 5: Превышение лимита
            {
                // LogWarning($"WARN: Order total ({order.TotalAmount}) exceeds maximum allowed({ MaxOrderTotal}) for OrderId { order.OrderId} ");
            return false; // Превышение лимита -> заказ не валиден
            }
            // --- Еще одна потенциальная точка для статического анализа ---
            // Пример: Использование переменной, которая могла быть null в какой-то ветке
            List<string> potentialIssues = null; // Инициализация как null
                                                 // Умышленно оставлен потенциально опасный код для примера:
            if (potentialIssues.Count > 0) // <-- Здесь анализатор покажет предупреждение(CS8602)
            {
                // LogInfo("INFO: Found potential issues.");
            }
            // Если дошли сюда, все базовые проверки пройдены
            // validationStatusMessage = "Validation successful"; // Если бы переменная использовалась
            // LogInfo($"INFO: Order {order.OrderId} validation finished."); //Предполагаем наличие метода логирования
            return true; // Ветвь 6: Заказ валиден по всем пройденным проверкам
        }
        // Предполагаем наличие простых методов логирования или просим студента их удалить/закомментировать
        private void LogInfo(string message) { /* Console.WriteLine(message); */ }
        private void LogWarning(string message)
        { /* Console.WriteLine($"WARN:
{message}"); */
        }
        private void LogError(string message)
        { /* Console.WriteLine($"ERROR: {message}");
*/
        }
        // Метод для примера тестирования (простая проверка клиента)
        public bool CheckCustomerId(int customerId)
        {
            return validCustomerIds.Contains(customerId); // Простой метод для теста
        }
    }
    // Класс Program может быть минимальным
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Run tests from Test Explorer to analyze code quality and coverage.");
           
            Console.ReadKey();
        }
    }
}