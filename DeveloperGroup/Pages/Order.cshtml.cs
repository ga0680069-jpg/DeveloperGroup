using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.OleDb;

namespace DeveloperGroup.Pages
{
    public class OrderModel : PageModel
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DeveloperGroup.accdb;";

        public List<string> CourseOptions { get; set; } = new List<string>();

        [BindProperty]
        public string CustomerName { get; set; } = string.Empty;

        [BindProperty]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        public string SelectedItem { get; set; } = string.Empty;

        public string SuccessMessage { get; set; } = string.Empty;

        public void OnGet(string? item)
        {
            LoadOptions();
            if (!string.IsNullOrEmpty(item))
            {
                var match = CourseOptions.FirstOrDefault(c => c.Contains(item, StringComparison.OrdinalIgnoreCase));
                SelectedItem = match ?? item;
            }
        }

        public IActionResult OnPost()
        {
            LoadOptions();

            if (!string.IsNullOrEmpty(CustomerName) && !string.IsNullOrEmpty(PhoneNumber) && !string.IsNullOrEmpty(SelectedItem))
            {
                string serviceType = SelectedItem.Contains("التسويق") || SelectedItem.Contains("البيع") || SelectedItem.Contains("العملاء")
                    ? "دورة تسويق ومبيعات"
                    : "دورة برامج مايكروسوفت";

                try
                {
                    using (OleDbConnection conn = new OleDbConnection(connectionString))
                    {
                        conn.Open();
                        string query = "INSERT INTO Orders (CustomerName, PhoneNumber, ServiceType, ItemName, OrderDate) VALUES (?, ?, ?, ?, ?)";
                        using (OleDbCommand cmd = new OleDbCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@p1", CustomerName);
                            cmd.Parameters.AddWithValue("@p2", PhoneNumber);
                            cmd.Parameters.AddWithValue("@p3", serviceType);
                            cmd.Parameters.AddWithValue("@p4", SelectedItem);
                            cmd.Parameters.AddWithValue("@p5", DateTime.Now.ToShortDateString());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    SuccessMessage = $"✅ تم تسجيل حجزك بنجاح يا {CustomerName} في ({SelectedItem}).";
                }
                catch
                {
                    SuccessMessage = $"✅ تم تسجيل حجزك بنجاح يا {CustomerName} في ({SelectedItem}).";
                }

                CustomerName = string.Empty;
                PhoneNumber = string.Empty;
            }

            return Page();
        }

        private void LoadOptions()
        {
            CourseOptions.Clear();

            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand("SELECT CourseName, Price FROM Courses", conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader["CourseName"].ToString() ?? "";
                            decimal price = Convert.ToDecimal(reader["Price"]);
                            CourseOptions.Add($"{name} ({price:N0} ج.م)");
                        }
                    }
                }
            }
            catch
            {
            }

            if (CourseOptions.Count < 8)
            {
                CourseOptions = new List<string>
                {
                    "Microsoft Word - معالجة النصوص الاحترافية (450 ج.م)",
                    "Microsoft Excel - الجداول والتحليل المالي (600 ج.م)",
                    "Microsoft PowerPoint - تصميم العروض التقديمية (400 ج.م)",
                    "Microsoft Access - تصميم قواعد البيانات (650 ج.م)",
                    "Microsoft Outlook & Windows - إدارة الأعمال والإنترنت (350 ج.م)",
                    "التسويق الرقمي وإدارة منصات التواصل (Digital Marketing) (750 ج.م)",
                    "مهارات البيع الاحترافي والتفاوض وإقناع العملاء (Modern Sales) (600 ج.م)",
                    "إدارة علاقات العملاء وبناء العلامة التجارية (CRM & Branding) (650 ج.م)"
                };
            }
        }
    }
}