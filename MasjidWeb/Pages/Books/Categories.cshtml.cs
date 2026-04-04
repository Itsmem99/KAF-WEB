using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace kaf.Pages.Books
{
    public class CategoriesModel : PageModel
    {
        // تعريف فئة الكتاب لجعل البيانات منظمة
        public class BookItem
        {
            public int Id { get; set; }
            public string TitleAr { get; set; }
            public string TitleSv { get; set; }
            public string ImagePath { get; set; }
            public string GumroadUrl { get; set; }
            public string[] Categories { get; set; }
            public string BadgeAr { get; set; }
            public string BadgeSv { get; set; }
        }

        public List<BookItem> Books { get; set; }

        public void OnGet()
        {
            // شحن قائمة الكتب عند تحميل الصفحة
            // هذه البيانات يمكن جلبها لاحقاً من قاعدة بيانات بسهولة
            Books = new List<BookItem>
            {
                new BookItem {
                    Id = 1,
                    TitleAr = "ما أحد قال لي كذا",
                    TitleSv = "Ingen sa detta till mig",
                    ImagePath = "IMG_8065.jpg",
                    GumroadUrl = "https://mahalia5.gumroad.com/l/slqtcz",
                    Categories = new[] { "thoughts", "human" },
                    BadgeAr = "الأكثر مبيعاً ✨",
                    BadgeSv = "Bestseller ✨"
                },
                new BookItem {
                    Id = 2,
                    TitleAr = "الشفاء بعد علاقة مؤلمة",
                    TitleSv = "Healing efter ett förhållande",
                    ImagePath = "12345.jpg",
                    GumroadUrl = "https://mahalia5.gumroad.com/l/HEALING",
                    Categories = new[] { "feelings", "human" },
                    BadgeAr = "إصدار ملهم",
                    BadgeSv = "Inspirerande"
                },
                new BookItem {
                    Id = 5,
                    TitleAr = "شفرة روح",
                    TitleSv = "Själens Kod",
                    ImagePath = "IT.jpg",
                    GumroadUrl = "https://mahalia5.gumroad.com/l/IT",
                    Categories = new[] { "novel", "thoughts" },
                    BadgeAr = "تكنولوجيا وأدب 💻",
                    BadgeSv = "Kod möter äventyr"
                },
                new BookItem {
                    Id = 6,
                    TitleAr = "HON",
                    TitleSv = "HON",
                    ImagePath = "HON.jpg",
                    GumroadUrl = "https://mahalia5.gumroad.com/l/HON",
                    Categories = new[] { "human", "novel" },
                    BadgeAr = "قوة المرأة 🌸",
                    BadgeSv = "Kvinnlig kraft"
                }
                // يمكنك إضافة بقية الكتب هنا بنفس النمط
            };
        }
    }
}