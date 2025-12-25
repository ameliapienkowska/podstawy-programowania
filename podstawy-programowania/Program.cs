using System;
using System.Linq;

class Program
{
    static void Main()
    {
        // odkomentuj JEDNO zadanie naraz

        // Zadanie1_Palindrom();
        // Zadanie2_SamogloskiSpolgloski();
        // Zadanie3_UsunCyfry();
        // Zadanie4_Haslo();
        // Zadanie5_BinarnyNaDziesietny();
        // Zadanie6_DziesietnyNaBinarny();
        // Zadanie7_NWD();
        // Zadanie8_LiczbaPierwsza();
        // Zadanie9_Fibonacci();
        // Zadanie10_TablicaSymetryczna();
        // Zadanie11_TablicaSrednia();
        // Zadanie12_RokPrzestepny();
        // Zadanie13_LiczbaCyfr();
        // Zadanie14_SumaCyfr();
        // Zadanie15_Potega();
        // Zadanie16_Osoba();
        // Zadanie17_Samochod();
        // Zadanie18_Prostokat();
        // Zadanie19_MatematykaStatyczna();
        // Zadanie20_BankAccount();
        // Zadanie21_PeselSprawdzenie();
        // Zadanie22_PeselDataPlec();
        // Zadanie23_RzymskieNaArabskie();
        // Zadanie24_ArabskieNaRzymskie();
        // Zadanie25_NWW();
        // Zadanie26_OdwrocLiczbe();
        // Zadanie27_TablicaNajczestsza();
        // Zadanie28_TablicaCiagJedynek();
        // Zadanie29_FunkcjaSumaParzystych();
        // Zadanie30_OOP_Dziedziczenie();

        Console.WriteLine("odkomentuj zadanie w main");
    }

    /* zadanie 1 palindrom */
    static void Zadanie1_Palindrom()
    {
        string text = "kajak";
        string rev = "";

        for (int i = text.Length - 1; i >= 0; i--)
            rev += text[i];

        Console.WriteLine(text == rev ? "palindrom" : "nie palindrom");
    }

    /* zadanie 2 samogloski i spolgloski */
    static void Zadanie2_SamogloskiSpolgloski()
    {
        string text = "programowanie";
        int sam = 0;
        int spol = 0;

        foreach (char c in text)
        {
            if ("aeiouy".Contains(c)) sam++;
            else if (char.IsLetter(c)) spol++;
        }

        Console.WriteLine(sam);
        Console.WriteLine(spol);
    }

    /* zadanie 3 usun cyfry */
    static void Zadanie3_UsunCyfry()
    {
        string text = "abc123def";
        string res = "";

        foreach (char c in text)
            if (!char.IsDigit(c))
                res += c;

        Console.WriteLine(res);
    }

    /* zadanie 4 haslo */
    static void Zadanie4_Haslo()
    {
        string pass = "Test1234";
        bool upper = false;
        bool digit = false;

        foreach (char c in pass)
        {
            if (char.IsUpper(c)) upper = true;
            if (char.IsDigit(c)) digit = true;
        }

        Console.WriteLine(pass.Length >= 8 && upper && digit ? "ok" : "slabe");
    }

    /* zadanie 5 binarny na dziesietny */
    static void Zadanie5_BinarnyNaDziesietny()
    {
        string bin = "1011";
        int w = 0;

        foreach (char c in bin)
            w = w * 2 + (c - '0');

        Console.WriteLine(w);
    }

    /* zadanie 6 dziesietny na binarny */
    static void Zadanie6_DziesietnyNaBinarny()
    {
        int n = 13;
        string bin = "";

        while (n > 0)
        {
            bin = (n % 2) + bin;
            n /= 2;
        }

        Console.WriteLine(bin);
    }

    /* zadanie 7 nwd */
    static void Zadanie7_NWD()
    {
        int a = 36;
        int b = 24;

        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }

