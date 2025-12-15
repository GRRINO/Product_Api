using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Product_Api.Models
{
    [Table("tblProduct")]
    public class tblProduct
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string? ProductDescription { get; set; }

        public decimal Price { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string? ModifyBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        public bool IsDelete { get; set; } 
    }
    
 

}
