namespace MauiApp19
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        /********************************************
        nazwa funkcji: ValidateRegistrationForm
        opis funkcji: Sprawdza poprawność danych w formularzu rejestracji. Waliduje email, hasło, potwierdzenie hasła, wiek oraz akceptację regulaminu. 
        Zbiera wszystkie błędy i zwraca je w postaci listy.
        parametry: brak
        zwracany typ i opis: List<string> – lista komunikatów błędów, pusta lista oznacza brak błędów
        autor:           
        ********************************************/
        private List<string> ValidateRegistrationForm()
        {
            List<string> errors = new List<string>();

            string email = EmailEntry.Text ?? string.Empty;
            string password = PasswordEntry.Text ?? string.Empty;
            string confirmPassword = ConfirmPasswordEntry.Text ?? string.Empty;
            string ageText = AgeEntry.Text ?? string.Empty;
            bool termsAccepted = TermsCheckBox.IsChecked;

            if (string.IsNullOrWhiteSpace(email))
                errors.Add("Email nie może być pusty.");
            else if (!email.Contains("@") || !email.Contains("."))
                errors.Add("Email musi zawierać znak '@' oraz '.'.");

            if (string.IsNullOrWhiteSpace(password))
                errors.Add("Hasło nie może być puste.");
            else if (!IsPasswordStrong(password))
                errors.Add("Hasło musi mieć min. 8 znaków, zawierać cyfrę i wielką literę.");

            if (string.IsNullOrWhiteSpace(confirmPassword))
                errors.Add("Pole potwierdzenia hasła nie może być puste.");
            else if (password != confirmPassword)
                errors.Add("Hasła muszą być identyczne.");

            if (!int.TryParse(ageText, out int age))
                errors.Add("Wiek musi być liczbą.");
            else if (age < 13 || age > 120)
                errors.Add("Wiek musi być w zakresie 13–120.");

            if (!termsAccepted)
                errors.Add("Musisz zaakceptować regulamin.");

            return errors;
        }
        /********************************************
        nazwa funkcji: IsPasswordStrong
        opis funkcji: Sprawdza, czy hasło spełnia wymagania bezpieczeństwa: minimum 8 znaków, co najmniej jedna cyfra oraz co najmniej jedna wielka litera.
        parametry: password – hasło wpisane przez użytkownika
        zwracany typ i opis: bool – true, jeśli hasło jest silne, false w przeciwnym przypadku
        autor:           
        ********************************************/
        private bool IsPasswordStrong(string password)
        {

            if (password.Length < 8)
                return false;

            if (!password.Any(char.IsDigit))
                return false;

            if (!password.Any(char.IsUpper))
                return false;

            return true;
        }
        /********************************************
        nazwa funkcji: OnRegisterClicked
        opis funkcji: Obsługuje kliknięcie przycisku rejestracji. 
        Uruchamia walidację formularza, wyświetla wszystkie błędy w alercie lub informuje o sukcesie. 
        W przypadku poprawnej rejestracji czyści pola formularza.
        parametry: sender – obiekt wywołujący zdarzenie, e – argumenty zdarzenia kliknięcia
        zwracany typ i opis: void – metoda nie zwraca wartości
        autor:           
        ********************************************/
        private void OnRegisterClicked(object sender, EventArgs e)
        {
            List<string> errors = ValidateRegistrationForm();

            if (errors.Count > 0)
            {
                string errorMessage = string.Join("\n• ", errors);
                DisplayAlert("Błędy walidacji", "• " + errorMessage, "OK");
            }

            else
            {
                if (errors.Count > 0)
                {
                    string errorMessage = string.Join("\n• ", errors);
                    DisplayAlert("Błędy walidacji", "• " + errorMessage, "OK");
                }
                else
                {
                    DisplayAlert("Sukces", "Rejestracja zakończona pomyślnie!", "OK");

                    EmailEntry.Text = string.Empty;
                    PasswordEntry.Text = string.Empty;
                    ConfirmPasswordEntry.Text = string.Empty;
                    AgeEntry.Text = string.Empty;
                    TermsCheckBox.IsChecked = false;

                }

            }

        }
    }
}