using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Descroption { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // nav prop

        public virtual ICollection<Photo> Photos { get; set; } = new HashSet<Photo>();

        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = default!;  // lazy loading
    }
}
