using System.ComponentModel.DataAnnotations;

namespace Medical_Device_Safety_Recall.ViewModels
{
    // View models carry the data of a form. They are not database tables.

    // Data typed on the login form (US01)
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    // Data typed on the customer registration form (US02)
    public class RegisterViewModel
    {
        [Required, Display(Name = "Full name")]
        public string FullName { get; set; }

        public string Company { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password), Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The two passwords do not match.")]
        public string ConfirmPassword { get; set; }
    }

    // Data typed when the admin creates an employee account
    public class CreateEmployeeViewModel
    {
        [Required, Display(Name = "Full name")]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), Display(Name = "Temporary password")]
        public string Password { get; set; }
    }

    // One row of the admin user list
    public class UserListViewModel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
        public string Role { get; set; }
    }
}
