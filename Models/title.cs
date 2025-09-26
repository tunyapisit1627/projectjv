using System;
namespace projectjv.Models
{
    public class title
    {
        public int titleId { get; set; }
        public string titleName { get; set; }
     //   public virtual ICollection<student> Students { get; set; }
        public virtual ICollection<teacher> Teachers { get; set; }
    }
}

