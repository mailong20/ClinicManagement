namespace ClinicManagement.BO.MD
{
    public partial class CustomerGroupPriceLevelDto
    {
        public int CustomerGroupId { get; set; }
        public string CustomerGroupName { get; set; }

        public decimal Level1QtyFrom { get; set; }
        public decimal Level1QtyTo { get; set; }

        public decimal Level2QtyFrom { get; set; }
        public decimal Level2QtyTo { get; set; }

        public decimal Level3QtyFrom { get; set; }
        public decimal Level3QtyTo { get; set; }

        public decimal Level4QtyFrom { get; set; }
        public decimal Level4QtyTo { get; set; }

        public decimal Level5QtyFrom { get; set; }
        public decimal Level5QtyTo { get; set; }
    }
}
