using Kelner.Models;
using System.Text.Json;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Kelner.Services
{
    public class DataService
    {
        private readonly string _dataDirectory;
        private const string UsersFile = "users.json";
        private const string MenuItemsFile = "menu_items.json";
        private const string OrdersFile = "orders.json";
        private const string ReservationsFile = "reservations.json";

        public DataService()
        {
            _dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kelner");
            EnsureDirectoryExists();
            InitializeFiles();
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
        }

        private void InitializeFiles()
        {
            CreateFileIfNotExists(UsersFile, "[]");
            CreateFileIfNotExists(MenuItemsFile, "[]");
            CreateFileIfNotExists(OrdersFile, "[]");
            CreateFileIfNotExists(ReservationsFile, "[]");
        }

        private void CreateFileIfNotExists(string fileName, string defaultContent)
        {
            var filePath = Path.Combine(_dataDirectory, fileName);
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, defaultContent);
            }
        }

        #region Users
        public List<User> GetAllUsers()
        {
            var filePath = Path.Combine(_dataDirectory, UsersFile);
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new();
        }

        public User GetUserByLogin(string login)
        {
            return GetAllUsers().FirstOrDefault(u => u.Login == login);
        }

        public void SaveUser(User user)
        {
            var users = GetAllUsers();
            var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
            
            if (existingUser != null)
            {
                var index = users.IndexOf(existingUser);
                users[index] = user;
            }
            else
            {
                users.Add(user);
            }

            SaveUsers(users);
        }

        private void SaveUsers(List<User> users)
        {
            var filePath = Path.Combine(_dataDirectory, UsersFile);
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        #endregion

        #region MenuItems
        public List<MenuItem> GetAllMenuItems()
        {
            var filePath = Path.Combine(_dataDirectory, MenuItemsFile);
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<MenuItem>>(json) ?? new();
        }

        public void SaveMenuItem(MenuItem item)
        {
            var items = GetAllMenuItems();
            var existingItem = items.FirstOrDefault(i => i.Id == item.Id);
            
            if (existingItem != null)
            {
                var index = items.IndexOf(existingItem);
                items[index] = item;
            }
            else
            {
                items.Add(item);
            }

            SaveMenuItems(items);
        }

        public void DeleteMenuItem(string id)
        {
            var items = GetAllMenuItems();
            items.RemoveAll(i => i.Id == id);
            SaveMenuItems(items);
        }

        private void SaveMenuItems(List<MenuItem> items)
        {
            var filePath = Path.Combine(_dataDirectory, MenuItemsFile);
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        #endregion

        #region Orders
        public List<Order> GetAllOrders()
        {
            var filePath = Path.Combine(_dataDirectory, OrdersFile);
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Order>>(json) ?? new();
        }

        public List<Order> GetOrdersByDate(DateTime date)
        {
            return GetAllOrders().Where(o => o.CreatedAt.Date == date.Date).ToList();
        }

        public void SaveOrder(Order order)
        {
            var orders = GetAllOrders();
            var existingOrder = orders.FirstOrDefault(o => o.Id == order.Id);
            
            if (existingOrder != null)
            {
                var index = orders.IndexOf(existingOrder);
                orders[index] = order;
            }
            else
            {
                orders.Add(order);
            }

            SaveOrders(orders);
        }

        private void SaveOrders(List<Order> orders)
        {
            var filePath = Path.Combine(_dataDirectory, OrdersFile);
            var json = JsonSerializer.Serialize(orders, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        #endregion

        #region Reservations
        public List<Reservation> GetAllReservations()
        {
            var filePath = Path.Combine(_dataDirectory, ReservationsFile);
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Reservation>>(json) ?? new();
        }

        public void SaveReservation(Reservation reservation)
        {
            var reservations = GetAllReservations();
            reservations.Add(reservation);
            SaveReservations(reservations);
        }

        public void DeleteReservation(string id)
        {
            var reservations = GetAllReservations();
            reservations.RemoveAll(r => r.Id == id);
            SaveReservations(reservations);
        }

        private void SaveReservations(List<Reservation> reservations)
        {
            var filePath = Path.Combine(_dataDirectory, ReservationsFile);
            var json = JsonSerializer.Serialize(reservations, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        #endregion
    }
}
