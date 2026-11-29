// <copyright file="INotifier.cs" company="Baranavichy State University">
// Copyright (c) Nikolayenko A. A. All rights reserved.
// </copyright>

namespace IPPRPO_lab1.Notifications
{
    using IPPRPO_lab1.Models;

    /// <summary>
    /// Канал отправки уведомлений.
    /// </summary>
    public interface INotifier
    {
        /// <summary>
        /// Gets имя канала, которое выводится в журнал.
        /// </summary>
        /// <value>Короткое имя канала, например <c>Email</c>.</value>
        string ChannelName { get; }

        /// <summary>
        /// Отправляет сообщение пользователю.
        /// </summary>
        /// <param name="user">Получатель уведомления.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <exception cref="System.ArgumentNullException">Параметр <paramref name="user"/> равен <c>null</c>.</exception>
        /// <exception cref="System.ArgumentException">Текст сообщения пуст или состоит из пробелов.</exception>
        /// <exception cref="System.InvalidOperationException">У пользователя не заполнен адрес для этого канала.</exception>
        void Send(User user, string message);
    }
}
