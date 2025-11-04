using System;

namespace TaskManagement
{
    public class MyTask
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public bool Completed { get; set; }
        public string FilePath { get; set; }  

        public MyTask(int id, string title, string description, DateTime date, bool completed, string filePath)
        {
            ID = id;
            Title = title;
            Description = description;
            Date = date;
            Completed = completed;
            FilePath = filePath;
        }
    }
}
