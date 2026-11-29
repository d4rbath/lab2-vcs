// <copyright file="App.xaml.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO
{
    using System;
    using System.Windows;
    using System.Windows.Threading;
    using IPPRPO_lab1.Logging;
    using Serilog;

    /// <summary>
    /// Точка входа приложения: настраивает журнал и перехватывает необработанные исключения.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        public App()
        {
            LoggingSetup.CreateLogger();
            this.DispatcherUnhandledException += this.OnDispatcherUnhandledException;
            Log.Information("Приложение запущено");
        }

        /// <inheritdoc/>
        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("Приложение завершено");
            LoggingSetup.Shutdown();
            base.OnExit(e);
        }

        /// <summary>
        /// Записывает необработанное исключение в журнал и показывает сообщение пользователю.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные необработанного исключения.</param>
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);

            Log.Fatal(e.Exception, "Необработанное исключение в UI-потоке");
            MessageBox.Show(
                $"Произошла непредвиденная ошибка:\n{e.Exception.Message}\n\nПодробности записаны в logs/app-*.log",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}
