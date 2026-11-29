// <copyright file="PushNotifier.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using System;
    using IPPRPO_lab1.Models;
    using Serilog;

    /// <summary>
    /// Канал отправки push-уведомлений через сервис Firebase.
    /// </summary>
    public sealed class PushNotifier : NotifierBase
    {
        private readonly string appKey;

        /// <summary>
        /// Initializes a new instance of the <see cref="PushNotifier"/> class.
        /// </summary>
        /// <param name="appKey">Ключ приложения Firebase.</param>
        /// <param name="logger">Логгер для записи событий отправки.</param>
        public PushNotifier(string appKey, ILogger logger)
            : base("PUSH", logger)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(appKey);
            this.appKey = appKey;
        }

        /// <inheritdoc/>
        protected override string GetRecipient(User user) => user.Name;

        /// <inheritdoc/>
        protected override string GetTransportInfo() => $"ключ {MaskSecret(this.appKey)}";
    }
}
