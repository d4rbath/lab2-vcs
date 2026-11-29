// <copyright file="SmsNotifier.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Канал отправки SMS-уведомлений.
    /// </summary>
    public sealed class SmsNotifier : NotifierBase
    {
        private readonly string gateway;

        /// <summary>
        /// Initializes a new instance of the <see cref="SmsNotifier"/> class.
        /// </summary>
        /// <param name="gateway">Адрес SMS-шлюза.</param>
        /// <param name="logger">Логгер для записи событий отправки.</param>
        public SmsNotifier(string gateway, ILogger logger)
            : base("SMS", logger)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(gateway);
            this.gateway = gateway;
        }

        /// <inheritdoc/>
        protected override string GetRecipient(User user) => user.Phone;

        /// <inheritdoc/>
        protected override string GetTransportInfo() => $"шлюз {this.gateway}";
    }
}
