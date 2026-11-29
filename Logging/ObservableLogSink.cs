// <copyright file="ObservableLogSink.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Logging
{
    using System;
    using System.Globalization;
    using Serilog.Core;
    using Serilog.Events;

    /// <summary>
    /// Приёмник журнала, который передаёт отформатированные записи в UI.
    /// </summary>
    public sealed class ObservableLogSink : ILogEventSink
    {
        /// <summary>
        /// Gets or sets действие, которому передаётся готовая строка журнала.
        /// </summary>
        /// <value>Обработчик вывода либо <c>null</c>, если UI ещё не готов.</value>
        public Action<string>? Writer { get; set; }

        /// <inheritdoc/>
        public void Emit(LogEvent logEvent)
        {
            ArgumentNullException.ThrowIfNull(logEvent);

            var line = string.Create(
                CultureInfo.CurrentCulture,
                $"[{logEvent.Timestamp:HH:mm:ss}] [{logEvent.Level}] {logEvent.RenderMessage(CultureInfo.CurrentCulture)}");

            this.Writer?.Invoke(line);
        }
    }
}
