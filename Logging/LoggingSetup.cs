// <copyright file="LoggingSetup.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Logging
{
    using System;
    using System.Globalization;
    using System.IO;
    using Serilog;
    using Serilog.Events;

    /// <summary>
    /// Настройка логирования приложения: консоль, отладочный вывод и файл с ротацией.
    /// </summary>
    public static class LoggingSetup
    {
        private const string LogTemplate =
            "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}";

        /// <summary>
        /// Gets приёмник, который дублирует журнал в окно приложения.
        /// </summary>
        /// <value>Приёмник для подписки на события журнала из UI.</value>
        public static ObservableLogSink UiSink { get; } = new ObservableLogSink();

        /// <summary>
        /// Создаёт и назначает глобальный логгер приложения.
        /// </summary>
        /// <returns>Сконфигурированный логгер.</returns>
        /// <exception cref="IOException">Не удалось открыть каталог журналов.</exception>
        public static ILogger CreateLogger()
        {
            Directory.CreateDirectory("logs");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .Enrich.FromLogContext()
                .WriteTo.Console(
                    outputTemplate: LogTemplate,
                    formatProvider: CultureInfo.InvariantCulture,
                    restrictedToMinimumLevel: LogEventLevel.Information)
                .WriteTo.Debug(outputTemplate: LogTemplate, formatProvider: CultureInfo.InvariantCulture)
                .WriteTo.Sink(UiSink)
                .WriteTo.File(
                    path: Path.Combine("logs", "app-.log"),
                    outputTemplate: LogTemplate,
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    shared: true)
                .CreateLogger();

            return Log.Logger;
        }

        /// <summary>
        /// Сбрасывает буферы журнала при закрытии приложения.
        /// </summary>
        public static void Shutdown()
        {
            UiSink.Writer = null;
            Log.CloseAndFlush();
        }
    }
}
