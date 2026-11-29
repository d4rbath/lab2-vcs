// <copyright file="NotificationService.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Основной модуль рассылки: вызывает все внедрённые каналы отправки.
    /// </summary>
    public sealed class NotificationService
    {
        private readonly IReadOnlyCollection<INotifier> notifiers;
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationService"/> class.
        /// </summary>
        /// <param name="notifiers">Каналы отправки, полученные через внедрение зависимостей.</param>
        /// <param name="logger">Логгер для записи хода рассылки и ошибок.</param>
        /// <exception cref="ArgumentNullException">Список каналов или логгер не переданы.</exception>
        public NotificationService(IEnumerable<INotifier> notifiers, ILogger logger)
        {
            ArgumentNullException.ThrowIfNull(notifiers);
            ArgumentNullException.ThrowIfNull(logger);

            this.notifiers = notifiers.ToList();
            this.logger = logger;
        }

        /// <summary>
        /// Gets количество подключённых каналов отправки.
        /// </summary>
        /// <value>Число каналов, переданных в конструктор.</value>
        public int ChannelCount => this.notifiers.Count;

        /// <summary>
        /// Отправляет сообщение через все каналы.
        /// Ошибка отдельного канала не прерывает рассылку по остальным.
        /// </summary>
        /// <param name="user">Получатель уведомления.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <returns>Количество каналов, которые успешно отправили сообщение.</returns>
        /// <exception cref="ArgumentNullException">Получатель не передан.</exception>
        /// <exception cref="ArgumentException">Текст сообщения пуст.</exception>
        /// <exception cref="InvalidOperationException">Не подключён ни один канал.</exception>
        public int NotifyAll(User user, string message)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentException.ThrowIfNullOrWhiteSpace(message);

            if (this.notifiers.Count == 0)
            {
                throw new InvalidOperationException("Не выбран ни один канал отправки.");
            }

            var sentCount = 0;
            foreach (var notifier in this.notifiers)
            {
                try
                {
                    notifier.Send(user, message);
                    sentCount++;
                }
                catch (InvalidOperationException ex)
                {
                    this.logger.Warning(
                        ex,
                        "Канал {Channel} пропущен: получателю {User} не заполнен адрес",
                        notifier.ChannelName,
                        user.Name);
                }
            }

            return sentCount;
        }
    }
}
