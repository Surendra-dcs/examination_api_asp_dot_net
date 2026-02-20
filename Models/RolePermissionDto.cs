namespace VSUAPI.Models
{
    public class RolePermissionDto
    {
        public string Mode { get; set; }
        public int MenuId { get; set; }
        public int SubMenuId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanExcel { get; set; }
    }
}
