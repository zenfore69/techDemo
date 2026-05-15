using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using techDemo.Model;

namespace techDemo.Pages
{
    public partial class AddEditOrderPage : Page
    {
        private СоставЗаказа _currentOrderItem;
        private bool isEditMode = false;

        public AddEditOrderPage(СоставЗаказа orderItem)
        {
            InitializeComponent();
            _currentOrderItem = orderItem ?? new СоставЗаказа();

            if (orderItem != null)
            {
                // -- РЕЖИМ РЕДАКТИРОВАНИЯ --
                isEditMode = true;

                TxtOrderNumber.Text = _currentOrderItem.Заказы.Номер_заказа.ToString();

                // Чтобы показать Артикул, тянем его из связанной таблицы Товары
                TxtArticle.Text = _currentOrderItem.Товары?.Артикул;

                TxtQuantity.Text = _currentOrderItem.Количество.ToString();
                CmbStatus.Text = _currentOrderItem.Заказы.Статус_заказа;
                TxtPickupCode.Text = _currentOrderItem.Заказы.Код_Пункт_Выдачи.ToString();

                // Форматируем даты в строки
                TxtOrderDate.Text = _currentOrderItem.Заказы.Дата_заказа?.ToString("dd.MM.yyyy");
                TxtDeliveryDate.Text = _currentOrderItem.Заказы.Дата_доставки?.ToString("dd.MM.yyyy");

                TxtReceiveCode.Text = _currentOrderItem.Заказы.Код_для_получения.ToString();
            }
            else
            {
                // -- РЕЖИМ ДОБАВЛЕНИЯ --
                using (var db = new techDemoEntities())
                {
                    // Генерируем номер заказа (+1 к максимальному)
                    int maxOrderNum = db.Заказы.Any() ? db.Заказы.Max(z => z.Номер_заказа) ?? 0 : 0;
                    TxtOrderNumber.Text = (maxOrderNum + 1).ToString();

                    TxtOrderDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
                    TxtReceiveCode.Text = "123";
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new techDemoEntities())
            {
                // 1. ПРОСТЫЕ ПРОВЕРКИ ТИПОВ ДАННЫХ ИЗ ТВОЕЙ БД
                if (!byte.TryParse(TxtQuantity.Text, out byte qty) || qty <= 0)
                {
                    MessageBox.Show("Количество должно быть числом (от 1 до 255)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(TxtPickupCode.Text, out int pickupId))
                {
                    MessageBox.Show("Код пункта выдачи должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!short.TryParse(TxtReceiveCode.Text, out short receiveCode))
                {
                    MessageBox.Show("Код получения должен быть небольшим числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime.TryParse(TxtOrderDate.Text, out DateTime orderDate);
                DateTime.TryParse(TxtDeliveryDate.Text, out DateTime deliveryDate);

                // 2. ИЩЕМ ТОВАР ПО АРТИКУЛУ (т.к. в СоставЗаказа нужен числовой КодТовар)
                string article = TxtArticle.Text;
                var foundProduct = db.Товары.FirstOrDefault(p => p.Артикул == article);
                if (foundProduct == null)
                {
                    MessageBox.Show("Товар с таким артикулом не найден в базе!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 3. СОХРАНЯЕМ САМ ЗАКАЗ (ТАБЛИЦА: Заказы)
                Заказы orderToSave;
                if (isEditMode)
                {
                    orderToSave = db.Заказы.First(z => z.Код == _currentOrderItem.Заказы.Код);
                }
                else
                {
                    orderToSave = new Заказы();
                    int maxOrderCode = db.Заказы.Any() ? db.Заказы.Max(z => z.Код) : 0;
                    orderToSave.Код = maxOrderCode + 1; // Первичный ключ
                    orderToSave.Номер_заказа = (byte)int.Parse(TxtOrderNumber.Text); // Номер (byte)
                    orderToSave.Код_Пользователя = 1; // Админ по умолчанию
                    db.Заказы.Add(orderToSave);
                }

                // Заполняем поля Заказа
                orderToSave.Статус_заказа = CmbStatus.Text;
                orderToSave.Код_Пункт_Выдачи = pickupId;
                orderToSave.Код_для_получения = receiveCode;
                orderToSave.Дата_заказа = orderDate;
                orderToSave.Дата_доставки = deliveryDate;

                // 4. СОХРАНЯЕМ СОСТАВ ЗАКАЗА (ТАБЛИЦА: СоставЗаказа)
                СоставЗаказа itemToSave;
                if (isEditMode)
                {
                    itemToSave = db.СоставЗаказа.First(s => s.Код == _currentOrderItem.Код);
                }
                else
                {
                    itemToSave = new СоставЗаказа();
                    int maxSostavCode = db.СоставЗаказа.Any() ? db.СоставЗаказа.Max(s => s.Код) : 0;
                    itemToSave.Код = maxSostavCode + 1;
                    itemToSave.КодЗаказ = orderToSave.Код; // Связываем с Заказом
                    db.СоставЗаказа.Add(itemToSave);
                }

                // Заполняем поля Состава (подставляем найденный КодТовар и Количество)
                itemToSave.КодТовар = foundProduct.Код;
                itemToSave.Количество = qty;

                // 5. ФИНАЛ: СОХРАНЯЕМ ВСЁ
                db.SaveChanges();
                MessageBox.Show("Заказ успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.GoBack();
            }
        }
    }
}