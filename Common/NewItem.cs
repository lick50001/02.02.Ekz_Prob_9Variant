using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Common
{
    public class NewItem
    {
        public string Title { get; set; } = "";
        public string Descr { get; set; } = "";
        public DateTime Date { get; set; }
        public string Link { get; set; } = "";
        public string Element { get; set; } = "";

        public NewItem(string title, string desc, DateTime date, string link)
        {
            Title = title;
            Desc = desc;
            Date = date;
            Link = link;
        }
        public NewItem() { }
    }
}
