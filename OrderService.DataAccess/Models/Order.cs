namespace OrderService.DataAccess.Models
{
    /// <summary>
    /// Модель для хранения информации о заказе.
    /// Используется в OrderService для управления заказами и их статусами оплаты.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Уникальный идентификатор заказа.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ФИО клиента. Поле обязательно для заполнения.
        /// Поле обязательно для заполнения.
        /// </summary>
        public required string FullName { get; set; }

        /// <summary>
        /// Email клиента. Поле обязательно для заполнения.
        /// Поле обязательно для заполнения.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Сумма заказа.
        /// Хранится в виде десятичного числа с высокой точностью.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Статус оплаты заказа.
        /// Возможные значения: "Pending" – в процессе оплаты, "Paid" – оплачен, "Cancelled" – отменён.
        /// Поле обязательно для заполнения.
        /// </summary>
        public required string PaymentStatus { get; set; }
    }
}
