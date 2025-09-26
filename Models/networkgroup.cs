using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projectjv.Models
{
	public class networkgroup
	{
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        [Key]
        public int id { get; set; }
        public string ss_code { get; set; }
        [Display(Name = "ชั้นมัธยมศึกษาปีที่")]
        public string s_floor { get; set; }
        public int no { get; set; }
        public int? n_id { get; set; }
        public string position { get; set; }
        public string status { get; set; }
        public int u_id { get; set; }
        public DateTime lastupdate { get; set; }

        [ForeignKey("n_id")]
        public virtual network  Network { get; set; }

        /*
         * CREATE TABLE `new_schema1`.`networkgroup` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `ss_code` VARCHAR(45) NULL,
  `s_floor` VARCHAR(45) NULL,
  `no` INT NULL,
  `n_id` INT NULL,
  `position` VARCHAR(45) NULL,
  `status` VARCHAR(1) NULL,
  `u_id` INT NULL,
  `lastupdate` DATETIME NULL,
  PRIMARY KEY (`id`));
*/
    }
}

