using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace project
{
    public static class DatabaseHelper
    {
        private static string connectionString = "server=localhost;database=stock;user=root;password=;SslMode=none;";
        public static string ConnectionString => connectionString;

        // ------------------ USERS ------------------
        public static User GetUserById(int userId)
        {
            User user = null;
            using (var con = new MySqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM users WHERE id=@Id";
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Name = reader["name"].ToString(),
                                Email = reader["Email"].ToString(),
                                TelephoneNumber = reader["TelephoneNumber"].ToString(),
                                Password = reader["Password"].ToString(),
                                ConfirmPassword = reader["confirmpassword"].ToString(),
                                ProfileImagePath = reader["profile_image_path"].ToString()
                            };
                        }
                    }
                }
            }
            return user;
        }

        public static void UpdateUserProfile(User user)
        {
            using (var con = new MySqlConnection(connectionString))
            {
                con.Open();
                string query = "UPDATE users SET name=@Name, TelephoneNumber=@Tel" +
                               (string.IsNullOrEmpty(user.ProfileImagePath) ? "" : ", profile_image_path=@Image") +
                               " WHERE id=@Id";

                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Tel", user.TelephoneNumber);
                    cmd.Parameters.AddWithValue("@Id", user.Id);

                    if (!string.IsNullOrEmpty(user.ProfileImagePath))
                        cmd.Parameters.AddWithValue("@Image", user.ProfileImagePath);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ------------------ ORDER VALIDATION ------------------
        public static bool HasUnpaidOrder(int userId)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT COUNT(*) FROM orders 
                                 WHERE customer_id=@Id 
                                 AND (status='pending' OR status='not_paid')
                                 AND (slip_path IS NULL OR slip_path='')";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", userId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public static bool OrderAlreadyExists(int userId, List<CartItem> items, decimal totalAmount)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT order_id FROM orders WHERE customer_id=@Id ORDER BY order_date DESC LIMIT 1";
                int? lastOrderId = null;

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", userId);
                    var result = cmd.ExecuteScalar();
                    if (result != null) lastOrderId = Convert.ToInt32(result);
                }

                if (lastOrderId == null) return false;

                List<OrderItem> lastOrderItems = new List<OrderItem>();
                string itemQuery = "SELECT product_name, quantity, price FROM order_items WHERE order_id=@OrderId";

                using (var cmd = new MySqlCommand(itemQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", lastOrderId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lastOrderItems.Add(new OrderItem
                            {
                                ProductName = reader["product_name"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"]),
                                Price = Convert.ToDecimal(reader["price"])
                            });
                        }
                    }
                }

                if (items.Count != lastOrderItems.Count) return false;

                foreach (var ci in items)
                {
                    bool found = lastOrderItems.Any(o =>
                        o.ProductName == ci.Product.Name &&
                        o.Quantity == ci.Quantity &&
                        o.Price == ci.Product.Price);
                    if (!found) return false;
                }

                return true;
            }
        }

        // ------------------ INSERT ORDER ------------------
        public static int InsertOrderWithItems(
            int customerId,
            string customerName,
            string deliveryAddress,
            decimal totalAmount,
            string slipPath,
            List<CartItem> cartItems)
        {
            var mergedItems = cartItems
                .GroupBy(i => i.Product.Id)
                .Select(g => new CartItem
                {
                    Product = g.First().Product,
                    Quantity = g.Sum(x => x.Quantity)
                }).ToList();

            if (HasUnpaidOrder(customerId))
                throw new Exception("คุณมีออเดอร์ที่ยังไม่ชำระ กรุณาชำระก่อนทำรายการใหม่");

            if (OrderAlreadyExists(customerId, mergedItems, totalAmount))
                throw new Exception("ออเดอร์นี้ถูกสร้างไว้แล้ว ไม่สามารถสร้างซ้ำได้");

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string orderQuery = @"INSERT INTO orders 
(customer_id, CustomerName, DeliveryAddress, total_amount, slip_path, status, order_date)
VALUES (@CustomerId, @CustomerName, @DeliveryAddress, @TotalAmount, @SlipPath, 'pending', NOW());
SELECT LAST_INSERT_ID();";


                        int orderId;
                        using (var cmd = new MySqlCommand(orderQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@CustomerId", customerId);
                            cmd.Parameters.AddWithValue("@CustomerName", customerName);
                            cmd.Parameters.AddWithValue("@DeliveryAddress", deliveryAddress);
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@SlipPath", slipPath);
                            cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(slipPath) ? "pending" : "waiting_payment");

                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string itemQuery = @"INSERT INTO order_items (order_id, product_name, quantity, price)
                                             VALUES (@OrderId, @ProductName, @Quantity, @Price)";
                        foreach (var item in mergedItems)
                        {
                            using (var cmd = new MySqlCommand(itemQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@OrderId", orderId);
                                cmd.Parameters.AddWithValue("@ProductName", item.Product.Name);
                                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                cmd.Parameters.AddWithValue("@Price", item.Product.Price);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // ------------------ UPDATE ORDER ------------------
        public static void UpdateOrderStatus(int orderId, string newStatus)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE orders SET status=@Status WHERE order_id=@OrderId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateOrderSlip(int orderId, string slipPath)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE orders SET slip_path=@SlipPath, status='waiting_payment' WHERE order_id=@OrderId";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SlipPath", slipPath);
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ------------------ GET ORDERS ------------------
        public static List<Order> GetOrders()
        {
            List<Order> orders = new List<Order>();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT o.order_id, o.customer_id, o.CustomerName, o.DeliveryAddress, 
                                        o.totalamount, o.status, o.slip_path, u.profile_image_path
                                 FROM orders o
                                 LEFT JOIN users u ON o.customer_id = u.id
                                 ORDER BY o.order_date DESC";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            Id = reader["order_id"] != DBNull.Value ? Convert.ToInt32(reader["order_id"]) : 0,
                            CustomerId = reader["customer_id"] != DBNull.Value ? Convert.ToInt32(reader["customer_id"]) : 0,
                            CustomerName = reader["CustomerName"]?.ToString() ?? "",
                            DeliveryAddress = reader["DeliveryAddress"]?.ToString() ?? "",
                            TotalAmount = reader["totalamount"] != DBNull.Value ? Convert.ToDecimal(reader["totalamount"]) : 0m,
                            Status = reader["status"]?.ToString() ?? "",
                            SlipPath = reader["slip_path"]?.ToString() ?? "",
                            ProfileImagePath = reader["profile_image_path"]?.ToString() ?? "",
                            Items = new List<OrderItem>()
                        });
                    }
                }

                foreach (var order in orders)
                {
                    using (var conn2 = new MySqlConnection(connectionString))
                    {
                        conn2.Open();
                        string itemsQuery = "SELECT product_name, quantity, price FROM order_items WHERE order_id=@OrderId";

                        using (var cmd = new MySqlCommand(itemsQuery, conn2))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", order.Id);
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    order.Items.Add(new OrderItem
                                    {
                                        ProductName = reader["product_name"].ToString(),
                                        Quantity = Convert.ToInt32(reader["quantity"]),
                                        Price = Convert.ToDecimal(reader["price"])
                                    });
                                }
                            }
                        }
                    }
                }
            }

            return orders;
        }

        // ------------------ MENU ITEMS ------------------
        public static List<MenuItem> GetMenuItems()
        {
            List<MenuItem> items = new List<MenuItem>();
            using (var con = new MySqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM seramics";
                using (var cmd = new MySqlCommand(query, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new MenuItem
                        {
                            Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                            Name = reader["Name"]?.ToString() ?? "",
                            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
                            Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                            PhotoPath = reader["ImgPath"]?.ToString(),
                            Category = reader["Category"] != DBNull.Value ? Convert.ToInt32(reader["Category"]) : 0
                        });
                    }
                }
            }
            return items;
        }

        public static void AddMenuItem(MenuItem item)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO seramics (Name, Price, Quantity, ImgPath, Category) 
                                 VALUES (@Name, @Price, @Quantity, @ImgPath, @Category)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@ImgPath", item.PhotoPath);
                    cmd.Parameters.AddWithValue("@Category", item.Category);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateMenuItem(MenuItem item)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE seramics 
                                 SET Name=@Name, Price=@Price, Quantity=@Quantity, ImgPath=@ImgPath, Category=@Category
                                 WHERE id=@Id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@ImgPath", item.PhotoPath);
                    cmd.Parameters.AddWithValue("@Category", item.Category);
                    cmd.Parameters.AddWithValue("@Id", item.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static DataTable GetCategories()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM categories", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable GetCategoriesFromSeramics()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT DISTINCT s.Category, c.name AS CategoryName
            FROM seramics s
            LEFT JOIN categories c ON s.Category = c.id
            ORDER BY c.name";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void AddCategory(string name)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("INSERT INTO categories(name) VALUES(@name)", conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.ExecuteNonQuery();
            }
        }



        public static void DeleteMenuItem(int itemId)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM seramics WHERE id=@Id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SellMenuItem(int itemId, int soldQuantity)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT Quantity FROM seramics WHERE id=@Id";
                using (var selectCmd = new MySqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@Id", itemId);
                    int currentQty = Convert.ToInt32(selectCmd.ExecuteScalar());
                    if (currentQty < soldQuantity)
                        throw new InvalidOperationException("จำนวนสินค้าไม่เพียงพอ");

                    string updateQuery = "UPDATE seramics SET Quantity=@NewQty WHERE id=@Id";
                    using (var updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@NewQty", currentQty - soldQuantity);
                        updateCmd.Parameters.AddWithValue("@Id", itemId);
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
