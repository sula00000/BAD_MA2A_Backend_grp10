namespace BAD_MA2A_Solution_grp10.Dtos
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }   // "Admin", "Manager", "Cook", "Cyclist"
    }
}
