namespace SomaShare.Services;

/// <summary>
/// Africanisation: Simple in-memory localisation toggling between English and isiZulu.
/// Inject as Scoped so state is per-user session.
/// </summary>
public class LocalisationService
{
    public bool IsZulu { get; private set; } = false;

    public event Action? OnLanguageChanged;

    public void Toggle()
    {
        IsZulu = !IsZulu;
        OnLanguageChanged?.Invoke();
    }

    public string T(string english, string zulu) => IsZulu ? zulu : english;

    // Common strings
    public string Home          => T("Home", "Ikhaya");
    public string Browse        => T("Browse Textbooks", "Phequlula Izincwadi");
    public string WantedAds     => T("Wanted Ads", "Izimemezelo");
    public string Dashboard     => T("My Dashboard", "Idashbhodi Yami");
    public string Login         => T("Login", "Ngena");
    public string Register      => T("Register", "Bhalisa");
    public string Logout        => T("Logout", "Phuma");
    public string PostListing   => T("Post a Listing", "Thwala Incwadi");
    public string Search        => T("Search", "Sesha");
    public string Filter        => T("Filter", "Hlunga");
    public string Price         => T("Price", "Intengo");
    public string Condition     => T("Condition", "Isimo");
    public string Campus        => T("Campus", "Ikhampasi");
    public string MakeOffer     => T("Make an Offer", "Enza Umnikelo");
    public string SaveListing   => T("Save", "Gcina");
    public string CashOnMeetup  => T("Cash on Meetup", "Imali Ekuhlanganisweni");
    public string TrustScore    => T("Community Trust Score", "Iphuzu Lokwethembana Komphakathi");
    public string LanguageLabel => IsZulu ? "Switch to English" : "Shintsha isiZulu";
}
