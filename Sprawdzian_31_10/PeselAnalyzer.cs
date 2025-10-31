namespace Sprawdzian_31_10;

public class PeselAnalyzer
{
    private string Pesel { get; set; }

    public PeselAnalyzer(string pesel)
    {
        this.Pesel = pesel;
    }

    public string GetGender()
    {
        if (this.Pesel[9] % 2 == 0)
            return "KOBIETA";
        else
            return "MĘŻCZYZNA";
    }

    public int GetControlSum()
    {
        int[] weights = new int[] { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int S = 0;
        
        for (int i = 0; i < 10; i++)
        {
            S += (this.Pesel[i] - '0') * weights[i];
        }
        
        int M = S % 10;
        int R;

        if (M == 0)
            R = 0;
        else
            R = 10 - M;

        return R;
    }

    public DateTime GetDateOfBirth()
    {
        string yearString = Pesel.Substring(0, 2);
        string monthString = Pesel.Substring(2, 2);
        string dayString = Pesel.Substring(4, 2);

        int year = int.Parse(yearString);
        int month = int.Parse(monthString);
        int day = int.Parse(dayString);

        if (month > 80)
        {
            year = 1800 + year;
            month -= 80;
        }
        else if (month > 60)
        {
            year = 2200 + year;
            month -= 60;
        }
        else if (month > 40)
        {
            year = 2100 + year;
            month -= 40;
        }
        else if (month > 20)
        {
            year = 2000 + year;
            month -= 20;
        }
        else
        {
            year = 1900 + year;
        }
        
        return new DateTime(year, month, day);
    }

    public int GetAge(DateTime dateOfBirth)
    {
        DateTime now = DateTime.Now;
        int age = now.Year - dateOfBirth.Year;

        if (now.Month < dateOfBirth.Month || (now.Month == dateOfBirth.Month && now.Day < dateOfBirth.Day))
        {
            age--;
        }

        return age;
    }
    
    public bool IsValid()
    {
        return this.GetControlSum() == (this.Pesel[10] - '0');
    }
}