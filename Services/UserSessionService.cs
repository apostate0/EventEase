using System.ComponentModel.DataAnnotations;

namespace EventEase.Services
{
    public class UserSessionService
    {
        public UserModel? CurrentUser { get; private set; }

        public bool IsActive => CurrentUser != null;

        public void StartSession(UserModel user)
        {
            CurrentUser = user;
        }

        public void EndSession()
        {
            CurrentUser = null;
        }

        public class UserModel
        {
            [Required(ErrorMessage = "Name is required")]
            [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address")]
            public string Email { get; set; } = string.Empty;
        }
    }
}
