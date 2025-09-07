using EventEaseApp.Pages;


namespace EventEaseApp.Services
{
    public class UserSessionService
    {
        public List<Registration.UserModel> RegisteredUsers { get; set; } = new();
        public List<string> RegisteredEvents { get; set; } = new();

        public void RegisterUser(Registration.UserModel user)
        {
            RegisteredUsers.Add(user);
        }

        public void RegisterEvent(string title)
        {
            if (!RegisteredEvents.Contains(title))
                RegisteredEvents.Add(title);
        }
    }
}
