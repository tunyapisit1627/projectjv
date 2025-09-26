using System;
using System.Text.Json.Serialization;

namespace projectjv.Models
{
	public class projectrequest
	{
        public int Id { get; set; }
        public int SubProjectId { get; set; }
        public RequestType RequestType { get; set; }
        public string Purpose { get; set; }
        public int ?ItemCount { get; set; }
        public int ?EquipmentCount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<itemdetail> itemdetail { get; set; } = new List<itemdetail>();
        // ผู้ที่เกี่ยวข้องในการขอใช้โครงการ
        public int ResponsiblePersonId { get; set; }
        public Account ResponsiblePerson { get; set; }

        public int ProcurementOfficerId { get; set; }
        public Account ProcurementOfficer { get; set; }

        public int HeadOfSubjectGroupId { get; set; }
        public Account HeadOfSubjectGroup { get; set; }

        public int DeputyDirectorId { get; set; }
        public Account DeputyDirector { get; set; }
        public List<committeemember> CommitteeMembers { get; set; } = new List<committeemember>();
        public string? OrderNumber { get; set; }
    }
    public class itemdetail
    {
        public int Id { get; set; }
        public int ?ProjectRequestId { get; set; }
        public int ?ItemNumber { get; set; }
        public string Description { get; set; }
        public int UnitCount { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal ?TotalPrice => UnitCount * UnitPrice;
        public BudgetType1 BudgetType { get; set; }
        public bool IsInPlan { get; set; }
    }
    public class committeemember
    {
        public int Id { get; set; }
        public string ?Name { get; set; }
        public string ?Position { get; set; }
        public int ?ProjectRequestId { get; set; }
        public projectrequest ?ProjectRequest { get; set; }
    }
    public enum RequestType
    {
        จัดซื้อ = 1,
        จัดจ้าง = 2,
        จัดกิจกรรม = 3
    }

    public enum BudgetType1
    {
        ค่าตอบแทน = 1,
        ค่าใช้สอย = 2,
        ค่าวัสดุ = 3,
        ค่าครุภัณฑ์ = 4
    }
}

