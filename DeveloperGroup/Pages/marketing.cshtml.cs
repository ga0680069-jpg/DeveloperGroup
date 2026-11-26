using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.OleDb;

namespace DeveloperGroup.Pages
{
    public class MarketingModel : PageModel
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DeveloperGroup.accdb;";
        public List<MarketingCourseRow> MarketingCourses { get; set; } = new List<MarketingCourseRow>();

        public void OnGet()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT CourseID, CourseName, Duration, Price FROM Courses WHERE CourseName LIKE '%التسويق%' OR CourseName LIKE '%البيع%' OR CourseName LIKE '%العملاء%' OR CourseName LIKE '%Marketing%' OR CourseName LIKE '%Sales%'";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MarketingCourses.Add(new MarketingCourseRow
                            {
                                CourseID = Convert.ToInt32(reader["CourseID"]),
                                CourseName = reader["CourseName"].ToString() ?? "",
                                Duration = reader["Duration"].ToString() ?? "",
                                Price = Convert.ToDecimal(reader["Price"]),
                                Category = "التسويق والمبيعات",
                                Description = "تدريب عملي تطبيقي على أحدث استراتيجيات التسويق والمبيعات وبناء قاعدة عملاء."
                            });
                        }
                    }
                }
            }
            catch { }

            if (MarketingCourses.Count < 3)
            {
                MarketingCourses = new List<MarketingCourseRow>
                {
                    new MarketingCourseRow
                    {
                        CourseID = 101,
                        CourseName = "التسويق الرقمي وإدارة منصات التواصل (Digital Marketing)",
                        Duration = "3 أسابيع",
                        Price = 750,
                        Category = "التسويق الرقمي",
                        Description = "احتراف إنشاء الحملات الإعلانية الممولة، كتابة المحتوى التسويقي، وتحليل النتائج على فيسبوك وإنستجرام.",
                        ImageUrl = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?auto=format&fit=crop&w=700&q=80"
                    },
                    new MarketingCourseRow
                    {
                        CourseID = 102,
                        CourseName = "مهارات البيع الاحترافي والتفاوض وإقناع العملاء (Modern Sales)",
                        Duration = "أسبوعان",
                        Price = 600,
                        Category = "فنون المبيعات",
                        Description = "تعلم خطوات العملية البيعية، لغة الجسد، الرد على اعتراضات العملاء، وإغلاق الصفقات بنجاح.",
                        ImageUrl = "https://images.unsplash.com/photo-1556761175-5973dc0f32e7?auto=format&fit=crop&w=700&q=80"
                    },
                    new MarketingCourseRow
                    {
                        CourseID = 103,
                        CourseName = "إدارة علاقات العملاء وبناء العلامة التجارية (CRM & Branding)",
                        Duration = "أسبوعان",
                        Price = 650,
                        Category = "إدارة الأعمال",
                        Description = "كيفية بناء هوية تجارية قوية، الحفاظ على ولاء العملاء، واستخدام أنظمة متابعة المبيعات.",
                        ImageUrl = "https://images.unsplash.com/photo-1552664730-d307ca884978?auto=format&fit=crop&w=700&q=80"
                    }
                };
            }
        }
    }

    public class MarketingCourseRow
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = "التسويق والمبيعات";
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?auto=format&fit=crop&w=700&q=80";
    }
}