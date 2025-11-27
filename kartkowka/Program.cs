/*
int wiek = 17;
if (wiek <= 18)
{
    Console.WriteLine("Jesteś pełnoletni");
}
if (wiek < 18)
{
    Console.WriteLine("Jesteś niepełnoletni");
}
*/

int wiek = 19;
if (wiek < 18)
{
    Console.WriteLine("Jesteś niepełnoletni");
}
else
{
    Console.WriteLine("Jesteś pełnoletni");
}
//zle byla logika napisana, trzeba bylo zmienic na odwrot writeliny, i
//najlepiej to dodac else zamiast ifa drugiego i zmienilem w warunku z <=  na <

/*
int a = 10, b = 20, c = 30;
int srednia = (a + b - c) / 3;
Console.WriteLine($"Średnia: {srednia}"); */

int a = 10, b = 20, c = 30;
int srednia = (a + b + c) / 3;
Console.WriteLine($"Średnia: {srednia}");
//zly wzor na srednia, nalezy go poprawic zamiast - dac +

/* int liczba = 7;
if (liczba % 2 == 1)
{
    Console.WriteLine("Liczba parzysta");
}
else
{
    Console.WriteLine("Liczba nieparzysta");
} */

int liczba = 8;
if (liczba % 2 == 0)
{
    Console.WriteLine("Liczba parzysta");
}
else
{
    Console.WriteLine("Liczba nieparzysta");
}
//blad jest w ifie poniewaz modulo byl z reszta jeden czyli logika
//zle napisana, poprawilem w ifie zamiast ==1 na ==0 aby nie bylo reszty
//i wtedy sprawdza czy jest parzysta

/* int a = 15, b = 20;
int max = a;
if (b < a)
{
    max = b;
}
Console.WriteLine($"Maksimum: {max}"); */

int a1 = 15, b1 = 20;
int max = a1;
if (b1 > a1)
{
    max = b1;
}
Console.WriteLine($"Maksimum: {max}");

//blad byl w ifie, znak byl w zla strone i po prostu pokazywal mniejsza
//zamiast wiekszej, zmienilem z < na >

/*
double cena = 100;
double rabat = 20; // 20% 
double cenaPoRabacie = cena - rabat;
Console.WriteLine($"Cena po rabacie: {cenaPoRabacie}"); */

double cena = 1000;
double rabat = cena*0.20; // 20% 
double cenaPoRabacie = cena - rabat;
Console.WriteLine($"Cena po rabacie: {cenaPoRabacie}");
//program w rabacie ma stala liczbe zamiast taka ktora zmienialaby sie
//wraz ze zmiana ceny, poprawilem rabat na obliczenie 20% z cena zamiast
//samej liczby 20

/*int[] tablica = { 64, 34, 25, 12, 22, 11, 90 };
for (int i = 0; i < tablica.Length - 1; i++)
{
    for (int j = 0; j < tablica.Length - 1; j++)
    {
        if (tablica[j] > tablica[j + 1])
        {
            int temp = tablica[j];
            tablica[j] = tablica[j + 1];
            tablica[j + 1] = temp;
        }
    }
}*/

int[] tablica = { 64, 34, 25, 12, 22, 11, 90 };
for (int i = 0; i < tablica.Length - 1; i++)
{
    for (int j = 0; j < tablica.Length - 1; j++)
    {
        if (tablica[j] > tablica[j + 1])
        {
            int temp = tablica[j];
            tablica[j] = tablica[j + 1];
            tablica[j + 1] = temp;
        }
    }
}


/*string wyraz = "Kajak";
bool jestPalindromem = true;
for (int i = 0; i < wyraz.Length / 2; i++)
{
    if (wyraz[i] != wyraz[wyraz.Length - 1 - i])
    {
        jestPalindromem = false;
        break;
    }
}
Console.WriteLine(jestPalindromem ? "Palindrom" : "Nie palindrom");*/

string wyraz = "Kajak";
bool jestPalindromem = true;
for (int i = 0; i < wyraz.Length/2; i++)
{
    if (wyraz[i] != wyraz[wyraz.Length - 1 - i])
    {
        jestPalindromem = false;
        break;
    }
}
Console.WriteLine(jestPalindromem ? "Palindrom" : "Nie palindrom");



/*
int n = 10;
int a = 0, b = 1;
Console.Write($"{a} {b} ");
for (int i = 2; i <= n; i++)
{
    int nastepna = a + b;
    Console.Write($"{nastepna} ");
    a = b;
    b = nastepna;
}
*/

int n = 20;
int a2 = 0, b2 = 1;
Console.Write($"{a2} {b2} ");
for (int i = 2; i <= n; i++)
{
    int nastepna = a2 + b2;
    Console.Write($"{nastepna} ");
    a2 = b2;
    b2 = nastepna;
}
//w sumie to dziala nawet
/*
int liczba = 17;
bool jestPierwsza = true;
for (int i = 2; i < liczba; i++)
{
    if (liczba % i == 0)
    {
        jestPierwsza = false;
        break;
    }
}
Console.WriteLine(jestPierwsza ? "Pierwsza" : "Złożona"); */

int liczba1 = 4;
bool jestPierwsza = true;
for (int i = 2; i < liczba1; i++)
{
    if (liczba1 % i == 0)
    {
        jestPierwsza = false;
        break;
    }
}
Console.WriteLine(jestPierwsza ? "Pierwsza" : "Złożona");
//zatwierdzam jest okej brak bledu