        Console.WriteLine(a);
    }

    /* zadanie 8 liczba pierwsza */
    static void Zadanie8_LiczbaPierwsza()
    {
        int n = 17;
        bool p = n >= 2;

        for (int i = 2; i < n; i++)
            if (n % i == 0)
                p = false;

        Console.WriteLine(p ? "pierwsza" : "nie");
    }

    /* zadanie 9 fibonacci */
    static void Zadanie9_Fibonacci()
    {
        int a = 0, b = 1;

        for (int i = 0; i < 10; i++)
        {
            Console.Write(a + " ");
            int t = a + b;
            a = b;
            b = t;
        }
    }

    /* zadanie 10 tablica symetryczna */
    static void Zadanie10_TablicaSymetryczna()
    {
        int[] t = { 1, 2, 3, 2, 1 };
        bool ok = true;

        for (int i = 0; i < t.Length / 2; i++)
            if (t[i] != t[t.Length - 1 - i])
                ok = false;

        Console.WriteLine(ok);
    }

    /* zadanie 11 tablica > sredniej */
    static void Zadanie11_TablicaSrednia()
    {
        int[] t = { 2, 4, 6, 8, 10 };
        int sum = 0;

        foreach (int x in t) sum += x;
        double avg = (double)sum / t.Length;

        int c = 0;
        foreach (int x in t)
            if (x > avg) c++;

        Console.WriteLine(c);
    }

    /* zadanie 12 rok przestepny */
    static void Zadanie12_RokPrzestepny()
    {
        Console.WriteLine(CzyPrzestepny(2024));
    }

    static bool CzyPrzestepny(int r)
    {
        return (r % 4 == 0 && r % 100 != 0) || r % 400 == 0;
    }

    /* zadanie 13 liczba cyfr */
    static void Zadanie13_LiczbaCyfr()
    {
        Console.WriteLine(LiczbaCyfr(12345));
    }

    static int LiczbaCyfr(int n)
    {
        int c = 0;
        while (n != 0) { c++; n /= 10; }
        return c;
    }

    /* zadanie 14 suma cyfr */
    static void Zadanie14_SumaCyfr()
    {
        int n = 123, s = 0;
        while (n > 0) { s += n % 10; n /= 10; }
        Console.WriteLine(s);
    }

    /* zadanie 15 potega */
    static void Zadanie15_Potega()
    {
        int a = 2, b = 5, r = 1;
        for (int i = 0; i < b; i++) r *= a;
        Console.WriteLine(r);
    }

    /* zadanie 16 osoba */
    static void Zadanie16_Osoba()
    {
        Osoba o = new Osoba("jan", "kowalski", 20);
        o.PrzedstawSie();
    }

    /* zadanie 17 samochod */
    static void Zadanie17_Samochod()
    {
        Samochod s = new Samochod("audi", "a4", 2018);
        s.Opis();
    }

    /* zadanie 18 prostokat */
    static void Zadanie18_Prostokat()
    {
        Prostokat p = new Prostokat(4, 5);
        Console.WriteLine(p.Pole());
        Console.WriteLine(p.Obwod());
    }

    /* zadanie 19 statyczna matematyka */
    static void Zadanie19_MatematykaStatyczna()
    {
        Console.WriteLine(Matematyka.Dodaj(3, 4));
    }

    /* zadanie 20 bank account */
    static void Zadanie20_BankAccount()
    {
        BankAccount b = new BankAccount();
        b.Wplac(100);
        b.Wyplac(30);
        b.PokazSaldo();
    }

    /* zadanie 21 pesel dlugosc */
    static void Zadanie21_PeselSprawdzenie()
    {
        string p = "44051401458";
        Console.WriteLine(p.Length == 11);
    }

    /* zadanie 22 pesel data i plec */
    static void Zadanie22_PeselDataPlec()
    {
        string p = "44051401458";
        int plec = p[9] - '0';

        Console.WriteLine(p.Substring(4, 2) + "-" + p.Substring(2, 2) + "-" + p.Substring(0, 2));
        Console.WriteLine(plec % 2 == 0 ? "kobieta" : "mezczyzna");
    }

    /* zadanie 23 rzymskie na arabskie */
    static void Zadanie23_RzymskieNaArabskie()
    {
        string r = "xv";
        int w = 0;

        foreach (char c in r)
        {
            if (c == 'i') w += 1;
            if (c == 'v') w += 5;
            if (c == 'x') w += 10;
        }

        Console.WriteLine(w);
    }

    /* zadanie 24 arabskie na rzymskie */
    static void Zadanie24_ArabskieNaRzymskie()
    {
        int n = 12;
        string r = "";

        while (n >= 10) { r += "x"; n -= 10; }
        if (n >= 5) { r += "v"; n -= 5; }
        while (n > 0) { r += "i"; n--; }

        Console.WriteLine(r);
    }

    /* zadanie 25 nww */
    static void Zadanie25_NWW()
    {
        int a = 12, b = 18;
        int x = a, y = b;

        while (y != 0)
        {
            int t = y;
            y = x % y;
            x = t;
        }

        Console.WriteLine((a * b) / x);
    }

    /* zadanie 26 odwroc liczbe */
    static void Zadanie26_OdwrocLiczbe()
    {
        int n = 12345, r = 0;
        while (n > 0) { r = r * 10 + n % 10; n /= 10; }
        Console.WriteLine(r);
    }

    /* zadanie 27 najczestsza wartosc */
    static void Zadanie27_TablicaNajczestsza()
    {
        int[] t = { 1, 2, 2, 3, 2 };
        int best = t[0], bestc = 0;

        for (int i = 0; i < t.Length; i++)
        {
            int c = 0;
            for (int j = 0; j < t.Length; j++)
                if (t[j] == t[i]) c++;

            if (c > bestc) { bestc = c; best = t[i]; }
        }

        Console.WriteLine(best);
    }

    /* zadanie 28 najdluzszy ciag jedynek */
    static void Zadanie28_TablicaCiagJedynek()
    {
        int[] t = { 1, 1, 0, 1, 1, 1 };
        int max = 0, cur = 0;

        foreach (int x in t)
        {
            if (x == 1)
            {
                cur++;
                if (cur > max) max = cur;
            }
            else cur = 0;
        }

        Console.WriteLine(max);
    }

    /* zadanie 29 funkcja suma parzystych */
    static void Zadanie29_FunkcjaSumaParzystych()
    {
        int[] t = { 1, 2, 4, 7, 8 };
        Console.WriteLine(SumaParzystych(t));
    }

    static int SumaParzystych(int[] t)
    {
        int s = 0;
        foreach (int x in t)
            if (x % 2 == 0) s += x;
        return s;
    }

    /* zadanie 30 oop dziedziczenie */
    static void Zadanie30_OOP_Dziedziczenie()
    {
        Pojazd p = new Rower(15);
        p.Jedz();
    }
}

