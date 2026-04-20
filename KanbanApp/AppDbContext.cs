using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KanbanApp
{
    public class AppDbContext: DbContext
    {
        private readonly string _Connetionstring;
        public AppDbContext()
        {
            _Connetionstring = (@"Server=.\SQLEXPRESS;Database=KanbanDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_Connetionstring);
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
