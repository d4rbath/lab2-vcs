// <copyright file="EmailNotifier.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Канал отправки уведомлений по электронной почте.
    /// </summary>
    public sealed class EmailNotifier : NotifierBase
    {
        private readonly string smtpServer;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailNotifier"/> class.
        /// </summary>
        /// <param name="smtpServer">Адрес SMTP-сервера.</param>
        /// <param name="logger">Логгер для записи событий отправки.</param>
        public EmailNotifier(string smtpServer, ILogger logger)
            : base("EMAIL", logger)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(smtpServer);
            this.smtpServer = smtpServer;
        }

        /// <inheritdoc/>
        protected override string GetRecipient(User user) => user.Email;

        /// <inheritdoc/>
        protected override string GetTransportInfo() => $"сервер {this.smtpServer}";
    }
}
