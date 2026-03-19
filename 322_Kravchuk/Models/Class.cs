using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _322_Kravchuk.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Навигационное свойство
        public virtual ICollection<Payment> Payments { get; set; }
    }
}