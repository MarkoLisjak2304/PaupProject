using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using PaupProject.Models;
using System.Diagnostics;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
#pragma warning disable
namespace PaupProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MySqlConnection _conn;

        public HomeController(ILogger<HomeController> logger, MySqlConnection conn)
        {
            _logger = logger;
            _conn = conn;
        }

        #region General
        // Pocetna stranica
        public IActionResult Index()
        {
            // List to hold active products from DB
            var products = new List<Product>();

            try
            {
                // Open database connection
                _conn.Open();

                // Query all active products
                using var cmd = new MySqlCommand("SELECT Id, Name, ImageUrl, Price FROM Products WHERE Active=1", _conn);
                using var reader = cmd.ExecuteReader();

                // Read query results into product list
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        ImageUrl = reader.GetString("ImageUrl"),
                        Price = reader.GetDecimal("Price")
                    });
                }
            }
            finally
            {
                // Always close DB connection
                _conn.Close();
            }

            // Read cart items from cookie (or empty list if not found)
            var cartJson = Request.Cookies["Cart"];
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<int>()
                : System.Text.Json.JsonSerializer.Deserialize<List<int>>(cartJson);

            // Remove products already in the cart from product list
            products = products.Where(p => !cart.Contains(p.Id)).ToList();

            // Read username from cookie and pass it to the view
            var username = Request.Cookies["Username"];
            ViewBag.Username = username;

            // Render Index view with product list
            return View($"~/Views/Home/Index.cshtml", products);
        }

        // Stranica O Nama
        [HttpGet("/about")]
        public IActionResult AboutUs()
        {
            return View($"~/Views/Home/About.cshtml");
        }
        #endregion

        #region Testers
        // Tester za connection na SQL
        [HttpGet("/testsql")]
        public IActionResult TestSQL()
        {
            _conn.Open();
            using var cmd = new MySqlCommand("SELECT NOW();", _conn);
            var dt = (DateTime)cmd.ExecuteScalar();
            return Ok(dt.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        #endregion

        #region Admin
        // Stranica Evidencija o kupcima
        [HttpGet("/admin/manage")]
        public IActionResult Manage()
        {
            // Check if logged-in user is Admin, otherwise redirect
            var username = HttpContext.Request.Cookies["Username"];
            if (username != "Admin")
                return RedirectToAction("Index");

            // List to hold all users and their orders
            var userOrders = new List<UserOrdersViewModel>();

            try
            {
                // Open database connection
                _conn.Open();

                // Get distinct list of users who placed orders
                using var userCmd = new MySqlCommand("SELECT DISTINCT Username FROM Orders", _conn);
                using var userReader = userCmd.ExecuteReader();
                var users = new List<string>();
                while (userReader.Read()) users.Add(userReader.GetString("Username"));
                userReader.Close();

                // For each user, load their order details
                foreach (var user in users)
                {
                    var orders = new List<OrderItem>();
                    using var orderCmd = new MySqlCommand(
                        "SELECT p.Name, p.Price, o.PurchaseDate " +
                        "FROM Orders o " +
                        "JOIN Products p ON o.ProductId = p.Id " +
                        "WHERE o.Username=@u", _conn);
                    orderCmd.Parameters.AddWithValue("@u", user);

                    using var orderReader = orderCmd.ExecuteReader();
                    while (orderReader.Read())
                    {
                        orders.Add(new OrderItem
                        {
                            ProductName = orderReader.GetString("Name"),
                            Price = orderReader.GetDecimal("Price"),
                            PurchaseDate = orderReader.GetDateTime("PurchaseDate")
                        });
                    }
                    orderReader.Close();

                    // Add this user and their orders to the list
                    userOrders.Add(new UserOrdersViewModel
                    {
                        Username = user,
                        Orders = orders
                    });
                }
            }
            finally
            {
                // Always close DB connection
                _conn.Close();
            }

            // Render Manage view with list of users and their orders
            return View($"~/Views/Admin/Manage.cshtml", userOrders);
        }
        #endregion

        #region Account
        // Stranica Registracije
        [HttpGet("/account/register")]
        public IActionResult Register()
        {
            return View($"~/Views/Account/Register.cshtml");
        }
        // Logika registracije
        [HttpPost("/account/register")]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid) // Validate required fields and password match automatically
                return View("~/Views/Account/Register.cshtml", model);

            try
            {
                _conn.Open();

                // Check if username already exists
                using var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", _conn);
                checkCmd.Parameters.AddWithValue("@u", model.Username);
                var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

                if (exists)
                {
                    ModelState.AddModelError("", "Username already taken");
                    return View("~/Views/Account/Register.cshtml", model);
                }

                // Insert new user with hashed password
                using var cmd = new MySqlCommand("INSERT INTO Users (Username, PasswordHash) VALUES (@u, @p)", _conn);
                cmd.Parameters.AddWithValue("@u", model.Username);
                cmd.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword(model.Password));
                cmd.ExecuteNonQuery();

                ViewBag.Success = "User registered successfully!";
                return View($"~/Views/Account/Register.cshtml");
            }
            finally
            {
                _conn.Close();
            }
        }
        // Stranica Logiranja
        [HttpGet("/account/login")]
        public IActionResult Login()
        {
            var username = Request.Cookies["Username"];
            if (!string.IsNullOrEmpty(username))
                return RedirectToAction("Index");

            return View($"~/Views/Account/Login.cshtml");
        }

        // Logika logiranja
        [HttpPost("/account/login")]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginModel model)
        {
            // Validate username and password required
            if (!ModelState.IsValid) 
                return View($"~/Views/Account/Login.cshtml", model);

            var loggedInUser = Request.Cookies["Username"];
            if (!string.IsNullOrEmpty(loggedInUser))
                return RedirectToAction("Index");

            try
            {
                _conn.Open();

                // Retrieve password hash for the provided username
                using var cmd = new MySqlCommand("SELECT PasswordHash FROM Users WHERE Username=@u", _conn);
                cmd.Parameters.AddWithValue("@u", model.Username);
                var dbHash = cmd.ExecuteScalar() as string;

                // Verify the password against the hash
                if (dbHash == null || !BCrypt.Net.BCrypt.Verify(model.Password, dbHash))
                {
                    ModelState.AddModelError("", "Invalid username or password");
                    return View($"~/Views/Account/Login.cshtml", model);
                }

                // Set login cookie valid for 1 hour
                HttpContext.Response.Cookies.Append(
                    "Username",
                    model.Username,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        IsEssential = true,
                        Expires = DateTimeOffset.Now.AddHours(1)
                    });

                return RedirectToAction("Index");
            }
            finally
            {
                _conn.Close();
            }
        }

        // Logika logoutanja
        public IActionResult Logout()
        {
            // Delete login cookie
            Response.Cookies.Delete("Username");

            // Clear other cookies
            foreach (var cookie in Request.Cookies.Keys)
                Response.Cookies.Delete(cookie);

            return RedirectToAction("Login");
        }
        #endregion

        #region Order
        // Stranica Izdavanje racuna
        [HttpGet("/order/receipt")]
        public IActionResult Receipt()
        {
            // Get the logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Redirect Admin to home page (Admin cannot view receipts)
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get purchased products from cookie
            var purchasedJson = HttpContext.Request.Cookies["PurchasedProducts"];

            // If no purchased products found, redirect to home page
            if (string.IsNullOrEmpty(purchasedJson))
                return RedirectToAction("Index");

            // Deserialize purchased products JSON into a list
            var purchasedProducts = System.Text.Json.JsonSerializer.Deserialize<List<Product>>(purchasedJson);

            // Render the Receipt view with purchased products
            return View("~/Views/Home/Receipt.cshtml", purchasedProducts);
        }

        // Logika kupnje
        [HttpPost("/order/purchase")]
        [ValidateAntiForgeryToken]
        public IActionResult Purchase()
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from making purchases
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get cart data from cookie
            var cartJson = Request.Cookies["Cart"];
            if (string.IsNullOrEmpty(cartJson))
                return RedirectToAction("Cart");

            // Deserialize cart into list of product IDs
            var cart = System.Text.Json.JsonSerializer.Deserialize<List<int>>(cartJson);
            if (!cart.Any())
                return RedirectToAction("Cart");

            // Fetch product details from database
            var products = new List<Product>();
            try
            {
                _conn.Open();
                using var cmd = new MySqlCommand(
                    $"SELECT Id, Name, Price FROM Products WHERE Id IN ({string.Join(',', cart)})", _conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        Price = reader.GetDecimal("Price")
                    });
                }
            }
            finally
            {
                _conn.Close();
            }

            // Record purchase and deactivate products
            try
            {
                _conn.Open();
                foreach (var product in products)
                {
                    // Mark product as inactive
                    using var updateCmd = new MySqlCommand("UPDATE Products SET Active=0 WHERE Id=@id", _conn);
                    updateCmd.Parameters.AddWithValue("@id", product.Id);
                    updateCmd.ExecuteNonQuery();

                    // Insert order record
                    using var orderCmd = new MySqlCommand(
                        "INSERT INTO Orders (ProductId, Username, PurchaseDate) VALUES (@pid, @user, @date)", _conn);
                    orderCmd.Parameters.AddWithValue("@pid", product.Id);
                    orderCmd.Parameters.AddWithValue("@user", username); // from cookie
                    orderCmd.Parameters.AddWithValue("@date", DateTime.Now);
                    orderCmd.ExecuteNonQuery();
                }
            }
            finally
            {
                _conn.Close();
            }

            // Clear cart cookie after purchase
            Response.Cookies.Delete("Cart");

            // Save purchased products to cookie for showing receipt (expires in 10 min)
            Response.Cookies.Append("PurchasedProducts",
                System.Text.Json.JsonSerializer.Serialize(products),
                new CookieOptions { Expires = DateTimeOffset.Now.AddMinutes(10) });

            // Redirect to receipt page
            return RedirectToAction("Receipt");
        }

        // Logika printanja racuna
        [HttpPost("/order/downloadreceiptpdf")]
        [ValidateAntiForgeryToken]
        public IActionResult DownloadReceiptPdf()
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from downloading receipts
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get purchased products from cookie
            var purchasedJson = HttpContext.Request.Cookies["PurchasedProducts"];
            if (string.IsNullOrEmpty(purchasedJson))
                return RedirectToAction("Index");

            // Deserialize purchased products
            var purchasedProducts = System.Text.Json.JsonSerializer.Deserialize<List<Product>>(purchasedJson);

            // Create PDF document
            using var pdf = new PdfDocument();
            var page = pdf.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            var font = new XFont("Arial", 14, XFontStyle.Regular);

            int y = 40;

            // Draw receipt title
            gfx.DrawString("Purchase Receipt", new XFont("Arial", 20, XFontStyle.Bold), XBrushes.Black,
                new XRect(0, y, page.Width, page.Height), XStringFormats.TopCenter);
            y += 40;

            // List all purchased products
            foreach (var p in purchasedProducts)
            {
                gfx.DrawString($"{p.Name} - ${p.Price}", font, XBrushes.Black,
                    new XRect(40, y, page.Width, page.Height), XStringFormats.TopLeft);
                y += 30;
            }

            // Draw total price
            gfx.DrawString($"Total: ${purchasedProducts.Sum(p => p.Price)}",
                new XFont("Arial", 16, XFontStyle.Bold), XBrushes.Black,
                new XRect(40, y, page.Width, page.Height), XStringFormats.TopLeft);

            // Save PDF to memory stream
            using var ms = new MemoryStream();
            pdf.Save(ms, false);

            // Remove purchased products cookie after download
            Response.Cookies.Delete("PurchasedProducts");

            // Return PDF file for download
            return File(ms.ToArray(), "application/pdf", "Receipt.pdf");
        }

        #region Cart
        // Stranica Kosarica
        [HttpGet("/order/cart")]
        public IActionResult Cart()
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from accessing the cart
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get cart items from cookie, or empty list if not present
            var cartJson = Request.Cookies["Cart"];
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<int>()
                : System.Text.Json.JsonSerializer.Deserialize<List<int>>(cartJson);

            // Fetch all products from the database
            var products = new List<Product>();
            try
            {
                _conn.Open();
                using var cmd = new MySqlCommand("SELECT Id, Name, ImageUrl, Price FROM Products", _conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        Id = reader.GetInt32("Id"),
                        Name = reader.GetString("Name"),
                        ImageUrl = reader.GetString("ImageUrl"),
                        Price = reader.GetDecimal("Price")
                    });
                }
            }
            finally
            {
                // Always close database connection
                _conn.Close();
            }

            // Filter products to only those in the cart
            var cartProducts = products.Where(p => cart.Contains(p.Id)).ToList();

            // Render cart view with selected products
            return View(cartProducts);
        }

        // Logika dodavanja u kosaricu 
        [HttpPost("/order/addtocart")]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId)
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from adding products to cart
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get cart from cookie or create a new list if not present
            var cartJson = Request.Cookies["Cart"];
            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<int>()
                : System.Text.Json.JsonSerializer.Deserialize<List<int>>(cartJson);

            // Add product to cart if not already present
            if (!cart.Contains(productId))
                cart.Add(productId);

            // Save updated cart in cookie (expires in 7 days)
            var options = new CookieOptions { Expires = DateTimeOffset.Now.AddDays(7) };
            Response.Cookies.Append("Cart", System.Text.Json.JsonSerializer.Serialize(cart), options);

            // Redirect to cart view
            return RedirectToAction("Cart");
        }

        // Logika uzimanja iz kosarice
        [HttpPost("/order/removefromcart")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int productId)
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from modifying cart
            if (username == "Admin")
                return RedirectToAction("Index");

            // Get cart from cookie
            var cartJson = Request.Cookies["Cart"];
            if (!string.IsNullOrEmpty(cartJson))
            {
                // Deserialize cart, remove the specified product, and save back to cookie
                var cart = System.Text.Json.JsonSerializer.Deserialize<List<int>>(cartJson);
                cart.Remove(productId);
                Response.Cookies.Append("Cart", System.Text.Json.JsonSerializer.Serialize(cart),
                    new CookieOptions { Expires = DateTimeOffset.Now.AddDays(7) });
            }

            // Redirect back to cart view
            return RedirectToAction("Cart");
        }

        // Logika ciscenja kosarice
        [HttpPost("/order/clearcart")]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            // Get logged-in username from cookie
            var username = HttpContext.Request.Cookies["Username"];

            // Prevent Admin from clearing cart
            if (username == "Admin")
                return RedirectToAction("Index");

            // Delete the cart cookie to clear all items
            Response.Cookies.Delete("Cart");

            // Redirect back to cart view
            return RedirectToAction("Cart");
        }

        #endregion

        #endregion

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
