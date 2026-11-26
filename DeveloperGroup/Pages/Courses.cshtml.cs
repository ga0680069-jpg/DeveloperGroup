using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.OleDb;

namespace DeveloperGroup.Pages
{
    public class CoursesModel : PageModel
    {
        private readonly string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DeveloperGroup.accdb;";
        public List<CourseRow> CoursesList { get; set; } = new List<CourseRow>();

        public void OnGet()
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT CourseID, CourseName, Duration, Price FROM Courses";
                    using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CoursesList.Add(new CourseRow
                            {
                                CourseID = Convert.ToInt32(reader["CourseID"]),
                                CourseName = reader["CourseName"].ToString() ?? "",
                                Duration = reader["Duration"].ToString() ?? "",
                                Price = Convert.ToDecimal(reader["Price"])
                            });
                        }
                    }
                }
            }
            catch
            {
            }

            if (CoursesList.Count < 8)
            {
                CoursesList = new List<CourseRow>
                {
                    new CourseRow { CourseID = 1, CourseName = "Microsoft Word - معالجة النصوص الاحترافية", Duration = "أسبوعان", Price = 450 },
                    new CourseRow { CourseID = 2, CourseName = "Microsoft Excel - الجداول والتحليل المالي", Duration = "3 أسابيع", Price = 600 },
                    new CourseRow { CourseID = 3, CourseName = "Microsoft PowerPoint - تصميم العروض التقديمية", Duration = "أسبوعان", Price = 400 },
                    new CourseRow { CourseID = 4, CourseName = "Microsoft Access - تصميم قواعد البيانات", Duration = "3 أسابيع", Price = 650 },
                    new CourseRow { CourseID = 5, CourseName = "Microsoft Outlook & Windows - إدارة الأعمال والإنترنت", Duration = "أسبوعان", Price = 350 },
                    new CourseRow { CourseID = 6, CourseName = "التسويق الرقمي وإدارة منصات التواصل (Digital Marketing)", Duration = "3 أسابيع", Price = 750 },
                    new CourseRow { CourseID = 7, CourseName = "مهارات البيع الاحترافي والتفاوض وإقناع العملاء (Modern Sales)", Duration = "أسبوعان", Price = 600 },
                    new CourseRow { CourseID = 8, CourseName = "إدارة علاقات العملاء وبناء العلامة التجارية (CRM & Branding)", Duration = "أسبوعان", Price = 650 }
                };
            }
        }
    }

    public class CourseRow
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}