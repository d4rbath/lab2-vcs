// <copyright file="TelegramNotifier.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Канал отправки уведомлений в Telegram.
    /// </summary>
    public sealed class TelegramNotifier : NotifierBase
    {
        private readonly string botToken;

        /// <summary>
        /// Initializes a new instance of the <see cref="TelegramNotifier"/> class.
        /// </summary>
        /// <param name="botToken">Токен бота Telegram.</param>
        /// <param name="logger">Логгер для записи событий отправки.</param>
        public TelegramNotifier(string botToken, ILogger logger)
            : base("TELEGRAM", logger)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(botToken);
            this.botToken = botToken;
        }

        /// <inheritdoc/>
        protected override string GetRecipient(User user) => user.TelegramHandle;

        /// <inheritdoc/>
        protected override string GetTransportInfo() => $"токен {MaskSecret(this.botToken)}";
    }
}