/* ===== klasy oop ===== */

class Osoba
{
    string imie;
    string nazwisko;
    int wiek;

    public Osoba(string i, string n, int w)
    {
        imie = i;
        nazwisko = n;
        wiek = w;
    }

    public void PrzedstawSie()
    {
        Console.WriteLine("czesc jestem " + imie + " " + nazwisko + " mam " + wiek + " lat");
    }
}

class Samochod
{
    string marka;
    string model;
    int rok;

    public Samochod(string m, string mo, int r)
    {
        marka = m;
        model = mo;
        rok = r;
    }

    public void Opis()
    {
        Console.WriteLine(marka + " " + model + " " + rok);
    }
}

class Prostokat
{
    int s, w;

    public Prostokat(int a, int b)
    {
        s = a;
        w = b;
    }

    public int Pole() { return s * w; }
    public int Obwod() { return 2 * (s + w); }
}

static class Matematyka
{
    public static int Dodaj(int a, int b)
    {
        return a + b;
    }
}

class BankAccount
{
    decimal saldo = 0;

    public void Wplac(decimal k) { saldo += k; }
    public void Wyplac(decimal k) { saldo -= k; }
    public void PokazSaldo() { Console.WriteLine(saldo); }
}

class Pojazd
{
    protected int predkosc;

    public Pojazd(int p) { predkosc = p; }

    public virtual void Jedz()
    {
        Console.WriteLine("pojazd jedzie");
    }
}

class Rower : Pojazd
{
    public Rower(int p) : base(p) { }

    public override void Jedz()
    {
        Console.WriteLine("rower jedzie z predkoscia " + predkosc);
    }
}
