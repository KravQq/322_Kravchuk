using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _322_Kravchuk.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public int Num { get; set; }
        public decimal Price { get; set; }

        // Навигационные свойства
        public virtual User User { get; set; }
        public virtual Category Category { get; set; }

        // Вычисляемое поле
        public decimal Sum => Price * Num;
    }
}