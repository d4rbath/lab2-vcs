// <copyright file="User.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Models
{
    /// <summary>
    /// Получатель уведомлений с адресами во всех поддерживаемых каналах.
    /// </summary>
    public sealed class User
    {
        /// <summary>
        /// Gets or sets имя получателя.
        /// </summary>
        /// <value>Имя, отображаемое в журнале отправки.</value>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets адрес электронной почты.
        /// </summary>
        /// <value>Адрес, используемый каналом <see cref="Notifications.EmailNotifier"/>.</value>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets номер телефона.
        /// </summary>
        /// <value>Номер в международном формате, используется каналом <see cref="Notifications.SmsNotifier"/>.</value>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets имя пользователя в Telegram.
        /// </summary>
        /// <value>Имя вида <c>@user</c>, используется каналом <see cref="Notifications.TelegramNotifier"/>.</value>
        public string TelegramHandle { get; set; } = string.Empty;
    }
}
