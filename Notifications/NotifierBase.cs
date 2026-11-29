// <copyright file="NotifierBase.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Базовая реализация канала отправки: проверяет входные данные,
    /// формирует сообщение журнала и скрывает секреты от записи в лог.
    /// </summary>
    public abstract class NotifierBase : INotifier
    {
        private readonly ILogger logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotifierBase"/> class.
        /// </summary>
        /// <param name="channelName">Имя канала для журнала.</param>
        /// <param name="logger">Логгер, в который пишутся события отправки.</param>
        /// <exception cref="ArgumentException">Имя канала пусто.</exception>
        /// <exception cref="ArgumentNullException">Логгер не передан.</exception>
        protected NotifierBase(string channelName, ILogger logger)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(channelName);
            ArgumentNullException.ThrowIfNull(logger);

            this.ChannelName = channelName;
            this.logger = logger;
        }

        /// <summary>
        /// Gets имя канала, которое выводится в журнал.
        /// </summary>
        /// <value>Короткое имя канала, например <c>Email</c>.</value>
        public string ChannelName { get; }

        /// <inheritdoc/>
        public void Send(User user, string message)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentException.ThrowIfNullOrWhiteSpace(message);

            var recipient = this.GetRecipient(user);
            if (string.IsNullOrWhiteSpace(recipient))
            {
                throw new InvalidOperationException(
                    $"Канал {this.ChannelName}: не указан адрес получателя.");
            }

            this.logger.Information(
                "[{Channel}] Отправка на {Recipient} ({Transport}): {Message}",
                this.ChannelName,
                recipient,
                this.GetTransportInfo(),
                message);
        }

        /// <summary>
        /// Скрывает секрет (токен, ключ) от записи в журнал.
        /// </summary>
        /// <param name="secret">Секретное значение.</param>
        /// <returns>Значение, в котором оставлены только первые четыре символа.</returns>
        protected static string MaskSecret(string secret)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secret);
            return secret.Length <= 4 ? "****" : $"{secret[..4]}****";
        }

        /// <summary>
        /// Возвращает адрес получателя для конкретного канала.
        /// </summary>
        /// <param name="user">Получатель уведомления.</param>
        /// <returns>Адрес, телефон или имя пользователя.</returns>
        protected abstract string GetRecipient(User user);

        /// <summary>
        /// Возвращает описание транспорта канала для журнала.
        /// </summary>
        /// <returns>Адрес сервера либо замаскированный ключ доступа.</returns>
        protected abstract string GetTransportInfo();
    }
}
