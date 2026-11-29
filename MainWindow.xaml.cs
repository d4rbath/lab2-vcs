// <copyright file="MainWindow.xaml.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Controls;
    using IPPRPO_lab1.Logging;
    using IPPRPO_lab1.Models;
    using IPPRPO_lab1.Notifications;
    using Serilog;

    /// <summary>
    /// Главное окно системы отправки уведомлений.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            this.InitializeComponent();

            LoggingSetup.UiSink.Writer = this.AppendLogLine;
            Log.Debug("Главное окно загружено");
        }

        /// <summary>
        /// Выполняет рассылку по выбранным пользователем каналам.
        /// </summary>
        /// <param name="sender">Кнопка отправки.</param>
        /// <param name="e">Параметры события.</param>
        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = new User
                {
                    Name = this.TxtName.Text,
                    Email = this.TxtEmail.Text,
                    Phone = this.TxtPhone.Text,
                    TelegramHandle = this.TxtTelegram.Text,
                };

                var notifiers = this.CreateNotifiers();
                var service = new NotificationService(notifiers, Log.Logger);

                Log.Information("=== СТАРТ РАССЫЛКИ ДЛЯ {Name} ===", user.Name.ToUpperInvariant());
                var sentCount = service.NotifyAll(user, this.TxtMessage.Text);
                Log.Information(
                    "=== РАССЫЛКА ЗАВЕРШЕНА: {Sent} из {Total} каналов ===",
                    sentCount,
                    service.ChannelCount);
            }
            catch (ArgumentException ex)
            {
                Log.Warning(ex, "Отправка отменена: некорректные входные данные");
                MessageBox.Show(ex.Message, "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning(ex, "Отправка отменена: не выбран канал");
                MessageBox.Show(ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Очищает журнал в окне приложения.
        /// </summary>
        /// <param name="sender">Кнопка очистки.</param>
        /// <param name="e">Параметры события.</param>
        private void BtnClearLog_Click(object sender, RoutedEventArgs e)
        {
            this.LstLog.Items.Clear();
        }

        /// <summary>
        /// Создаёт каналы, отмеченные пользователем в интерфейсе.
        /// </summary>
        /// <returns>Список выбранных каналов отправки.</returns>
        private List<INotifier> CreateNotifiers()
        {
            var channels = new (CheckBox Toggle, Func<INotifier> Factory)[]
            {
                (this.ChkEmail, () => new EmailNotifier("smtp.mail.com", Log.Logger)),
                (this.ChkSms, () => new SmsNotifier("api.sms.by", Log.Logger)),
                (this.ChkPush, () => new PushNotifier("Firebase_Key_12345", Log.Logger)),
                (this.ChkTelegram, () => new TelegramNotifier("BOT_TOKEN_99887766", Log.Logger)),
            };

            var notifiers = new List<INotifier>();
            foreach (var channel in channels)
            {
                if (channel.Toggle.IsChecked == true)
                {
                    notifiers.Add(channel.Factory());
                }
            }

            return notifiers;
        }

        /// <summary>
        /// Добавляет строку журнала в окно и прокручивает список к концу.
        /// </summary>
        /// <param name="line">Готовая строка журнала.</param>
        private void AppendLogLine(string line)
        {
            this.LstLog.Items.Add(line);
            if (this.LstLog.Items.Count > 0)
            {
                this.LstLog.ScrollIntoView(this.LstLog.Items[this.LstLog.Items.Count - 1]);
            }
        }
    }
}
