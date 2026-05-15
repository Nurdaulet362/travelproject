namespace TravelProject.Models;

public class PrivacyPageViewModel
{
    public FeedbackFormModel Feedback { get; set; } = new();

    public RegistrationFormModel Registration { get; set; } = new();
}
